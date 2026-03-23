using System;
using UnityEngine;
using UnityEngine.UI;

public class UI_Behaviour : MonoBehaviour
{
    [SerializeField]
    private Image SprintBar;
    [SerializeField]
    private Image JumpBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(JumpBar.GetComponent<RectTransform>().sizeDelta.x == 300f)
        {
            JumpBar.GetComponent<Image>().color = Color.cyan;
        }
        else
        {
            JumpBar.GetComponent<Image>().color = Color.gray;
        }
    }

    public void SprintBar_Update(float Sprintpool)
    {
        SprintBar.GetComponent<RectTransform>().sizeDelta = new Vector2((Sprintpool / 100f) * 300, SprintBar.GetComponent<RectTransform>().sizeDelta.y);
    }

    public void JumpBar_Update(float Jumppool)
    {
        JumpBar.GetComponent<RectTransform>().sizeDelta = new Vector2((Jumppool / 100f) * 300, JumpBar.GetComponent<RectTransform>().sizeDelta.y);
    }
}