using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FilePrefab : MonoBehaviour
{

    private Explorer explorer;
    private File file;

    public Image icon;
    public TMP_Text nameText;

    public Sprite folderSprite;
    public Sprite fileSprite;

    public GameObject encrypted;

    void Start()
    {
        Button btn = GetComponent<Button>();

        btn.onClick.AddListener(() =>
        {
            if(explorer.GetAction() != null && file.IsFolder())
            {
                explorer.GetAction().Invoke(file);
                explorer.SelectFile(null);
                return;
            }

            if (file.encrypted)
            {
                Player.Instance.errorAudioSource.PlayOneShot(Player.Instance.errorAudioSource.clip);
                return;
            }

            if(!file.IsFolder())
            {
                explorer.ShowPreview(file);
                return;
            }

            explorer.GenerateFiles(file, file.files);
        });
    }

    void Update()
    {
        
    }

    public void SetFile(Explorer explorer, File file)
    {
        this.explorer = explorer;
        this.file = file;
        nameText.text = file.name;
        icon.sprite = file.IsFolder() ? folderSprite : fileSprite;
        encrypted.SetActive(file.encrypted);
    }
}
