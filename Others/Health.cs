using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int minHealth = 0;
    [SerializeField] private int currentHealth = 100;
    // [SerializeField] private GameObject player;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void Damage(int damgeAmount)
    {
        currentHealth = currentHealth - damgeAmount;
        if (currentHealth <= minHealth) Destroy(this.gameObject);
    }
}
