// EnemyProjectile.cs · Desafío ★★★ «Proyectiles esquivables» (2 de 2)
// Viaja en línea recta hacia la posición que tenía el jugador al ser
// lanzado. Si el jugador se inclina o se agacha a tiempo, lo esquiva.

using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float velocidad = 1.2f;      // m/s: lento para reaccionar
    [SerializeField] private int danio = 1;
    [SerializeField] private float radioImpacto = 0.25f;  // m
    [SerializeField] private float vidaUtil = 6f;         // s

    private Vector3 direccion;
    private Transform jugador;

    public void Lanzar(Vector3 destino)
    {
        direccion = (destino - transform.position).normalized;
        jugador = Camera.main.transform;
        Destroy(gameObject, vidaUtil);
    }

    private void Update()
    {
        transform.position += direccion * velocidad * Time.deltaTime;
        if (jugador == null || !GameManager.Instance.Jugando) return;

        if (Vector3.Distance(transform.position, jugador.position) < radioImpacto)
        {
            GameManager.Instance.RecibirDanio(danio);
            Destroy(gameObject);
        }
    }
}
