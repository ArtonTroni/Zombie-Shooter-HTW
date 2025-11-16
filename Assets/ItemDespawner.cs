using UnityEngine;

public class ItemDespawner : MonoBehaviour
{
    // Zeit in Sekunden, nach der das Item verschwindet
    public float despawnTime = 30f;

    void Start()
    {
        // Selbstzerstörungs Timer wird gestartet
        Destroy(gameObject, despawnTime);
    }
}