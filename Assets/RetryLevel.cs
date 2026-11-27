using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RetryLevel : MonoBehaviour
{
    // press r to retry the level.
    private void Update()
    {
        // Reload scene if the player presses the R key.
        //Keyboard.current.rKey.wasPressedThisFrame returns a boolean, a true or false value.
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            //reload the current scene, effectively giving the player another chance to play.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}