using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tasks : Program
{
    private List<Task> tasks;

    public GameObject prefabParent;
    public GameObject taskPrefab;

    void Start()
    {
        tasks = new List<Task>();
    }

    private Coroutine updateCoroutine;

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

        tasks.ForEach(task =>
        {
            if(task != null) Destroy(task.gameObject);
        });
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
