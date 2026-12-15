// GroundPulse.cs · Desafío ★★ «Onda expansiva con gesto»
// Si el jugador apunta el teléfono hacia el suelo durante 1 s, libera una
// onda que daña a todos los enemigos cercanos. Tiene tiempo de espera.

using System.Collections.Generic;
using UnityEngine;

public class GroundPulse : MonoBehaviour
{
    [SerializeField] private Camera camara;
    [SerializeField] private float tiempoApuntando = 1f;
    [SerializeField] private float radio = 2.5f;          // m
    [SerializeField] private int danio = 3;
    [SerializeField] private float enfriamiento = 20f;    // s
    [SerializeField] private LayerMask capasEnemigos = ~0;
    [SerializeField] private GameObject efectoOnda;

    private float acumulado;
    private float disponibleEn;

    private void Start() { if (camara == null) camara = Camera.main; }

    private void Update()
    {
        if (!GameManager.Instance.Jugando) return;

        // forward.y cercano a -1 = la cámara mira hacia el suelo
        bool haciaElSuelo = camara.transform.forward.y < -0.75f;
        if (haciaElSuelo && Time.time >= disponibleEn)
        {
            acumulado += Time.deltaTime;
            if (acumulado >= tiempoApuntando) Liberar();
        }
        else acumulado = 0f;
    }

    private void Liberar()
    {
        acumulado = 0f;
        disponibleEn = Time.time + enfriamiento;
        Vector3 centro = camara.transform.position;
        if (efectoOnda != null)
            Destroy(Instantiate(efectoOnda, centro + Vector3.down * 1.2f, Quaternion.identity), 2f);

        // Un enemigo puede tener varios Colliders: dañarlo una sola vez.
        HashSet<Enemy> alcanzados = new HashSet<Enemy>();
        foreach (Collider c in Physics.OverlapSphere(centro, radio, capasEnemigos))
        {
            Enemy e = c.GetComponentInParent<Enemy>();
            if (e != null && alcanzados.Add(e)) e.RecibirDisparo(danio, c.transform.position);
        }
        GameManager.Instance.Mensaje("¡Onda expansiva!");
    }
}
