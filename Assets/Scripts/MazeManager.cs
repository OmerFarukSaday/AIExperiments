using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class MazeManager : MonoBehaviour
{
    [SerializeField]
    private MazeCell_Behaviour _mazeCellPrefab;

    [SerializeField]
    private int _mazeWidth;

    [SerializeField]
    private int _mazeDepth;

    private MazeCell_Behaviour[,] _mazeGrid;

    [SerializeField]
    private float _loopChance = 0.2f;

    [SerializeField]
    private SpawnManager SpawnManager;

    [SerializeField]
    private NavMeshSurface Surface;

    void Start()
    {
        _mazeGrid = new MazeCell_Behaviour[_mazeWidth, _mazeDepth];

        for (int x = 0; x < _mazeWidth; x++)
        {
            for (int z = 0; z < _mazeDepth; z++)
            {
                _mazeGrid[x, z] = Instantiate(_mazeCellPrefab, new Vector3(x, 0, z), Quaternion.identity);
                _mazeGrid[x, z].gameObject.isStatic = true;
            }
        }

        GenerateMaze(null, _mazeGrid[0, 0]);
        AddLoops();
        Surface.BuildNavMesh();
        SpawnManager.PlayerSpawn();
        SpawnManager.EnemySpawn();
    }

    private void GenerateMaze(MazeCell_Behaviour previousCell, MazeCell_Behaviour currentCell)
    {
        currentCell.Visit();
        SpawnManager.Waypoints.Add(currentCell.Waypoint_Spawnpoint);
        ClearWalls(previousCell, currentCell);

        MazeCell_Behaviour nextCell;

        do
        {
            nextCell = GetNextUnvisitedCell(currentCell);

            if (nextCell != null)
            {
                GenerateMaze(currentCell, nextCell);
            }
        } while (nextCell != null);
    }

    private MazeCell_Behaviour GetNextUnvisitedCell(MazeCell_Behaviour currentCell)
    {
        var unvisitedCells = GetUnvisitedCells(currentCell);

        return unvisitedCells.OrderBy(_ => Random.Range(1, 10)).FirstOrDefault();
    }

    private IEnumerable<MazeCell_Behaviour> GetUnvisitedCells(MazeCell_Behaviour currentCell)
    {
        int x = (int)currentCell.transform.position.x;
        int z = (int)currentCell.transform.position.z;

        if (x + 1 < _mazeWidth)
        {
            var cellToRight = _mazeGrid[x + 1, z];

            if (cellToRight.IsVisited == false)
            {
                yield return cellToRight;
            }
        }

        if (x - 1 >= 0)
        {
            var cellToLeft = _mazeGrid[x - 1, z];

            if (cellToLeft.IsVisited == false)
            {
                yield return cellToLeft;
            }
        }

        if (z + 1 < _mazeDepth)
        {
            var cellToFront = _mazeGrid[x, z + 1];

            if (cellToFront.IsVisited == false)
            {
                yield return cellToFront;
            }
        }

        if (z - 1 >= 0)
        {
            var cellToBack = _mazeGrid[x, z - 1];

            if (cellToBack.IsVisited == false)
            {
                yield return cellToBack;
            }
        }
    }

    private void ClearWalls(MazeCell_Behaviour previousCell, MazeCell_Behaviour currentCell)
    {
        if (previousCell == null)
        {
            return;
        }

        if (previousCell.transform.position.x < currentCell.transform.position.x)
        {
            previousCell.ClearRightWall();
            currentCell.ClearLeftWall();
            return;
        }

        if (previousCell.transform.position.x > currentCell.transform.position.x)
        {
            previousCell.ClearLeftWall();
            currentCell.ClearRightWall();
            return;
        }

        if (previousCell.transform.position.z < currentCell.transform.position.z)
        {
            previousCell.ClearFrontWall();
            currentCell.ClearBackWall();
            return;
        }

        if (previousCell.transform.position.z > currentCell.transform.position.z)
        {
            previousCell.ClearBackWall();
            currentCell.ClearFrontWall();
            return;
        }
    }

    private void AddLoops()
    {
        for (int x = 0; x < _mazeWidth; x++)
        {
            for (int z = 0; z < _mazeDepth; z++)
            {
                if (Random.value < _loopChance)
                {
                    TryRemoveRandomWall(_mazeGrid[x, z]);
                }
            }
        }
    }

    private void TryRemoveRandomWall(MazeCell_Behaviour cell)
    {
        int x = (int)cell.transform.position.x;
        int z = (int)cell.transform.position.z;

        var neighbors = new List<MazeCell_Behaviour>();

        if (x + 1 < _mazeWidth) neighbors.Add(_mazeGrid[x + 1, z]);
        if (x - 1 >= 0) neighbors.Add(_mazeGrid[x - 1, z]);
        if (z + 1 < _mazeDepth) neighbors.Add(_mazeGrid[x, z + 1]);
        if (z - 1 >= 0) neighbors.Add(_mazeGrid[x, z - 1]);

        if (neighbors.Count == 0) return;

        var randomNeighbor = neighbors[Random.Range(0, neighbors.Count)];

        ClearWalls(cell, randomNeighbor);
    }
}