using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Program;

public class Computer : MonoBehaviour
{

    public static Computer Instance;

    private List<Program> programs; //Opened programs

    public int availableRam;
    private int usedRam;

    public float downloadTime; //Time to download folder of customer
    public float decryptTime; //Time to download folder of customer

    public Slider slider;
    public TMP_Text ramUsage;
    public Button homeBtn;
    public Button exitBtn;
    public TMP_Text clockText;

    private float nextUpdate;
    public GameObject notEnoughRam;


    void Start()
    {
        Instance = this;

        availableRam = 4096; //4GB
        downloadTime = 5.0f;
        decryptTime = 8.0f;

        programs = new List<Program>();
        UpdateRam(0); //Init RAM usage display

        homeBtn.onClick.AddListener(CloseAllPrograms);
        UpdateClock();
        nextUpdate = Time.unscaledTime + 1f;
    }

    void Update()
    {
        if (Time.unscaledTime < nextUpdate) return;

        UpdateClock();
        nextUpdate = Time.unscaledTime + 1f;
    }


    private void UpdateClock()
    {
        clockText.text = DateTime.Now.ToString("HH:mm");
    }

    public bool IsSafe()
    {
        Tables tables = (Tables) GetProgram(ProgramType.Tables);
        if (tables != null && tables.IsMaximazed()) return true;

        foreach (var program in programs)
        {
            if (program.IsMaximazed()) return false;
        }

        return true;
    }

    public void CloseAllPrograms()
    {
        foreach (var program in programs)
        {
            if (!program.IsMaximazed()) continue;
            program.Toggle();
        }
    }

    public Program GetProgram(ProgramType type)
    {
        Program program = null;
        foreach (var p in programs)
        {
            if (p.type == type) program = p;
        }
        return program;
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
            Player.Instance.errorAudioSource.PlayOneShot(Player.Instance.errorAudioSource.clip);
            notEnoughRam.SetActive(true);
            StartCoroutine(HideNotEnoughRam());
        }
    }

    private IEnumerator HideNotEnoughRam()
    {
        yield return new WaitForSeconds(1f);
        notEnoughRam.SetActive(false);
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

    private void UpdateRam(int value)
    {
        usedRam += value;
        float usage = (float)usedRam / availableRam;
        slider.value = usage;
        int percentage = Mathf.RoundToInt(usage * 100);
        ramUsage.text = $"{percentage}%";
    }

    public void IncreaseRam(int amount)
    {
        availableRam += amount;
        UpdateRam(0);
    }

    public void DecreaseDownloadTime(float time) => downloadTime -= time;
    public void DecreaseDecryptTime(float time) => decryptTime -= time;

    public List<Program> GetPrograms() => programs;
    public float GetDownloadSpeed() => downloadTime;
}
