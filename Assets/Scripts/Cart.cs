using UnityEngine;

public class Cart : MonoBehaviour
{
    [Min(1)] public int maxHealth = 60;
    [Min(1)] public int damage = 1;
    [Min(.1f)] public float interval = 1;
    [Range(1, 15)] public int goal = 4;
    public PlayerMovement player;
    public GameHUD hud;
    public GameNavigation navigation;

    public Collider Zone { get; private set; }
    public int Health { get; private set; }
    public int Delivered { get; private set; }
    public bool Playing { get; private set; }
    public int SecondsLeft
    {
        get
        {
            if (Health == 0) return 0;
            int hitsAfterNext = (Health - 1) / damage;
            return Mathf.CeilToInt(nextDamage - elapsed + hitsAfterNext * interval);
        }
    }
    private float elapsed, nextDamage;
    private const string RecordKey = "CabbageCart.BestTime";
    public static float Record => PlayerPrefs.GetFloat(RecordKey, 0);

    private void Awake()
    {
        foreach (Collider area in GetComponents<Collider>())
            if (area.isTrigger) Zone = area;
    }

    private void Start()
    {
        Health = maxHealth;
        if (!player || !hud || !navigation || !player.ground || !Zone ||
            !TryGetComponent(out ChestSpawner spawner) || !spawner.Spawn(goal, player.ground.bounds, player.transform.position))
        {
            Debug.LogError("Check cart references, items, chest count and spawn area.", this);
            if (player) player.enabled = false;
            return;
        }
        nextDamage = interval;
        Playing = true;
        hud.Refresh(this, player);
    }

    private void Update()
    {
        if (!Playing || navigation.Busy) return;
        int previousSeconds = SecondsLeft;
        elapsed += Time.deltaTime;
        bool damaged = elapsed >= nextDamage;
        while (elapsed >= nextDamage && Health > 0)
        {
            nextDamage += Mathf.Max(.1f, interval);
            Health = Mathf.Max(0, Health - damage);
        }
        if (damaged || previousSeconds != SecondsLeft) hud.Refresh(this, player);
        if (Health == 0) Finish(false);
    }

    public void Deliver(int cabbage, int repair)
    {
        if (!Playing) return;
        Delivered += cabbage;
        int restored = Mathf.Min(maxHealth - Health, repair);
        Health += restored;
        hud.Refresh(this, player);
        if (Delivered >= goal) Finish(true);
        else
        {
            string message = cabbage > 0 ? string.Format(GameText.Get("delivered"), cabbage) : "";
            if (cabbage > 0 && repair > 0) message += "     ";
            if (repair > 0) message += string.Format(GameText.Get("repaired"), restored);
            hud.Notify(message);
        }
    }

    private void Finish(bool won)
    {
        Playing = false;
        if (won && (Record == 0 || elapsed < Record))
        {
            PlayerPrefs.SetFloat(RecordKey, elapsed);
            PlayerPrefs.Save();
        }
        hud.Result(won, elapsed);
        navigation.ShowRestart();
    }
}
