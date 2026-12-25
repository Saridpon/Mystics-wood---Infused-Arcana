using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RunResult : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] GameObject demoComplete;
    [SerializeField] GameObject death;
    [SerializeField] Button restart;
    [SerializeField] Button mainMenu;
    bool leaving;

    void Awake()
    {
        panel.SetActive(false);
        restart.onClick.AddListener(() => Leave(FindFirstObjectByType<DungeonGeneration>() ? gameObject.scene.name : "SetroomTest"));
        mainMenu.onClick.AddListener(() => Leave("Main Menu"));
    }

    public static void Show(bool won)
    {
        var hud = FindFirstObjectByType<RunResult>();
        if (!hud || hud.panel.activeSelf) return;

        var pause = FindFirstObjectByType<PauseMenu>();
        if (pause) pause.enabled = false;
        Time.timeScale = 0f;
        hud.demoComplete.SetActive(won);
        hud.death.SetActive(!won);
        hud.GetComponent<Canvas>().sortingOrder = 450;
        hud.panel.transform.SetAsLastSibling();
        hud.panel.SetActive(true);
        hud.restart.Select();
    }

    void Leave(string scene)
    {
        if (leaving) return;
        leaving = true;
        Time.timeScale = 1f;
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemies"), false);
        CoinSystem.coinCount = 0;
        SceneManager.LoadScene(scene);
    }
}

