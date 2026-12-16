using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OpenProgram : MonoBehaviour
{
    private Program program;

    public Button toggleBtn;
    public Button closeBtn;

    public Sprite maximazeTexture;
    public Sprite minimazeTexture;

    public Button iconToggle;
    public Button nameToggle;

    void Start() {}

    void Update() {}

    public void ToggleProgram()
    {
        if (program == null) return;
        program.Toggle();
        UpdateToggleSprite();
    }

    public void UpdateToggleSprite()
    {
        if (program == null) return;
        toggleBtn.image.sprite = program.IsMaximazed() ? minimazeTexture : maximazeTexture;
        iconToggle.gameObject.GetComponentInChildren<RawImage>().color = program.IsMaximazed() ? Color.softRed : new Color(0.7843137f, 0.7843137f, 0.7843137f);
        //nameToggle.gameObject.GetComponent<TMP_Text>().color = program.IsMaximazed() ? Color.red : Color.white;
    }

    public void SetProgram(Program program)
    {
        this.program = program;
        UpdateToggleSprite();

        toggleBtn.onClick.AddListener(ToggleProgram);
        closeBtn.onClick.AddListener(() => Computer.Instance.CloseProgram(program));
        iconToggle.onClick.AddListener(ToggleProgram);
        nameToggle.onClick.AddListener(ToggleProgram);
    }
}
