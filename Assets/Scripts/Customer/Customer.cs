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
        gender = Random.Range(0, 2) == 0 ? CustomerGender.Female : CustomerGender.Male;
        customerName = CustomerManager.Instance.GetRandomName(gender);
        foreach(var model in maleModels)
        {
            model.SetActive(false);
        }
        foreach(var model in femaleModels)
        {
            model.SetActive(false);
        }
        if (gender == CustomerGender.Male)
        {
            int modelIndex = Random.Range(0, maleModels.Length);
            maleModels[modelIndex].SetActive(true);
        }
        else if (gender == CustomerGender.Female)
        {
            int modelIndex = Random.Range(0, femaleModels.Length);
            femaleModels[modelIndex].SetActive(true);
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
        int sittingTime = Random.Range(60, 120);
        yield return new WaitForSeconds(sittingTime);
        GetUp();
        LeaveCurrentSpot();

        int randomNumber = Random.Range(0, 10);
        if (randomNumber <= 7 && CanMoveToToilets())
        {
            MoveToToilets();
            yield return new WaitWhile(() => movement.IsMoving);
            int toiletTime = Random.Range(10, 15);
            yield return new WaitForSeconds(toiletTime);
            Player.Instance.toiletAudioSource.Play();
            yield return new WaitWhile(() => (Player.Instance.toiletAudioSource.isPlaying || Player.Instance.inPauseMenu));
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
        currentPoint.seated = true;
    }

    void GetUp()
    {
        movement.GetUp(currentPoint.mainPoint);
        currentPoint.seated = false;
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
