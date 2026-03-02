using UnityEngine;

public class EnemyFollower : Enemy // Hereda de Enemy
{
    [SerializeField] private float speed = 3f;

    void Update()
    {
        if (player != null)
        {
            // Mirar al jugador
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
            // Moverse hacia adelante
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }
}