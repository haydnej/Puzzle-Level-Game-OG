using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private GameOverUI gameOverUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        
       
            other.GetComponent<SpriteRenderer>().enabled = false;
            //other.GetComponent<Animator>().enabled = false;

            var rigidbody = other.GetComponent<Rigidbody2D>();
            rigidbody.linearVelocity = Vector2.zero;
            rigidbody.simulated = false;

            foreach (var characterCollider in other.GetComponents<Collider2D>())
            {
                characterCollider.enabled = false;
            }

            // Show text.
            gameOverUI.Show();
        
    }
}