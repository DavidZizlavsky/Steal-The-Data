using System;

public class TaskInfo
{
    public string desc;
    public string information; //Information that needs to be found
    public int reward;

    public TaskInfo(string desc, string information, int reward)
    {
        this.desc = desc;
        this.information = information;
        this.reward = reward;
    }

    public bool IsCorrect(string input) => !string.IsNullOrWhiteSpace(input) &&
        information.Equals(input.Trim(), StringComparison.OrdinalIgnoreCase);
}