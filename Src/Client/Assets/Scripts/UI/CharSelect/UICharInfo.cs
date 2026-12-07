using Assets.Scripts.Services;
using SkillBridge.Message;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UICharInfo : MonoBehaviour
{
    public GameObject[] icons;
    public Text name;
    public Text level;
    public Text charClass;
    public Text lastTime;
    public Button deleteChar;

    private NCharacterInfo characterInfo;

    void Start()
    {
        deleteChar.onClick.AddListener(OnClickDelete);
    }



    private void OnClickDelete()
    {
        if(characterInfo != null)
        {
            UIMessageBox box = MessageBox.Show(MessageBoxType.Question, "É¾³ý½ÇÉ«", "ÊÇ·ñÉ¾³ý½ÇÉ«£¿");
            box.OnYes += () =>
            {
                CharacterService.Instance.SendCharacterDeleteRequest(characterInfo);
            };
        }
    }

    public void InitCharacterView(NCharacterInfo charInfo)
    {
        if (charInfo != null)
        {
            this.characterInfo = charInfo;
            for (int i = 0; i < icons.Length; i++)
                icons[i].SetActive((int)charInfo.Class == i + 1);
            name.text = charInfo.Name;
            level.text = charInfo.Level.ToString();
            charClass.text = charInfo.Class.ToString();
            //lastTime.text = charInfo.LastLoginTime.ToString();
        }
    }
}
