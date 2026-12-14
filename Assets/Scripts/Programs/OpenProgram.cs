using System;
using UnityEngine;
using UnityEngine.UI;

public class OpenProgram : MonoBehaviour
{
    private Program program;

    public Button toggleBtn;
    public Button closeBtn;

    public Sprite maximazeTexture;
    public Sprite minimazeTexture;

    void Start()
    {
    }

    void Update()
    {
        
    }

    public void ToggleProgram()
    {
        Debug.Log("Toggle: Program null: " + (program == null));
        if (program == null) return;
        program.Toggle();
        UpdateToggleSprite();
    }

    public void UpdateToggleSprite()
    {
        if (program == null) return;
        toggleBtn.image.sprite = program.IsMaximazed() ? minimazeTexture : maximazeTexture;
    }


    [ContextMenu("Test Toggle Button")]
    private void TestToggleButton()
    {
        toggleBtn.onClick.Invoke();
    }

    public void SetProgram(Program program)
    {
        this.program = program;
        UpdateToggleSprite();

        toggleBtn.onClick.AddListener(() =>
        {
            Debug.Log("Toggle listener triggered");
            ToggleProgram();
        });

        closeBtn.onClick.AddListener(() =>
        {
            Debug.Log("Close listener triggered");
            Computer.Instance.CloseProgram(program);
        });
        Debug.Log("Opened program: " + program.name);
    }
}
