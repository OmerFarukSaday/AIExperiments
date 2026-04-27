using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class Player_Behaviour : MonoBehaviour
{
    [SerializeField] private int Speed = 1;
    private float MoveX;
    private float MoveZ;
    private Vector3 Movement;
    private bool IsPlayerSprinting = false;
    private bool IsPlayerIdle = false;
    [SerializeField] private float SprintPool = 100;

    [SerializeField]
    private UI_Behaviour UIScript;

    public event Action GameOver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            GameOver?.Invoke();
            SceneManager.LoadScene(0);
        }
    }
}