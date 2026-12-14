using UnityEngine;

public abstract class Program : MonoBehaviour
{

    public long requiredRam; //in MB
    private bool open;
    private bool maximazed;

    public GameObject screen;

    public GameObject openPrefabParent;
    public GameObject openPrefab;
    private GameObject openActivePrefab;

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

    public void Open()
    {
        if (open) return;
        OnOpen();
        open = true;
        maximazed = true;
        screen.gameObject.SetActive(true);
        openActivePrefab = Instantiate(openPrefab, openPrefabParent.transform);
        OpenProgram openProgram = openActivePrefab.GetComponent<OpenProgram>();
        openProgram.SetProgram(this);
    }

    public void Close()
    {
        if (!open) return;
        OnClose();
        open = false;
        maximazed = false;
        screen.gameObject.SetActive(false);
        if(openActivePrefab != null) Destroy(openActivePrefab);
    }

    protected abstract void OnOpen();
    protected abstract void OnClose();

    public void Toggle()
    {
        if (!open) return;
        maximazed = !maximazed;
        screen.SetActive(maximazed);
    }

    public bool IsOpen() => open;
    
    public bool IsMaximazed() => maximazed;
    
}
