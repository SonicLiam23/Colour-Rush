using UnityEngine;
using System.Collections;

public class Boost : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Player.Instance.Input.spd = Player.Instance.Input.baseSpd * 3f;
            Player.Instance.rb.linearVelocity *= 3f;
            StopCoroutine(SpeedDecay());
            StartCoroutine(SpeedDecay());
        }
    }
    static IEnumerator SpeedDecay()
    {
        while (Player.Instance.Input.spd > Player.Instance.Input.baseSpd)
        {
            yield return new WaitForFixedUpdate();
            Player.Instance.Input.spd -= 0.5f;
        }
    }
}
