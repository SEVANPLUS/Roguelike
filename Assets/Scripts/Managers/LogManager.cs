using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LogManager : MonoBehaviour
{
    public static LogManager Instance;
    [SerializeField] TMP_Text logText;
    [SerializeField] int maxLogLines = 10;
    List<string> logMessages = new List<string>();

    private void Awake()
    {
        if (Instance != null)
        {
            return;
        }
        Instance = this;
    }

    public void AddLog(string message, Color color = default)
    {
        string formatedMessage = HighlightMessage(message, color);
        logMessages.Insert(0, message);
        if (logMessages.Count > maxLogLines)
        {
            logMessages.RemoveAt(logMessages.Count - 1);
        }
        UpdLogDisplay();
    }

    public string HighlightMessage(string line, Color color)
    {
        //создать паттерн дл€ регул€рного выржани€
        return null;
    }

    public void UpdLogDisplay()
    {
        if (logText != null)
        {
            logText.text = string.Join("\n", logMessages.ToArray());
        }
    }

    public void ClearLogs()
    {
        logMessages.Clear();
        UpdLogDisplay();
    }
}
