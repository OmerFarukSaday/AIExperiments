using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu_Behaviour : MonoBehaviour
{
    [SerializeField] private TMP_InputField Width_InputField;
    [SerializeField] private TextMeshProUGUI Width_Text;
    private bool IsWidthValid = false;
    [SerializeField] private TMP_InputField Height_InputField;
    [SerializeField] private TextMeshProUGUI Height_Text;
    private bool IsHeightValid = false;
    [SerializeField] private TMP_Dropdown Difficulty_Dropdown;

    [SerializeField] private TextMeshProUGUI Highscore_Text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Highscore_Text.text = PlayerPrefs.GetInt("Highscore").ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Width_OnEndEdit()
    {
        if (int.TryParse(Width_InputField.text, out int result))
        {
            Width_Text.color = Color.green;
            IsWidthValid = true;
        }
        else
        {
            Width_Text.color = Color.red;
            IsWidthValid = false;
        }
    }

    public void Height_OnEndEdit()
    {
        if (int.TryParse(Height_InputField.text, out int result))
        {
            Height_Text.color = Color.green;
            IsHeightValid = true;
        }
        else
        {
            Height_Text.color = Color.red;
            IsHeightValid = false;
        }
    }

    public void StartGame_OnClick()
    {
        switch (Difficulty_Dropdown.value)
        {
            case 0:
                Settings.Difficulty = Settings.Difficulties.Easy; break;
            case 1:
                Settings.Difficulty = Settings.Difficulties.Normal; break;
            case 2:
                Settings.Difficulty = Settings.Difficulties.Hard; break;
        }

        if (IsWidthValid && IsHeightValid)
        {
            int WidthInput_int = int.Parse(Width_InputField.text);
            Settings.MazeWidth = WidthInput_int;
            int HeightInput_int = int.Parse(Height_InputField.text);
            Settings.MazeHeight = HeightInput_int;
            SceneManager.LoadScene(1);
        }
    }
}
