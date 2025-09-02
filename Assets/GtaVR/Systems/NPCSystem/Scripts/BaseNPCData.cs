using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Base NPC Data", menuName = "NPCs/Base NPC Data")]
public class BaseNPCData : ScriptableObject
{
    [Header("Basic Info")]
    public string npcName;

    [Header("Interaction Settings")]
    public float interactionCooldown = 3f;

    [Header("Buyer Settings")]
    public bool sequenceGreetings = true;
    public List<string> greetings = new List<string> { "Hello!", "Hi!", "Hey!" };
    public List<string> positiveResponses = new List<string> { "Thanks!", "Great deal!", "I'll take it!" };
    public List<string> negativeResponses = new List<string> { "Not interested.", "Maybe later.", "No thanks." };
    public List<string> neutralResponses = new List<string> { "Not interested.", "Maybe later.", "No thanks." };
}