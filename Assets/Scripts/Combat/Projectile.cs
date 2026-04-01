using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private AudioClip hitSound;
    
    private int damage;
    private bool isPlayerProjectile;
    private Transform target;
    private bool hasHit;
    private AudioSource audioSource;
    
    public void Initialize(int dmg, bool fromPlayer, Transform targetTransform)
    {
        damage = dmg;
        isPlayerProjectile = fromPlayer;
        target = targetTransform;
        
        audioSource = GetComponent<AudioSource>();
        
        Destroy(gameObject, 5f);
    }
    
    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }
        
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
        
        if (!hasHit && Vector3.Distance(transform.position, target.position) < 0.5f)
        {
            HitTarget();
        }
    }
    
    private void HitTarget()
    {
        hasHit = true;
        
        if (hitSound) audioSource.PlayOneShot(hitSound);
        
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }
        
        if (isPlayerProjectile)
        {
            var enemy = target.GetComponent<EnemyController>();
            enemy?.TakeDamage(damage);
        }
        else
        {
            var player = target.GetComponent<PlayerController>();
            player?.TakeDamage(damage);
        }
        
        Destroy(gameObject, 0.1f);
    }
}