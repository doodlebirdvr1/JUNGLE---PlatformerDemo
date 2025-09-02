using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveButtonEffectHandler : MonoBehaviour
{
    [SerializeField]
    private InteractiveButton _interactiveButton;
    [SerializeField]
    private Effect _buttonDownEffect;
    [SerializeField]
    private GameObject _visuals;
    [SerializeField]
    private Vector3 _buttonDownScale;
    private Vector3 _initialScale;
    // Start is called before the first frame update
    void Start()
    {
        _interactiveButton.OnButtonDown += InteractiveButton_OnButtonDown;
        _interactiveButton.OnButtonUp += InteractiveButton_OnButtonUp;
        _initialScale = _visuals.transform.localScale;
    }

    private void OnDestroy()
    {
        _interactiveButton.OnButtonDown -= InteractiveButton_OnButtonDown;
        _interactiveButton.OnButtonUp -= InteractiveButton_OnButtonDown;
    }

    private void InteractiveButton_OnButtonDown(string id)
    {
        _buttonDownEffect.Initialize();
        _visuals.transform.transform.localScale = _buttonDownScale;
    }

    private void InteractiveButton_OnButtonUp(string id)
    {
        _visuals.transform.transform.localScale = _initialScale;
    }
}
