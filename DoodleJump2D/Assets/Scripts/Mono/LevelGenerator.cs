using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform playerT;
    [SerializeField]
    private GameObject platformPrefab;

    [Header("Spawn Area")]
    [SerializeField]
    private float minX = -2.2f;
    [SerializeField]
    private float maxX = 2.2f;
    [SerializeField]
    private float minYGap = 1f;
    [SerializeField]
    private float maxYGap = 1.5f;
    [SerializeField]
    private float SpawnAheadDistance = 12f;
    private float HighestY;
    private Camera mainCam;
    
    private void Start()
    {
        mainCam = Camera.main;
        float baseY = playerT.position.y;
        HighestY = baseY - 2f;

        SpawnUntil(baseY + SpawnAheadDistance);
    }


    private void Update()
    {
        if (platformPrefab == null) { return; }
        float topEdge = Camera.main.transform.position.x + Camera.main.orthographicSize;

        float desiredTop = topEdge + SpawnAheadDistance;
        if (HighestY < topEdge)
        {
            HighestY = topEdge;
        }
        SpawnUntil(desiredTop);
    }

    private void SpawnUntil(float targerY)
    {
        float safeMinGap = Mathf.Max(0.2f, minYGap);
        float safeMaxGap = Mathf.Max(safeMinGap, maxYGap);
        int safetyCounter = 0;

        while (HighestY < targerY && safetyCounter < 200)
        {
            HighestY += Random.Range(safeMinGap, safeMaxGap);
            float randomX = Random.Range(minX, maxX);

            Instantiate(platformPrefab, new Vector3(randomX, HighestY, 0f), Quaternion.identity);

            safetyCounter++;
        }
    }
}

