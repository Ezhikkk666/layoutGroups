using TMPro;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Level Settings")]
    public GameObject levelButtonPrefab;
    public Transform levelsContainer;

    [Header("Lock Settings")]
    public int firstLockedLevel = 9;
    public Sprite lockSprite;

    [Header("Generation")]
    public int totalLevels = 20;

    void Start()
    {
        GenerateLevels();
    }

    void GenerateLevels()
    {
        for (int i = 1; i <= totalLevels; i++)
        {
            GameObject level = Instantiate(
                levelButtonPrefab,
                levelsContainer
                );

            level.name = "Level_" + i;

            Transform numberObject = level.transform.Find("LevelNumber");

            if (numberObject != null)
            {
                TMP_Text numberText = numberObject.GetComponent<TMP_Text>();
                if (numberText != null)
                {
                    numberText.text = i.ToString();
                }
            }
        }
    }
}