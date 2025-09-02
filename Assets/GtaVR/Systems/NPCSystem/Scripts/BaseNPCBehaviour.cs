using System.Collections.Generic;
using AI;
using Fusion;
using PlayerServices.Players;
using UnityEngine;
using Random = UnityEngine.Random;

public abstract class BaseNPCBehaviour : MonoBehaviour
{
    private static readonly int Grab = Animator.StringToHash("Grab");
    private static readonly int Hit = Animator.StringToHash("Hit");

    [Header("Animation")]
    [SerializeField]
    protected Animator animator;
    [SerializeField]
    private ParticleSystem _hitParticles;
    [Header("Audio")]
    [SerializeField] 
    private AudioSource audioSource;
    [SerializeField]
    protected AudioClip positiveSound; 
    [SerializeField] 
    protected AudioClip negativeSound;
    [SerializeField] 
    protected AudioClip neutralSound;

    [SerializeField] 
    private List<AudioClip> _hitReactSFXs = new List<AudioClip>();

    [Header("Subtitles")]
    [SerializeField] 
    protected SubtitleManager subtitleManager;

    [SerializeField] 
    private bool _isInteracting = false;
    public bool IsInteracting => _isInteracting;
    
    public BaseNPCData npcData;
    public AIController aiController;

    public delegate void InteractionResponseHandler(NPCResponseType type, PlayerRef aggressor);
    public event InteractionResponseHandler OnResponseChosen;

    public virtual void Start()
    {
        if(subtitleManager != null)
            subtitleManager.SetName(npcData.npcName);

        aiController.OnClosePlayerAdded += OnClosePlayerAdded;
        aiController.OnClosePlayerRemoved += OnClosePlayerRemoved;
    }
    
    public virtual void OnDestroy()
    {
        aiController.OnClosePlayerAdded -= OnClosePlayerAdded;
        aiController.OnClosePlayerRemoved -= OnClosePlayerRemoved;
    }
    
    public void SetInteracting(bool isInteracting)
    {
        // if starting a new interaction
        if(animator != null && !_isInteracting && isInteracting) 
            animator.SetTrigger(Grab);
        _isInteracting = isInteracting;

    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    protected void ShowSubtitle(string message, SubtitleManager.BackgroundType backgroundType, float duration = 2f)
    {
        if (subtitleManager != null)
        {
            subtitleManager.Clear();
            subtitleManager.ShowBackground(backgroundType);
            subtitleManager.EnqueueTimed(message, duration);
        }
    }

    public virtual void PlayPositiveFeedback(PlayerRef player)
    {
        PlaySound(positiveSound);
        ShowSubtitle(GetRandomDialogue(npcData.positiveResponses), SubtitleManager.BackgroundType.Positive);
        OnResponseChosen?.Invoke(NPCResponseType.Positive, player);
    }

    public virtual void PlayNegativeFeedback(PlayerRef player)
    {
        PlaySound(negativeSound);
        ShowSubtitle(GetRandomDialogue(npcData.negativeResponses), SubtitleManager.BackgroundType.Negative);
        OnResponseChosen?.Invoke(NPCResponseType.Negative, player);
    }

    public virtual void PlayNeutralFeedback(PlayerRef player)
    {
        PlaySound(neutralSound);
        ShowSubtitle(GetRandomDialogue(npcData.neutralResponses), SubtitleManager.BackgroundType.Neutral);
        OnResponseChosen?.Invoke(NPCResponseType.Neutral, player);
    }

    /// <summary>
    /// Implement this in subclasses to enqueue your custom subtitle lines.
    /// Use subtitleManager.EnqueueTimed(...) and EnqueuePersistent(...).
    /// </summary>
    public virtual void StartDialogue()
    {
        if (subtitleManager == null)
            return;
        
        //Sequenced or random dialogue
        if (npcData.sequenceGreetings)
        {
            for (var i = 0; i < npcData.greetings.Count; i++)
            {
                var greeting = npcData.greetings[i];
                if (i == npcData.greetings.Count - 1)
                {
                    subtitleManager.EnqueuePersistent(greeting);
                }
                else
                {
                    subtitleManager.EnqueueTimed(greeting, 2f);
                }
            }
        }
        else
        {
            subtitleManager.EnqueuePersistent(GetRandomDialogue(npcData.greetings));
        }
    }

    protected string GetRandomDialogue(List<string> dialogues)
    {
        int index = Random.Range(0, dialogues.Count);
        string randomDialogue = dialogues[index];
        return randomDialogue;
    }

    protected virtual void OnClosePlayerAdded(PlayerController player)
    {
        StartDialogue();
    }

    protected virtual void OnClosePlayerRemoved(PlayerController player)
    {
        //// Return to idle
        SetInteracting(false);

        //// Remove subtitles
        if(subtitleManager != null)
            subtitleManager.Clear();
    }
    
    public void PlayHitParticles()
    {
        if(_hitParticles != null)
            _hitParticles.Play();
        
        if(audioSource != null && _hitReactSFXs.Count > 0)
            audioSource.PlayOneShot(_hitReactSFXs[Random.Range(0, _hitReactSFXs.Count)]);
        animator.SetTrigger(Hit);
    }

    public void ShowName()
    {
        if(subtitleManager != null)
            subtitleManager.ShowName(true);
    }
    
    public void HideTexts()
    {
        if (subtitleManager != null)
        {
            subtitleManager.Clear();
            subtitleManager.ShowName(false);
        }
    }
}