using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoginManager : MonoBehaviour
{
    [Header("Elementos de la pantalla")]
    [SerializeField] private TMP_InputField campoAlias;
    [SerializeField] private Button botonIniciarSesion;
    [SerializeField] private Button botonRegistrarse;
    [SerializeField] private Button botonSalir;
    [SerializeField] private TMP_Text mensaje;

    private void Start()
    {
        botonIniciarSesion.onClick.AddListener(IniciarSesion);
        botonRegistrarse.onClick.AddListener(Registrarse);
        botonSalir.onClick.AddListener(Salir);
    }

    private void IniciarSesion()
    {
        string alias = campoAlias.text.Trim();

        if (string.IsNullOrEmpty(alias))
        {
            mensaje.text = "Escribe tu alias.";
            return;
        }

        if (SupabaseManager.Instance == null)
        {
            mensaje.text = "No se encontró la conexión con Supabase.";
            return;
        }

        mensaje.text = "Buscando jugador...";

        SupabaseManager.Instance.BuscarJugador(alias, (correcto, resultado) =>
        {
            mensaje.text = resultado;

            if (correcto)
            {
                StartCoroutine(CargarMenu());
            }
        });
    }

    private void Registrarse()
    {
        string alias = campoAlias.text.Trim();

        if (string.IsNullOrEmpty(alias))
        {
            mensaje.text = "Escribe tu alias.";
            return;
        }

        if (SupabaseManager.Instance == null)
        {
            mensaje.text = "No se encontró la conexión con Supabase.";
            return;
        }

        mensaje.text = "Registrando jugador...";

        SupabaseManager.Instance.RegistrarJugador(alias, (correcto, resultado) =>
        {
            mensaje.text = resultado;

            if (correcto)
            {
                StartCoroutine(CargarMenu());
            }
        });
    }

    private IEnumerator CargarMenu()
    {
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene("MenuInicio");
    }

    private void Salir()
    {
        Application.Quit();
    }
}