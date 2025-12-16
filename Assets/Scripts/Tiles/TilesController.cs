using UnityEngine;

public class TilesController : MonoBehaviour
{
    [SerializeField] Tiles[] objectPrefabs;
    [SerializeField] Transform lastPos = null;

    public void CreatePlatform()
    {
        int randomTile = Random.Range(0, objectPrefabs.Length);
        Tiles platform = Instantiate(objectPrefabs[randomTile],lastPos.position,lastPos.rotation);
        lastPos = platform.getNextTile();
    }
}