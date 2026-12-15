using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Extractor : Program
{

    public TMP_InputField input;
    public Button downloadBtn;
    public Slider progressBar;
    public TMP_Text infoText;

    private bool downloading;

    public void Start()
    {
        progressBar.minValue = 0;
        progressBar.maxValue = 1;
        progressBar.value = 0;

        progressBar.gameObject.SetActive(false);
        infoText.gameObject.SetActive(false);
        downloadBtn.gameObject.SetActive(true);
        downloadBtn.interactable = !string.IsNullOrWhiteSpace(input.text);

        input.onValueChanged.AddListener((value) =>
        {
            if (downloading) return;

            infoText.gameObject.SetActive(false);
            progressBar.gameObject.SetActive(false);

            downloadBtn.gameObject.SetActive(true);
            downloadBtn.interactable = !string.IsNullOrWhiteSpace(value);
        });

        downloadBtn.onClick.AddListener(() =>
        {
            string ip = input.text.Trim();
            Customer customer = CustomerManager.Instance.FindCustomerByIP(ip);

            if (customer == null)
            {
                ShowInfo($"Customer with IP {ip} was not found.");
                return;
            }

            StartCoroutine(DownloadFolder(customer, ip));
        });
    }

    private IEnumerator DownloadFolder(Customer customer, string ip)
    {
        downloading = true;

        downloadBtn.gameObject.SetActive(false);
        infoText.gameObject.SetActive(false);
        progressBar.gameObject.SetActive(true);

        progressBar.value = 0;

        float duration = Computer.Instance.GetDownloadSpeed();
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            progressBar.value = Mathf.Clamp01(elapsed / duration);

            yield return null;
        }

        FileManager.Instance.AddFolder(customer.GetFolder());
        downloading = false;

        ShowInfo($"Folder {ip} was saved into Explorer.");
    }

    private void ShowInfo(string message)
    {
        downloadBtn.gameObject.SetActive(false);
        progressBar.gameObject.SetActive(false);

        infoText.text = message;
        infoText.gameObject.SetActive(true);
    }

    protected override void OnOpen()
    {}

    protected override void OnClose()
    {}
}
