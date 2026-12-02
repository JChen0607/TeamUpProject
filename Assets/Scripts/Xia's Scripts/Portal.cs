using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public GameController gc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string Level2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")&&gc.progressAmount == 3)
        {
            
            
                SceneManager.LoadScene(Level2);
            
        }
        else
        {
            Debug.Log("You need to collect 3 spraycans to enter the portal!");
        }
    }
}
