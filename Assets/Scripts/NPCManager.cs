using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static NPCManager instance;

    [SerializeField] private NPCMovement waitressMovementScript;
    private MapPoint waitressPoint;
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

        waitressMovementScript.Init();
        StartCoroutine(WaitressRoutine());
    }

    private IEnumerator WaitressRoutine()
    {
        while(true)
        {
            MoveWaitressToBarPoint();
            yield return new WaitWhile(() => waitressMovementScript.IsMoving);
            yield return new WaitForSeconds(Random.Range(4, 11));
            LeaveCurrentPoint();
            MoveWaitressToCoffeePoint();
            yield return new WaitWhile(() => waitressMovementScript.IsMoving);
            yield return new WaitForSeconds(Random.Range(4, 11));
            LeaveCurrentPoint();
            for (int i = 0; i < 1; i++)
            {
                int randomGoToTables = Random.Range(0, 11);
                if (randomGoToTables > 7) break;
                MoveWaitressToTable();
                yield return new WaitWhile(() => waitressMovementScript.IsMoving);
                yield return new WaitForSeconds(Random.Range(5, 8));
                LeaveCurrentPoint();
            }
        }
    }

    void MoveWaitressToCoffeePoint()
    {
        MapPoint point = GetCoffeeMachinePoint();
        point.AddOccupant(waitressMovementScript);
        waitressPoint = point;
        waitressMovementScript.MoveTo(point.mainPoint);
    }

    void MoveWaitressToBarPoint()
    {
        MapPoint point = GetBarWaiterPoint();
        point.AddOccupant(waitressMovementScript);
        waitressPoint = point;
        waitressMovementScript.MoveTo(point.mainPoint);
    }

    void MoveWaitressToTable()
    {
        List<MapPoint> tablePoints = new();
        foreach (var point in points)
        {
            if (point.type == MapPointType.Table && point.IsFullyOccupied() && point.seated)
                tablePoints.Add(point);
        }
        if (tablePoints.Count < 1)
        {
            foreach (var point in points)
            {
                if (point.type == MapPointType.Table)
                    tablePoints.Add(point);
            }
        }

        // Select random table from list of tables
        int randomNumber = Random.Range(0, tablePoints.Count);
        waitressPoint = tablePoints[randomNumber];
        waitressPoint.AddOccupant(waitressMovementScript);
        waitressMovementScript.MoveTo(waitressPoint.mainPoint);
    }

    void LeaveCurrentPoint()
    {
        waitressPoint.RemoveOccupant(waitressMovementScript);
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
