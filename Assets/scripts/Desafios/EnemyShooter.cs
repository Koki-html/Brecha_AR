// EnemyShooter.cs · Desafío ★★★ «Proyectiles esquivables» (1 de 2)
// Se agrega a un enemigo: cada cierto tiempo, si está a tiro, lanza un
// proyectil hacia donde está el jugador EN ESE MOMENTO.

using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private EnemyProjectile proyectil;
    [SerializeField] private Transform boca;              // punto de salida
    [SerializeField] private float intervalo = 3f;
    [SerializeField] private float alcance = 4f;          // m

    private Transform objetivo;
    private float proximo;

    private void Start()
    {
        objetivo = Camera.main.transform;
        proximo = Time.time + Random.Range(1f, intervalo); // no todos a la vez
    }

    private void Update()
    {
        if (!GameManager.Instance.Jugando || objetivo == null || Time.time < proximo) return;
        if (Vector3.Distance(transform.position, objetivo.position) > alcance) return;

        proximo = Time.time + intervalo;
        Transform salida = boca != null ? boca : transform;
        EnemyProjectile p = Instantiate(proyectil, salida.position, Quaternion.identity);
        p.Lanzar(objetivo.position);
    }
}
