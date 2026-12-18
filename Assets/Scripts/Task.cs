using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Task : MonoBehaviour
{

    private Customer target;
    public TMP_Text targetName;
    public TMP_Text desc;
    public TMP_InputField input;
    public TMP_Text inputText;
    public Button submitBtn;
    public TMP_Text reward;

    void Start()
    {
        input.onValueChanged.AddListener(value =>
        {
            submitBtn.interactable = !string.IsNullOrWhiteSpace(value);
            inputText.color = Color.black;
        });
    }

    void Update()
    {
        
    }

    public void SetTarget(Customer target)
    {
        this.target = target;
        TaskInfo taskInfo = target.GetTaskInfo();

        targetName.text = target.GetCustomerName();
        desc.text = taskInfo.desc;
        reward.text = "" + taskInfo.reward;

        submitBtn.onClick.AddListener(() =>
        {
            if (taskInfo.IsCorrect(input.text))
            {
                //Reward player
                Player.Instance.CompleteTask(target, taskInfo);
                Destroy(gameObject);
            }
            else
            {
                inputText.color = Color.red;
                Player.Instance.errorAudioSource.PlayOneShot(Player.Instance.errorAudioSource.clip);
            }
        });
    }

    public Customer GetTarget() => target;
}
