using System.Collections;
using UnityEngine;

public class EnemyShooter : Enemy // Hereda de Enemy
{
    [Header("Ajustes de Tirador")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float speed = 4f;

    private Vector3 targetPosition;
    private bool isMoving = false;

    protected override void Start()
    {
        base.Start(); // Ejecuta el Start de la clase Enemy
        StartCoroutine(ShootingRoutine());
    }

    IEnumerator ShootingRoutine()
    {
        while (true)
        {
            // 1. Disparar
            if (player != null)
            {
                transform.LookAt(player);
                Shoot();
            }

            yield return new WaitForSeconds(1f);

            // 2. Moverse a sitio aleatorio
            targetPosition = transform.position + new Vector3(Random.Range(-5, 5), 0, Random.Range(-5, 5));
            isMoving = true;

            // Esperar mientras llega al sitio o pasan 2 segundos
            yield return new WaitForSeconds(fireRate);
            isMoving = false;
        }
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}