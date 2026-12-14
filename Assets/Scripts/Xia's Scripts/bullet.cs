using UnityEngine;

public class bullet : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D rb;
    public PlayerHealth playerHealth;  
    public HealthUI HealthUI;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        Vector3 direction = player.transform.position - transform.position;
        rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * 5f;
        float rot = Mathf.Atan2(-direction.y, -direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rot);
        // transform.rotation = Quaternion.Euler(0, 0, rot);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerHealth.TakeDamage(1);
            HealthUI.UpdateHearts(playerHealth.currentHealth);
            DontDestroyOnLoad(HealthUI.gameObject);
        }
    }
}
