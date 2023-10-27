using Project.Enums;
using UnityEngine;

namespace Project
{
    public sealed class ProjectStartBehaviour : MonoBehaviour
    {
        [SerializeField]
        private bool _overrideInitialState;

        [SerializeField]
        private EStateType _initialState;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public EStateType InitialState => _initialState;
    }
}
