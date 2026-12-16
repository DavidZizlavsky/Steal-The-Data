using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NetMap : Program
{
    private readonly Dictionary<Customer, DeviceEntry> entries = new();

    public GameObject entryPrefabParent;
    public GameObject entryPrefab;

    private Coroutine updateCoroutine;

    protected override void OnOpen()
    {
        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
            updateCoroutine = null;
        }

        RefreshCustomerList();
        updateCoroutine = StartCoroutine(UpdateCustomerList());
    }

    private IEnumerator UpdateCustomerList()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            RefreshCustomerList();
        }
    }

    private void RefreshCustomerList()
    {
        var customers = new List<Customer>(CustomerManager.Instance.GetCustomers());

        for (int i = customers.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (customers[i], customers[j]) = (customers[j], customers[i]);
        }

        var currentCustomers = new HashSet<Customer>(customers);

        List<Customer> removedCustomers = new();

        foreach (var entry in entries)
        {
            if (!currentCustomers.Contains(entry.Key)) removedCustomers.Add(entry.Key);
        }

        foreach (var customer in removedCustomers)
        {
            Destroy(entries[customer].gameObject);
            entries.Remove(customer);
        }

        foreach (var customer in customers)
        {
            if (entries.ContainsKey(customer)) continue;

            GameObject deviceEntry = Instantiate(entryPrefab, entryPrefabParent.transform);
            DeviceEntry entry = deviceEntry.GetComponent<DeviceEntry>();

            entry.SetCustomer(customer);
            entries.Add(customer, entry);
        }
    }

    protected override void OnClose()
    {
        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
            updateCoroutine = null;
        }

        foreach (var entry in entries.Values)
        {
            if (entry == null) continue;
            Destroy(entry.gameObject);
        }

        entries.Clear();
    }
}