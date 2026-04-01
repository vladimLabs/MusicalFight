using UnityEngine;
using System;

public class MusicManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField] [Range(60, 200)] private float bpm = 120f;
    [SerializeField] [Range(2, 8)] private int beatsPerBar = 4;
    
    [Header("References")]
    [SerializeField] private AudioSource musicSource;
    
    private double secondsPerBeat;
    private double secondsPerBar;
    private double dspStartTime;
    private bool isMusicPlaying;
    
    public event Action<float> OnBeat; 
    public event Action<int> OnBar;
    public event Action<float> OnBeatUpdate; 
    
    public static MusicManager Instance { get; private set; }
    public double CurrentMusicTime => isMusicPlaying ? AudioSettings.dspTime - dspStartTime : 0;
    public float CurrentBeat => (float)(CurrentMusicTime / secondsPerBeat);
    public int CurrentBar => (int)(CurrentMusicTime / secondsPerBar);
    public float SecondsPerBeat => (float)secondsPerBeat;
    public float BPM => bpm;
    public bool IsMusicPlaying => isMusicPlaying;
    
    private float lastReportedBeat = -1f;
    private int lastReportedBar = -1;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeAudioSource();
    }
    
    void Start()
    {
        CalculateTimingConstants();
        StartMusic();
    }
    
    void Update()
    {
        if (!isMusicPlaying) return;
        
        float currentBeat = CurrentBeat;
        OnBeatUpdate?.Invoke(currentBeat);
        
        int currentBeatInt = Mathf.FloorToInt(currentBeat);
        if (currentBeatInt > lastReportedBeat)
        {
            for (float i = lastReportedBeat + 1; i <= currentBeatInt; i++)
            {
                OnBeat?.Invoke(i);
            }
            lastReportedBeat = currentBeatInt;
        }
        
        int currentBarInt = CurrentBar;
        if (currentBarInt > lastReportedBar)
        {
            for (int i = lastReportedBar + 1; i <= currentBarInt; i++)
            {
                OnBar?.Invoke(i);
            }
            lastReportedBar = currentBarInt;
        }
    }
    
    private void InitializeAudioSource()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();
        if (musicSource == null)
            musicSource = gameObject.AddComponent<AudioSource>();
            
        musicSource.playOnAwake = false;
        musicSource.clip = musicClip;
        musicSource.loop = true;
    }
    
    private void CalculateTimingConstants()
    {
        secondsPerBeat = 60.0 / bpm;
        secondsPerBar = secondsPerBeat * beatsPerBar;
    }
    
    private void StartMusic()
    {
        if (musicClip == null)
        {
            return;
        }
        
        dspStartTime = AudioSettings.dspTime + 0.2;
        musicSource.PlayScheduled(dspStartTime);
        isMusicPlaying = true;
        
        lastReportedBeat = -1;
        lastReportedBar = -1;
    }
    
    public bool DidCrossBeat(float targetBeat, float previousTime, float currentTime)
    {
        float previousBeat = (float)(previousTime / secondsPerBeat);
        float currentBeat = (float)(currentTime / secondsPerBeat);
        return previousBeat <= targetBeat && currentBeat > targetBeat;
    }
    
    public float GetTimeForBeat(float beat)
    {
        return (float)(beat * secondsPerBeat);
    }
    
    private void OnDestroy()
    {
        OnBeat = null;
        OnBar = null;
        OnBeatUpdate = null;
    }
}