using System.Collections.Generic;
using UnityEngine;

public enum MapPointType
{
    SpawnPoint = 0,
    Toilets,
    BarCustomer,
    BarWaiter,
    CoffeeMachine,
    Table
}

public class MapPoint : MonoBehaviour
{
    public MapPointType type;
    public List<NPCMovement> occupants;
    public int maxOccupants;
    public Transform mainPoint;
    public Transform sitPoint;

    public bool IsFullyOccupied()
    {
        return occupants.Count >= maxOccupants;
    }

    public bool AddOccupant(NPCMovement npc)
    {
        if (IsFullyOccupied())
            return false;

        occupants.Add(npc);
        return true;
    }

    public bool RemoveOccupant(NPCMovement npc)
    {
        return occupants.Remove(npc);
    }
}
