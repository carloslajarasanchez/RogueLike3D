using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomSpawner : MonoBehaviour
{
    [SerializeField] private int _openSide;
    // 1 = down, 2 = up, 3 = left, 4 = right

    private RoomTemplates _roomTemplates;
    private int _rand;
    private bool _spawned = false;

    // Start is called before the first frame update
    private void Awake()
    {
        GameObject roomsObj = GameObject.FindGameObjectWithTag("Rooms");
        if (roomsObj != null)
        {
            _roomTemplates = roomsObj.GetComponent<RoomTemplates>();
        }
        else
        {
            Debug.LogError("No se encontró el objeto con el Tag 'Rooms'. Asegúrate de que existe en la escena.");
        }
    }
    void Start()
    {
        //_roomTemplates = GameObject.FindGameObjectWithTag("Rooms").GetComponent<RoomTemplates>();
        Invoke("Spawn", 0.1f);
    }

    // Update is called once per frame
    private void Spawn()
    {
        if (!_spawned)
        {
            switch (_openSide)
            {
                case 1:
                    // Necesitamos puerta abajo
                    _rand = Random.Range(0, _roomTemplates.BottomRooms.Length);
                    Instantiate(_roomTemplates.BottomRooms[_rand], transform.position, _roomTemplates.BottomRooms[_rand].transform.rotation);
                    break;
                case 2:
                    // Necesitamos puerta arriba
                    _rand = Random.Range(0, _roomTemplates.TopRooms.Length);
                    Instantiate(_roomTemplates.TopRooms[_rand], transform.position, _roomTemplates.TopRooms[_rand].transform.rotation);
                    break;
                case 3:
                    // Necesitamos puerta izquierda
                    _rand = Random.Range(0, _roomTemplates.LeftRooms.Length);
                    Instantiate(_roomTemplates.LeftRooms[_rand], transform.position, _roomTemplates.LeftRooms[_rand].transform.rotation);
                    break;
                case 4:
                    // Necesitamos puerta derecha
                    _rand = Random.Range(0, _roomTemplates.RightRooms.Length);
                    Instantiate(_roomTemplates.RightRooms[_rand], transform.position, _roomTemplates.RightRooms[_rand].transform.rotation);
                    break;
            }
            _spawned = true;
        }
    }

    /// <summary>

    /// Para no instanciar 2 en el mismo sitio

    /// </summary>

    /// <param name="other"></param>

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpawnPoint"))
        {
            // Si yo aún no he spawneado y el otro tampoco, o si hay conflicto:
            if (other.GetComponent<RoomSpawner>()._spawned == false && _spawned == false)
            {
                // Solo si no hay ninguna sala ya en esta posición
                if (!Physics.CheckSphere(transform.position, 1f, LayerMask.GetMask("Room")))
                {
                    Instantiate(_roomTemplates.ClosedRoom, transform.position, Quaternion.identity);
                }
            }
            _spawned = true;
            // No destruyas el objeto inmediatamente, deja que el sistema termine el frame
        }
    }
}
