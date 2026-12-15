using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{

    private string customerName;

    private DeviceInfo deviceInfo;
    private TaskInfo taskInfo;
    private File folder; //Customer folder with info

    void Start()
    {
        customerName = CustomerManager.CustomerNames[Random.Range(0, CustomerManager.CustomerNames.Length)];
        deviceInfo = DeviceInfo.Generate();

        Dictionary<TaskInfo, File> tasks = TaskManager.Instance.GenerateTasks(this);

        List<TaskInfo> availableTasks = new(tasks.Keys);

        taskInfo = availableTasks[Random.Range(0, availableTasks.Count)];
        folder = tasks[taskInfo];
    }

    void Update()
    {
        
    }

    public string GetCustomerName() => customerName;
    public File GetFolder() => folder;
    public DeviceInfo GetDeviceInfo() => deviceInfo;
    public TaskInfo GetTaskInfo() => taskInfo;
}
