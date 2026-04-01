using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackBindingType(typeof(EnemyController))]
[TrackClipType(typeof(EnemyActionClip))]
public class EnemyActionTrack : TrackAsset
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<EnemyActionMixerBehaviour>.Create(graph, inputCount);
        
        var binding = GetBinding(go);
        if (binding != null)
        {
            var mixerBehaviour = mixer.GetBehaviour();
            mixerBehaviour.boundEnemy = binding as EnemyController;
        }
        
        return mixer;
    }
    
    private Object GetBinding(GameObject gameObject)
    {
        if (gameObject == null) return null;
        
        var director = gameObject.GetComponent<PlayableDirector>();
        if (director == null) return null;
        
        foreach (var binding in director.playableAsset.outputs)
        {
            if (binding.sourceObject == this)
            {
                return director.GetGenericBinding(this);
            }
        }
        
        return null;
    }
}

public class EnemyActionMixerBehaviour : PlayableBehaviour
{
    public EnemyController boundEnemy;
    
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (playerData != null)
        {
            boundEnemy = playerData as EnemyController;
        }
        
        if (boundEnemy == null) return;
        
        int inputCount = playable.GetInputCount();
        for (int i = 0; i < inputCount; i++)
        {
            var inputPlayable = (ScriptPlayable<EnemyActionBehaviour>)playable.GetInput(i);
            var behaviour = inputPlayable.GetBehaviour();
            
            if (behaviour != null && inputPlayable.GetPlayState() == PlayState.Playing)
            {
           
            }
        }
    }
}