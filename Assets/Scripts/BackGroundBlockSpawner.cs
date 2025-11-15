using UnityEngine;

public class BackGroundBlockSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject blockPrefabs; // 배경 블럭 프리팹

    [SerializeField]
    private int oderInLayer; // 블럭 레이어 순서

    private Vector2Int blockCount = new Vector2Int(10, 10); // 블럭 개수
    private Vector2    blockHalf = new Vector2(0.5f, 0.5f); // 블럭 반지름

    private void Awake()
    {
        for (int y = 0; y < blockCount.y; ++y) // 0
        {
            for (int x = 0; x < blockCount.x; ++x) // 0
            {
                float px = -blockCount.x * 0.5f + blockHalf.x + x;
                float py = blockCount.y * 0.5f - blockHalf.y - y;
                Vector3 position = new Vector3(px, py, 0);

                GameObject clone = Instantiate(blockPrefabs, position, Quaternion.identity , transform);

                clone.GetComponent<SpriteRenderer>().sortingOrder = oderInLayer;
                
            }
        }
    }
}
