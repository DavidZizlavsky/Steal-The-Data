using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{
    public NPCMovement movement { get; private set; }
    private string customerName;

    private DeviceInfo deviceInfo;
    private TaskInfo taskInfo;
    private File folder; //Customer folder with info

    MapPoint currentPoint;

    void Start()
    {
        customerName = CustomerManager.CustomerNames[Random.Range(0, CustomerManager.CustomerNames.Length)];
        deviceInfo = DeviceInfo.Generate();

        movement = GetComponent<NPCMovement>();
        if (movement == null)
        {
            Debug.LogError("Movement is null in Customer script");
        }

        Dictionary<TaskInfo, File> tasks = TaskManager.Instance.GenerateTasks(this);

        List<TaskInfo> availableTasks = new(tasks.Keys);

        taskInfo = availableTasks[Random.Range(0, availableTasks.Count)];
        folder = tasks[taskInfo];

        StartCoroutine(CustomerRoutine());
    }

    private IEnumerator CustomerRoutine()
    {
        MoveToEmptyTable();
        yield return new WaitWhile(() => movement.IsMoving);
        Sit();
        int sittingTime = Random.Range(50, 100);
        yield return new WaitForSeconds(sittingTime);
        GetUp();
        LeaveCurrentSpot();

        int randomNumber = Random.Range(0, 10);
        if (randomNumber <= 5 && CanMoveToToilets())
        {
            MoveToToilets();
            yield return new WaitWhile(() => movement.IsMoving);
            int toiletTime = Random.Range(10, 15);
            yield return new WaitForSeconds(toiletTime);
            LeaveCurrentSpot();
        }

        LeaveMap();
        yield return new WaitWhile(() => movement.IsMoving);
        CustomerManager.Instance.CustomerLeaving(this);
        Destroy(gameObject);
    }

    void Sit()
    {
        movement.Sit(currentPoint.sitPoint);
    }

    void GetUp()
    {
        movement.GetUp(currentPoint.mainPoint);
    }

    void MoveToEmptyTable()
    {
        MapPoint emptyTable = NPCManager.instance.GetEmptyTablePoint();
        if (!emptyTable.AddOccupant(movement))
            Debug.LogError("Failed to move occupant to an empty table");
        movement.MoveTo(emptyTable.mainPoint);
        currentPoint = emptyTable;
    }

    bool CanMoveToToilets()
    {
        MapPoint toilets = NPCManager.instance.GetToiletsPoint();
        return !toilets.IsFullyOccupied();
    }

    void MoveToToilets()
    {
        MapPoint toilets = NPCManager.instance.GetToiletsPoint();
        if (!toilets.AddOccupant(movement))
            Debug.LogError("Failed to move occupant to an empty table");
        movement.MoveTo(toilets.mainPoint);
        currentPoint = toilets;
    }

    void LeaveMap()
    {
        MapPoint spawnPoint = NPCManager.instance.GetSpawnPoint();
        movement.MoveTo(spawnPoint.mainPoint);
        currentPoint = spawnPoint;
    }

    void LeaveCurrentSpot()
    {
        currentPoint.RemoveOccupant(movement);
    }

    void Update()
    {
        
    }

    public string GetCustomerName() => customerName;
    public File GetFolder() => folder;
    public DeviceInfo GetDeviceInfo() => deviceInfo;
    public TaskInfo GetTaskInfo() => taskInfo;
}
