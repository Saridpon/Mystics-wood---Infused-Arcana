using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private bool loading;
    private RoomStateCheck room;

    private void Awake() => room = GetComponentInParent<RoomStateCheck>();

    private void OnTriggerEnter(Collider other)
    {
        if (loading || RoomTransition.InProgress || !other.attachedRigidbody || !other.CompareTag("Player") || (room && (!room.isRoomClear || room.enemies.transform.childCount > 0)))
            return;

        loading = true;
        var dungeon = FindFirstObjectByType<DungeonGeneration>();
        if (dungeon ? dungeon.IsLastFloor : gameObject.scene.name == "Floor03")
        {
            RunResult.Show(won: true);
            return;
        }
        RoomTransition.Begin(other.attachedRigidbody, () =>
        {
            if (!dungeon) return LoadFloor(other);
            dungeon.NextFloor();
            return null;
        });
    }

    private AsyncOperation LoadFloor(Collider other)
    {
        var floor = gameObject.scene.name;
        string next = floor switch
        {
            "SetroomTest" => "Floor02",
            "Floor02" => "Floor03",
            _ => "Main Menu"
        };

        if (next != "Main Menu")
        {
            var inventory = other.GetComponent<PlayerInventory>();
            var items = inventory.items.ToArray();
            int hp = other.GetComponent<Health>().CurrentHealth;
            SceneManager.sceneLoaded += Restore;

            void Restore(Scene scene, LoadSceneMode mode)
            {
                SceneManager.sceneLoaded -= Restore;
                if (scene.name != next) return;
                var player = GameObject.FindGameObjectWithTag("Player");
                var bag = player.GetComponent<PlayerInventory>();
                bag.items.Clear();
                bag.items.AddRange(items);
                bag.RecalculateStats();
                var health = player.GetComponent<Health>();
                health.Heal(hp - health.CurrentHealth);
            }
        }

        return SceneManager.LoadSceneAsync(next);
    }
}
