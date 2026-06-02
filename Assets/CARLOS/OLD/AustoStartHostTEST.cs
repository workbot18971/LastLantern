using UnityEngine;
using Unity.Netcode;

public class AutoStartHost : MonoBehaviour
{
    private void Start()
    {
        NetworkManager.Singleton.StartHost();
    }
}