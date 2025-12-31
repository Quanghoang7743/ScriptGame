using UnityEngine;

public class Player : MonoBehaviour
{
    public CharacterController controller;

    [Header("Movement Settings")]
    public float walkSpeed = 2f;
    public float runSpeed = 4f;
    public float gravity = -9.81f * 2;
    public float jumpHeight = 1f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public float maxSlopeAngle = 45f;
    private RaycastHit slopeHit;

    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    Vector3 velocity;
    bool isGrounded;

    bool exitingSlope = false;

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            exitingSlope = false;
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        } else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (OnSlope() && !exitingSlope)
        {
            controller.Move(GetSlopeMoveDirection(move) * currentSpeed * Time.deltaTime);
            if(velocity.y != 0)
                velocity.y = -10f;
        }
        else
        {
            controller.Move(move * currentSpeed * Time.deltaTime);
        }

        controller.Move(move * currentSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            exitingSlope = true;
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            coyoteTimeCounter = 0f;
        }


        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);


    }

    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, groundDistance + 0.5f))
        {
            float angle = Vector3.Angle(slopeHit.normal, Vector3.up);
            return angle > 0 && angle <= maxSlopeAngle;
        }
        return false;
    }
    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            // Nếu đang chạm đất thì màu Xanh, không thì màu Đỏ
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }

    private Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        return Vector3.ProjectOnPlane(direction, slopeHit.normal).normalized;
    }
}
