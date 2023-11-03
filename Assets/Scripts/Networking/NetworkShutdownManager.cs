using System.Collections;
using Game.States;
using Injection;
using Unity.Netcode;
using UnityEngine;
using Project.States;

public sealed class NetworkShutdownManager : NetworkBehaviour
{
    [Inject]
    private GameStateManager _gameStateManager;

    [Inject]
    private LevelController _level;

    public void GoToMenu()
    {
        if (IsServer)
        {
            StartCoroutine(HostShutdown());
        }
        else
        {
            Shutdown();
        }
    }

    private IEnumerator HostShutdown()
    {
        // Tell all clients to shutdown
        ShutdownClientRpc();

        // Wait some time for the message to get to clients
        yield return new WaitForSeconds(0.5f);

        // Shutdown server/host
        Shutdown();
    }

    [ClientRpc]
    private void ShutdownClientRpc()
    {
        if (IsClient && !IsHost)
        {
            Shutdown();
        }
    }

    private void Shutdown()
    {
        _gameStateManager.SwitchToState(new MainMenuState());

        _level.UnloadScene();

        NetworkManager.Singleton.Shutdown();
    }
}
