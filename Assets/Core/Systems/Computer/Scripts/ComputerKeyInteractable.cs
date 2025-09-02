using Core.Systems.ButtonInteraction;
using Core.Systems.Computer;
using Interactions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class ComputerKeyInteractable : ButtonInteractable
{
    [SerializeField] private int keyNumber = -1; // -1 for clear, -2 for public, -3 for enter
    [SerializeField] private ComputerKey _computerKey;
    [SerializeField] private Effect _audioEffect;
    [SerializeField] private float interactionCooldown = 0.5f; // Cooldown time in seconds
    
    private ComputerService _computerService;
    private float lastInteractionTime;
    private bool isOnCooldown = false;
    public bool isComputerKey = true;
    public UnityEvent keyInteractedEvent;
    protected override void Initialize()
    {
        base.Initialize();
        
        // Get or add required components
        if (_computerKey == null)
        {
            _computerKey = GetComponent<ComputerKey>();
            if (_computerKey == null)
            {
                Debug.LogError("[ComputerKeyInteractable] ComputerKey component not found!");
                return;
            }
        }

        if (_audioEffect == null)
        {
            _audioEffect = GetComponent<Effect>();
        }

        // Get the computer service
        if (!GameServiceManager.TryGetService(out _computerService))
        {
            Debug.LogError("[ComputerKeyInteractable] ComputerService not found!");
            return;
        }

    }

    public override void Interact(ButtonInteractor interactor)
    {
        if (_computerService == null) return;

       

        if (isComputerKey)
        {
            // Visual feedback
            _computerKey?.OnPress();
            StartCoroutine(ResetVisualState());

            //Audio Feedback
            _audioEffect?.Initialize();

            // Handle the interaction based on key number
            if (keyNumber >= 0)
            {
                _computerService.OnNumberPressed(keyNumber);
            }
            else if (keyNumber == -1)
            {
                _computerService.OnClearPressed();
            }
            else if (keyNumber == -2)
            {
                _computerService.OnPublicPressed();
            }
            else if (keyNumber == -3)
            {
                _computerService.OnEnterPressed();
            }
        }
        else
        {
            // Check if we're on cooldown
            if (isOnCooldown)
            {
                return;
            }

            // Set cooldown
            isOnCooldown = true;
            lastInteractionTime = Time.time;
            
            StartCoroutine(ResetVisualState());
            //Audio Feedback
            _audioEffect?.Initialize();
            keyInteractedEvent?.Invoke();
        }
    }

    private void Update()
    {
        // Check if cooldown has expired
        if (isOnCooldown && Time.time >= lastInteractionTime + interactionCooldown)
        {
            isOnCooldown = false;
        }
    }

    private System.Collections.IEnumerator ResetVisualState()
    {
        yield return new WaitForSeconds(0.1f);
        _computerKey?.OnRelease();
    }

    public override bool IsValid()
    {
        return base.IsValid() && _computerService != null && _computerKey != null;
    }

    public override void OnHoverEnter()
    {
        _computerKey?.OnHoverEnter();
    }

    public override void OnHoverExit()
    {
        _computerKey?.OnHoverExit();
    }
}
