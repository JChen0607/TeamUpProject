using UnityEngine;

public class Powerup : MonoBehaviour
{
    private bool doubleJump;
    public PlayerMove PlayerMove;
  // public PlayerMove IsGrounded;
   // public PlayerMove rb;
 //   public  PlayerMove jumpingPower;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         
       // rb = GetComponent<PlayerMove>();
      //  IsGrounded = GetComponent<PlayerMove>();
      //  jumpingPower = GetComponent<PlayerMove>();

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
         /*   if (PlayerMove.IsGrounded() && !Input.GetButton("Jump"))
            {
                doubleJump = false;
            }
            /*     if (Input.GetButton("Jump") || !doubleJump)
                {
                    PlayerMove.rb.linearVelocity = new Vector2(PlayerMove.rb.linearVelocity.x, PlayerMove.jumpingPower);
                    doubleJump = !doubleJump;
                }
                  */
            if (Input.GetButtonUp("Jump") && PlayerMove.rb.linearVelocity.y > -10)

            {
              
                PlayerMove.rb.linearVelocity = new Vector2(PlayerMove.rb.linearVelocity.x, PlayerMove.jumpingPower * 0.5f);

            }
              //  Destroy(gameObject);
        }
    }
}

