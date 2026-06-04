using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClientUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_InputField codeInputField;
    [SerializeField] private Button joinButton;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Panels")]
    [SerializeField] private GameObject hostPanel; // drag HostPanel in here in Inspector

    private async void Start()
    {
        await RelayManager.Instance.InitializeUGS();
        statusText.text = "Enter a join code to connect.";
    }

    public void OnJoinPressed()
    {
        Debug.Log("ClientUI: OnJoinPressed called");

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

            // Hand off panel navigation to NewMenu_Multi
            NewMenu_Multi menu = FindAnyObjectByType<NewMenu_Multi>();
            if (menu != null)
                menu.OnClientJoinSuccess(hostPanel);
            else
                Debug.LogWarning("ClientUI: NewMenu_Multi not found");
        }
        catch (System.Exception e)
        {
            statusText.text = "Failed to join. Check the code and try again.";
            joinButton.interactable = true;
            Debug.LogError($"Join failed: {e.Message}");
        }
    }
}