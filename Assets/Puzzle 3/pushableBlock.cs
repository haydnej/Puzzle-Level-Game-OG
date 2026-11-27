using System.Collections;
using UnityEngine;


public class pushableBlock : MonoBehaviour
{
    public float moveSpeed = 5f;

    
    public void MoveTo(Vector3 targetPosition)
    {
        StartCoroutine(Slide(targetPosition));
    }

    IEnumerator Slide(Vector3 targetPosition)
    {
        while (transform.position != targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
