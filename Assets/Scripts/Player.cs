using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System;

public enum PlayerView
{
    FreeView = 0,
    Notebook = 1
}

public class Player : MonoBehaviour
{
    public static Player Instance;

    public AudioSource clickAudioSource;
    public AudioSource errorAudioSource;
    public AudioSource successAudioSource;
    public AudioSource toiletAudioSource;

    public int currency;
    public TMP_Text currencyText;
    public GameObject notebookGUI;
    public InputActionReference focusAction;
    public InputActionReference unfocusAction;
    public InputActionReference desktopAction;
    public InputActionReference pauseMenuAction;
    public PlayerView currentView;

    private List<Customer> completedTasks;
    private Dictionary<MarketItem, int> itemPurchases;

    public int playerWatchedByCount = 0;

    public bool inPauseMenu = false;
    public GameObject pauseMenu;
    public GameObject gameOverMenu;

    public event Action onPause;
    public event Action onUnpause;
    public RectTransform cursorPoint;

    void Awake()
    {
        Instance = this;
        completedTasks = new List<Customer>();
        itemPurchases = new Dictionary<MarketItem, int>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
        playerWatchedByCount = 0;
        inPauseMenu = false;

        UpdateCurrency(0);

        ChangePlayerView(PlayerView.FreeView);
    }

    // AI: Vytvoř kód, který vyšle ray z prostředu hlavní kamery a vrátí mi layer meshe, kterého se dotkne
    /// <summary>Vrátí číslo vrstvy zasaženého objektu, nebo -1, když ray nic netrefí.</summary>
    public int GetLayerAtScreenCenter()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            return hit.collider.gameObject.layer;
        }

        return -1;
    }

    public void TogglePauseMenu()
    {
        inPauseMenu = !inPauseMenu;
        if (inPauseMenu)
        {
            pauseMenu.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
            onPause.Invoke();
        }
        else
        {
            pauseMenu.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1;
            onUnpause.Invoke();
        }
    }

    public void ExitGame()
    {
        SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOverMenu.activeInHierarchy) return;
        if (pauseMenuAction.action.WasPressedThisFrame())
        {
            TogglePauseMenu();
            return;
        }

        if (inPauseMenu) return;

        if (playerWatchedByCount > 0 && !Computer.Instance.IsSafe())
        {
            Cursor.lockState = CursorLockMode.None;
            notebookGUI.SetActive(false);
            pauseMenu.SetActive(false);
            gameOverMenu.SetActive(true);
        }

        if (currentView == PlayerView.Notebook && desktopAction.action.WasPressedThisFrame())
        {
            Computer.Instance.CloseAllPrograms();
        }

        if (currentView == PlayerView.Notebook && unfocusAction.action.WasPressedThisFrame())
        {
            ChangePlayerView(PlayerView.FreeView);
        }

        if (currentView == PlayerView.FreeView && focusAction.action.WasPressedThisFrame())
        {
            if (GetLayerAtScreenCenter() == 6)
            {
                ChangePlayerView(PlayerView.Notebook);
            }
        }

        if (currentView == PlayerView.FreeView && GetLayerAtScreenCenter() == 6) cursorPoint.sizeDelta = new Vector2(30, 30);
        else if(currentView == PlayerView.FreeView) cursorPoint.sizeDelta = new Vector2(15, 15);
    }

    public void LeaveNotebookView()
    {
        ChangePlayerView(PlayerView.FreeView);
    }

    public void ChangePlayerView(PlayerView newView)
    {
        switch(newView)
        {
            case PlayerView.Notebook:
                currentView = PlayerView.Notebook;
                notebookGUI.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                return;
            case PlayerView.FreeView:
                currentView = PlayerView.FreeView;
                notebookGUI.SetActive(false);
                Cursor.lockState = CursorLockMode.Locked;
                return;
        }
    }

    public bool PurchaseItem(MarketItem item)
    {
        int purchased = GetItemPurchasesCount(item);
        if (purchased >= item.maxPurchases) return false;

        if (currency < item.price) return false;
        UpdateCurrency(-item.price);
        itemPurchases[item] = purchased + 1;
        return true;
    }

    public int GetItemPurchasesCount(MarketItem item) => itemPurchases.GetValueOrDefault(item, 0);

    public void CompleteTask(Customer target, TaskInfo taskInfo)
    {
        UpdateCurrency(taskInfo.reward);
        successAudioSource.PlayOneShot(successAudioSource.clip);
        completedTasks.Add(target);
    }

    public bool HasComletedTask(Customer target) => completedTasks.Contains(target);

    public void UpdateCurrency(int amount)
    {
        currency += amount;
        currencyText.text = $"{currency}";
    }
}