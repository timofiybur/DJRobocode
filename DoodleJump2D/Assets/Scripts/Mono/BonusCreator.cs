using UnityEngine;

public class BonusCreator : MonoBehaviour
{
    [Header("Variables")]
    [SerializeField]
    private float bonusSpawnChance = 0.25f;
    [SerializeField]
    private float bonusOffsetY = 0.8f;
    
    [SerializeField]
    private GameObject[] bonusPrefabs;


    public void TrySpawn(Transform parentPlatform)
    {
        if (Random.value > bonusSpawnChance) return;

        var bonusPos = parentPlatform.position + Vector3.up * bonusOffsetY;
        var bonus = Instantiate(bonusPrefabs[0], bonusPos, Quaternion.identity);
    }
}
