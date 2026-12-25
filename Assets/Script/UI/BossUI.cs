using UnityEngine;
using UnityEngine.UI;

public sealed class BossUI : MonoBehaviour
{
    [SerializeField] private Slider healthBar;
    private EnemyHealth target;

    private void Awake() => gameObject.SetActive(false);

    public void Show(EnemyHealth boss)
    {
        target = boss;
        healthBar.maxValue = boss.Stats.maxHealth;
        healthBar.value = boss.health;
        gameObject.SetActive(true);
    }

    private void LateUpdate()
    {
        if (!target || target.health <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        healthBar.value = target.health;
    }
}
