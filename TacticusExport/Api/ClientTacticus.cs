using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TacticusExport.Api;

/// <summary>Erreur dont le message peut être montré tel quel à l'utilisateur.</summary>
public sealed class ErreurTacticus : Exception
{
    public ErreurTacticus(string message, Exception? cause = null) : base(message, cause) { }
}

/// <summary>Appelle l'API officielle de Tacticus (lecture seule).</summary>
public sealed class ClientTacticus
{
    private const string UrlJoueur = "https://api.tacticusgame.com/api/v1/player";

    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _http;

    public ClientTacticus(HttpMessageHandler? gestionnaire = null)
    {
        _http = gestionnaire is null ? new HttpClient() : new HttpClient(gestionnaire);
        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<ReponseJoueur> LireJoueurAsync(string cleApi)
    {
        cleApi = cleApi.Trim();
        if (cleApi.Length == 0)
            throw new ErreurTacticus("Saisis d'abord ta clé API.");
        if (cleApi.Any(c => c <= ' ' || c > '~'))
            throw new ErreurTacticus("La clé API contient des caractères inattendus : recopie-la depuis le site.");

        try
        {
            using var requete = new HttpRequestMessage(HttpMethod.Get, UrlJoueur);
            requete.Headers.Add("X-API-KEY", cleApi);
            requete.Headers.Add("Accept", "application/json");

            using HttpResponseMessage reponse = await _http.SendAsync(requete);

            if (reponse.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
                throw new ErreurTacticus(
                    "Clé refusée par Tacticus. Vérifie qu'elle est complète, non expirée, et créée avec le droit « Player ».");
            if (!reponse.IsSuccessStatusCode)
                throw new ErreurTacticus(
                    $"Le serveur Tacticus a répondu par une erreur ({(int)reponse.StatusCode}). Réessaie dans quelques minutes.");

            string json = await reponse.Content.ReadAsStringAsync();
            ReponseJoueur? donnees = JsonSerializer.Deserialize<ReponseJoueur>(json, Options);
            if (donnees?.Player is null)
                throw new ErreurTacticus("La réponse de Tacticus ne contient pas de données de joueur.");
            return donnees;
        }
        catch (HttpRequestException ex)
        {
            throw new ErreurTacticus("Impossible de joindre Tacticus. Vérifie ta connexion Internet.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ErreurTacticus("Tacticus met trop de temps à répondre. Réessaie plus tard.", ex);
        }
        catch (JsonException ex)
        {
            throw new ErreurTacticus("Réponse illisible : le format de l'API a peut-être changé.", ex);
        }
    }
}
