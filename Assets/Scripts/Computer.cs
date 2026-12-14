using System.Collections.Generic;
using UnityEngine;

public class Computer : MonoBehaviour
{

    public static Computer Instance;

    private long availableRam;
    private long usedRam;

    private List<Program> programs; //Opened programs


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        programs = new List<Program>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenProgram(Program program)
    {
        if (availableRam - usedRam >= program.requiredRam)
        {
            programs.Add(program);
            usedRam += program.requiredRam;
            program.OnOpen();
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
            usedRam -= program.requiredRam;
            program.OnClose();
        }
        else
        {
            Debug.Log("Program is not currently open.");
        }
    }
}
