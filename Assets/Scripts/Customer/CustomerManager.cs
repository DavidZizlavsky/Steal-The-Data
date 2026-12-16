using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class CustomerManager : MonoBehaviour
{

    public static CustomerManager Instance;

    private List<Customer> customers;

    public GameObject customerPrefab;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        customers = new List<Customer>();

        SpawnCustomer();
        StartCoroutine(SpawnAfterDelay(Random.Range(2, 10)));
        StartCoroutine(SpawnAfterDelay(Random.Range(20, 30)));
    }

    private IEnumerator SpawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnCustomer();
    }

    void Update()
    {
        
    }

    public void SpawnCustomer()
    {
        Transform spawnPoint = NPCManager.instance.GetSpawnPoint().mainPoint;
        GameObject gameObject = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation, NPCManager.instance.transform);
        Customer customer = gameObject.GetComponent<Customer>();
        customers.Add(customer);
    }

    public void CustomerLeaving(Customer customer)
    {
        customers.Remove(customer);
        StartCoroutine(SpawnAfterDelay(Random.Range(5, 15)));
    }

    public Customer FindCustomerByIP(string ip)
    {
        Customer customer = null;
        foreach (var item in customers)
        {
            if (!item.GetDeviceInfo().IpAddress.Equals(ip)) continue;
            customer = item;
        }

        return customer;
    }

    public List<Customer> GetCustomers() => customers;

    public string GetRandomName()
    {
        string name = CustomerNames[Random.Range(0, CustomerNames.Length)];
        while(customers.Any(c => name.Equals(c.GetCustomerName())))
        {
            name = CustomerNames[Random.Range(0, CustomerNames.Length)];
        }

        return name;
    }

    public static readonly string[] CustomerNames =
    {
        "Oliver Hayes",
        "Emma Wilson",
        "Lucas Bennett",
        "Sophie Miller",
        "Daniel Foster",
        "Olivia Carter",
        "Ethan Brooks",
        "Chloe Parker",
        "Noah Anderson",
        "Mia Collins",
        "James Mitchell",
        "Charlotte Reed",
        "William Turner",
        "Grace Thompson",
        "Henry Cooper",
        "Amelia Scott",
        "Jack Morgan",
        "Emily Richardson",
        "Thomas Walker",
        "Lily Harrison",
        "Benjamin Clark",
        "Ella Peterson",
        "Alexander Wright",
        "Lucy Edwards",
        "Samuel Bennett",
        "Isabella Moore",
        "Nathan Campbell",
        "Hannah Lewis",
        "Sebastian Ward",
        "Victoria Russell"
    };
}
