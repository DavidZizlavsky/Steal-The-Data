
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Decrypt : Program
{

    public Button browseBtn;
    public TMP_Text info;
    public Slider progressBar;

    public void Start()
    {
        browseBtn.onClick.AddListener(() =>
        {
            Explorer explorer = (Explorer) Computer.Instance.GetProgram(ProgramType.Explorer);
            if(explorer == null)
            {
                ShowInfo("Explorer must be opened in order to decrypt!", Color.red);
                return;
            }

            Action<File> action = (file) =>
            {
                info.gameObject.SetActive(false);
                browseBtn.gameObject.SetActive(false);
                progressBar.gameObject.SetActive(true);

                Toggle();
                StartCoroutine(DecryptFile(file));
            };

            explorer.SelectFile(action);
        });
    }

    protected override void OnOpen()
    {
        Explorer explorer = (Explorer) Computer.Instance.GetProgram(ProgramType.Explorer);
        if (explorer == null) ShowInfo("Explorer must be opened in order to decrypt!", Color.red);
        else
        {
            info.gameObject.SetActive(false);
            progressBar.gameObject.SetActive(false);
            browseBtn.gameObject.SetActive(true);
        }
    }
    
    
    protected override void OnClose() {}

    private IEnumerator DecryptFile(File file)
    {
        browseBtn.gameObject.SetActive(false);
        info.gameObject.SetActive(false);
        progressBar.gameObject.SetActive(true);

        progressBar.value = 0;

        float duration = 5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            progressBar.value = Mathf.Clamp01(elapsed / duration);

            yield return null;
        }

        Explorer explorer = (Explorer)Computer.Instance.GetProgram(ProgramType.Explorer);
        if (explorer == null)
        {
            ShowInfo("Failed, explorer was closed during encrypt!", Color.red);
        }
        else
        {
            file.encrypted = false;
            explorer.Toggle();
        }
    }


    private void ShowInfo(string message, Color color)
    {
        browseBtn.gameObject.SetActive(false);
        progressBar.gameObject.SetActive(false);

        info.text = message;
        info.gameObject.SetActive(true);
        info.color = color;
    }
}
