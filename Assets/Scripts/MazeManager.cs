using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class MazeManager : MonoBehaviour
{
    [SerializeField] private MazeCell_Behaviour _mazeCellPrefab;

    [SerializeField] private int _mazeWidth;
    [SerializeField] private int _mazeDepth;

    [SerializeField] private float _cellSize = 2f; // NEW: spacing between cell centers

    private MazeCell_Behaviour[,] _mazeGrid;

    [SerializeField] private float _loopChance = 0.2f;

    [SerializeField] private SpawnManager SpawnManager;
    [SerializeField] private NavMeshSurface Surface;

    void Start()
    {
        _mazeWidth = Settings.MazeWidth;
        _mazeDepth = Settings.MazeHeight;

        _mazeGrid = new MazeCell_Behaviour[_mazeWidth, _mazeDepth];

        for (int x = 0; x < _mazeWidth; x++)
        {
            for (int z = 0; z < _mazeDepth; z++)
            {
                Vector3 cellPosition = new Vector3(x * _cellSize, 0, z * _cellSize);
                _mazeGrid[x, z] = Instantiate(_mazeCellPrefab, cellPosition, Quaternion.identity);
                _mazeGrid[x, z].gameObject.isStatic = true;

                ScaleWalls(_mazeGrid[x, z]);
            }
        }

        GenerateMazeIterative();
        AddLoops();

        Surface.BuildNavMesh();
        SpawnManager.PlayerSpawn();
        SpawnManager.EnemySpawn();
    }

    private void ScaleWalls(MazeCell_Behaviour cell)
    {
        // Assumes original wall scale was 0.2 thickness, 1 height, 1.2 depth
        // Scale thickness to cell size ratio
        float wallThickness = 0.2f;
        float wallHeight = 2f;
        float wallDepth = _cellSize; // optional: scale depth to corridor length

        // LEFT WALL
        cell.LeftWall.transform.localPosition = new Vector3(-_cellSize / 2f, 0, 0);
        cell.LeftWall.transform.localScale = new Vector3(wallThickness, wallHeight, wallDepth);

        // RIGHT WALL
        cell.RightWall.transform.localPosition = new Vector3(_cellSize / 2f, 0, 0);
        cell.RightWall.transform.localScale = new Vector3(wallThickness, wallHeight, wallDepth);

        // FRONT WALL
        cell.FrontWall.transform.localPosition = new Vector3(0, 0, _cellSize / 2f);
        cell.FrontWall.transform.localEulerAngles = new Vector3(0, 90, 0);
        cell.FrontWall.transform.localScale = new Vector3(wallThickness, wallHeight, wallDepth);

        // BACK WALL
        cell.BackWall.transform.localPosition = new Vector3(0, 0, -_cellSize / 2f);
        cell.BackWall.transform.localEulerAngles = new Vector3(0, 90, 0);
        cell.BackWall.transform.localScale = new Vector3(wallThickness, wallHeight, wallDepth);
    }

    // --- Rest of your maze generation code remains the same ---
    private void GenerateMazeIterative()
    {
        Stack<MazeCell_Behaviour> stack = new Stack<MazeCell_Behaviour>();

        MazeCell_Behaviour startCell = _mazeGrid[0, 0];
        startCell.Visit();
        SpawnManager.Waypoints.Add(startCell.Waypoint_Spawnpoint);

        stack.Push(startCell);

        while (stack.Count > 0)
        {
            MazeCell_Behaviour currentCell = stack.Peek();

            var nextCell = GetNextUnvisitedCell(currentCell);

            if (nextCell != null)
            {
                nextCell.Visit();
                ClearWalls(currentCell, nextCell);

                SpawnManager.Waypoints.Add(nextCell.Waypoint_Spawnpoint);

                stack.Push(nextCell);
            }
            else
            {
                stack.Pop();
            }
        }
    }

    private MazeCell_Behaviour GetNextUnvisitedCell(MazeCell_Behaviour currentCell)
    {
        var unvisitedCells = GetUnvisitedCells(currentCell);
        return unvisitedCells.OrderBy(_ => Random.Range(1, 10)).FirstOrDefault();
    }

    private IEnumerable<MazeCell_Behaviour> GetUnvisitedCells(MazeCell_Behaviour currentCell)
    {
        int x = (int)currentCell.transform.position.x / (int)_cellSize;
        int z = (int)currentCell.transform.position.z / (int)_cellSize;

        if (x + 1 < _mazeWidth && !_mazeGrid[x + 1, z].IsVisited)
        {
            yield return _mazeGrid[x + 1, z];
        } 
        if (x - 1 >= 0 && !_mazeGrid[x - 1, z].IsVisited)
        {
            yield return _mazeGrid[x - 1, z];
        }
        if (z + 1 < _mazeDepth && !_mazeGrid[x, z + 1].IsVisited)
        {
            yield return _mazeGrid[x, z + 1];
        }
        if (z - 1 >= 0 && !_mazeGrid[x, z - 1].IsVisited)
        {
            yield return _mazeGrid[x, z - 1];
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
        int x = (int)cell.transform.position.x / (int)_cellSize;
        int z = (int)cell.transform.position.z / (int)_cellSize;

        var neighbors = new List<MazeCell_Behaviour>();
        if (x + 1 < _mazeWidth)
        {
            neighbors.Add(_mazeGrid[x + 1, z]);
        }
        if (x - 1 >= 0)
        {
            neighbors.Add(_mazeGrid[x - 1, z]);
        }
        if (z + 1 < _mazeDepth)
        {
            neighbors.Add(_mazeGrid[x, z + 1]);
        }
        if (z - 1 >= 0)
        {
            neighbors.Add(_mazeGrid[x, z - 1]);
        }

        if (neighbors.Count == 0)
        {
            return;
        }
        var randomNeighbor = neighbors[Random.Range(0, neighbors.Count)];
        ClearWalls(cell, randomNeighbor);
    }
}