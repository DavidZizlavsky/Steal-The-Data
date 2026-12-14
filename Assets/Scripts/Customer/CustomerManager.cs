using UnityEngine;
using System.Collections.Generic;

public class CustomerManager : MonoBehaviour
{

    public static CustomerManager Instance;

    private List<Customer> customers;

    void Start()
    {
        Instance = this;
        customers = new List<Customer>();
    }

    void Update()
    {
        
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
