using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarketItem : MonoBehaviour
{

    public int price;
    public int maxPurchases;

    public Button btn;
    public TMP_Text btnText;
    private Color defaultColor;
    private Coroutine resetColorCoroutine;

    public TMP_Text limitText;

    void Start() {
        btnText.text = price + "";
        defaultColor = btnText.color;
        UpdateButton();
    }

    void Update() {}

    public void IncreaseRam(int amount)
    {
        if (!TryPurchase()) return;
        Computer.Instance.IncreaseRam(amount);
    }

    public void DecreaseDownloadSpeed(float speed)
    {
        if (!TryPurchase()) return;
        Computer.Instance.DecreaseDownloadTime(speed);
    }


    public void DecreaseDecryptTime(float speed)
    {
        if (!TryPurchase()) return;
        Computer.Instance.DecreaseDownloadTime(speed);
    }


    private bool TryPurchase()
    {
        if (!Player.Instance.PurchaseItem(this))
        {
            btnText.color = Color.red;

            if (resetColorCoroutine != null)
                StopCoroutine(resetColorCoroutine);

            resetColorCoroutine = StartCoroutine(ResetButtonColor());

            return false;
        }

        UpdateButton();

        return true;
    }

    private void UpdateButton()
    {
        int current = Player.Instance.GetItemPurchasesCount(this);
        limitText.text = current + "/" + maxPurchases;
        if (current >= maxPurchases) btn.interactable = false;
    }

    private IEnumerator ResetButtonColor()
    {
        yield return new WaitForSeconds(0.5f);

        btnText.color = defaultColor;
        resetColorCoroutine = null;
    }
}