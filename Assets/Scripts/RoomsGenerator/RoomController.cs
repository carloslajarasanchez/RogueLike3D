using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject[] enemyPrefabs;
    public Transform[] spawnPoints; // Puntos dentro de la sala donde salen enemigos
    public List<DoorsMove> doorsInRoom; // Arrastra aquí las puertas de este prefab

    private List<GameObject> _enemiesAlive = new List<GameObject>();
    private bool _roomActive = false;
    private bool _roomCleared = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !_roomActive && !_roomCleared)
        {
            StartCoroutine(StartRoomSequence());
        }
    }

    IEnumerator StartRoomSequence()
    {
        _roomActive = true;
        Debug.Log("<color=green>SALA ACTIVADA</color>");

        // 1. Cerrar puertas (con comprobación de nulidad)
        foreach (var door in doorsInRoom)
        {
            // Si la puerta fue destruida por el sistema de duplicados, la ignoramos
            if (door != null)
            {
                door.CloseDoor();
            }
        }
        // Usamos WaitForSecondsRealtime para que no le afecte el lag de los logs
        yield return new WaitForSecondsRealtime(0.5f);

        // 2. Spawn de enemigos
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogError("Faltan Prefabs o SpawnPoints en el Inspector");
            yield break;
        }

        int amount = Random.Range(2, 6);
        for (int i = 0; i < amount; i++)
        {
            Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

            GameObject enemy = Instantiate(prefab, sp.position, Quaternion.identity);

            // IMPORTANTE: Asegúrate de que el enemigo tenga el script EnemyHealth
            Enemy health = enemy.GetComponent<Enemy>();
            if (health != null)
            {
                health.OnDeath += OnEnemyDefeated;
                _enemiesAlive.Add(enemy);
                Debug.Log("Suscrito a la muerte de: " + enemy.name);
            }
            else
            {
                Debug.LogWarning("El prefab " + prefab.name + " no tiene EnemyHealth!");
            }
        }
    }

    void OnEnemyDefeated(GameObject enemy)
    {
        // 1. Intentamos eliminarlo de la lista
        if (_enemiesAlive.Contains(enemy))
        {
            _enemiesAlive.Remove(enemy);
        }
        else
        {
            // Esto nos dirá si estamos intentando matar a un enemigo que no estaba en la lista original
            Debug.LogWarning("Se intentó eliminar a " + enemy.name + " pero no estaba en la lista de la sala.");
        }

        Debug.Log("<color=orange>Enemigos restantes: </color>" + _enemiesAlive.Count);

        // 2. Comprobación de seguridad: 
        // Usamos <= 0 por si acaso y verificamos que el objeto no sea nulo
        if (_enemiesAlive.Count <= 0)
        {
            Debug.Log("Contador llegó a cero. Llamando a ClearRoom...");
            ClearRoom();
        }
    }

    void ClearRoom()
    {
        _roomCleared = true;
        _roomActive = false;
        Debug.Log("Abriendo puertas...");
        // 3. Abrir puertas al limpiar la sala
        foreach (var door in doorsInRoom) door.OpenDoor();
    }
}
