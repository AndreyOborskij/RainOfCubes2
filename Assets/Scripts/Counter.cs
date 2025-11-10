using TMPro;
using UnityEngine;

public class Counter<T> : MonoBehaviour where T : Element
{
    [SerializeField] private TextMeshProUGUI _totalCreateInfo;
    [SerializeField] private TextMeshProUGUI _createInfo;
    [SerializeField] private TextMeshProUGUI _activateInfo;

    protected BaseSpawner<T> _spawner;

    private void OnEnable()
    {
        _spawner.Created += Created;
        _spawner.Activated += Activated;
        _spawner.Returned += Returned;
    }

    private void OnDisable()
    {
        _spawner.Created -= Created;
        _spawner.Activated -= Activated;
        _spawner.Returned -= Returned;
    }

    private void Created(int count)
    {
        Print(_totalCreateInfo, _createInfo, _activateInfo, count);
    }

    private void Activated(int createCount, int activateCount)
    {
        Print(_totalCreateInfo, _createInfo, createCount, activateCount);
    }

    private void Returned(int count)
    {
        Print(_activateInfo, count);
    }

    private void Print(TextMeshProUGUI acticate, int count)
    {
        acticate.text = $"{count}";
    }

    private void Print(TextMeshProUGUI create, TextMeshProUGUI activate, int createCount, int activateCount)
    {
        create.text = $"{createCount}";
        activate.text = $"{activateCount}";
    }

    private void Print(TextMeshProUGUI totalCreate, TextMeshProUGUI create, TextMeshProUGUI activate, int count)
    {
        totalCreate.text = $"{count}";
        create.text = $"{count}";
        activate.text = $"{count}";
    }
}