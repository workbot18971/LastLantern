using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(FallingBallTrapController))]
public class FallingBallTrapNetwork : NetworkBehaviour
{
    private FallingBallTrapController _trap;

    private void Awake()
    {
        _trap = GetComponent<FallingBallTrapController>();
    }

    // Call this instead of TriggerTrapRemotely() in multiplayer
    public void TriggerTrapNetwork()
    {
        if (IsServer)
        {
            // Server triggers it directly
            TriggerTrapClientRpc();
        }
        else
        {
            // Client asks server to trigger it
            TriggerTrapServerRpc();
        }
    }

    [Rpc(SendTo.Server)]
    private void TriggerTrapServerRpc()
    {
        TriggerTrapClientRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerTrapClientRpc()
    {
        _trap.TriggerTrapRemotely();
    }
}