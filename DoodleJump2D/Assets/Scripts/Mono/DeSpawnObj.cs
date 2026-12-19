using UnityEngine;

public class DeSpawnObj : MonoBehaviour
{
    private void OnBecameInvisible()
    {
        if (Camera.main == null) return;
        if (transform.position.y < Camera.main.transform.position.y - Camera.main.orthographicSize)
        {
            Destroy(gameObject);
        }
    }
}
