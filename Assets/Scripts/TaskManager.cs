using System;
using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //AI: ChatGPT, prompt: "Vygeneruj dle TaskInfo úkoly zákazníků a jejich soubory ve kterých půjde daná informace najít"
    public Dictionary<TaskInfo, File> GenerateTasks(Customer customer)
    {
        Dictionary<TaskInfo, File> tasks = new();

        string customerName = customer.GetCustomerName();
        DeviceInfo device = customer.GetDeviceInfo();

        // Contacts
        string email = $"{customerName.ToLowerInvariant()}{UnityEngine.Random.Range(10, 999)}@mail.test";
        string phone = $"+420 60{UnityEngine.Random.Range(0, 10)} {UnityEngine.Random.Range(100, 1000)} {UnityEngine.Random.Range(100, 1000)}";

        // Payments
        int oldPokerPayment = UnityEngine.Random.Range(100, 5000);
        int lastPokerPayment = UnityEngine.Random.Range(100, 5000);
        int declinedPokerPayment = UnityEngine.Random.Range(100, 5000);

        DateTime oldPaymentDate = DateTime.Today.AddDays(-20);
        DateTime lastPaymentDate = DateTime.Today.AddDays(-3);
        DateTime declinedPaymentDate = DateTime.Today.AddDays(-1);

        string lastPokerPaymentValue = $"{lastPokerPayment} credits";

        string paymentsData =
            $"Date: {oldPaymentDate:yyyy-MM-dd} | Poker Shop | Amount: {oldPokerPayment} credits | PAID\n" +
            $"Date: {lastPaymentDate:yyyy-MM-dd} | Poker Shop | Amount: {lastPokerPayment} credits | PAID\n" +
            $"Date: {declinedPaymentDate:yyyy-MM-dd} | Poker Shop | Amount: {declinedPokerPayment} credits | DECLINED\n" +
            $"Date: {DateTime.Today.AddDays(-5):yyyy-MM-dd} | Grocery Store | Amount: {UnityEngine.Random.Range(100, 2000)} credits | PAID\n" +
            $"Date: {DateTime.Today.AddDays(-10):yyyy-MM-dd} | Electronics Shop | Amount: {UnityEngine.Random.Range(500, 5000)} credits | PAID";

        // Orders
        int lastOrderValue = UnityEngine.Random.Range(500, 10000);
        DateTime lastOrderDate = DateTime.Today.AddDays(-4);

        string ordersData =
            $"Date: {DateTime.Today.AddDays(-30):yyyy-MM-dd} | Tech Store | Total: {UnityEngine.Random.Range(500, 5000)} credits | COMPLETED\n" +
            $"Date: {lastOrderDate:yyyy-MM-dd} | Tech Store | Total: {lastOrderValue} credits | COMPLETED\n" +
            $"Date: {DateTime.Today.AddDays(-1):yyyy-MM-dd} | Tech Store | Total: {UnityEngine.Random.Range(500, 5000)} credits | CANCELLED";

        // Network
        string routerIp = $"192.168.{UnityEngine.Random.Range(1, 255)}.1";
        string wifiName = $"HOME-{UnityEngine.Random.Range(1000, 9999)}";
        string dns = "1.1.1.1";

        // Account
        string accountId = $"ACC-{UnityEngine.Random.Range(100000, 999999)}";
        string username = $"{customerName.ToLowerInvariant()}{UnityEngine.Random.Range(10, 99)}";

        // Customer files
        List<File> files = new()
        {
            new File("contacts.txt",
                $"Customer: {customerName}\n" +
                $"Email: {email}\n" +
                $"Phone: {phone}\n" +
                $"Account owner: {customerName}"),

            new File("payments.txt", paymentsData),

            new File("orders.txt", ordersData),

            new File("device_info.txt",
                $"Device name: {device.Name}\n" +
                $"IP Address: {device.IpAddress}\n" +
                $"MAC Address: {device.MacAddress}\n" +
                $"Owner: {customerName}"),

            new File("network_config.txt",
                $"Router IP: {routerIp}\n" +
                $"Wi-Fi Name: {wifiName}\n" +
                $"Primary DNS: {dns}\n" +
                $"Device IP: {device.IpAddress}"),

            new File("account.txt",
                $"Account ID: {accountId}\n" +
                $"Username: {username}\n" +
                $"Email: {email}\n" +
                $"Account Status: Active"),

            new File("system_log.txt",
                $"System started: {DateTime.Today.AddDays(-5):yyyy-MM-dd}\n" +
                $"Last update: {DateTime.Today.AddDays(-2):yyyy-MM-dd}\n" +
                $"Status: Running"),

            new File("old_backup.txt",
                $"Backup date: {DateTime.Today.AddDays(-60):yyyy-MM-dd}\n" +
                $"Owner: {customerName}\n" +
                $"Status: Archived"),

            new File("personal_notes.txt",
                $"Remember to check the Poker Shop payments.\n" +
                $"Account username: {username}\n" +
                $"Owner: {customerName}")
        };

        // Customer root folder - named after customer's IP
        File folder = new File(device.IpAddress, files);

        // Tasks
        tasks.Add(new TaskInfo(
            "Find the last paid value at Poker Shop.",
            lastPokerPaymentValue,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the customer's primary email address.",
            email,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the customer's phone number.",
            phone,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the customer's device IP address.",
            device.IpAddress,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the MAC address of the customer's device.",
            device.MacAddress,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the last completed order value at Tech Store.",
            $"{lastOrderValue}",
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the router IP address.",
            routerIp,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the name of the customer's Wi-Fi network.",
            wifiName,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        tasks.Add(new TaskInfo(
            "Find the customer's account ID.",
            accountId,
            UnityEngine.Random.Range(100, 300)
        ), folder);

        return tasks;
    }
}
