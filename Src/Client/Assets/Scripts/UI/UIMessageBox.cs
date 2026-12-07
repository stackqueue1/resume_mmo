using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIMessageBox : MonoBehaviour
{
    public Text title;
    public Text message;
    public Image[] icons;
    public Button btnYes;
    public Button btnNo;
    public Button btnCancel;

    public UnityAction OnYes;
    public UnityAction OnNo;
    public void Init(MessageBoxType type, string title, string msg)
    {
        if(!string.IsNullOrEmpty(title))this.title.text = title;
        this.message.text = msg;
        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].gameObject.SetActive(i == (int)type);
        }
        btnYes.gameObject.SetActive(type == MessageBoxType.Question);
        btnNo.gameObject.SetActive(type == MessageBoxType.Question);
        btnCancel.gameObject.SetActive(type != MessageBoxType.Question);
        
        this.btnYes.onClick.AddListener(OnClickYes);
        this.btnNo.onClick.AddListener(OnClickNo);
        this.btnCancel.onClick.AddListener(OnClickCancel);

    }

    void OnClickYes()
    {
        Destroy(this.gameObject);
        if (OnYes != null)
        {
            OnYes.Invoke();
        }

    }
    void OnClickNo()
    {
        Destroy(this.gameObject);
        if (OnNo != null)
        {
            OnNo.Invoke();
        }
    }
    void OnClickCancel()
    {
        Destroy(this.gameObject);
    }
}
