// WeakPoint.cs · Desafío ★★ «Punto débil»
// Va en un hijo del enemigo con su PROPIO Collider pequeño (cabeza, ojo,
// núcleo brillante). PlayerWeapon multiplica el daño si acierta aquí.
//
// En PlayerWeapon.Disparar(), reemplaza el daño por:
//   WeakPoint punto = impacto.collider.GetComponent<WeakPoint>();
//   int dano = punto != null ? punto.Calcular(danio) : danio;
//   enemigo.RecibirDisparo(dano, impacto.point);

using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    [SerializeField] private float multiplicador = 2f;
    [SerializeField] private GameObject efectoCritico;   // opcional

    public int Calcular(int danioBase)
    {
        if (efectoCritico != null)
            Destroy(Instantiate(efectoCritico, transform.position, Quaternion.identity), 1.5f);
        return Mathf.RoundToInt(danioBase * multiplicador);
    }
}
