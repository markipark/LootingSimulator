using UnityEngine;


public class LootCollider : MonoBehaviour
{
    
    public Collider lootCollider;
   

    [SerializeField] private Loot loot;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Loot collected!");
            EntryPoint.Instance.AudioSystem.PlaySFX("Pickup");
            GameManager.Instance.ScoreSystem.AddScore(loot.lootValue);
            Destroy(gameObject);
        }
    }
}


