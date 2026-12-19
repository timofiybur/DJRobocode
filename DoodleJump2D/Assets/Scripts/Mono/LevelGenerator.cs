using UnityEditor.Build.Content;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform playerT;
    [SerializeField]
    private GameObject[] platformPrefabs;
    [SerializeField]
    private BonusCreator bonusCreator;

    [Header("Spawn Area")]
    [SerializeField]
    private float minYGap = 2.2f;
    [SerializeField]
    private float maxYGap = 3.5f;
    [SerializeField]
    private float SpawnAheadDistance = 8f;

    [Header("Variables:")]
    [SerializeField]
    private float basicPlatformSpawnChance = 0.9f;

    private float HighestY;
    private float minX = -2.2f;
    private float maxX = 2.2f;
    
    private Camera mainCam;
    
    private void Start()
    {
        mainCam = Camera.main;
        float baseY = playerT.position.y;
        HighestY = baseY - 2f;

        CalculateSpawnBoundsX();

        SpawnUntil(baseY + SpawnAheadDistance);
    }


    private void Update()
    {
        if (platformPrefabs == null) { return; }
        float topEdge = mainCam.transform.position.y + mainCam.orthographicSize;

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

            Instantiate(platformPrefabs[GetPlatformIndex()], new Vector3(randomX, HighestY, 0f), Quaternion.identity);

            bonusCreator.TrySpawn(platform.transform);

            safetyCounter++;
        }
    }

    private int GetPlatformIndex()
    {
      if (platformPrefabs.Length == 1) return 0;
      if (Random.value < basicPlatformSpawnChance) return 0;
        
      return Random.Range(1, platformPrefabs.Length);
    }

    private void CalculateSpawnBoundsX()
    {
        float halfWidth = mainCam.orthographicSize * mainCam.aspect;
        minX = -halfWidth;
        maxX = halfWidth;
    }
}
