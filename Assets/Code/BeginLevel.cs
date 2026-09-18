using UnityEngine;

public class BeginLevel : MonoBehaviour
{
    public int lvl;
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Timer.Instance.StartTimer();
            SongSwitcher.Instance.inGreen = false;
        }
    }    
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Timer.Instance.StopTimer();
            CameraMover.Instance.SetLevel(lvl);
            Player.Instance.start = transform;
            Player.Instance.rb.gravityScale = 1f;
            Invert.InvertVec = Vector3.one; 
            Player.Instance.transform.localScale = Vector3.one;
            SongSwitcher.Instance.inGreen = true;
        }
    }
}
