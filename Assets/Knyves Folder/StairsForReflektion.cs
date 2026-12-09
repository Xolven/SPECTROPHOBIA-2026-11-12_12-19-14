using UnityEngine;

public class StairsForReflektion : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out ReflektionPath ai))
        {
            ai.currentStairs = GetComponent<Collider2D>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out ReflektionPath ai))
        {
            ai.currentStairs = null;
        }
    }
}
