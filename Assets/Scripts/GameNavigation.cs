using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameNavigation : MonoBehaviour
{
    public CanvasGroup curtain, controls;
    [Min(.05f)] public float duration = .35f;
    public Button menu, restart;
    public bool Busy { get; private set; }

    private void Start()
    {
        if (!menu || !restart || !controls || !curtain)
        {
            Debug.LogError("Check the navigation references.", this);
            enabled = false;
            return;
        }
        menu.onClick.AddListener(ReturnToMenu);
        restart.onClick.AddListener(Restart);
        restart.gameObject.SetActive(false);
        menu.GetComponentInChildren<Text>().text = GameText.Get("menu");
        curtain.alpha = 1;
        Fade(0).OnComplete(() =>
        {
            Busy = false;
            controls.interactable = true;
            curtain.blocksRaycasts = false;
        });
    }

    private Tween Fade(float alpha)
    {
        Busy = true;
        controls.interactable = false;
        curtain.blocksRaycasts = true;
        return curtain.DOFade(alpha, duration).SetLink(gameObject);
    }

    public void ShowRestart()
    {
        if (!restart) return;
        restart.GetComponentInChildren<Text>().text = GameText.Get("restart");
        restart.gameObject.SetActive(true);
    }

    private void ReturnToMenu()
    {
        if (!Busy) Fade(1).OnComplete(() => SceneManager.LoadScene("MainMenu"));
    }

    private void Restart()
    {
        if (!Busy) Fade(1).OnComplete(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }
}
