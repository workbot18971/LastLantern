using System.Collections;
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

    [Header("Scene")]
    [SerializeField] private string gameSceneName = "Scene1"; // your game scene name

    private async void Start()
    {
        playButton.interactable = false;
        joinCodeText.text = "Generating code...";
        statusText.text = "Setting up relay...";

        await RelayManager.Instance.InitializeUGS();

        string code = await RelayManager.Instance.CreateRelay();

        joinCodeText.text = $"Join Code:\n{code}";
        statusText.text = "Waiting for players...";
        playButton.interactable = true;
    }

    public void OnPlayPressed()
    {
        if (!NetworkManager.Singleton.IsServer)
        {
            Debug.Log("OnPlayPressed: not the server, returning");
            return;
        }

        Debug.Log($"OnPlayPressed: loading scene '{gameSceneName}'");
        NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
}