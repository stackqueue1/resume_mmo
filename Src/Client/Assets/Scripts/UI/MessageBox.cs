using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageBox
{
    static Object cacheObject = null;
    public static UIMessageBox Show(MessageBoxType type, string title, string message)
    {
        if(cacheObject == null)
        {
            cacheObject = Resloader.Load<Object>("UI/UIMessageBox");
        }
        GameObject go = (GameObject)GameObject.Instantiate(cacheObject);
        UIMessageBox msgBox = go.GetComponent<UIMessageBox>();
        msgBox.Init(type, title, message);
        return msgBox;
    }
}
public enum MessageBoxType
{
    Info,
    Error,
    Question
}
