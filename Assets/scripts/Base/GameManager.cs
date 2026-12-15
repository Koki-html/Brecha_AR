// GameManager.cs · Proyecto «Brecha AR» · Unity 2022.3 + AR Foundation 5.x
// Estado de la partida, vida, puntaje e interfaz (HUD).

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum GameState { Escaneando, Jugando, Victoria, Derrota }

public class GameManager : MonoBehaviour
{
    private const float DuracionMensaje = 3f;

    public static GameManager Instance { get; private set; }

    [Header("Jugador")]
    [SerializeField] private int vidaMaxima = 5;
    [SerializeField] private Slider hpSlider;

    [Header("Textos (TextMeshPro)")]
    [SerializeField] private TMP_Text textoVida;
    [SerializeField] private TMP_Text textoPuntaje;
    [SerializeField] private TMP_Text textoPuntajeVictoria;
    [SerializeField] private TMP_Text textoPuntajeDerrota;
    [SerializeField] private TMP_Text textoOleada;
    [SerializeField] private TMP_Text textoMunicion;
    [SerializeField] private TMP_Text textoMensaje;

    [Header("Barras")]
    [SerializeField] private GameObject panelRecarga;    // contenedor de la barra
    [SerializeField] private Slider barraRecarga;       // progreso en la estación
    [SerializeField] private GameObject panelNucleo;     // contenedor de la barra
    [SerializeField] private Slider barraNucleo;        // vida del núcleo

    [Header("Paneles")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private GameObject panelDerrota;
    [SerializeField] private TMP_Text textoRecordVictoria;
    [SerializeField] private TMP_Text textoRecordDerrota;

    
    public GameState Estado { get; private set; } = GameState.Escaneando;
    public bool Jugando => Estado == GameState.Jugando;
    public bool Arcade { get; private set; }
    public int Puntaje => puntaje;

    // Otros scripts pueden reaccionar al daño (destello, vibración…).
    public event Action AlRecibirDanio;

    private int vida;
    private int puntaje;
    private int recordPuntaje;
    private const string ClaveRecord = "BreachRot_Record";

    private Coroutine ocultarMensajeCoroutine;

    private void Awake() { Instance = this; }

    private void Start()
    {
        vida = vidaMaxima;
        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = vidaMaxima;
            hpSlider.wholeNumbers = true;
        }
        if (barraNucleo != null)
        {
            barraNucleo.minValue = 0f;
            barraNucleo.maxValue = 1f;
            barraNucleo.wholeNumbers = false;
        }
        if (barraRecarga != null)
        {
            barraRecarga.minValue = 0f;
            barraRecarga.maxValue = 1f;
            barraRecarga.wholeNumbers = false;
        }
        if (hud != null) hud.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        MostrarRecarga(0f);
        MostrarNucleo(0f);
        Mensaje("Apunta al póster del portal");
        ActualizarHUD();
        
        recordPuntaje = PlayerPrefs.GetInt(ClaveRecord, 0);
    }

    // PortalPlacer → cuando aparece el portal.
    public void IniciarPartida(EnemySpawner spawner, bool arcade)
    {
        if (Estado != GameState.Escaneando) return;
        Estado = GameState.Jugando;
        Arcade = arcade;
        if (hud != null) hud.SetActive(true);
        Mensaje("¡La brecha se abrió!");
        if (spawner != null) spawner.Comenzar(Arcade);
        else Debug.LogWarning("El Prefab del portal no tiene EnemySpawner.");
    }

    public void MostrarOleada(int numero, int total, bool Arcade)
    {
        if (textoOleada != null) textoOleada.text = "Oleada " + numero + "/" + total;
        if (!Arcade) Mensaje(numero == total ? "¡Oleada final!" : "Oleada " + numero);
    }

    public void MostrarMunicion(int actual, int maxima)
    {
        if (textoMunicion != null) textoMunicion.text = actual + " / " + maxima;
    }

    public void MostrarRecarga(float progreso)          // 0 = oculta
    {
        bool visible = progreso > 0f;
        if (panelRecarga != null) panelRecarga.SetActive(visible);
        else if (barraRecarga != null) barraRecarga.gameObject.SetActive(visible);

        if (barraRecarga != null) barraRecarga.value = Mathf.Clamp01(progreso);
    }

    public void MostrarNucleo(float vidaRelativa)       // 0 = oculta
    {
        if (panelNucleo != null) panelNucleo.SetActive(vidaRelativa > 0f);
        if (barraNucleo != null) barraNucleo.value = Mathf.Clamp01(vidaRelativa);
    }

    public void SumarPuntos(int puntos)
    {
        if (!Jugando) return;

        puntaje += puntos;

        if (puntaje > recordPuntaje)
        {
            recordPuntaje = puntaje;

            PlayerPrefs.SetInt(ClaveRecord, recordPuntaje);
            PlayerPrefs.Save();
        }

        ActualizarHUD();
    }
    public void RecibirDanio(int danio)
    {
        if (!Jugando) return;
        vida = Mathf.Max(0, vida - danio);
        ActualizarHUD();
        
                
        if (AlRecibirDanio != null) AlRecibirDanio();
        if (vida == 0) Terminar(false);
    }

    // PortalCore → cuando el núcleo es destruido.
    public void GanarPartida()
    {
        if (Jugando) Terminar(true);
    }

    private void Terminar(bool gano)
    {
        Estado = gano ? GameState.Victoria : GameState.Derrota;

        if (hud != null) hud.SetActive(true);
        OcultarHUDDePartida();

        if (panelVictoria != null) panelVictoria.SetActive(gano);
        if (panelDerrota != null) panelDerrota.SetActive(!gano);

        if (textoRecordVictoria != null)
            textoRecordVictoria.text = "Récord: " + recordPuntaje;

        if (textoRecordDerrota != null)
            textoRecordDerrota.text = "Récord: " + recordPuntaje;

        MostrarNucleo(0f);
    }

    private void OcultarHUDDePartida()
    {
        if (hud == null) return;

        foreach (Transform elemento in hud.transform)
        {
            if (elemento.gameObject == panelVictoria || elemento.gameObject == panelDerrota) continue;
            elemento.gameObject.SetActive(false);
        }
    }

    public void Reiniciar()                              // botón Reiniciar
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Mensaje(string texto)
    {
        if (textoMensaje == null) return;

        textoMensaje.text = texto;
        Transform panelMensaje = textoMensaje.transform.parent;
        if (panelMensaje == null) return;

        panelMensaje.gameObject.SetActive(true);
        if (ocultarMensajeCoroutine != null) StopCoroutine(ocultarMensajeCoroutine);
        ocultarMensajeCoroutine = StartCoroutine(OcultarMensajeDespuesDeTiempo(panelMensaje.gameObject));
    }

    private IEnumerator OcultarMensajeDespuesDeTiempo(GameObject panelMensaje)
    {
        yield return new WaitForSeconds(DuracionMensaje);
        panelMensaje.SetActive(false);
        ocultarMensajeCoroutine = null;
    }

    private void ActualizarHUD()
    {
        if (textoVida != null) textoVida.text = "Vida: " + vida;
        if (hpSlider != null) hpSlider.value = vida;
        if (textoPuntaje != null) textoPuntaje.text = "Puntaje: " + puntaje;
        if (textoPuntajeVictoria != null) textoPuntajeVictoria.text = "Puntaje: " + puntaje;
        if (textoPuntajeDerrota != null) textoPuntajeDerrota.text = "Puntaje: " + puntaje;
    }
}
