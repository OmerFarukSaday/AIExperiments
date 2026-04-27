using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemy_Behaviour : MonoBehaviour
{
    [Header("Movement")]
    public float Speed;
    private int RandomWayPoint;
    public List<GameObject> WayPoints = new List<GameObject>();
    private NavMeshAgent EnemyNavMeshAgent;

    [Header("Light")]
    public Light EnemyLight;
    public float MinIntensity = 2f;
    public float MaxIntensity = 5f;

    [Header("Vision")]
    [SerializeField] private float VisionRange = 10f;
    [SerializeField] private float VisionAngle = 90f;
    [SerializeField] private LayerMask ObstacleMask;
    [SerializeField] private LayerMask PlayerMask;
    private Transform _playerTransform;
    private bool _playerDetected = false;
    private bool IsEnemyChasing = false;
    private float ChaseDuration;
    private float ChaseDurationMax;
    [SerializeField] private AudioSource Detected_AudioSource;

    void Start()
    {
        switch(Settings.Difficulty)
        {
            case Settings.Difficulties.Easy: Speed = 1f; ChaseDurationMax = 5f; break;
            case Settings.Difficulties.Normal: Speed = 1.25f; ChaseDurationMax = 7.5f; break;
            case Settings.Difficulties.Hard: Speed = 1.5f; ChaseDurationMax = 10f; break;
        }

        EnemyNavMeshAgent = GetComponent<NavMeshAgent>();

        // Cache the player transform — assumes player is tagged "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }

        SetWaypoint();
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * Speed) + 1f) / 2f;
        EnemyLight.intensity = Mathf.Lerp(MinIntensity, MaxIntensity, t);
        ChaseDuration -= Time.deltaTime;
        if(IsEnemyChasing && ChaseDuration <= 0f)
        {
            HandleDetectionLost();
        }

        if(IsEnemyChasing && ChaseDuration > 0f)
        {
            SetWayPoint_Player();
        }

        if (EnemyNavMeshAgent.remainingDistance < 0.5f && !IsEnemyChasing)
        {
            SetWaypoint();
        }

        CheckVision();
    }

    void SetWaypoint()
    {
        RandomWayPoint = Random.Range(0, WayPoints.Count);
        EnemyNavMeshAgent.destination = WayPoints[RandomWayPoint].transform.position;
    }

    void SetWayPoint_Player()
    {
        EnemyNavMeshAgent.destination = _playerTransform.position;
    }

    void CheckVision()
    {
        if (_playerTransform == null)
        {
            return;
        }

        Vector3 eyePosition = transform.position + Vector3.up * 0.6f;
        Vector3 playerTargetPosition = _playerTransform.position + Vector3.up * 0.6f;

        Vector3 directionToPlayer = playerTargetPosition - eyePosition;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > VisionRange)
        {
            return;
        }

        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
        if (angleToPlayer > VisionAngle / 2f)
        {
            return;
        }

        if (Physics.Linecast(eyePosition, playerTargetPosition, ObstacleMask))
        {
            return;
        }

        HandleDetectionFound();
    }

    void HandleDetectionFound()
    {
        if (!_playerDetected)
        {
            Detected_AudioSource.Play();
            IsEnemyChasing = true;
            _playerDetected = true;
            ChaseDuration = ChaseDurationMax;
            EnemyLight.color = Color.red;
            GetComponent<Renderer>().material.color = Color.red;
            Debug.Log($"{gameObject.name} detected the player!");
        }
    }

    void HandleDetectionLost()
    {
        if (_playerDetected)
        {
            IsEnemyChasing = false;
            _playerDetected = false;
            EnemyLight.color = Color.orange;
            GetComponent<Renderer>().material.color = Color.orange;
            Debug.Log($"{gameObject.name} lost sight of the player.");
        }
    }

    //Visualise the vision cone in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, VisionRange);

        Vector3 leftBoundary = Quaternion.Euler(0, -VisionAngle / 2f, 0) * transform.forward * VisionRange;
        Vector3 rightBoundary = Quaternion.Euler(0, VisionAngle / 2f, 0) * transform.forward * VisionRange;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, leftBoundary);
        Gizmos.DrawRay(transform.position, rightBoundary);
    }
}