using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Computer : MonoBehaviour
{

    public static Computer Instance;

    private List<Program> programs; //Opened programs

    private long availableRam;
    private long usedRam;

    public Slider slider;
    public TMP_Text ramUsage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        availableRam = 8192; //8GB
        programs = new List<Program>();
        UpdateRam(0); //Init RAM usage display
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenProgram(Program program)
    {
        if (program.IsOpen())
        {
            program.Toggle();
            return;
        }

        if (availableRam - usedRam >= program.requiredRam)
        {
            programs.Add(program);
            UpdateRam(program.requiredRam);
            program.Open();
        }
        else
        {
            Debug.Log("Not enough RAM to open the program.");
        }
    }

    public void CloseProgram(Program program)
    {
        if (programs.Contains(program))
        {
            programs.Remove(program);
            UpdateRam(-program.requiredRam);
            program.Close();
        }
        else
        {
            Debug.Log("Program is not currently open.");
        }
    }

    private void UpdateRam(long value)
    {
        usedRam += value;
        float usage = (float)usedRam / availableRam;
        slider.value = usage;
        int percentage = Mathf.RoundToInt(usage * 100);
        ramUsage.text = $"{percentage}%";
    }

    public List<Program> GetPrograms() => programs;
}
