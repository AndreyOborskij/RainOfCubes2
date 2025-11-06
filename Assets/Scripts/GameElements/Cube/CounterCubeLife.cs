using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CounterCubeLife : MonoBehaviour
{
    [SerializeField] private List<Floor> _floors;
    [SerializeField] private PainterCube _painter;

    public event Action<Cube> Destroyed;

    private void OnEnable()
    {
        foreach (Floor floor in _floors)
        {
            floor.Bumped += ComeEndOfLife;
        }
    }

    private void OnDisable()
    {
        foreach (Floor floor in _floors)
        {
            floor.Bumped -= ComeEndOfLife;
        }
    }

    public void ComeEndOfLife(Cube cube)
    {
        if (cube.isChangeColor == false)
        {
            _painter.ChangeColor(cube);
            StartCoroutine(Countdown(cube));
        }
    }

    private IEnumerator Countdown(Cube cube)
    {
        yield return new WaitForSeconds(cube.LifeTime);

        Destroyed?.Invoke(cube);
        cube.Destroyed();
    }
}
