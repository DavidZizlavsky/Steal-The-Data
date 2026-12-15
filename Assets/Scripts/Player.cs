using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    public static Player Instance;

    public int currency;
    public TMP_Text currencyText;

    private List<Customer> completedTasks;
    private Dictionary<MarketItem, int> itemPurchases;

    void Awake()
    {
        Instance = this;
        completedTasks = new List<Customer>();
        itemPurchases = new Dictionary<MarketItem, int>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateCurrency(0);
    }

    // Update is called once per frame
    void Update()
    {
        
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
        completedTasks.Add(target);
    }

    public bool HasComletedTask(Customer target) => completedTasks.Contains(target);

    public void UpdateCurrency(int amount)
    {
        currency += amount;
        currencyText.text = $"{currency}";
    }
}
