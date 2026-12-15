// Enemy.cs · Proyecto «Brecha AR»
// C4: avanza hacia el jugador (la cámara AR), lo ataca a corta distancia y
// muere con los disparos. Sus métodos son «virtual» para crear variantes
// (ver EnemyZigZag en Desafios).

using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Atributos")]
    [SerializeField] protected int vida = 2;
    [SerializeField] protected float velocidad = 0.35f;      // m/s
    [SerializeField] protected float distanciaAtaque = 0.6f; // m
    [SerializeField] protected int danio = 1;
    [SerializeField] protected float intervaloAtaque = 1.5f; // s
    [SerializeField] protected int puntos = 10;

    [Header("Efectos (opcionales)")]
    [SerializeField] protected Animator animator;            // trigger "Atacar"
    [SerializeField] protected GameObject efectoImpacto;
    [SerializeField] protected GameObject efectoMuerte;

    public event Action<Enemy> AlMorir;                      // para desafíos
    public EnemySpawner Spawner => spawner;

    protected Transform objetivo;
    protected EnemySpawner spawner;
    protected bool muerto;
    private float tiempoAtaque;

    public void Configurar(EnemySpawner origen, float multiplicadorVelocidad)
    {
        spawner = origen;
        velocidad *= multiplicadorVelocidad;
    }

    protected virtual void Start()
    {
        objetivo = Camera.main.transform;                    // el jugador
    }

    protected virtual void Update()
    {
        if (muerto || objetivo == null || !GameManager.Instance.Jugando) return;

        Vector3 mirar = objetivo.position - transform.position;
        mirar.y = 0f;
        if (mirar.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(mirar);

        float distancia = Vector3.Distance(transform.position, objetivo.position);
        if (distancia > distanciaAtaque)
        {
            Mover(objetivo.position);
        }
        else
        {
            tiempoAtaque -= Time.deltaTime;
            if (tiempoAtaque <= 0f)
            {
                tiempoAtaque = intervaloAtaque;
                if (animator != null) animator.SetTrigger("Atacar");
                GameManager.Instance.RecibirDanio(danio);
            }
        }
    }

    // Movimiento base: en línea recta hacia el jugador.
    protected virtual void Mover(Vector3 destino)
    {
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
    }

    public virtual void RecibirDisparo(int cantidad, Vector3 punto)
    {
        if (muerto) return;
        vida -= cantidad;
        if (efectoImpacto != null) Destroy(Instantiate(efectoImpacto, punto, Quaternion.identity), 2f);
        if (vida <= 0) Morir();
    }

    protected virtual void Morir()
    {
        muerto = true;
        GameManager.Instance.SumarPuntos(puntos);
        if (AlMorir != null) AlMorir(this);
        if (spawner != null) spawner.EnemigoEliminado();
        if (efectoMuerte != null) Destroy(Instantiate(efectoMuerte, transform.position, Quaternion.identity), 3f);
        Destroy(gameObject);
    }
}
