using UnityEngine;

public class EnemyBullet : Projectile
{
    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Aquí llamarías a la vida del jugador
            Debug.Log("Jugador Dañado");
            Deactivate();
        }
        Deactivate();
    }
}