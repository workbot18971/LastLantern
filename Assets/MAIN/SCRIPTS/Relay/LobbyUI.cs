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

    [Header("Lobby Screens")]
    [SerializeField] private GameObject[] lobbyScreens;

    private bool _initialized = false;

    private async void OnEnable()
    {
        if (_initialized) return;
        _initialized = true;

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

        UpdatePlayerCountText();

        NetworkManager.Singleton.OnClientConnectedCallback += OnLobbyClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnLobbyClientDisconnected;
    }

    public void SetupClientView()
    {
        Debug.Log("LobbyUI: SetupClientView called");
        joinCodeText.text = "";
        statusText.text = "Waiting for host to start...";
        playButton.gameObject.SetActive(false);

        UpdatePlayerCountText();
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnLobbyClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnLobbyClientDisconnected;
        }
    }

    public void OnPlayerCountUpdated(int count)
    {
        if (playerCountText != null)
            playerCountText.text = $"Players: {count}";
        UpdateLobbyScreen();
    }

    private void UpdatePlayerCountText()
    {
        int count = NetworkManager.Singleton.ConnectedClientsIds.Count;
        if (playerCountText != null)
            playerCountText.text = $"Players: {count}";
        UpdateLobbyScreen();
    }

    public void OnPlayPressed()
    {
        Debug.Log($"OnPlayPressed: IsServer={NetworkManager.Singleton.IsServer}");

        if (!NetworkManager.Singleton.IsServer) return;

        Debug.Log("OnPlayPressed: loading Level1");
        NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single);
        Debug.Log("OnPlayPressed: LoadScene called");
    }

    private void UpdateLobbyScreen()
    {
        int count = NetworkManager.Singleton.ConnectedClientsIds.Count;
        int screenIndex = Mathf.Clamp(count - 1, 0, lobbyScreens.Length - 1);

        for (int i = 0; i < lobbyScreens.Length; i++)
        {
            if (lobbyScreens[i] != null)
                lobbyScreens[i].SetActive(i == screenIndex);
        }
    }

    private void OnLobbyClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (LobbyPlayerCounter.Instance != null)
            LobbyPlayerCounter.Instance.SetCount(NetworkManager.Singleton.ConnectedClientsIds.Count);
    }

    private void OnLobbyClientDisconnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (LobbyPlayerCounter.Instance != null)
            LobbyPlayerCounter.Instance.SetCount(NetworkManager.Singleton.ConnectedClientsIds.Count);
    }
}