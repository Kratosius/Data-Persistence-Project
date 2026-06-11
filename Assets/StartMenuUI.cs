using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenuUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button startButton;
    [SerializeField] private GameData gameData; // drag GameData.asset here

    private void Start()
    {
        startButton.onClick.AddListener(OnStartClicked);
    }

    private void OnStartClicked()
    {
        string name = nameInputField.text.Trim();
        gameData.playerName = string.IsNullOrEmpty(name) ? "Player" : name;
        SceneManager.LoadScene("Main01"); // must match your scene name
    }
}
