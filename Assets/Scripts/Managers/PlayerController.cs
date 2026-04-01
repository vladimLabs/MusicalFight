using UnityEngine;
using UnityEngine.UI;
using System;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public int maxHealth = 100;
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private int rhythmDamageMultiplier = 2;
    [SerializeField] private float rhythmWindowSeconds = 0.2f;
    [SerializeField] private float shieldDuration = 2f;
    [SerializeField] private float attackCooldown = 0.3f;

    [SerializeField] private Image rhythmIndicator;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color rhythmColor = Color.red;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip shieldSound;
    [SerializeField] private AudioClip hitSound;
    
    private int currentHealth;
    private bool isShieldActive;
    private float shieldExpireTime;
    private float lastAttackTime;
    private bool canAttack = true;
    private AudioSource audioSource;
    private Camera mainCamera;
    
    public event Action OnDeath;
    public bool IsShieldActive => isShieldActive;
    public int CurrentHealth => currentHealth;
    
    void Start()
    {
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        
        mainCamera = Camera.main;
        if (shieldVisual) shieldVisual.SetActive(false);
         
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.OnBeatUpdate += UpdateRhythmUI;
        }
    }
    
    void Update()
    {
        HandleInput();
        UpdateShield();
    }
    
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canAttack)
        {
            PerformAttack();
        }
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleShield();
        }
    }
    
    private void PerformAttack()
    {
        lastAttackTime = Time.time;
        
        bool inRhythm = IsAttackInRhythm();
        int damage = inRhythm ? baseDamage * rhythmDamageMultiplier : baseDamage;
        
        if (attackSound) audioSource.PlayOneShot(attackSound);
        
        
        if (projectilePrefab && firePoint)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            var projComponent = projectile.GetComponent<Projectile>();
            if (projComponent)
            {
                var enemy = FindObjectOfType<EnemyController>();
                if (enemy != null) projComponent.Initialize(damage, true, enemy.transform);
            }
        }
        
        canAttack = false;
        Invoke(nameof(ResetAttackCooldown), attackCooldown);
    }
    
    private bool IsAttackInRhythm()
    {
        if (MusicManager.Instance == null) return false;
        
        float currentBeat = MusicManager.Instance.CurrentBeat;
        float nearestBeat = Mathf.Round(currentBeat);
        float timeToNearestBeat = Mathf.Abs((nearestBeat - currentBeat) * MusicManager.Instance.SecondsPerBeat);
        
        return timeToNearestBeat <= rhythmWindowSeconds;
    }
    
    private void UpdateRhythmUI(float currentBeat)
    {
        if (rhythmIndicator == null) return;
        
        bool inWindow = IsAttackInRhythm();
        float targetAlpha = inWindow ? 1f : 0.3f;
        
        Color targetColor = inWindow ? rhythmColor : normalColor;
        targetColor.a = targetAlpha;
        rhythmIndicator.color = Color.Lerp(rhythmIndicator.color, targetColor, Time.deltaTime * 15f);
    }
    
    private void ToggleShield()
    {
        if (isShieldActive)
        {
            DeactivateShield();
        }
        else
        {
            ActivateShield();
        }
    }
    
    private void ActivateShield()
    {
        isShieldActive = true;
        shieldExpireTime = Time.time + shieldDuration;
        if (shieldVisual) shieldVisual.SetActive(true);
        if (shieldSound) audioSource.PlayOneShot(shieldSound);
    }
    
    private void DeactivateShield()
    {
        isShieldActive = false;
        if (shieldVisual) shieldVisual.SetActive(false);
    }
    
    private void UpdateShield()
    {
        if (isShieldActive && Time.time >= shieldExpireTime)
        {
            DeactivateShield();
        }
    }
    
    private void ResetAttackCooldown()
    {
        canAttack = true;
    }
    
    public void TakeDamage(int amount)
    {
        if (isShieldActive)
        {
            return;
        }
        
        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (hitSound) audioSource.PlayOneShot(hitSound);
        
        StartCoroutine(DamageFlash());
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private System.Collections.IEnumerator DamageFlash()
    {
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            renderer.material.color = Color.white;
        }
    }
    
    private void Die()
    {
        OnDeath?.Invoke();
        enabled = false;
    }
    
    void OnDestroy()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.OnBeatUpdate -= UpdateRhythmUI;
        }
    }
}