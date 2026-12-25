using UnityEngine;

public class EnterRoomTrigger : MonoBehaviour
{
    public RoomStateCheck roomStateCheck;
    public GameObject enemies;

    public void Start()
    {
        if (enemies.transform.childCount == 0)
        {
            roomStateCheck.isRoomActive = false;
            roomStateCheck.isRoomClear = true;
        }
    }
    bool enterRoomForTheFirstTime = true;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RoomStateCheck roomStateCheck = GetComponentInParent<RoomStateCheck>();
            if (enterRoomForTheFirstTime && enemies.transform.childCount != 0)
            {
                roomStateCheck.isRoomActive = true;
                roomStateCheck.isRoomClear = false;
                enterRoomForTheFirstTime = false;
                Debug.Log("Enter the room");
                roomStateCheck.DoorState();
                roomStateCheck.DoesntEnterYet = false;
            }
            else
            {
                enterRoomForTheFirstTime = false;
            }
        }
    }
}
