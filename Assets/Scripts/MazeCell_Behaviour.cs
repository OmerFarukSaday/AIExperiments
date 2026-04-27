using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeCell_Behaviour : MonoBehaviour
{
    [SerializeField]
    public GameObject LeftWall;

    [SerializeField]
    public GameObject RightWall;

    [SerializeField]
    public GameObject FrontWall;

    [SerializeField]
    public GameObject BackWall;

    [SerializeField]
    public GameObject UnvisitedBlock;

    [SerializeField]
    public GameObject Waypoint_Spawnpoint;

    public bool IsVisited { get; private set; }

    public void Visit()
    {
        IsVisited = true;
        UnvisitedBlock.SetActive(false);
        Waypoint_Spawnpoint.SetActive(true);
    }

    public void ClearLeftWall()
    {
        LeftWall.SetActive(false);
    }

    public void ClearRightWall()
    {
        RightWall.SetActive(false);
    }

    public void ClearFrontWall()
    {
        FrontWall.SetActive(false);
    }

    public void ClearBackWall()
    {
        BackWall.SetActive(false);
    }
}