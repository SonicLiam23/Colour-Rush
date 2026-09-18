using UnityEngine;
using TMPro;
using System.Collections;

public class End : MonoBehaviour
{
    public Transform trueStart;
    public TextMeshProUGUI tmp;
    public SpriteRenderer sp;
    Color c = Color.black;

    void Awake()
    {
        c.a = 0f;
    }

        void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Timer.Instance.StopTimer();
  
            Player.Instance.start = trueStart;
            Player.Instance.transform.localScale = Vector3.one;
            SongSwitcher.Instance.inGreen = true;

            StartCoroutine(EndGame());
        }
    }

    IEnumerator EndGame()
    {
        while (sp.color.a <= 1f)
        {
            c.a += Time.deltaTime; 
            sp.color = c;
        }
        yield return new WaitForSeconds(0.5f);
        tmp.text = "Color Rush\nGMTK 2025 submission by SonicLiam23";
        yield return new WaitForSeconds(5f);
                tmp.text = "Wait...";
        yield return new WaitForSeconds(3f);
                tmp.text = "What's happening?!";
        yield return new WaitForSeconds(3f);
                tmp.text = "It's... LOOPing?";
        yield return new WaitForSeconds(3f);
        tmp.text = "";
                while (sp.color.a > 0f)
        {
                        c.a -= Time.deltaTime; 
            sp.color = c;
        }
                  CameraMover.Instance.SetLevel(0);

                  Player.Instance.Reset(trueStart);
    }
}
