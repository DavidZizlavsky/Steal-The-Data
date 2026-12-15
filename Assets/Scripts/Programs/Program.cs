using UnityEngine;

public abstract class Program : MonoBehaviour
{

    public enum ProgramType { Explorer, Tasks, Tables, SwMarket, NetMap, Xtractor, Dkrpt}

    public ProgramType type;
    public int requiredRam; //in MB
    private bool open;
    private bool maximazed;

    public GameObject screen;

    public GameObject openPrefabParent;
    public GameObject openPrefab;

    private OpenProgram openProgram; //OpenProgram instance can be null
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
        openProgram = openActivePrefab.GetComponent<OpenProgram>();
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
        openProgram = null;
    }

    protected abstract void OnOpen();
    protected abstract void OnClose();

    public void Toggle()
    {
        if (!open) return;

        foreach (var item in Computer.Instance.GetPrograms())
        {
            if (item != null && item != this && item.IsOpen() && item.IsMaximazed()) item.Toggle(); //Minimize all other programs
        }

        maximazed = !maximazed;
        if (maximazed) OnOpen();
        screen.SetActive(maximazed);
        if (openProgram != null) openProgram.UpdateToggleSprite();
    }


    public bool IsOpen() => open;
    
    public bool IsMaximazed() => maximazed;
    
}
