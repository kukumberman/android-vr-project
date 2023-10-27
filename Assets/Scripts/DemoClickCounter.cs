using UnityEngine;
using UnityEngine.UI;

public sealed class DemoClickCounter : MonoBehaviour
{
    [SerializeField]
    private Text _txt;

    private int _counter;

    private void Awake()
    {
        SyncText();
    }

    public void IncreaseCounter()
    {
        _counter += 1;

        SyncText();
    }

    private void SyncText()
    {
        _txt.text = $"{_counter}";
    }
}
