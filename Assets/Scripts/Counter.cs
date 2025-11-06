using System;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;
    [SerializeField] private TextMeshProUGUI _cubeInfo;
    [SerializeField] private TextMeshProUGUI _bombInfo;

    private int totalSpawnedCubes;
    private int createdCubes;
    private int activeCubes;
    private int totalSpawnedBombs;
    private int createdBombs;
    private int activeBombs;

    private Action cubeCreatedHandler;
    private Action cubeActivatedHandler;
    private Action cubeTotalSpawnedHandler;
    private Action bombCreatedHandler;
    private Action bombActivatedHandler;
    private Action bombTotalSpawnedHandler;

    private void OnEnable()
    {
        _cubeSpawner.Created += () => Created(ElementType.Cube);
        _cubeSpawner.Activated += () => Activated(ElementType.Cube);
        _cubeSpawner.SpawnedTotal += () => Returned(ElementType.Cube);

        _bombSpawner.Created += () => Created(ElementType.Bomb);
        _bombSpawner.Activated += () => Activated(ElementType.Bomb);
        _bombSpawner.SpawnedTotal += () => Returned(ElementType.Bomb);

        _cubeSpawner.Created += cubeCreatedHandler;
        _cubeSpawner.Activated += cubeActivatedHandler;
        _cubeSpawner.SpawnedTotal += cubeTotalSpawnedHandler;

        _bombSpawner.Created += bombCreatedHandler;
        _bombSpawner.Activated += bombActivatedHandler;
        _bombSpawner.SpawnedTotal += bombTotalSpawnedHandler;
    }

    private void OnDisable()
    {
        _cubeSpawner.Created -= cubeCreatedHandler;
        _cubeSpawner.Activated -= cubeActivatedHandler;
        _cubeSpawner.SpawnedTotal -= cubeTotalSpawnedHandler;

        _bombSpawner.Created -= bombCreatedHandler;
        _bombSpawner.Activated -= bombActivatedHandler;
        _bombSpawner.SpawnedTotal -= bombTotalSpawnedHandler;
    }


    private void Created(ElementType type)
    {
        if (type == ElementType.Cube)
            totalSpawnedCubes++;
        else
            totalSpawnedBombs++;

        Print();
    }

    private void Activated(ElementType type)
    {
        if (type == ElementType.Cube)
        {
            createdCubes++;
            activeCubes++;
        }
        else
        {
            createdBombs++;
            activeBombs++;
        }

        Print();
    }

    private void Returned(ElementType type)
    {
        if (type == ElementType.Cube)
            activeCubes--;
        else
            activeBombs--;

        Print();
    }

    private void Print()
    {
        _cubeInfo.text = $"{totalSpawnedCubes}     /      {createdCubes}     /     {activeCubes}";
        _bombInfo.text = $"{totalSpawnedBombs}     /      {createdBombs}     /     {activeBombs}";
    }
}
