using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private TMP_Text textoBienvenida;
    [SerializeField] private TMP_Text numeroVictorias;
    [SerializeField] private Button botonJugar;
    [SerializeField] private Button botonSalir;

    private void CargarDatosJugador()
    {
        string alias = PlayerPrefs.GetString("AliasJugador", "Jugador");
        string jugadorId = PlayerPrefs.GetString("JugadorID", "");

        textoBienvenida.text = "Bienvenido, " + alias;
        numeroVictorias.text = "...";

        if (string.IsNullOrEmpty(jugadorId))
        {
            numeroVictorias.text = "0";
            Debug.LogError("No se encontró el ID del jugador.");
            return;
        }

        SupabaseManager.Instance.ConsultarVictorias(
            jugadorId,
            (correcto, victorias, error) =>
            {
                if (correcto)
                {
                    numeroVictorias.text = victorias.ToString();
                }
                else
                {
                    numeroVictorias.text = "Error";
                    Debug.LogError("Error al consultar victorias: " + error);
                }
            }
        );
    }

    private void Jugar()
    {
        SceneManager.LoadScene("SampleScene");
    }

    private void Salir()
    {
        SceneManager.LoadScene("Login");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        botonJugar.onClick.AddListener(Jugar);
        botonSalir.onClick.AddListener(Salir);

        CargarDatosJugador();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
