using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Motor : MonoBehaviour
{
    Vector2 direction;
    Rigidbody2D Rigidbody2D;
  
    public float speed = 10;
    public float jumpForce = 10;
    public float maxSpeed = 5;
    public float stopping = 5;
    private bool canJump = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if(direction.x != 0)
        {
            Rigidbody2D.AddForce(new Vector2(direction.x * speed, 0));
        }
        else if (Rigidbody2D.linearVelocityX != 0)
        {
            Rigidbody2D.AddForce(new Vector2(-Rigidbody2D.linearVelocityX * stopping, 0));
        }
        //transform.position += new Vector3(direction.x, direction.y, 0) * Time.deltaTime * speed;
        if (Rigidbody2D.linearVelocityX >= maxSpeed)
        {
            Rigidbody2D.linearVelocityX = maxSpeed;
                }
        else if (Rigidbody2D.linearVelocityX <= -maxSpeed)
        {
            Rigidbody2D.linearVelocityX = -maxSpeed;
                }

        

    }

    private  void OnMove(InputValue Value)
    {
        //Debug.Log("Move");
        //Debug.Log(value.Get<Vector2>());
       direction = Value.Get<Vector2>();
       
    }


    private void OnJump()
    {
        if(canJump)
        {
            Rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            canJump = false;
        }
       
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        canJump = true;
    }

}
