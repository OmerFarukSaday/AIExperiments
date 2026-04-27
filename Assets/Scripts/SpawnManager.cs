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
        switch(Settings.Difficulty)
        {
            case Settings.Difficulties.Easy: EnemySpawnCooldown_Min = 100; EnemySpawnCooldown_Max = 200; break;
            case Settings.Difficulties.Normal: EnemySpawnCooldown_Min = 75; EnemySpawnCooldown_Max = 175; break;
            case Settings.Difficulties.Hard: EnemySpawnCooldown_Min = 50; EnemySpawnCooldown_Max = 150; break;
        }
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
