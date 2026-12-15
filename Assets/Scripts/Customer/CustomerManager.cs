using UnityEngine;
using System.Collections.Generic;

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

        for (int i = 0; i < 5; i++)
        {
            SpawnCustomer();
        }
    }

    void Update()
    {
        
    }

    public void SpawnCustomer()
    {
        GameObject gameObject = Instantiate(customerPrefab);
        Customer customer = gameObject.GetComponent<Customer>();
        customers.Add(customer);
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
