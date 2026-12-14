using UnityEngine;
using UnityEngine.SceneManagement;

public class Spikes : MonoBehaviour
{
    public PlayerHealth playerHealth; // Reference to the PlayerHealth script  
    public HealthUI HealthUI;
    public GameObject player;
    // Reference to the HealthUI script
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            playerHealth.TakeDamage(1);
            HealthUI.UpdateHearts(playerHealth.currentHealth);
            DontDestroyOnLoad(HealthUI.gameObject);
            //  playerHealth.Die(); 
            // SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            //    healthUI.UpdateHearts(playerHealth.currentHealth);

        }
    }
   
}
