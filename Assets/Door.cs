using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    private BoxCollider2D doorCollider;
    [SerializeField] private SpriteRenderer fence;

    [SerializeField] private Sprite opendoorsprite;
    [SerializeField] private Sprite closeddoorsprite;

    void Start()
    {

        doorCollider = GetComponent<BoxCollider2D>();
        if (fence == null)
        { fence = GetComponent<SpriteRenderer>();
    } }

    public void SetDoorState(bool isOpen)
    {
        if (isOpen)
        {
            if (opendoorsprite !=null) fence.sprite = opendoorsprite ;
            doorCollider.enabled = false;
           
            
            // We can probably add a sprite change animation here
        }
        else
        {
            if(closeddoorsprite != null) fence.sprite = closeddoorsprite;
            doorCollider.enabled = true;
            
           
        }
    }

}
