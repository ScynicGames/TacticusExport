using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using TacticusExport.Services;

namespace TacticusExport.Api;

/// <summary>Erreur dont le message peut être montré tel quel à l'utilisateur.</summary>
public sealed class ErreurTacticus : Exception
{
    private readonly string _francais;
    private readonly string _anglais;

    public ErreurTacticus(string francais, string anglais, Exception? cause = null) : base(francais, cause)
    {
        _francais = francais;
        _anglais = anglais;
    }

    public override string Message => Langue.T(_francais, _anglais);
}

/// <summary>Appelle l'API officielle de Tacticus (lecture seule).</summary>
public sealed class ClientTacticus
{
    private const string UrlJoueur = "https://api.tacticusgame.com/api/v1/player";

    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _http;

    public ClientTacticus(HttpMessageHandler? gestionnaire = null)
    {
        // Sans redirection : la clé ne peut partir vers aucune autre adresse
        _http = new HttpClient(gestionnaire ?? new HttpClientHandler { AllowAutoRedirect = false });
        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<ReponseJoueur> LireJoueurAsync(string cleApi)
    {
        cleApi = cleApi.Trim();
        if (cleApi.Length == 0)
            throw new ErreurTacticus("Saisis d'abord ta clé API.", "Enter your API key first.");
        if (cleApi.Any(c => c <= ' ' || c > '~'))
            throw new ErreurTacticus("La clé API contient des caractères inattendus : recopie-la depuis le site.",
                "The API key contains unexpected characters: copy it again from the website.");

        try
        {
            using var requete = new HttpRequestMessage(HttpMethod.Get, UrlJoueur);
            requete.Headers.Add("X-API-KEY", cleApi);
            requete.Headers.Add("Accept", "application/json");

            using HttpResponseMessage reponse = await _http.SendAsync(requete);

            if (reponse.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
                throw new ErreurTacticus(
                    "Clé refusée par Tacticus. Vérifie qu'elle est complète, non expirée, et créée avec le droit « Player ».",
                    "Key rejected by Tacticus. Check that it is complete, not expired, and created with the \"Player\" permission.");
            if (!reponse.IsSuccessStatusCode)
                throw new ErreurTacticus(
                    $"Le serveur Tacticus a répondu par une erreur ({(int)reponse.StatusCode}). Réessaie dans quelques minutes.",
                    $"The Tacticus server returned an error ({(int)reponse.StatusCode}). Try again in a few minutes.");

            string json = await reponse.Content.ReadAsStringAsync();
            ReponseJoueur? donnees = JsonSerializer.Deserialize<ReponseJoueur>(json, Options);
            if (donnees?.Player is null)
                throw new ErreurTacticus("La réponse de Tacticus ne contient pas de données de joueur.",
                    "The Tacticus response contains no player data.");
            return donnees;
        }
        catch (HttpRequestException ex)
        {
            throw new ErreurTacticus("Impossible de joindre Tacticus. Vérifie ta connexion Internet.",
                "Cannot reach Tacticus. Check your Internet connection.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ErreurTacticus("Tacticus met trop de temps à répondre. Réessaie plus tard.",
                "Tacticus is taking too long to respond. Try again later.", ex);
        }
        catch (JsonException ex)
        {
            throw new ErreurTacticus("Réponse illisible : le format de l'API a peut-être changé.",
                "Unreadable response: the API format may have changed.", ex);
        }
    }
}
