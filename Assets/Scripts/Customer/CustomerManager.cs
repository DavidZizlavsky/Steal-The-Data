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

    public string GetRandomName(CustomerGender gender)
    {
        switch(gender)
        {
            case CustomerGender.Male:
                string maleName = CustomerMaleNames[Random.Range(0, CustomerMaleNames.Length)];
                while (customers.Any(c => maleName.Equals(c.GetCustomerName())))
                {
                    maleName = CustomerMaleNames[Random.Range(0, CustomerMaleNames.Length)];
                }

                return maleName;
            case CustomerGender.Female:
                string femaleName = CustomerFemaleNames[Random.Range(0, CustomerFemaleNames.Length)];
                while (customers.Any(c => femaleName.Equals(c.GetCustomerName())))
                {
                    femaleName = CustomerFemaleNames[Random.Range(0, CustomerFemaleNames.Length)];
                }

                return femaleName;
        }
        return "Unnamed";
    }

    public static readonly string[] CustomerMaleNames =
    {
        "Oliver Hayes",
        "Lucas Bennett",
        "Daniel Foster",
        "Ethan Brooks",
        "Noah Anderson",
        "James Mitchell",
        "William Turner",
        "Henry Cooper",
        "Jack Morgan",
        "Thomas Walker",
        "Benjamin Clark",
        "Alexander Wright",
        "Samuel Bennett",
        "Nathan Campbell",
        "Sebastian Ward",
    };

    public static readonly string[] CustomerFemaleNames =
    {
        "Emma Wilson",
        "Sophie Miller",
        "Olivia Carter",
        "Chloe Parker",
        "Mia Collins",
        "Charlotte Reed",
        "Grace Thompson",
        "Amelia Scott",
        "Emily Richardson",
        "Lily Harrison",
        "Ella Peterson",
        "Lucy Edwards",
        "Isabella Moore",
        "Hannah Lewis",
        "Victoria Russell",
        "Monica Davidson",
    };
}
