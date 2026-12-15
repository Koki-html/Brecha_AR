// PortalCore.cs · Proyecto «Brecha AR»
// C6: núcleo del portal. Aparece tras la última oleada; al destruirlo se
// cierra la brecha y se gana la partida. Va como hijo del Prefab Portal,
// con un Collider en la capa «Enemigos».

using UnityEngine;

public class PortalCore : MonoBehaviour
{
    [SerializeField] private int vidaMaxima = 30;
    [SerializeField] private GameObject modeloNucleo;      // se oculta hasta activarse
    [SerializeField] private Collider colisionador;
    [SerializeField] private GameObject efectoImpacto;
    [SerializeField] private GameObject efectoDestruccion;

    private int vida;
    public bool Activo { get; private set; }

    private void Awake() { Mostrar(false); }

    // EnemySpawner → al terminar la última oleada.
    public void Activar()
    {
        vida = vidaMaxima;
        Activo = true;
        Mostrar(true);
        GameManager.Instance.MostrarNucleo(1f);
        GameManager.Instance.Mensaje("¡Destruye el núcleo para cerrar la brecha!");
    }

    // PlayerWeapon → cuando el disparo acierta en el núcleo.
    public void RecibirDisparo(int cantidad, Vector3 punto)
    {
        if (!Activo) return;
        vida -= cantidad;
        if (efectoImpacto != null) Destroy(Instantiate(efectoImpacto, punto, Quaternion.identity), 2f);
        GameManager.Instance.MostrarNucleo((float)vida / vidaMaxima);
        if (vida > 0) return;

        Activo = false;
        if (efectoDestruccion != null)
            Destroy(Instantiate(efectoDestruccion, transform.position, Quaternion.identity), 4f);
        Mostrar(false);
        GameManager.Instance.GanarPartida();
    }

    private void Mostrar(bool visible)
    {
        if (modeloNucleo != null) modeloNucleo.SetActive(visible);
        if (colisionador != null) colisionador.enabled = visible;
    }
}
