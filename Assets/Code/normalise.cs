using UnityEngine;

public class normalise : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (Invert.InvertVec.y != -1f)
                return;


            Player.Instance.rb.linearVelocity *= Vector2.right; // (1, 0). nullify y
            Player.Instance.rb.gravityScale = 1f;
            Invert.InvertVec = Vector3.one; 
            Player.Instance.transform.localScale = Vector3.one;
        }
    }
}
