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
        var customers = CustomerManager.Instance.GetCustomers();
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
            Destroy(entry.gameObject);
        }

        entries.Clear();
    }
}