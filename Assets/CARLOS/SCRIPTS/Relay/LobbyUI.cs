using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class LobbyUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI joinCodeText;
    [SerializeField] private Button playButton;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI playerCountText;

    [Header("Scene")]
    [SerializeField] private string gameSceneName = "Level1";

    private async void Start()
    {
        Debug.Log($"LobbyUI Start: IsClient={NetworkManager.Singleton.IsClient}, IsHost={NetworkManager.Singleton.IsHost}");

        playButton.interactable = false;
        joinCodeText.text = "Generating code...";
        statusText.text = "Setting up relay...";

        if (NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsHost)
        {
            Debug.Log("LobbyUI: taking client path, calling SetupClientView");
            SetupClientView();
            return;
        }

        Debug.Log("LobbyUI: taking host path");
        await RelayManager.Instance.InitializeUGS();
        string code = await RelayManager.Instance.CreateRelay();

        joinCodeText.text = $"Join Code:\n{code}";
        statusText.text = "Waiting for players...";
        playButton.interactable = true;
        playButton.gameObject.SetActive(true);

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

        UpdatePlayerCountText();
    }

    public void SetupClientView()
    {
        Debug.Log("LobbyUI: SetupClientView called");
        joinCodeText.text = "";
        statusText.text = "Waiting for host to start...";
        playButton.gameObject.SetActive(false);

        // Subscribe to connection events so player count updates live
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

        UpdatePlayerCountText();
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        UpdatePlayerCountText();
    }

    private void OnClientDisconnected(ulong clientId)
    {
        UpdatePlayerCountText();
    }

    private void UpdatePlayerCountText()
    {
        if (playerCountText != null)
            playerCountText.text = $"Players: {NetworkManager.Singleton.ConnectedClientsIds.Count}";
    }

    public void OnPlayPressed()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
}