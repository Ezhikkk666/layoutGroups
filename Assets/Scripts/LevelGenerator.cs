using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("Star Colors")]
    public Color activeStarColor = Color.yellow;
    public Color inactiveStarColor = Color.gray;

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
            bool isLocked = i >= firstLockedLevel;

            Transform numberObject = level.transform.Find("LevelNumber");

            if (numberObject != null)
            {
                TMP_Text numberText = numberObject.GetComponent<TMP_Text>();
                if (numberText != null)
                {
                    numberText.text = i.ToString();
                    numberObject.gameObject.SetActive(!isLocked);
                }
            }
            Transform starsContainer = level.transform.Find("StarsContainer");

            if (starsContainer != null)
            {
                starsContainer.gameObject.SetActive(true);
                int starCount = isLocked ? 0 : Random.Range(0, 4);
                for (int s = 1; s <= 3; s++)
                {

                    Transform star = starsContainer.Find("Star" + s);
                    if (star != null)
                    {

                        TMP_Text starText = star.GetComponent<TMP_Text>();
                        if (starText != null)
                        {

                            starText.color = s == 1 ? Color.yellow : Color.gray;

                        }

                    }

                }
            }
            Transform lockObject = level.transform.Find("LockIcon");
            
            if (lockObject != null)
            {
                lockObject.gameObject.SetActive(isLocked);
            }
            Button button = level.GetComponent<Button>();

            if (button != null)
            {

                button.interactable = !isLocked;

            }
                }
            }
        }