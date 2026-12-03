using UnityEngine;

public class playermovement : MonoBehaviour
{
   [Header("Movement")]
   public float playerSpeed=10f;
   public float jumpHeight=10f;
   public Rigidbody2D rb;
   private float horizontalInput;
   

  [Header("Groundcheck")]
  public Transform groundCheck;
  public float groundCheckRadius=0.2f;
  public LayerMask groundLayer;
  private bool isGrounded;
   
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(horizontalInput*playerSpeed, rb.linearVelocity.y);

        if(Input.GetButtonDown("Jump")&& isGrounded)
        {
            rb.AddForce(Vector2.up*jumpHeight, ForceMode2D.Impulse);
            
        }
        isGrounded=Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
private void OnDrawGizmosSelected()
{
    if (groundCheck == null) return;
    Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
}
}
