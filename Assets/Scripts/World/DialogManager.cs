using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    [SerializeField] GameObject dialogBox;
    [SerializeField] Text dialogText;
    [SerializeField] GameObject choiceBox;
    [SerializeField] Text yesText;
    [SerializeField] Text noText;
    [SerializeField] Color highlightColor = Color.blue;
    [SerializeField] int lettersPerSecond = 30;

    public static DialogManager Instance { get; private set; }

    public event Action OnShowDialog;
    public event Action OnCloseDialog;

    void Awake()
    {
        Instance = this;
    }

    public void Open()
    {
        OnShowDialog?.Invoke();
        dialogBox.SetActive(true);
    }

    public void Close()
    {
        choiceBox.SetActive(false);
        dialogBox.SetActive(false);
        OnCloseDialog?.Invoke();
    }

    public IEnumerator Say(string line, bool waitForInput = true)
    {
        dialogText.text = "";

        float timer = 0f;
        int shown = 0;

        while (shown < line.Length)
        {
            yield return null;

            if (Input.GetKeyDown(KeyCode.Z))
            {
                shown = line.Length;
            }
            else
            {
                timer += Time.deltaTime;
                shown = Mathf.Min(line.Length, Mathf.FloorToInt(timer * lettersPerSecond));
            }

            dialogText.text = line.Substring(0, shown);
        }

        float wait = 0f;

        while (wait < 1f)
        {
            yield return null;

            if (Input.GetKeyDown(KeyCode.Z))
                break;

            wait += Time.deltaTime;
        }

        if (waitForInput)
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Z));
    }

    public IEnumerator AskYesNo(Action<bool> onResult)
    {
        choiceBox.SetActive(true);
        int selected = 0; // 0 = Oui, 1 = Non

        while (true)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
                selected = 0;
            else if (Input.GetKeyDown(KeyCode.DownArrow))
                selected = 1;

            yesText.color = (selected == 0) ? highlightColor : Color.black;
            noText.color = (selected == 1) ? highlightColor : Color.black;

            if (Input.GetKeyDown(KeyCode.X))
            {
                selected = 1;
                break;
            }

            if (Input.GetKeyDown(KeyCode.Z))
                break;

            yield return null;
        }

        choiceBox.SetActive(false);
        onResult?.Invoke(selected == 0);
    }
}