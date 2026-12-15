using System;
using System.Security.Cryptography;
using UnityEngine;

//AI: ChatGPT, prompt: Vygeneruj mi třídu, která bude vytvářet náhodné ip adresy mac addresy a název zaříze (vygeneruj 20 originálních názvů zařízeních)
public class DeviceInfo
{
    private static readonly string[] DeviceNames =
    {
        "Nexora", "Veyphone", "Orvix", "Zentro", "Lumio",
        "Noviq", "Auron", "Qelix", "Velora", "Teryx",
        "Nuvio", "Elvion", "Zyro", "Kairox", "Oryon",
        "Mavix", "Xelto", "Avyra", "Solvex", "Elaro"
    };

    public string Name { get; private set; }
    public string IpAddress { get; private set; }
    public string MacAddress { get; private set; }

    public DeviceInfo(string name, string ipAddress, string macAddress)
    {
        Name = name;
        IpAddress = ipAddress;
        MacAddress = macAddress;
    }

    public static DeviceInfo Generate()
    {
        byte[] random = new byte[10];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(random);
        }

        string name = DeviceNames[UnityEngine.Random.Range(0, DeviceNames.Length)];

        // Generate private IPv4 address
        string ipAddress;

        switch (random[0] % 3)
        {
            case 0:
                ipAddress = $"10.{random[1]}.{random[2]}.{1 + random[3] % 254}";
                break;

            case 1:
                ipAddress = $"172.{16 + random[1] % 16}.{random[2]}.{1 + random[3] % 254}";
                break;

            default:
                ipAddress = $"192.168.{random[2]}.{1 + random[3] % 254}";
                break;
        }

        // Generate MAC address
        byte[] mac = new byte[6];
        Array.Copy(random, 4, mac, 0, 6);

        // Locally administered, unicast MAC address
        mac[0] = (byte)((mac[0] & 0xFC) | 0x02);

        string macAddress = string.Join(":", Array.ConvertAll(mac, b => b.ToString("X2")));

        return new DeviceInfo(name,ipAddress, macAddress);
    }
}