using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    // put this on the pressure plate yall :3
    [SerializeField] private GameObject targetDoor;
    [SerializeField] private Sprite opendoorsprite;
    [SerializeField] private Sprite closeddoorsprite;


    private void OnTriggerEnter2D(Collider2D other)
    {
        // MAKE SURE TO TAG THE HAY BAIL OR CRATE OR WHATEVER AS BLOCK YALL
        if (other.CompareTag("Block"))
        {
            //Make sure to drag the door into the field for this script
            if (targetDoor != null && targetDoor.TryGetComponent<BoxCollider2D>(out BoxCollider2D doorCollider))
            {
                doorCollider.enabled = false;
                
            }
            if (targetDoor != null && targetDoor.TryGetComponent< SpriteRenderer>(out SpriteRenderer fence)) 
            { fence.sprite = opendoorsprite; }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Block"))
        {
            if (targetDoor != null && targetDoor.TryGetComponent<BoxCollider2D>(out BoxCollider2D doorCollider))
            {
                doorCollider.enabled = true;
                
            }
            if (targetDoor != null && targetDoor.TryGetComponent<SpriteRenderer>(out SpriteRenderer fence))
            { fence.sprite = closeddoorsprite; }
        }
    }
}

