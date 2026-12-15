using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    private long currency;
    public TMP_Text currencyText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateCurrency(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateCurrency(long amount)
    {
        currency += amount;
        currencyText.text = $"{currency}";
    }
}
