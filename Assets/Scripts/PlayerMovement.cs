using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Min(0.1f)] public float speed = 8;
    [Min(1)] public int capacity = 2;
    public Cart cart;
    public GameHUD hud;
    public BoxCollider ground;

    private CharacterController controller;
    private readonly List<Collider> nearby = new();
    public int Cabbages { get; private set; }
    public int Repairs { get; private set; }
    public int Load => Cabbages + Repairs;
    private int delivery, repairPoints;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (!cart || !hud || !controller || !ground)
        {
            Debug.LogError("Check the player references.", this);
            enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (cart && other.isTrigger && (other == cart.Zone || other.TryGetComponent<Chest>(out _)) && !nearby.Contains(other))
            nearby.Add(other);
    }

    private void OnTriggerExit(Collider other) => nearby.Remove(other);

    private void Update()
    {
        if (!cart.Playing || cart.navigation.Busy) return;
        Vector3 direction = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        Vector3 next = transform.position + Vector3.ClampMagnitude(direction, 1) * (speed * Time.deltaTime);
        Bounds field = ground.bounds;
        next.x = Mathf.Clamp(next.x, field.min.x + controller.radius, field.max.x - controller.radius);
        next.z = Mathf.Clamp(next.z, field.min.z + controller.radius, field.max.z - controller.radius);
        next.y = field.max.y + controller.height / 2 - controller.center.y;
        controller.Move(next - transform.position);

        Collider closest = null;
        float distance = float.MaxValue;
        foreach (var zone in nearby)
        {
            if (!zone) continue;
            float d = (zone.bounds.center - controller.bounds.center).sqrMagnitude;
            if (d < distance)
            {
                closest = zone;
                distance = d;
            }
        }
        if (!closest)
        {
            hud.ShowPrompt(null);
            return;
        }
        bool interact = Input.GetKeyDown(KeyCode.E);
        if (closest == cart.Zone)
        {
            if (interact && Load > 0)
            {
                int food = delivery, repair = repairPoints;
                Cabbages = Repairs = delivery = repairPoints = 0;
                cart.Deliver(food, repair);
            }
            if (cart.Playing)
                hud.ShowPrompt(GameText.Get(Load == 0 ? "find" : Repairs > 0 ? "repair" : "deliver"));
        }
        else if (closest.TryGetComponent(out Chest chest))
        {
            if (interact) chest.Interact(this);
            hud.ShowPrompt(chest.Prompt(Load >= capacity));
        }
    }

    public bool TryTake(ItemDefinition item)
    {
        if (Load >= capacity) return false;
        if (item.kind == ItemKind.Cabbage)
        {
            Cabbages++;
            delivery += item.value;
        }
        else
        {
            Repairs++;
            repairPoints += item.value;
        }
        hud.Refresh(cart, this);
        hud.Notify(string.Format(GameText.Get("picked"), GameText.Item(item)));
        return true;
    }
}
