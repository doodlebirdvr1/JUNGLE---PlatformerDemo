using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScreen : MonoBehaviour
{
    [SerializeField]
    protected CanvasGroup mainGroup;
    [SerializeField]
    [Tooltip("Used if no animation time is provided")]
    protected float fadeInDuration;
    [SerializeField]
    [Tooltip("Used if no animation time is provided")]
    protected float fadeOutDuration;
    protected Coroutine animationCoroutine;

    /// <summary>
    /// Triggers <see cref="Show(float)"/> with default values
    /// </summary>
    [Button]
    public void Show(Action callback = null)
    {
        Show(fadeInDuration, callback);
    }

    public virtual void Show(float duration, Action callback = null)
    {
        if (animationCoroutine == null)
        {
            mainGroup.alpha = 0;
            gameObject.SetActive(true);
            animationCoroutine = StartCoroutine(PlayAnimation(1, duration, callback));
        }
    }

    [Button]
    public void Hide(Action callback = null)
    {
        Hide(fadeOutDuration, callback);
    }

    /// <summary>
    /// Triggers <see cref="Hide(float)"/> with default values
    /// </summary>
    public virtual void Hide(float duration, Action callback = null)
    {
        if (animationCoroutine == null)
        {
            mainGroup.alpha = 1;
            animationCoroutine = StartCoroutine(PlayAnimation(0, duration, () => { callback?.Invoke(); gameObject.SetActive(false); }));
        }

    }

    private IEnumerator PlayAnimation(float endAlpha, float animationTime, Action callback = null)
    {
        float time = animationTime;
        float currentAlpha = mainGroup.alpha;

        WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
        while (time > 0)
        {
            yield return waitForEndOfFrame;
            time -= Time.deltaTime;
            mainGroup.alpha = Mathf.Lerp(currentAlpha, endAlpha, (1 - time / animationTime));
        }
        mainGroup.alpha = endAlpha;

        callback?.Invoke();
        animationCoroutine = null;
    }
}
