using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using Localization;

public class SubtitleManager : MonoBehaviour
{
    public enum BackgroundType
    {
        Positive,
        Negative,
        Neutral
    }

    [Header("UI References")]
    [SerializeField]
    private TextMeshProUGUI nameText;
    [SerializeField]
    private TextMeshProUGUI subtitleText;
    [SerializeField]
    private CanvasGroup subtitleCanvasGroup;

    [SerializeField]
    private Image _backgroundImage;
    [SerializeField]
    private Sprite _positiveBgSprite;
    [SerializeField]
    private Sprite _negativeBgSprite;
    [SerializeField]
    private Sprite _neutralBgSprite;


    [Header("Settings")]
    [Tooltip("Default duration (in seconds) for timed subtitles when no duration is specified.")]
    [SerializeField] private float defaultDuration = 2f;

    private Queue<Subtitle> subtitleQueue = new Queue<Subtitle>();
    private Coroutine displayCoroutine;
    private Tween currentTween;
    private LocalizationService _localizationService;
    private struct Subtitle
    {
        public string Text;
        public float Duration;

        public Subtitle(string text, float duration)
        {
            Text = text;
            Duration = duration;
        }
    }

    private void Awake()
    {
        if (subtitleText == null)
            subtitleText = GetComponentInChildren<TextMeshProUGUI>();

        subtitleText.text = string.Empty;
        HideSubtitles();

        if (GameServiceManager.TryGetService(out LocalizationService localizationService, OnServiceFound))
        {
            _localizationService = localizationService;
        }
    }

    private void OnServiceFound(IService service)
    {
        if (service is LocalizationService localizationService)
        {
            _localizationService = localizationService;

            if (!string.IsNullOrEmpty(name))
            {
                SetName(name);
            }
        }
    }

    /// <summary>
    /// Enqueues a subtitle to show for the given duration (in seconds).
    /// </summary>
    public void EnqueueTimed(string text, float duration)
    {
        if (_localizationService != null)
        {
            text = _localizationService.GetLocalizedText(text);
        }

        subtitleQueue.Enqueue(new Subtitle(text, duration));
        if (displayCoroutine == null)
            displayCoroutine = StartCoroutine(ProcessQueue());
    }

    /// <summary>
    /// Enqueues a subtitle to show permanently until Clear() is called.
    /// </summary>
    public void EnqueuePersistent(string text)
    {
        if (_localizationService != null)
        {
            text = _localizationService.GetLocalizedText(text);
        }

        // Use a negative duration to mark as persistent
        subtitleQueue.Enqueue(new Subtitle(text, -1f));
        if (displayCoroutine == null)
            displayCoroutine = StartCoroutine(ProcessQueue());
    }

    /// <summary>
    /// Clears any current or queued subtitles and hides the text.
    /// </summary>
    public void Clear()
    {
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
            displayCoroutine = null;
        }
        subtitleQueue.Clear();
        subtitleText.text = string.Empty;
        HideSubtitles();
    }

    private IEnumerator ProcessQueue()
    {
        ShowSubtitles();

        while (subtitleQueue.Count > 0)
        {
            var sub = subtitleQueue.Dequeue();
            subtitleText.text = sub.Text;

            if (sub.Duration > 0f)
            {
                yield return new WaitForSeconds(sub.Duration);
            }
            else if (sub.Duration < 0f)
            {
                // Persistent: stop processing further entries
                displayCoroutine = null;
                yield break;
            }
        }

        // No more subtitles: clear text and stop
        subtitleText.text = string.Empty;
        displayCoroutine = null;
        HideSubtitles();
    }

    public void SetName(string name)
    {
        if (_localizationService != null)
        {
            name = _localizationService.GetLocalizedText(name);
        }

        nameText.text = name;
    }

    private void ShowSubtitles()
    {
        if (currentTween != null)
        {
            currentTween.Kill();
            subtitleCanvasGroup.alpha = 0.0f;
        }

        if (subtitleCanvasGroup.alpha == 0.0f)
        {
            subtitleCanvasGroup.alpha = 1.0f;
            subtitleCanvasGroup.transform.localScale = Vector3.zero;
            subtitleCanvasGroup.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }
    }

    private void HideSubtitles()
    {
        if (currentTween != null)
        {
            currentTween.Kill();
        }

        if (subtitleCanvasGroup.alpha != 0.0f)
        {
            currentTween = subtitleCanvasGroup.transform.DOScale(Vector3.zero, 0.3f)
                .SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    subtitleCanvasGroup.alpha = 0.0f;
                    ShowBackground(BackgroundType.Neutral);
                });
        }
    }

    public void ShowName(bool enable)
    {
        nameText.gameObject.SetActive(enable);
    }

    public void ShowBackground(BackgroundType type)
    {
        switch (type)
        {
            case BackgroundType.Positive:
                _backgroundImage.sprite = _positiveBgSprite;
                break;
            case BackgroundType.Negative:
                _backgroundImage.sprite = _negativeBgSprite;
                break;
            case BackgroundType.Neutral:
                _backgroundImage.sprite = _neutralBgSprite;
                break;
        }
    }
}