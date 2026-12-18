using DG.Tweening;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public CanvasGroup mainPanel, curtain;
    public Text title, subtitle, caption, play, language, quit;
    [Min(.05f)] public float duration = .3f;

    private void Start()
    {
        play.GetComponentInParent<Button>().onClick.AddListener(() => Leave(false));
        language.GetComponentInParent<Button>().onClick.AddListener(SwitchLanguage);
        quit.GetComponentInParent<Button>().onClick.AddListener(() => Leave(true));
        Refresh();
        curtain.alpha = 1;
        mainPanel.interactable = false;
        curtain.DOFade(0, duration).SetLink(gameObject).OnComplete(() =>
        {
            mainPanel.interactable = true;
            curtain.blocksRaycasts = false;
        });
    }

    private void Refresh()
    {
        title.text = GameText.Get("title");
        subtitle.text = GameText.Get("subtitle");
        caption.text = Cart.Record > 0 ? string.Format(GameText.Get("record"), Cart.Record) : "";
        play.text = GameText.Get("start");
        language.text = GameText.Russian ? "RU" : "EN";
        quit.text = GameText.Get("quit");
    }

    private void SwitchLanguage()
    {
        if (!mainPanel.interactable) return;
        var locale = LocalizationSettings.AvailableLocales.GetLocale(GameText.Russian ? "en" : "ru");
        if (locale == null) return;
        LocalizationSettings.SelectedLocale = locale;
        Refresh();
    }

    private void Leave(bool exit)
    {
        if (!mainPanel.interactable) return;
        mainPanel.interactable = false;
        curtain.blocksRaycasts = true;
        curtain.DOFade(1, duration).SetLink(gameObject).OnComplete(() =>
        {
            if (!exit) SceneManager.LoadScene("Game");
            else
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        });
    }
}
