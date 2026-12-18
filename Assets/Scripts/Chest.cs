using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator animator;
    public ItemDefinition Content { get; private set; }
    private bool open;

    private void Awake() => animator = GetComponent<Animator>();

    public void Fill(ItemDefinition item) => Content = item;

    public void Interact(PlayerMovement player)
    {
        open = !open;
        animator.SetBool("IsOpen", open);
        if (Content && player.TryTake(Content))
            Content = null;
    }

    public string Prompt(bool full)
    {
        if (!Content) return GameText.Get(open ? "close" : "empty");
        return GameText.Item(Content) + "\n" + GameText.Get(full ? "full" : "take");
    }
}
