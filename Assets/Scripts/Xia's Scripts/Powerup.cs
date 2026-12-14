using System.Runtime.CompilerServices;
using UnityEngine;

public class Powerup : MonoBehaviour
{
    public GameObject player;
    public PlayerMove PlayerMove;
    // public PlayerMove IsGrounded;
    // public PlayerMove rb;
    //   public  PlayerMove jumpingPower;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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

        //   if (Input.GetButtonUp("Jump")) //&& PlayerMove.rb.linearVelocity.y > -10)
    }

    // Update is called once per frame
    void Update()
    {
        

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            {
                Debug.Log("its jumping time");
                if (player.GetComponent<PlayerMove>().rb.linearVelocity.y == -10 && Input.GetButtonUp("Jump"))
                {
                    player.GetComponent<PlayerMove>().rb.linearVelocity = new Vector2(player.GetComponent<PlayerMove>().rb.linearVelocity.x, player.GetComponent<PlayerMove>().jumpingPower * 0.5f);
                    Debug.Log("im trying to jump!");
                }
            }



            //  Destroy(gameObject);

        }

    }
    /*  private void doubleJump()
      {
          if (!(GameObject.Player = Input.GetButtonUp("Jump")))
          {
              return;
          }
          PlayerMove.rb.linearVelocity = new Vector2(PlayerMove.rb.linearVelocity.x, PlayerMove.jumpingPower * 0.5f);
          Debug.Log("im trying to jump!");
    */


}

