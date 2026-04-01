using UnityEngine;
using UnityEngine.Playables;

public class EnemyActionBehaviour : PlayableBehaviour
{
    [Header("Action Settings")]
    public EnemyActionType actionType;
    public int beatsDuration = 1;
    public int startBeatOffset = 0;
    
    private bool actionExecuted = false;
    private EnemyController cachedEnemy;
    private double actionStartTime;
    private double actionEndTime;
    
    public override void OnGraphStart(Playable playable)
    {
        actionExecuted = false;
    }
    
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (MusicManager.Instance != null)
        {
            double currentMusicTime = MusicManager.Instance.CurrentMusicTime;
            double startBeat = currentMusicTime / MusicManager.Instance.SecondsPerBeat + startBeatOffset;
            
            actionStartTime = startBeat * MusicManager.Instance.SecondsPerBeat;
            actionEndTime = actionStartTime + (beatsDuration * MusicManager.Instance.SecondsPerBeat);
        }
        
        actionExecuted = false;
    }
    
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (MusicManager.Instance == null) return;
        
        cachedEnemy = playerData as EnemyController;
        if (cachedEnemy == null) return;
        
        double currentMusicTime = MusicManager.Instance.CurrentMusicTime;
        
        if (!actionExecuted && currentMusicTime >= actionStartTime)
        {
            ExecuteAction();
            actionExecuted = true;
        }
        
        if (actionType == EnemyActionType.Shield && actionExecuted)
        {
            if (currentMusicTime > actionEndTime)
            {
                cachedEnemy.DeactivateShield();
            }
        }
    }
    
    private void ExecuteAction()
    {
        if (cachedEnemy == null) return;
        
        switch (actionType)
        {
            case EnemyActionType.Shoot:
                cachedEnemy.ShootAtPlayer();
                break;
            case EnemyActionType.Shield:
                cachedEnemy.ActivateShield(beatsDuration);
                break;
        }
        
    }
    
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if (cachedEnemy != null && actionType == EnemyActionType.Shield)
        {
            cachedEnemy.DeactivateShield();
        }
        
        actionExecuted = false;
    }
}