using UnityEngine;
using System.Collections;

public class ZombieAI : MonoBehaviour
{
    [Header("Bewegung")]
    public float moveSpeed = 2f;

    [Header("Leben")]
    public int health = 3; 

    [Header("Angriff")]
    public int damage = 2;
    public float attackSpeed = 1f;
    public float stopDistance = 0.3f;
    public float actualHitRange = 0.5f;

    [Header("Drops")]
    public GameObject healthPackPrefab;
    [Range(0, 100)] public float healthDropChance = 5f;
    
    public GameObject nukePrefab; 
    [Range(0, 100)] public float nukeDropChance = 0.5f; 

    // Munitions-Drop
    public GameObject ammoPackPrefab;
    [Range(0, 100)] public float ammoDropChance = 7f;

    [Header("Sound")] 
    public AudioClip hitSound; 
    public AudioClip attackSound; 
    [Range(0f, 1f)]
    public float attackVolume = 0.7f;

    private float nextAttackTime = 0f;
    private PlayerController playerControllerCache;
    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private float originalMoveSpeed;
    private Collider2D myCollider;
    private Collider2D playerCollider;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource; 
    
    // Hit-Flash (Shader)
    private Material hitFlashMaterial;
    private int flashAmountID;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        myCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        audioSource = GetComponent<AudioSource>(); 
        originalMoveSpeed = moveSpeed; 
        
      
        // Instanz des Materials, um nur diesen Zombie zu flashen
        hitFlashMaterial = spriteRenderer.material; 
        flashAmountID = Shader.PropertyToID("_FlashAmount");
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;
        playerControllerCache = playerObject.GetComponent<PlayerController>();
        playerCollider = playerObject.GetComponent<Collider2D>();
    }
    
    public void SetInitialSpeed(float speed)
    {
        moveSpeed = speed;
        originalMoveSpeed = speed; 
    }

    void FixedUpdate()
    {
        if (anim.GetBool("isHurt"))
        {
            if (player != null)
            {
                rb.linearVelocity = (player.position - transform.position).normalized * moveSpeed;
            }
            else
            {
                rb.linearVelocity = Vector2.zero; 
            }
            
            anim.SetFloat("Speed", rb.linearVelocity.magnitude);
            return; 
        }

        if (this.enabled == false)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetFloat("Speed", 0f);
            return;
        }

        ColliderDistance2D distanceInfo = myCollider.Distance(playerCollider);
        float distanceToPlayer = distanceInfo.distance;
        Vector2 movementDirection = (distanceInfo.pointB - distanceInfo.pointA).normalized;
        float directionToPlayerCenter = player.position.x - transform.position.x;
        
        if (distanceToPlayer > stopDistance)
        {
            rb.linearVelocity = movementDirection * moveSpeed;
            if (directionToPlayerCenter != 0)
            {
                spriteRenderer.flipX = directionToPlayerCenter < 0;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (directionToPlayerCenter != 0)
            {
                spriteRenderer.flipX = directionToPlayerCenter < 0;
            }
            if (Time.time > nextAttackTime)
            {
                AttackPlayer(); 
                nextAttackTime = Time.time + attackSpeed;
            }
        }

            anim.SetFloat("Speed", rb.linearVelocity.magnitude);
    }

    public void TakeDamage(int damageAmount)
    {
        if (this.enabled == false) return; 
        
        health -= damageAmount;

        // Hit-Flash wird ausgelöst
        StartCoroutine(HitFlashEffect());


        audioSource.pitch = Random.Range(0.6f, 1.4f); 
        audioSource.PlayOneShot(hitSound);

        if (health <= 0)
        {
            Die();
            return; 
        }
        
        if (this.enabled && !anim.GetBool("isHurt"))
        {
            anim.SetBool("isHurt", true);
            moveSpeed = originalMoveSpeed * 0.3f;
        }
    }

    public void RestoreMoveSpeed()
    {
        moveSpeed = originalMoveSpeed;
    }

    void Die()
    {
        if (this.enabled == false) return; 
        this.enabled = false; 

        GameManager.Instance.ZombieDied(); 

        // Drop-Logik
        float randomValue = Random.Range(0f, 100f);
        if (randomValue <= nukeDropChance)
        {
            Instantiate(nukePrefab, transform.position, Quaternion.identity);
        }
        
        randomValue = Random.Range(0f, 100f); 
        if (randomValue <= healthDropChance)
        {
            Instantiate(healthPackPrefab, transform.position, Quaternion.identity);
        }
        
        randomValue = Random.Range(0f, 100f); 
        if (randomValue <= ammoDropChance)
        {
            Instantiate(ammoPackPrefab, transform.position, Quaternion.identity);
        }

        

        myCollider.enabled = false;
        rb.simulated = false;
        anim.SetTrigger("Dead");
        Destroy(gameObject, 3f);
    }

    void AttackPlayer()
    {
        anim.SetTrigger("Attack");
    }
    
    public void PlayAttackSound()
    {
        audioSource.pitch = 1.0f;
            
        audioSource.PlayOneShot(attackSound, attackVolume);
    }

    public void DealDamage()
    {

        float distanceToPlayer = myCollider.Distance(playerCollider).distance;

        if (distanceToPlayer <= actualHitRange)
        {
            playerControllerCache.TakeDamage(damage);
        }
    }
    
    IEnumerator HitFlashEffect()
    {
        hitFlashMaterial.SetFloat(flashAmountID, 1f);
        
        yield return new WaitForSeconds(0.1f);
        
        hitFlashMaterial.SetFloat(flashAmountID, 0f);
    }
}