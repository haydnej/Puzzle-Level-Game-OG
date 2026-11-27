using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    //declear a private variable to hold the message, editor editable
    [SerializeField] private GameObject message;

    public void Show()
    {
        // Show the message.
        message.SetActive(true);
    }
}