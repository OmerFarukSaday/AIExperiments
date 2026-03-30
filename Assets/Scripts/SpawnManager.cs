using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject Enemy_Prefab;
    [SerializeField] private GameObject Player;
    public List<GameObject> Waypoints = new List<GameObject>();
    private int RandomWaypoint;

    [SerializeField] private int EnemySpawnCooldown_Min;
    [SerializeField] private int EnemySpawnCooldown_Max;
    [SerializeField] private float EnemySpawnCooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        EnemySpawnCooldown -= Time.deltaTime;

        if(EnemySpawnCooldown < 0)
        {
            EnemySpawn();
        }
    }

    public void PlayerSpawn()
    {
        RandomWaypoint = Random.Range(0, Waypoints.Count);
        Player.transform.position = Waypoints[RandomWaypoint].transform.position;

    }

    public void EnemySpawn()
    {
        RandomWaypoint = Random.Range(0, Waypoints.Count);
        GameObject EnemyInstance = Instantiate(Enemy_Prefab, Waypoints[RandomWaypoint].transform.position, Quaternion.identity);
        EnemyInstance.GetComponent<Enemy_Behaviour>().WayPoints = Waypoints;
        EnemySpawnCooldown = Random.Range(EnemySpawnCooldown_Min, EnemySpawnCooldown_Max);
    }
}
