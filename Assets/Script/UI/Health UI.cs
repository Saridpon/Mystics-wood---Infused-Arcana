using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public Health playerHealth;
    [SerializeField] public Transform heartContainer;

    [Header("Heart Sprites")]
    [SerializeField] public Sprite fullHeart;
    [SerializeField] public Sprite halfHeart;
    [SerializeField] public Sprite emptyHeart;

    [Header("UI Settings")]
    [SerializeField] public GameObject heartPrefab;

    public List<Image> hearts = new List<Image>();

    private void Start()
    {
        playerHealth.OnHealthChanged += UpdateUI;

        UpdateUI();
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateUI;
        }
    }

    private void UpdateUI()
    {
        CreateHearts();

        int currentHealth = playerHealth.CurrentHealth;

        for (int i = 0; i < hearts.Count; i++)
        {
            int heartValue = i * 2;

            if (currentHealth >= heartValue + 2)
            {
                // Full Heart
                hearts[i].sprite = fullHeart;
            }
            else if (currentHealth == heartValue + 1)
            {
                // Half Heart
                hearts[i].sprite = halfHeart;
            }
            else
            {
                // Empty Heart
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    private void CreateHearts()
    {
        int requiredHearts = Mathf.CeilToInt(
            playerHealth.MaxHealth / 2f
        );

        // เพิ่ม Heart
        while (hearts.Count < requiredHearts)
        {
            GameObject heartObject = Instantiate(
                heartPrefab,
                heartContainer
            );

            Image heartImage = heartObject.GetComponent<Image>();

            hearts.Add(heartImage);
        }

        // ลบ Heart ถ้า Max HP ลดลง
        while (hearts.Count > requiredHearts)
        {
            Image heart = hearts[hearts.Count - 1];

            hearts.RemoveAt(hearts.Count - 1);

            Destroy(heart.gameObject);
        }
    }
}