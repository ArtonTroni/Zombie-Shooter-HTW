using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Spieler-Einstellungen")]
    public float moveSpeed = 6f;  
    public float runSpeed = 10f;  
    public float reloadSpeed = 4.5f; 
    public int maxHealth = 12; 
    private int currentHealth; 

    [Header("Waffen-Einstellungen")]
    public GameObject bulletPrefab; 
    public Transform firePoint;     
    public float fireRate = 0.2f; 
    private float nextFireTime = 0f; 
    public AudioClip gunshotSound; 

    [Header("Sound")] 
    public AudioClip playerHitSound; 

    [Header("Munition")]
    public int maxAmmoInMag = 70;
    public int totalReserveAmmo = 650;
    private int currentAmmoInMag;
    private bool isReloading = false;

    [Header("UI-Referenzen")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText; 
    public GameOverMenu gameOverMenu; 

    // --- Private Variablen ---
    private Rigidbody2D rb;
    private Camera cam;
    private Vector2 moveInput;
    private Vector2 mousePos;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private float walkSpeed; 
    private AudioSource audioSource; 

    public static bool isDead = false;

    
    void Awake()
    {
        isDead = false; 
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main; 
        anim = GetComponent<Animator>(); 
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        walkSpeed = moveSpeed; 
        audioSource = GetComponent<AudioSource>(); 

        // Animator nutzt die echte Zeit, dadurch kann die Sterbe Animation auch nach Ende des Spiels weiterlaufen
        if (anim != null)
        {
            anim.updateMode = AnimatorUpdateMode.UnscaledTime;
        }

        currentHealth = maxHealth; 
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth; 
            UpdateHealthUI(); 
        }

        currentAmmoInMag = maxAmmoInMag;
        UpdateAmmoUI();
    }

    
    void Update()
    { 
        if (PauseMenu.isPaused)
        {
            moveInput = Vector2.zero;
            if (anim != null) 
            {
                anim.SetFloat("Speed", 0);
                anim.SetBool("isShooting", false); 
            }
            return; 
        }
        
        if (isReloading)
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
            if (anim != null)
            {
                anim.SetFloat("Speed", moveInput.magnitude);
                anim.SetBool("isShooting", false); 
                anim.SetBool("isRunning", false); 
            }
            mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 lookDir = Vector2.zero; 
            if (firePoint != null)
            {
                lookDir = mousePos - (Vector2)firePoint.position;
                float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
                firePoint.rotation = Quaternion.Euler(0, 0, angle);
            }
            if (moveInput.x < -0.1f) spriteRenderer.flipX = true; 
            else if (moveInput.x > 0.1f) spriteRenderer.flipX = false; 
            return; 
        }
        
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        bool isShootingInput = Input.GetButton("Fire1");
        bool isMoving = moveInput.magnitude > 0.1f; 

        if (Input.GetKey(KeyCode.LeftShift) && isMoving && !isShootingInput)
        {
            moveSpeed = runSpeed; 
            if(anim != null) anim.SetBool("isRunning", true);
        }
        else
        {
            moveSpeed = walkSpeed; 
            if(anim != null) anim.SetBool("isRunning", false);
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", moveInput.magnitude);
        }
        
        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDir_aim = Vector2.zero; 
        if (firePoint != null)
        {
            lookDir_aim = mousePos - (Vector2)firePoint.position;
            float angle = Mathf.Atan2(lookDir_aim.y, lookDir_aim.x) * Mathf.Rad2Deg - 90f;
            firePoint.rotation = Quaternion.Euler(0, 0, angle);
        }

        if (Input.GetKeyDown(KeyCode.R) && !isReloading && currentAmmoInMag < maxAmmoInMag)
        {
            Reload();
            return; 
        }

        if (isShootingInput) 
        {
            if (currentAmmoInMag > 0)
            {
                if(anim != null) anim.SetBool("isShooting", true);
                if (Time.time > nextFireTime)
                {
                    nextFireTime = Time.time + fireRate;
                    Shoot(); 
                }
            }
            else
            {
                if(anim != null) anim.SetBool("isShooting", false);
            }
        }
        else
        {
            if(anim != null) anim.SetBool("isShooting", false);
        }
        
        bool isShooting = (anim != null && anim.GetBool("isShooting"));
        if (isShooting) 
        {
            if (lookDir_aim.x < 0) spriteRenderer.flipX = true; 
            else if (lookDir_aim.x > 0) spriteRenderer.flipX = false; 
        }
        else 
        {
            if (moveInput.x < -0.1f) spriteRenderer.flipX = true; 
            else if (moveInput.x > 0.1f) spriteRenderer.flipX = false; 
        }
    }
    
    void FixedUpdate()
    {
        if (isReloading)
        {
            rb.linearVelocity = moveInput.normalized * reloadSpeed;
        }
        else
        {
            rb.linearVelocity = moveInput.normalized * moveSpeed; 
        }
    }

    void Shoot()
    {
        if (currentAmmoInMag <= 0)
        {
            return; 
        }
        currentAmmoInMag--; 
        UpdateAmmoUI();
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            
            if (audioSource != null && gunshotSound != null)
            {
                audioSource.PlayOneShot(gunshotSound);
            }
        }
    }

    public void TakeDamage(int damageAmount)
    { 
        if (audioSource != null && playerHitSound != null)
        {
            audioSource.PlayOneShot(playerHitSound);
        }

        currentHealth -= damageAmount; 
        UpdateHealthUI(); 
        
        if (currentHealth <= 0) 
        {
            Die(); 
        }
        else
        {
            if (anim != null) anim.SetTrigger("Hurt"); 
        }
    }

    public void Heal(int amount)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += amount;
            if (currentHealth > maxHealth)
            {
                currentHealth = maxHealth;
            }
            UpdateHealthUI();
        }
    }

        void OnTriggerEnter2D(Collider2D other)
        {
            // HealthPack-Logik
            if (other.CompareTag("HealthPack"))
            {
                HealthPack pack = other.GetComponent<HealthPack>(); 
                int healAmount = (pack != null) ? pack.healAmount : 5;
                Heal(healAmount);
                Destroy(other.gameObject);
            }
            
            // AmmoPack-Logik
            else if (other.CompareTag("AmmoPack"))
            {
                AmmoPack pack = other.GetComponent<AmmoPack>();
                int ammoAmount = (pack != null) ? pack.ammoAmount : 20;
                
                // Reserve wird erhöht
                AddAmmo(ammoAmount); 
                
                Destroy(other.gameObject);
            }
        }

    void UpdateHealthUI()
    {
        if (healthSlider != null) healthSlider.value = currentHealth;
        if (healthText != null) healthText.text = currentHealth + " / " + maxHealth;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true; 
        
        if (anim != null) anim.SetTrigger("Dead");
        
        int currentScore = GameManager.Instance.score;
        int highscore = PlayerPrefs.GetInt("Highscore", 0); 
        if (currentScore > highscore)
        {
            PlayerPrefs.SetInt("Highscore", currentScore);
        }
        
        int currentWave = GameManager.Instance.currentWave; 
        int completedWave = currentWave - 1; 
        int highWave = PlayerPrefs.GetInt("HighWave", 0);
        if (completedWave > highWave) 
        {
            PlayerPrefs.SetInt("HighWave", completedWave);
        }
        
        Debug.Log("GAME OVER");
        
        if (gameOverMenu != null)
        {
            gameOverMenu.ShowGameOverScreen(currentScore, completedWave);
        }
        
        if (transform.Find("Main Camera") != null)
        {
            transform.Find("Main Camera").parent = null;
        }
        
        Time.timeScale = 0f; 
        
        this.enabled = false; 
        GetComponent<Collider2D>().enabled = false;
        
        if (rb != null) rb.simulated = false; 

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.red; 
    }
    
    // Munitions-Funktionen 
    void Reload()
    {
        if (totalReserveAmmo <= 0) return; 
        isReloading = true;
        Debug.Log("Nachladen gestartet...");
        if (anim != null)
        {
            anim.SetTrigger("Reload");
        }
    }

    public void FinishReload()
    {
        Debug.Log("Nachladen beendet.");
        int ammoNeeded = maxAmmoInMag - currentAmmoInMag;
        int ammoToReload = Mathf.Min(ammoNeeded, totalReserveAmmo);
        currentAmmoInMag += ammoToReload;
        totalReserveAmmo -= ammoToReload;
        isReloading = false;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmoInMag + " / " + totalReserveAmmo;
        }
    }

    public void AddAmmo(int ammoAmount)
    {
        totalReserveAmmo += ammoAmount;
        UpdateAmmoUI();
        Debug.Log("Munition aufgesammelt: " + ammoAmount);
    }
}