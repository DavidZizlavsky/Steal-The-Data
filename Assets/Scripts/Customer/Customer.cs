using UnityEngine;

public class Customer : MonoBehaviour
{

    public string customerName;

    private DeviceInfo deviceInfo;

    void Start()
    {
        customerName = CustomerManager.CustomerNames[Random.Range(0, CustomerManager.CustomerNames.Length)];
        deviceInfo = DeviceInfo.Generate();
    }

    void Update()
    {
        
    }

    public DeviceInfo GetDeviceInfo() => deviceInfo;
}
