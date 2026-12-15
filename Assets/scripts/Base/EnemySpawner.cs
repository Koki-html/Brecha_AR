// EnemySpawner.cs · Proyecto «Brecha AR»
// C3: oleadas desde el portal. Al terminar la última, activa el núcleo (C6)
// y sigue enviando refuerzos mientras el núcleo resista.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Oleada
{
    public int cantidad = 5;                  // enemigos de la oleada
    public float intervalo = 3f;              // segundos entre enemigos
    public float multiplicadorVelocidad = 1f; // 1 = velocidad base
}

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy[] prefabsEnemigos;     // al menos 2 tipos (C4)
    [SerializeField] private Transform puntoSalida;
    [SerializeField] private float pausaEntreOleadas = 3f;
    [SerializeField] private List<Oleada> oleadas = new List<Oleada>
    {
        new Oleada { cantidad = 5,  intervalo = 3f,   multiplicadorVelocidad = 1f },
        new Oleada { cantidad = 8,  intervalo = 2.5f, multiplicadorVelocidad = 1.2f },
        new Oleada { cantidad = 12, intervalo = 2f,   multiplicadorVelocidad = 1.4f },
    };

    [Header("Fase final")]
    [SerializeField] private PortalCore nucleo;           // hijo del portal
    [SerializeField] private float intervaloRefuerzos = 4f;

    private int vivos;

    public bool Arcade { get; private set; }

    public void Comenzar(bool arcade) { StartCoroutine(EjecutarOleadas(arcade)); }

    private IEnumerator EjecutarOleadas(bool arcade)
    {
        Arcade = arcade;

        int OleadasInicial = oleadas.Count;

        if (Arcade == true)
        {
            for (int i = 0; i < oleadas.Count; i++)
            {
                
                GameManager.Instance.MostrarOleada(i + 1, oleadas.Count, Arcade);
                yield return new WaitForSeconds(pausaEntreOleadas);

                for (int n = 0; n < oleadas[i].cantidad; n++)
                {
                    if (!GameManager.Instance.Jugando) yield break;
                    Crear(oleadas[i].multiplicadorVelocidad);
                    yield return new WaitForSeconds(oleadas[i].intervalo);
                }
                yield return new WaitUntil(() => vivos == 0 || !GameManager.Instance.Jugando);
                if (!GameManager.Instance.Jugando) yield break;

                if (i >= OleadasInicial - 1)
                {
                    int Enemigos = oleadas[i].cantidad+3;

                    oleadas.Add(new Oleada { cantidad = Enemigos, intervalo = 1.5f, multiplicadorVelocidad = 1.6f });

                }
            }
        } else {

            for (int i = 0; i < oleadas.Count; i++)
            {
                GameManager.Instance.MostrarOleada(i + 1, oleadas.Count, Arcade);
                yield return new WaitForSeconds(pausaEntreOleadas);

                for (int n = 0; n < oleadas[i].cantidad; n++)
                {
                    if (!GameManager.Instance.Jugando) yield break;
                    Crear(oleadas[i].multiplicadorVelocidad);
                    yield return new WaitForSeconds(oleadas[i].intervalo);
                }
                yield return new WaitUntil(() => vivos == 0 || !GameManager.Instance.Jugando);
                if (!GameManager.Instance.Jugando) yield break;
            }

            if (nucleo == null) { GameManager.Instance.GanarPartida(); yield break; }

            // Fase final: el núcleo aparece y llegan refuerzos mientras resista.
            nucleo.Activar();
            float multiplicadorFinal = oleadas.Count > 0 ? oleadas[oleadas.Count - 1].multiplicadorVelocidad : 1f;
            while (nucleo.Activo && GameManager.Instance.Jugando)
            {
                yield return new WaitForSeconds(intervaloRefuerzos);
                if (nucleo.Activo && GameManager.Instance.Jugando) Crear(multiplicadorFinal);
            }
        }
    }

    private void Crear(float multiplicador)
    {
        if (prefabsEnemigos == null || prefabsEnemigos.Length == 0) return;
        Transform salida = puntoSalida != null ? puntoSalida : transform;
        Enemy prefab = prefabsEnemigos[Random.Range(0, prefabsEnemigos.Length)];
        RegistrarEnemigo(Instantiate(prefab, salida.position, salida.rotation), multiplicador);
    }

    // También lo usan scripts de desafío que crean enemigos (p. ej. SplitOnDeath).
    public void RegistrarEnemigo(Enemy enemigo, float multiplicador)
    {
        enemigo.Configurar(this, multiplicador);
        vivos++;
    }

    public void EnemigoEliminado() { vivos = Mathf.Max(0, vivos - 1); }
}
