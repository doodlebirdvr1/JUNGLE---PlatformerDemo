using Fusion;
using UnityEngine;

public class GoalCelebrationTrigger : NetworkBehaviour
{
    [SerializeField]
    private Effect _goalEffect;
    
    [SerializeField]
    private BallType _ballType;

    private void OnTriggerEnter(Collider other)
    {
        if (!HasStateAuthority) 
            return;

        Ball ball = other.GetComponent<Ball>();
        if (ball != null && ball.BallType == _ballType)
        {
            PlayCelebrationEffect();
            RPC_PlayCelebrationEffect();
        }
    }

    private void PlayCelebrationEffect()
    {
        if (_goalEffect != null)
        {
            _goalEffect.Initialize();
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_PlayCelebrationEffect()
    {
        PlayCelebrationEffect();
    }
}