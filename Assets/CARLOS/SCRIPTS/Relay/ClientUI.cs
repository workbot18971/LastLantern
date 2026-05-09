using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClientUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_InputField codeInputField;
    [SerializeField] private Button joinButton;
    [SerializeField] private TextMeshProUGUI statusText;

    private async void Start()
    {
        await RelayManager.Instance.InitializeUGS();
        statusText.text = "Enter a join code to connect.";
    }

    public void OnJoinPressed()
    {
        string code = codeInputField.text.Trim().ToUpper();

        if (string.IsNullOrEmpty(code))
        {
            statusText.text = "Please enter a code.";
            return;
        }

        _ = JoinWithCode(code);
    }

    private async System.Threading.Tasks.Task JoinWithCode(string code)
    {
        joinButton.interactable = false;
        statusText.text = "Joining...";

        try
        {
            await RelayManager.Instance.JoinRelay(code);
            statusText.text = "Connected!";

            GameObject hostPanel = null;

            foreach (MenuController mc in FindObjectsByType<MenuController>(FindObjectsInactive.Include))
            {
                foreach (GameObject panel in mc.localPanels)
                {
                    if (panel.name == "HostPanel") hostPanel = panel;
                }
            }

            if (hostPanel != null)
            {
                // Hide all sibling panels first
                Transform parent = hostPanel.transform.parent;
                foreach (Transform child in parent)
                {
                    child.gameObject.SetActive(false);
                }

                // Then show only the host panel
                hostPanel.SetActive(true);
            }

            LobbyUI lobbyUI = hostPanel?.GetComponent<LobbyUI>();
            if (lobbyUI != null)
                lobbyUI.SetupClientView();
        }
        catch (System.Exception e)
        {
            statusText.text = "Failed to join. Check the code and try again.";
            joinButton.interactable = true;
            Debug.LogError($"Join failed: {e.Message}");
        }
    }
}