using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Tasks : Program
{
    private Dictionary<string, Task> tasks = new();

    public GameObject prefabParent;
    public GameObject taskPrefab;
    private Coroutine updateCoroutine;

    void Start() {}


    protected override void OnOpen()
    {
        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
            updateCoroutine = null;
        }

        GenerateTasks();
        updateCoroutine = StartCoroutine(UpdateTasks());
    }

    protected override void OnClose()
    {
        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
            updateCoroutine = null;
        }

        foreach (var task in tasks.Values)
        {
            if (task != null) Destroy(task.gameObject);
        }

        tasks.Clear();
    }

    private IEnumerator UpdateTasks()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            GenerateTasks();
        }
    }

    public void GenerateTasks()
    {
        var customers = CustomerManager.Instance.GetCustomers().Where(customer => !Player.Instance.HasComletedTask(customer)).ToList();

        HashSet<string> activeIps = new HashSet<string>(customers.Select(customer => customer.GetDeviceInfo().IpAddress));

        foreach (var entry in tasks.ToList())
        {
            if (activeIps.Contains(entry.Key)) continue;
            if (entry.Value != null) Destroy(entry.Value.gameObject);
            tasks.Remove(entry.Key);
        }

        foreach (var customer in customers)
        {
            string ip = customer.GetDeviceInfo().IpAddress;

            if (tasks.TryGetValue(ip, out Task existingTask) && existingTask != null)
            {
                existingTask.SetTarget(customer);
                continue;
            }

            tasks.Remove(ip);

            GameObject gameObjectTask = Instantiate(taskPrefab, prefabParent.transform);
            Task task = gameObjectTask.GetComponent<Task>();

            task.SetTarget(customer);
            tasks.Add(ip, task);
        }
    }
}
