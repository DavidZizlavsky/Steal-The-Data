using UnityEngine;

public abstract class Program : MonoBehaviour
{

    public long requiredRam; //in MB
    private bool open;
    private bool maximazed;

    public GameObject screen;

    public GameObject prefabParent;
    public GameObject prefab;
    private GameObject activePrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        open = false;
        maximazed = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnOpen()
    {
        open = true;
        maximazed = true;
        activePrefab = Instantiate(prefab, prefabParent.transform);
        OpenProgram openProgram = activePrefab.GetComponent<OpenProgram>();
        openProgram.SetProgram(this);
    }

    public void OnClose()
    {
        open = false;
        maximazed = false;
        screen.gameObject.SetActive(false);
        if(activePrefab != null) Destroy(activePrefab);
    }

    public void Toggle()
    {
        if (!open) return;
        maximazed = !maximazed;
        screen.SetActive(maximazed);
    }

    public bool IsOpen() => open;
    
    public bool IsMaximazed() => maximazed;
    
}
