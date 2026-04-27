using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Behaviour : MonoBehaviour
{
    [SerializeField] private Image SprintBar;
    [SerializeField] private TextMeshProUGUI ScoreText;
    private float ScoreText_Float = 0;
    private int ScoreText_Int;
    [SerializeField] private Player_Behaviour PlayerBehaviour;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayerBehaviour.GameOver += GameOver_UI;
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText_Float += Time.deltaTime;
        ScoreText_Int = (int)ScoreText_Float;
        ScoreText.text = ScoreText_Int.ToString();
    }

    public void SprintBar_Update(float Sprintpool)
    {
        SprintBar.GetComponent<RectTransform>().sizeDelta = new Vector2((Sprintpool / 100f) * 300, SprintBar.GetComponent<RectTransform>().sizeDelta.y);
    }

    private void GameOver_UI()
    {
        if(PlayerPrefs.GetInt("Highscore") < ScoreText_Int)
        {
            PlayerPrefs.SetInt("Highscore", ScoreText_Int);
        }
    }
}