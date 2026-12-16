using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.AdaptivePerformance.Provider.AdaptivePerformanceSubsystemDescriptor;

public class DeviceEntry : MonoBehaviour
{

    private Customer customer;
    public TMP_Text nameText;
    public TMP_Text deviceInfoText;

    public Button copyBtn;
    public Button scanBtn;

    public Slider progressBar;
    public GameObject scannedObject;

    private bool scanned;

    void Start()
    {
        nameText.text = "???";
        copyBtn.onClick.AddListener(() => WebClipboard.Copy(customer.GetDeviceInfo().IpAddress));
        scanBtn.onClick.AddListener(() => StartCoroutine(ScanCustomerName()));
    }

    void Update()
    {
        
    }

    void OnDisable()
    {
        if (scanned) return;
        scannedObject.SetActive(false);
        progressBar.gameObject.SetActive(false);
        scanBtn.gameObject.SetActive(true);
    }

    public void Scan()
    {
        if (scanned) return;
        scanned = true;
        nameText.text = customer.GetCustomerName();
        scannedObject.SetActive(true);
        progressBar.gameObject.SetActive(false);
        scanBtn.gameObject.SetActive(false);
    }

    private IEnumerator ScanCustomerName()
    {

        scanBtn.gameObject.SetActive(false);
        scannedObject.SetActive(false);
        progressBar.gameObject.SetActive(true);

        progressBar.value = 0;

        float duration = 1.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            progressBar.value = Mathf.Clamp01(elapsed / duration);

            yield return null;
        }
        Scan();
    }

    public void SetCustomer(Customer customer)
    {
        this.customer = customer;
        DeviceInfo info = customer.GetDeviceInfo();
        deviceInfoText.text = $"{info.Name}\n{info.IpAddress}\n{info.MacAddress}";
    }
}
