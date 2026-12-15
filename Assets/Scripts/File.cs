using System.Collections.Generic;

public class File
{

    public string name;
    public List<File> files; //Only set for folders
    public string data; //Only set for files
    public bool encrypted;


    public File(string name, string data)
    {
        this.name = name;
        this.data = data;
    }

    public File(string name,  List<File> files)
    {
        this.name = name;
        this.files = files;
        this.encrypted = true;
    }

    public void Decrypt() => encrypted = false;

    public bool IsFolder() => files != null;
}
