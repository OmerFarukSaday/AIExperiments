using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Player_Behaviour : MonoBehaviour
{
    private Rigidbody RB;
    [SerializeField] private int Speed = 1;
    private float MoveX;
    private float MoveZ;
    private Vector3 Movement;
    private bool IsPlayerSprinting = false;
    private bool IsPlayerIdle = false;
    private bool IsPlayerAirborne = false;
    [SerializeField] private float SprintPool = 100;
    [SerializeField] private float Jumppool = 100;
    private Vector3 Jumping_StartingPosition;
    private Vector3 Jumping_EndPosition;

    [SerializeField]
    private UI_Behaviour UIScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        MoveX = Input.GetAxis("Horizontal");
        MoveZ = Input.GetAxis("Vertical");
        Movement = new Vector3(MoveX, 0, MoveZ);

        // Recharge sprint when not sprinting
        if (!IsPlayerSprinting && !IsPlayerIdle)
        {
            SprintPool += 0.005f;
            SprintPool = Mathf.Clamp(SprintPool, 0, 100);
            UIScript.SprintBar_Update(SprintPool);
        }
        else if(!IsPlayerSprinting && IsPlayerIdle)
        {
            SprintPool += 0.025f;
            SprintPool = Mathf.Clamp(SprintPool, 0, 100);
            UIScript.SprintBar_Update(SprintPool);
        }

        // Toggle sprint on Shift key press
        if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && SprintPool > 0)
        {
            IsPlayerSprinting = !IsPlayerSprinting;
            Speed = IsPlayerSprinting ? 2 : 1;
        }

        // If SprintPool reaches 0, force stop sprinting
        if (SprintPool <= 0 && IsPlayerSprinting)
        {
            IsPlayerSprinting = false;
            Speed = 1;
        }

        // Handle movement
        if (Movement != Vector3.zero)
        {
            transform.Translate(Movement * Speed * Time.deltaTime);

            // Drain sprint pool while sprinting
            if (IsPlayerSprinting)
            {
                SprintPool -= 0.05f;
                SprintPool = Mathf.Clamp(SprintPool, 0, 100);
                UIScript.SprintBar_Update(SprintPool);
            }

            IsPlayerIdle = false;
        }
        else
        {
            IsPlayerIdle = true;
        }

        Jumppool += 0.01f;
        Jumppool = Mathf.Clamp(Jumppool, 0, 100);
        UIScript.JumpBar_Update(Jumppool);

        if(Input.GetKeyDown(KeyCode.Space) && Jumppool == 100f)
        {
            PlayerJumps();
        }
    }

    private void PlayerJumps()
    {
        Jumping_StartingPosition = transform.position;
        RB.AddForce(Vector3.up * 4f, ForceMode.Impulse);
        IsPlayerAirborne = true;
        Jumppool = 0;
        UIScript.JumpBar_Update(Jumppool);
    }

    private void PlayerLands(Collision collision)
    {
        if (collision.gameObject.tag == "Wall_Rooftop")
        {
            Vector3 topPosition = collision.contacts[0].point;
            topPosition.y += transform.localScale.y / 2;
            transform.position = topPosition;

            Vector3 forwardDir = transform.forward;
            RB.linearVelocity = new Vector3(forwardDir.x, 0, forwardDir.z) * 2f;
            IsPlayerAirborne = false;
        }
        else if (collision.gameObject.tag == "Ground")
        {
            IsPlayerAirborne = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(IsPlayerAirborne == true)
        {
            PlayerLands(collision);
        }
    }
}