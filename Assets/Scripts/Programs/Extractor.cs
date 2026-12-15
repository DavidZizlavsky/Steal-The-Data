using TMPro;
using UnityEngine.UI;

public class Extractor : Program
{

    public TMP_InputField input;
    public Button downloadBtn;

    public void Start()
    {
        input.onValueChanged.AddListener((value) =>
        {
            downloadBtn.interactable = !string.IsNullOrEmpty(value);
        });

        downloadBtn.onClick.AddListener(() =>
        {

        });
    }

    protected override void OnOpen()
    {
        
    }

    protected override void OnClose()
    {

    }
}
