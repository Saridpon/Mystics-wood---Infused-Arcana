using UnityEngine;
using System.Collections.Generic;

public class RoomStateCheck : MonoBehaviour
{
    public List<GameObject> door = new List<GameObject>();
    public bool isRoomActive = false;
    public bool isRoomClear = false;
    public bool DoesntEnterYet = true;
    [SerializeField] private GameObject coinPrefab;
    public GameObject enemies;
    public bool spawnCoinYet = false;

    private void Start()
    {

        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.CompareTag("Door"))
            {
                door.Add(child.gameObject);
            }
        }

        if (DoesntEnterYet)
        {
            foreach (GameObject door in door)
            {
                door.SetActive(false);
            }
        }

        if (enemies.transform.childCount == 0)
        {
            spawnCoinYet = true;   
        }

        DoorState();

    }

    private void Update()
    {
        #if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F8))
        {
            isRoomActive = !isRoomActive;
            Debug.Log("Room Active: " + isRoomActive);
            isRoomClear = !isRoomClear;
            DoorState();
        }
        #endif
        if (enemies.transform.childCount == 0)
        {
            isRoomActive = false;
            isRoomClear = true;
            if(!spawnCoinYet)
            {
                var trigger = GetComponentInChildren<RoomTrigger>();
                var offset = trigger && trigger.footprint == RoomTrigger.Shape.Pit
                    ? Vector3.back * 3.3f : Vector3.zero;
                SpawnCoin(transform.position + offset);
                spawnCoinYet = true;
            }
            DoorState();
        }
    }
    public void SpawnCoin(Vector3 position)
    {
        if (coinPrefab == null)
        {
            return;
        }

        Instantiate(coinPrefab, position, Quaternion.identity);
    }
    public void DoorState()
    {
        if (isRoomClear)
        {
            foreach (GameObject door in door)
            {
                door.SetActive(false);
            }
        }
        else if (isRoomActive)
        {
            foreach (GameObject door in door)
            {
                door.SetActive(true);
            }
        }
    }


}



