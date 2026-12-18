using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public Text scoreText, noticeText, promptText;
    public Image durabilityBar;
    public GameObject promptPanel;
    [Min(0)] public int warningSeconds = 10;

    private void Awake()
    {
        noticeText.gameObject.SetActive(false);
        ShowPrompt(null);
    }

    public void Refresh(Cart cart, PlayerMovement player)
    {
        int seconds = cart.SecondsLeft;
        string time = $"{seconds / 60:00}:{seconds % 60:00}";
        durabilityBar.color = seconds <= warningSeconds
            ? new Color32(255, 135, 110, 255)
            : new Color32(248, 219, 143, 255);
        durabilityBar.rectTransform.localScale = new Vector3((float)cart.Health / cart.maxHealth, 1, 1);
        scoreText.text = string.Format(GameText.Get("hud"), time, ColorUtility.ToHtmlStringRGB(durabilityBar.color),
            player.Cabbages, player.Repairs, player.Load, player.capacity, cart.Delivered, cart.goal);
    }

    public void ShowPrompt(string message)
    {
        promptPanel.SetActive(message != null);
        if (message != null) promptText.text = message;
    }

    public void Notify(string message)
    {
        CancelInvoke(nameof(HideNotice));
        noticeText.text = message;
        noticeText.gameObject.SetActive(true);
        Invoke(nameof(HideNotice), 2.5f);
    }

    private void HideNotice() => noticeText.gameObject.SetActive(false);

    public void Result(bool won, float time)
    {
        CancelInvoke(nameof(HideNotice));
        ShowPrompt(null);
        noticeText.text = won ? string.Format(GameText.Get("win"), time, Cart.Record) : GameText.Get("loss");
        noticeText.gameObject.SetActive(true);
    }
}
