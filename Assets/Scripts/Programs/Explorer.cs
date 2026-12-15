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

    public Button back;

    public GameObject preview;
    public TMP_Text previewText;

    private Action<File> action;

    public void Start()
    {
        filePrefabs = new List<GameObject>();
        back.onClick.AddListener(() => GenerateFiles(FileManager.Instance.GetFolders()));
    }

    protected override void OnOpen()
    {
        GenerateFiles(FileManager.Instance.GetFolders());
    }

    protected override void OnClose()
    {
    }

    public void GenerateFiles(List<File> files)
    {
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

        back.gameObject.SetActive(!folders);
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
