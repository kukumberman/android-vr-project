using UnityEngine;

public sealed class PlaneMeshGeneratorBehaviour : MonoBehaviour
{
    [SerializeField]
    private bool _regenerateInUpdate;

    [SerializeField]
    private MeshFilter _meshFilter;

    [SerializeField]
    private PlaneMeshGenerator _meshGenerator;

    private void Start()
    {
        GenerateAndApply();
    }

    private void Update()
    {
        if (_regenerateInUpdate)
        {
            GenerateAndApply();
        }
    }

    private void GenerateAndApply()
    {
        _meshFilter.mesh = _meshGenerator.Generate();
    }
}
