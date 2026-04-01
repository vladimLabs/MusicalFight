using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[System.Serializable]
public class EnemyActionClip : PlayableAsset, ITimelineClipAsset
{
    public EnemyActionType actionType = EnemyActionType.Shoot;
    
    public int beatsDuration = 1;
    
    public int startBeatOffset = 0;
    
    public Color warningColor = Color.red;
    public bool showWarning = true;
    
    public ClipCaps clipCaps => ClipCaps.None;
    
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<EnemyActionBehaviour>.Create(graph);
        var behaviour = playable.GetBehaviour();
        
        behaviour.actionType = actionType;
        behaviour.beatsDuration = beatsDuration;
        behaviour.startBeatOffset = startBeatOffset;
        
        return playable;
    }
}

public enum EnemyActionType
{
    Shoot,
    Shield
}