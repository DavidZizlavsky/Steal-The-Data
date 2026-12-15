using UnityEngine;
using System.Collections.Generic;

public class Tasks : Program
{
    private List<Task> tasks;

    public GameObject prefabParent;
    public GameObject taskPrefab;

    void Start()
    {
        tasks = new List<Task>();
    }

    void Update()
    {
        
    }

    protected override void OnOpen()
    {
        GenerateTasks();
    }

    protected override void OnClose()
    {
        tasks.ForEach(task => Destroy(task.gameObject));
    }

    public void GenerateTasks()
    {
        tasks.ForEach(task =>
        {
            if (task != null) Destroy(task.gameObject);
        });

        tasks.Clear();

        foreach (var customer in CustomerManager.Instance.GetCustomers())
        {
            if (Player.Instance.HasComletedTask(customer)) continue;
            GameObject gameObjectTask = Instantiate(taskPrefab, prefabParent.transform);
            Task task = gameObjectTask.GetComponent<Task>();
            task.SetTarget(customer);
            tasks.Add(task);
        }
    }
}
