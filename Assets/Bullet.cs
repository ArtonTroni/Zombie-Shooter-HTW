using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Kugel-Einstellungen")]
    public float speed = 60f; 
    public float lifetime = 0.25f;
    public int damage = 10;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, lifetime); //Selbstzerstörungstimer
    }

    // wird aufgerufen, wenn die Kugel etwas berührt
    void OnTriggerEnter2D(Collider2D collision)
    {
        

        // Ignoriere den Spieler
        if (collision.CompareTag("Player"))
        {
            return; // nichts
        }

        // Tag "Enemy" vorhanden?
        if (collision.CompareTag("Enemy"))
        {
            // ZombieAI-Komponente
            ZombieAI zombie = collision.GetComponent<ZombieAI>();
            
            if (zombie != null)
            {
                // ruft die "TakeDamage"-Funktion auf dem Zombie auf
                zombie.TakeDamage(damage);
            }
        }

        // Zerstöre die Kugel (trifft Zombie oder Wand)
        Destroy(gameObject);
    }
}