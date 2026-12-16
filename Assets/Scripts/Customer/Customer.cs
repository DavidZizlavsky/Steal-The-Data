using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CustomerGender
{
    Male = 0,
    Female
}

public class Customer : MonoBehaviour
{
    public NPCMovement movement { get; private set; }
    private string customerName;
    private CustomerGender gender = CustomerGender.Male;
    [SerializeField] private GameObject[] maleModels;
    [SerializeField] private GameObject[] femaleModels;

    private DeviceInfo deviceInfo;
    private TaskInfo taskInfo;
    private File folder; //Customer folder with info

    MapPoint currentPoint;

    void Start()
    {
        customerName = CustomerManager.Instance.GetRandomName();
        gender = CustomerGender.Male;
        if (gender == CustomerGender.Male)
        {
            int modelIndex = Random.Range(0, maleModels.Length);
            for (int i = 0; i < maleModels.Length; i++)
            {
                if (modelIndex == i)
                {
                    maleModels[i].SetActive(true);
                    continue;
                }
                maleModels[i].SetActive(false);
            }
        }
        else if (gender == CustomerGender.Female)
        {
            int modelIndex = Random.Range(0, femaleModels.Length);
            for (int i = 0; i < femaleModels.Length; i++)
            {
                if (modelIndex == i)
                {
                    femaleModels[i].SetActive(true);
                    continue;
                }
                femaleModels[i].SetActive(false);
            }
        }

        movement = GetComponent<NPCMovement>();
        if (movement == null)
        {
            Debug.LogError("Movement is null in Customer script");
        }
        movement.Init();
        deviceInfo = DeviceInfo.Generate();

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
