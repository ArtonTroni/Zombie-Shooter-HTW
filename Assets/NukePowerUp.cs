using UnityEngine;

public class NukePowerUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nur Spieler darf Nuke aufsammeln
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.ActivateSimpleNuke();

            // Objekt verschwindet nach der Funktion 
            Destroy(gameObject);
        }
    }
}