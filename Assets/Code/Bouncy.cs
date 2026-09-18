using UnityEngine;

public class Bouncy : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Player.Instance.Bounce(5f);
        }
    }
}
