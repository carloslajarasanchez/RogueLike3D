using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorsSpawnController : MonoBehaviour
{
    // Usamos una variable estática para dar un ID único a cada puerta
    // Esto nos servirá para decidir cuál se queda y cuál se va
    private int _doorID;
    private static int _idCounter = 0;

    private void Start()
    {
        _doorID = _idCounter++;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Importante: Asegúrate de que el Tag sea "Doors" (o el que uses)
        if (other.CompareTag("Doors"))
        {
            DoorsSpawnController otherDoor = other.GetComponent<DoorsSpawnController>();

            if (otherDoor != null)
            {
                if (this._doorID > otherDoor._doorID)
                {
                    Debug.Log("Puerta duplicada detectada. Eliminando redundancia.");
                    Destroy(gameObject);
                }
            }
        }
    }
}
