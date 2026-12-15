using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeviceEntry : MonoBehaviour
{

    private Customer customer;
    public TMP_Text nameText;
    public TMP_Text deviceInfoText;

    public Button copyBtn;
    public Button scanBtn;

    private bool scanned;

    void Start()
    {
        nameText.text = "???";
        copyBtn.onClick.AddListener(() => GUIUtility.systemCopyBuffer = customer.GetDeviceInfo().IpAddress);
        scanBtn.onClick.AddListener(Scan);
    }

    void Update()
    {
        
    }

    public void Scan()
    {
        if (scanned) return;
        scanned = true;
        nameText.text = customer.GetCustomerName();
    }

    public void SetCustomer(Customer customer)
    {
        this.customer = customer;
        DeviceInfo info = customer.GetDeviceInfo();
        deviceInfoText.text = $"{info.Name}\n{info.IpAddress}\n{info.MacAddress}";
    }
}
