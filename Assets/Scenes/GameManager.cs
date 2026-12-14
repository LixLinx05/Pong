using UnityEngine;
using TMPro;
using System.Collections;
using System.Diagnostics;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text PlayerScoreText;
    [SerializeField] private TMP_Text BotScoreText;
    private int PlayerScore = 0;
    private int BotScore = 0;
    private int CurrentRound = 1;
    private bool RoundFinish = false;
    [SerializeField] private Ball ball;
    [SerializeField] private Bot bot;
    [SerializeField] private TMP_Text RoundText;
    [SerializeField] private TMP_Text VictoriaText;
    [SerializeField] private Button BotonInicio;
    [SerializeField] private Button BotonReinicio;
    [Header("Sonidos")]
    [SerializeField] private AudioSource reproductor;
    [SerializeField] private AudioClip sonidoPaddle;
    [SerializeField] private AudioClip sonidoPunto;
    [SerializeField] private AudioClip sonidoPared;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScoreUI();
        UpdateRoundUI();
        bot.SetDifficulty(CurrentRound);
        VictoriaText.gameObject.SetActive(false);
        BotonInicio.onClick.AddListener(Inicio);
        BotonReinicio.onClick.AddListener(Reiniciar);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateScoreUI()
    {
        PlayerScoreText.text = PlayerScore.ToString();
        BotScoreText.text = BotScore.ToString();
    }

    public void AddPlayerPoint()
    {
        PlayerScore++;
        UpdateScoreUI();
        SonidoPunto();
        if (PlayerScore >= 3)
        {
            StartCoroutine(PlayerWon());
        }
    }

    public void AddBotPoint()
    {
        BotScore++;
        UpdateScoreUI();
        SonidoPunto();
        if (BotScore >= 3)
        {
            StartCoroutine(BotWon());
        }
    }

    IEnumerator BotWon()
    {
        RoundFinish = true;
        yield return new WaitForSeconds(2f);
        CurrentRound = 1;
        ResetRound();
    }

    IEnumerator PlayerWon()
    {
        RoundFinish = true;

        yield return new WaitForSeconds(2f);

        if (CurrentRound < 3)
        {
            CurrentRound++;
            ResetRound();
        }
        else
        {
            UnityEngine.Debug.Log("¡Ganaste la run!");

            // Mostrar mensaje de victoria
            VictoriaText.gameObject.SetActive(true);

            //Mostrar botones de win
            BotonInicio.gameObject.SetActive(true);
            BotonReinicio.gameObject.SetActive(true);

            // Detener el movimiento del juego
            Time.timeScale = 0f;

            // Guardar victoria en Supabase
            if (SupabaseManager.Instance != null)
            {
                SupabaseManager.Instance.SumarWin((correcto, mensaje) =>
                {
                    if (correcto)
                    {
                        UnityEngine.Debug.Log(mensaje);
                    }
                    else
                    {
                        UnityEngine.Debug.LogError(
                            "Error al guardar victoria: " + mensaje
                        );
                    }
                });
            }
        }
    }

    void ResetRound()
    {
        PlayerScore = 0;
        BotScore = 0;
        RoundFinish = false;
        UpdateScoreUI();
        UpdateRoundUI();
        bot.SetDifficulty(CurrentRound);
        ball.ResetBall();
    }

    void UpdateRoundUI()
    {
        RoundText.text = "RONDA " + CurrentRound;
    }

    private void Reiniciar()
    {
        SceneManager.LoadScene("SampleScene");
        ResetRound();
        VictoriaText.gameObject.SetActive(false);
        BotonInicio.gameObject.SetActive( false);
        BotonReinicio.gameObject.SetActive( false);
        Time.timeScale = 1f;
    }

    private void Inicio()
    {
        SceneManager.LoadScene("MenuInicio");
    }

    public void SonidoPaddle()
    {
        reproductor.PlayOneShot(sonidoPaddle);
    }

    public void SonidoPunto()
    {
        reproductor.PlayOneShot(sonidoPunto);
    }

    public void SonidoPared()
    {
        reproductor.PlayOneShot(sonidoPared);
    }
}
