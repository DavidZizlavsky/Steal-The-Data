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
    public bool seated;

    public bool IsFullyOccupied()
    {
        return occupants.Count >= maxOccupants;
    }

    // Adds occupant even though list can be full
    public bool AddOccupant(NPCMovement npc)
    {
        bool res = !IsFullyOccupied();

        occupants.Add(npc);
        return res;
    }

    public bool RemoveOccupant(NPCMovement npc)
    {
        return occupants.Remove(npc);
    }
}
