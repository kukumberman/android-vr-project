using Unity.Netcode;

public sealed class NetworkInventoryManager : NetworkBehaviour
{
    [ServerRpc(RequireOwnership = false)]
    public void TryPickupItemServerRpc(
        NetworkObjectReference networkObjectReference,
        ServerRpcParams serverRpcParams = default
    )
    {
        if (networkObjectReference.TryGet(out var networkObject))
        {
            // Dima: todo
            // check raycast and distance
            // create item in sender inventory

            networkObject.Despawn();
        }
    }
}
