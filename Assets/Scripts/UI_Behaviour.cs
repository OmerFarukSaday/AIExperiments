using System;
using UnityEngine;
using UnityEngine.UI;

public class UI_Behaviour : MonoBehaviour
{
    [SerializeField]
    private Image SprintBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SprintBar_Update(float Sprintpool)
    {
        SprintBar.GetComponent<RectTransform>().sizeDelta = new Vector2((Sprintpool / 100f) * 300, SprintBar.GetComponent<RectTransform>().sizeDelta.y);
    }
}