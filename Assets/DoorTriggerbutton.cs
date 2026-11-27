using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorTriggerbutton : MonoBehaviour
{
    [SerializeField] private Dooractive door;

    private void Update()
    {
       if(Input.GetKeyDown(KeyCode.Space))
        {
            door.OpenDoor();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            door.ClosedDoor();
        }
    }

}
