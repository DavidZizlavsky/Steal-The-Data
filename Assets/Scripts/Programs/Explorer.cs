using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Explorer : Program
{

    private List<GameObject> filePrefabs;
    public GameObject parentPrefab;
    public GameObject filePrefab;

    public Button backBtn;
    public Button deleteBtn;

    public GameObject preview;
    public TMP_InputField previewText;

    private Action<File> action;

    private File rootFolder; //Root folder of files can be null

    public void Start()
    {
        filePrefabs = new List<GameObject>();
        backBtn.onClick.AddListener(() => GenerateFiles(null, FileManager.Instance.GetFolders()));
        deleteBtn.onClick.AddListener(() =>
        {
            if (rootFolder == null) return;
            FileManager.Instance.RemoveFolder(rootFolder);
            GenerateFiles(null, FileManager.Instance.GetFolders());
        });
    }

    protected override void OnOpen()
    {
        GenerateFiles(null, FileManager.Instance.GetFolders());
    }

    protected override void OnClose()
    {
        action = null;
    }

    public void GenerateFiles(File rootFolder, List<File> files)
    {
        this.rootFolder = rootFolder;
        filePrefabs.ForEach(prefab => Destroy(prefab));
        bool folders = true;
        foreach (var file in files)
        {
            if (!file.IsFolder() && folders) folders = false;
            GameObject prefab = Instantiate(filePrefab, parentPrefab.transform);
            FilePrefab f = prefab.GetComponent<FilePrefab>();
            f.SetFile(this, file);
            filePrefabs.Add(prefab);
        }

        backBtn.gameObject.SetActive(!folders);
        deleteBtn.gameObject.SetActive(!folders);
        preview.gameObject.SetActive(!folders);
    }

    public void ShowPreview(File file)
    {
        previewText.text = file.data;
    }

    public void SelectFile(Action<File> action)
    {
        this.action = action;
        if (action == null) return;
        Toggle();
    }

    public Action<File> GetAction() => action;
}
