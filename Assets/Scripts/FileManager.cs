using System.Collections.Generic;
using UnityEngine;

public class FileManager : MonoBehaviour
{

    public static FileManager Instance;

    private List<File> folders; //Folders

    void Start()
    {
        Instance = this;
        folders = new List<File>();
    }

    public void AddFolder(File folder)
    {
        folders.Add(folder);
    }

    public void RemoveFolder(File folder)
    {
        folders.Remove(folder);
    }

    public List<File> GetFolders() => folders;

}
