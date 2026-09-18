using UnityEngine;

public class Invert : MonoBehaviour
{
    static public Vector3 InvertVec = Vector3.one;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

                
            Player.Instance.rb.linearVelocity *= Vector2.right; // (1, 0). nullify y
            Player.Instance.rb.gravityScale *= -1;
            InvertVec.y *= -1f;
            Player.Instance.transform.localScale= InvertVec;
        }
    }
}
