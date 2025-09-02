using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleAnimatedEffect : Effect
{
    [SerializeField]
    private float _animationTime;
    [SerializeField]
    private float _highestVFXTime = 2;
    [SerializeField]
    private AnimationCurve _animationCurve;
    [SerializeField]
    private GameObject _visuals;
    private float _time;

    private void Start()
    {
        Initialize();
    }

    public override void Initialize()
    {
        gameObject.SetActive(true);
        _visuals.SetActive(true);
        StartCoroutine(Animate());
    }

 

    private IEnumerator Animate()
    {
        WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
        WaitForSeconds waitVisualEffects = new WaitForSeconds(_highestVFXTime);
        _time = _animationTime;
        Vector3 originalScale = Vector3.one;

        while (_time > 0)
        {
            yield return waitForEndOfFrame;
            _time -= Time.deltaTime;
            _visuals.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, _animationCurve.Evaluate(_time / _animationTime));
        }

        Play();
        yield return waitVisualEffects;

        Cleanup();
    }
    private void Cleanup()
    {
        Destroy(gameObject);
    }
}
