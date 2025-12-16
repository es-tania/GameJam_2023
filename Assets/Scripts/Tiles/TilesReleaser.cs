using UnityEngine;

public class TilesReleaser : MonoBehaviour
{
    [SerializeField] private TilesController platformPool;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Tile"))
        {
            Destroy(collision.gameObject);
            platformPool.CreatePlatform();
        }
    }
}
