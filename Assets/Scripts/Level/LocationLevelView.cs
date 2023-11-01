using UnityEngine;

public sealed class LocationLevelView : MonoBehaviour
{
    [SerializeField]
    private Transform[] _spawnPoints;

    public Transform[] SpawnPoints => _spawnPoints;
}
