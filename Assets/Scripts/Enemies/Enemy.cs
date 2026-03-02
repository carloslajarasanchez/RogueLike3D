using System;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public event Action<GameObject> OnDeath;
    [SerializeField] protected int health = 3;
    protected Transform player; // Compartido con las hijas

    protected virtual void Start()
    {
        // Buscamos al jugador por el Tag
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    public void TakeDamage()
    {
        health--;
        if (health <= 0) Die();
    }

    public virtual void Die()
    {
        Debug.Log("Enemigo eliminado");
        OnDeath?.Invoke(this.gameObject);
        Destroy(this.gameObject);
    }
}