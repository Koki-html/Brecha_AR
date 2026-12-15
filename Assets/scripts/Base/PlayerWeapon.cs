// PlayerWeapon.cs · Proyecto «Brecha AR»
// C5: disparo desde la mira (centro de la pantalla) con cadencia y
// munición limitada. Se recarga en la estación (RechargeStation).

using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private Camera camara;
    [SerializeField] private int danio = 1;
    [SerializeField] private float alcance = 15f;
    [SerializeField] private float cadencia = 0.25f;        // s entre disparos
    [SerializeField] private int municionMaxima = 12;       // cargador
    [SerializeField] private LayerMask capasObjetivo = ~0;  // capa «Enemigos»

    [Header("Efectos (opcionales)")]
    [SerializeField] private Transform modeloArma;          // hijo de Main Camera
    [SerializeField] private float retroceso = 0.02f;
    [SerializeField] private ParticleSystem fogonazo;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoDisparo;
    [SerializeField] private AudioClip sonidoVacio;
    [SerializeField] private AudioClip sonidoRecarga;

    private int municion;
    private float proximoDisparo;
    private Vector3 posicionArma;

    public bool CargadorLleno => municion == municionMaxima;

    private void Start()
    {
        if (camara == null) camara = Camera.main;
        if (modeloArma != null) posicionArma = modeloArma.localPosition;
        municion = municionMaxima;
        GameManager.Instance.MostrarMunicion(municion, municionMaxima);
    }

    private void Update()
    {
        if (modeloArma != null)
            modeloArma.localPosition = Vector3.Lerp(modeloArma.localPosition, posicionArma, 10f * Time.deltaTime);
    }

    // Botón «Disparar» → On Click
    public void Disparar()
    {
        if (!GameManager.Instance.Jugando || Time.time < proximoDisparo) return;
        proximoDisparo = Time.time + cadencia;

        if (municion <= 0)
        {
            Sonar(sonidoVacio);
            GameManager.Instance.Mensaje("¡Sin munición! Busca la estación");
            return;
        }
        municion--;
        GameManager.Instance.MostrarMunicion(municion, municionMaxima);

        if (fogonazo != null) fogonazo.Play();
        Sonar(sonidoDisparo);
        if (modeloArma != null) modeloArma.localPosition = posicionArma - Vector3.forward * retroceso;

        Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(rayo, out RaycastHit impacto, alcance, capasObjetivo))
        {
            Enemy enemigo = impacto.collider.GetComponentInParent<Enemy>();
            if (enemigo != null) { enemigo.RecibirDisparo(danio, impacto.point); return; }

            PortalCore nucleo = impacto.collider.GetComponentInParent<PortalCore>();
            if (nucleo != null) nucleo.RecibirDisparo(danio, impacto.point);
        }
    }

    // RechargeStation → al completar la recarga.
    public void RecargarCompleto()
    {
        municion = municionMaxima;
        GameManager.Instance.MostrarMunicion(municion, municionMaxima);
        Sonar(sonidoRecarga);
    }

    private void Sonar(AudioClip clip)
    {
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }
}
