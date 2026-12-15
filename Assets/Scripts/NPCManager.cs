using UnityEngine;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private NPCMovement waitressMovementScript;
    [SerializeField] private Transform[] npcPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waitressMovementScript.MoveTo(npcPoints[0]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
