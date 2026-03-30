using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeCell_Behaviour : MonoBehaviour
{
    [SerializeField]
    private GameObject LeftWall;

    [SerializeField]
    private GameObject RightWall;

    [SerializeField]
    private GameObject FrontWall;

    [SerializeField]
    private GameObject BackWall;

    [SerializeField]
    private GameObject UnvisitedBlock;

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