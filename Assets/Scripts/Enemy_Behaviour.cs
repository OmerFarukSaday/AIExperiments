using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_Behaviour : MonoBehaviour
{
    public Light EnemyLight;
    public float Speed = 3f;
    public float MinIntensity = 2f;
    public float MaxIntensity = 5f;
    private float T;

    private int RandomWayPoint;
    public List<GameObject> WayPoints = new List<GameObject>();
    private NavMeshAgent EnemyNavMeshAgent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyNavMeshAgent = GetComponent<NavMeshAgent>();
        SetWaypoint();
    }

    // Update is called once per frame
    void Update()
    {
        float T = (Mathf.Sin(Time.time * Speed) + 1f) / 2f;
        EnemyLight.intensity = Mathf.Lerp(MinIntensity, MaxIntensity, T);

        if(EnemyNavMeshAgent.remainingDistance < 0.5)
        {
            SetWaypoint();
        }
    }

    void SetWaypoint()
    {
        RandomWayPoint = Random.Range(0, WayPoints.Count);
        EnemyNavMeshAgent.destination = WayPoints[RandomWayPoint].transform.position;
    }
}