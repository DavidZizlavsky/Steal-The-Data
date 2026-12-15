using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static NPCManager instance;

    [SerializeField] private NPCMovement waitressMovementScript;
    [SerializeField] private MapPoint[] points;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        StartCoroutine(WaitressRoutine());
    }

    private IEnumerator WaitressRoutine()
    {
        while(true)
        {
            MoveWaitressToCoffeePoint();
            yield return new WaitUntil(() => waitressMovementScript.IsMoving);
            // TODO: add waitress logic
            break;
        }
    }

    void MoveWaitressToCoffeePoint()
    {
        MapPoint point = GetCoffeeMachinePoint();
        waitressMovementScript.MoveTo(point.mainPoint);
        point.AddOccupant(waitressMovementScript);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public MapPoint GetSpawnPoint()
    {
        foreach (var point in points)
        {
            if (point.type == MapPointType.SpawnPoint)
                return point;
        }
        Debug.LogError("Point missing");
        return points[0];
    }

    public MapPoint GetEmptyTablePoint()
    {
        List<MapPoint> emptyTablePoints = new();
        foreach (var point in points)
        {
            if (point.type == MapPointType.Table && !point.IsFullyOccupied())
                emptyTablePoints.Add(point);
        }
        if (emptyTablePoints.Count < 1) 
            Debug.LogError("Failed to find empty table point");

        // Select random table from list of empty tables
        int randomNumber = Random.Range(0, emptyTablePoints.Count);
        return emptyTablePoints[randomNumber];
    }

    public MapPoint GetToiletsPoint()
    {
        foreach (var point in points)
        {
            if (point.type == MapPointType.Toilets)
                return point;
        }
        Debug.LogError("Point missing");
        return points[0];
    }

    public MapPoint GetBarCustomerPoint()
    {
        foreach (var point in points)
        {
            if (point.type == MapPointType.BarCustomer)
                return point;
        }
        Debug.LogError("Point missing");
        return points[0];
    }

    public MapPoint GetBarWaiterPoint()
    {
        foreach (var point in points)
        {
            if (point.type == MapPointType.BarWaiter)
                return point;
        }
        Debug.LogError("Point missing");
        return points[0];
    }

    public MapPoint GetCoffeeMachinePoint()
    {
        foreach (var point in points)
        {
            if (point.type == MapPointType.CoffeeMachine)
                return point;
        }
        Debug.LogError("Point missing");
        return points[0];
    }
}
