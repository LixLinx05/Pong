using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SupabaseManager : MonoBehaviour
{
    public static SupabaseManager Instance;

    [Header("Configuración de Supabase")]
    [SerializeField] private string supabaseURL = "";
    [SerializeField] private string supabaseKey = "";

    private string accessToken;
    private string userId;

    public string UserId => userId;
    public string AccessToken => accessToken;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // REGISTRO DE JUGADOR

    public void RegistrarJugador(string alias, Action<bool, string> callback)
    {
        StartCoroutine(ProcesoRegistro(alias, callback));
    }

    private IEnumerator ProcesoRegistro(string alias, Action<bool, string> callback)
    {
        // Primero comprobamos que el alias no exista.
        bool consultaCorrecta = false;
        string jugadorExistente = "";
        string errorConsulta = "";

        yield return StartCoroutine(
            ConsultarAlias(alias, (correcto, id, error) =>
            {
                consultaCorrecta = correcto;
                jugadorExistente = id;
                errorConsulta = error;
            })
        );

        if (!consultaCorrecta)
        {
            callback(false, errorConsulta);
            yield break;
        }

        if (!string.IsNullOrEmpty(jugadorExistente))
        {
            callback(false, "Ese alias ya está registrado.");
            yield break;
        }

        // Creamos la sesión anónima.
        bool sesionCorrecta = false;
        string resultadoSesion = "";

        yield return StartCoroutine(
            CrearSesionAnonima((correcto, resultado) =>
            {
                sesionCorrecta = correcto;
                resultadoSesion = resultado;
            })
        );

        if (!sesionCorrecta)
        {
            callback(false, "Error de autenticación: " + resultadoSesion);
            yield break;
        }

        // Guardamos al jugador en la tabla.
        string url = supabaseURL + "/rest/v1/jugadores";

        RegistroRequest datos = new RegistroRequest
        {
            id_jugador = userId,
            alias = alias
        };

        string json = JsonUtility.ToJson(datos);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(
                System.Text.Encoding.UTF8.GetBytes(json)
            );

            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Prefer", "return=minimal");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                PlayerPrefs.SetString("JugadorID", userId);
                PlayerPrefs.SetString("AliasJugador", alias);
                PlayerPrefs.Save();

                callback(true, "Registro exitoso. ¡Bienvenido!");
            }
            else
            {
                callback(false, "No se pudo registrar: " +
                    request.downloadHandler.text);
            }
        }
    }

    // INICIO DE SESIÓN POR ALIAS

    public void BuscarJugador(string alias, Action<bool, string> callback)
    {
        StartCoroutine(BuscarJugadorCoroutine(alias, callback));
    }

    private IEnumerator BuscarJugadorCoroutine(
        string alias, Action<bool, string> callback)
    {
        bool consultaCorrecta = false;
        string jugadorId = "";
        string error = "";

        yield return StartCoroutine(
            ConsultarAlias(alias, (correcto, id, mensajeError) =>
            {
                consultaCorrecta = correcto;
                jugadorId = id;
                error = mensajeError;
            })
        );

        if (!consultaCorrecta)
        {
            callback(false, error);
            yield break;
        }

        if (string.IsNullOrEmpty(jugadorId))
        {
            callback(false, "No existe un jugador con ese alias.");
            yield break;
        }

        PlayerPrefs.SetString("JugadorID", jugadorId);
        PlayerPrefs.SetString("AliasJugador", alias);
        PlayerPrefs.Save();

        callback(true, "Bienvenido, " + alias + ".");
    }

    // CONSULTA DE ALIAS EN SUPABASE

    private IEnumerator ConsultarAlias(
        string alias, Action<bool, string, string> callback)
    {
        string url = supabaseURL +
            "/rest/v1/jugadores?select=id_jugador&alias=eq." +
            UnityWebRequest.EscapeURL(alias);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", "Bearer " + supabaseKey);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                callback(false, "", request.downloadHandler.text);
                yield break;
            }

            try
            {
                string respuesta = request.downloadHandler.text;

                JugadorArrayWrapper wrapper =
                    JsonUtility.FromJson<JugadorArrayWrapper>(
                        "{\"items\":" + respuesta + "}"
                    );

                if (wrapper == null || wrapper.items == null ||
                    wrapper.items.Length == 0)
                {
                    callback(true, "", "");
                }
                else
                {
                    callback(true, wrapper.items[0].id_jugador, "");
                }
            }
            catch (Exception e)
            {
                callback(false, "", e.Message);
            }
        }
    }

    // CREACIÓN DE SESIÓN ANÓNIMA

    public void IniciarSesionAnonima(Action<bool, string> callback)
    {
        StartCoroutine(CrearSesionAnonima(callback));
    }

    private IEnumerator CrearSesionAnonima(Action<bool, string> callback)
    {
        string url = supabaseURL + "/auth/v1/signup";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(
                System.Text.Encoding.UTF8.GetBytes("{}")
            );

            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                callback(false, request.downloadHandler.text);
                yield break;
            }

            try
            {
                AuthResponse respuesta =
                    JsonUtility.FromJson<AuthResponse>(
                        request.downloadHandler.text
                    );

                if (respuesta == null ||
                    string.IsNullOrEmpty(respuesta.access_token) ||
                    respuesta.user == null)
                {
                    callback(false, "No se recibió una sesión válida.");
                    yield break;
                }

                accessToken = respuesta.access_token;
                userId = respuesta.user.id;

                callback(true, userId);
            }
            catch (Exception e)
            {
                callback(false, e.Message);
            }
        }
    }

    [Serializable]
    private class RegistroRequest
    {
        public string id_jugador;
        public string alias;
    }

    [Serializable]
    private class Jugador
    {
        public string id_jugador;
    }

    [Serializable]
    private class JugadorArrayWrapper
    {
        public Jugador[] items;
    }

    [Serializable]
    private class AuthResponse
    {
        public string access_token;
        public AuthUser user;
    }

    [Serializable]
    private class AuthUser
    {
        public string id;
    }

    public void ConsultarVictorias(
    string jugadorId,
    Action<bool, int, string> callback)
    {
        StartCoroutine(ObtenerVictorias(jugadorId, callback));
    }

    private IEnumerator ObtenerVictorias(
        string jugadorId,
        Action<bool, int, string> callback)
    {
        string url = supabaseURL +
            "/rest/v1/partidas?select=wins&id_jugador=eq." +
            UnityWebRequest.EscapeURL(jugadorId) +
            "&limit=1";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", "Bearer " + supabaseKey);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                callback(false, 0, request.downloadHandler.text);
                yield break;
            }

            try
            {
                VictoriasWrapper datos =
                    JsonUtility.FromJson<VictoriasWrapper>(
                        "{\"items\":" + request.downloadHandler.text + "}"
                    );

                if (datos == null || datos.items == null ||
                    datos.items.Length == 0)
                {
                    callback(true, 0, "");
                }
                else
                {
                    callback(true, datos.items[0].wins, "");
                }
            }
            catch (Exception e)
            {
                callback(false, 0, e.Message);
            }
        }
    }

    [Serializable]
    private class VictoriasRegistro
    {
        public int wins;
    }

    [Serializable]
    private class VictoriasWrapper
    {
        public VictoriasRegistro[] items;
    }

    public void SumarWin(Action<bool, string> callback)
    {
        StartCoroutine(EnviarWin(callback));
    }

    private IEnumerator EnviarWin(Action<bool, string> callback)
    {
        // Recuperamos el ID del jugador que inició sesión
        string jugadorId = PlayerPrefs.GetString("JugadorID", "");

        if (string.IsNullOrEmpty(jugadorId))
        {
            callback(false, "No se encontró el ID del jugador.");
            yield break;
        }

        string url = supabaseURL + "/rest/v1/rpc/sumar_win";

        string json = "{\"p_jugador_id\":\"" + jugadorId + "\"}";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(
                System.Text.Encoding.UTF8.GetBytes(json)
            );

            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", "Bearer " + supabaseKey);
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                callback(true, "Victoria guardada correctamente.");
            }
            else
            {
                callback(false, request.downloadHandler.text);
            }
        }
    }
}
