using System;
using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int damage = 15;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float shootCooldown = 0.5f;
    
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip shieldSound;
    
    private int currentHealth;
    private bool isShieldActive;
    private float shieldExpireTime;
    private bool canShoot = true;
    private AudioSource audioSource;
    
    public event Action OnDeath;
    public bool IsShieldActive => isShieldActive;
    
    void Start()
    {
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        if (shieldVisual) shieldVisual.SetActive(false);
    }
    
    void Update()
    {
        if (isShieldActive && Time.time >= shieldExpireTime)
        {
            DeactivateShield();
        }
    }
    
    public void ShootAtPlayer()
    {
        if (!canShoot) return;
        
        StartCoroutine(ShootRoutine());
    }
    
    private IEnumerator ShootRoutine()
    {
        canShoot = false;
        
        if (shootSound) audioSource.PlayOneShot(shootSound);
        
        if (projectilePrefab && firePoint)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            var projComponent = projectile.GetComponent<Projectile>();
            if (projComponent) projComponent.Initialize(damage, false, FindObjectOfType<PlayerController>()?.transform);
        }
        
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true;
    }
    
    public void ActivateShield(int beatsDuration)
    {
        if (isShieldActive) return;
        
        isShieldActive = true;
        float duration = beatsDuration * MusicManager.Instance.SecondsPerBeat;
        shieldExpireTime = Time.time + duration;
        
        if (shieldVisual) shieldVisual.SetActive(true);
        if (shieldSound) audioSource.PlayOneShot(shieldSound);
        
    }
    
    public void DeactivateShield()
    {
        if (!isShieldActive) return;
        
        isShieldActive = false;
        if (shieldVisual) shieldVisual.SetActive(false);
    }
    
    public void TakeDamage(int amount)
    {
        if (isShieldActive)
        {
            return;
        }
        
        currentHealth = Mathf.Max(0, currentHealth - amount);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        Debug.Log("[Enemy] Defeated!");
        OnDeath?.Invoke();
        Destroy(gameObject, 0.5f);
    }
}