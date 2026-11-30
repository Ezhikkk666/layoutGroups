using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelGenerator : MonoBehaviour
{
    [Header("Level Settings")]
    public GameObject levelButtonPrefab;
    public Transform levelsContainer;

    [Header("Lock Settings")]
    public int firstLockedLevel = 9;

    [Header("Generation")]
    public int totalLevels = 20;

    [Header("Manual Stars")]
    public int[] starsPerLevel = new int[20];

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
            // Создаём уровень
            GameObject level = Instantiate(
                levelButtonPrefab,
                levelsContainer
            );

            level.name = "Level_" + i;

            bool isLocked = i >= firstLockedLevel;

            // Номер уровня
            Transform numberObject =
                level.transform.Find("LevelNumber");

            if (numberObject != null)
            {
                TMP_Text numberText =
                    numberObject.GetComponent<TMP_Text>();

                if (numberText != null)
                {
                    numberText.text = i.ToString();
                    numberObject.gameObject.SetActive(!isLocked);
                }
            }

            // Звёзды
            Transform starsContainer =
                level.transform.Find("StarsContainer");

            if (starsContainer != null)
            {
                starsContainer.gameObject.SetActive(true);

                // Случайное количество звёзд от 0 до 3
                int starCount = 0;

                if (!isLocked)
                {
                    int manualStars = starsPerLevel[i - 1];

                    if (manualStars == 0)
                    {
                        starCount = Random.Range(1, 4);
                    }
                    else
                    {
                        starCount = Mathf.Clamp(manualStars, 1, 3);
                    }
                }

                for (int s = 1; s <= 3; s++)
                {
                    Transform star =
                        starsContainer.Find("Star" + s);

                    if (star != null)
                    {
                        TMP_Text starText =
                            star.GetComponent<TMP_Text>();

                        if (starText != null)
                        {
                            starText.color = s <= starCount
                                ? activeStarColor
                                : inactiveStarColor;
                        }
                    }
                }
            }

            // Замочек
            Transform lockObject =
                level.transform.Find("LockIcon");

            if (lockObject != null)
            {
                lockObject.gameObject.SetActive(isLocked);
            }

            // Блокировка кнопки
            Button button = level.GetComponent<Button>();

            if (button != null)
            {
                button.interactable = !isLocked;
            }
        }
    }
}