using AI;
using AI.Awareness;
using Locomotion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AwarenessUpdater : MonoBehaviour
{
    //to be replaced with data class later
    [SerializeField]
    private CopAIController aiController;
    //TODO: move this to it's own handler placed here temporarily
    public List<AwarenessData> awarenessDatas = new List<AwarenessData>();
    //optimizing search by using dictionary
    private Dictionary<AwarenessState, AwarenessData> _awarenessDataDict = new Dictionary<AwarenessState, AwarenessData>();
    private AwarenessData _awarenessData;

    private void Awake()
    {
        foreach (AwarenessData data in awarenessDatas)
        {
            _awarenessDataDict.Add(data.state, data);
        }
    }

    public void UpdateAwarenessState(AwarenessState awarenessState)
    {
        aiController.awarenessState = awarenessState;
   
        if (_awarenessDataDict.TryGetValue(awarenessState, out _awarenessData))
        {
            aiController.locomotion.UpdateSettings(_awarenessData.characterMovementSettings);
        }
    }

}
