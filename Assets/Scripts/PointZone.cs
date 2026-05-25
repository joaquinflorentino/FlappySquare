using UnityEngine;

public class PointZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D coll) {
        if (coll.CompareTag("Player")) {
            GameManager.Instance.AddPoint();
            AudioManager.Instance.PlayPoint();
        }
    }
}
