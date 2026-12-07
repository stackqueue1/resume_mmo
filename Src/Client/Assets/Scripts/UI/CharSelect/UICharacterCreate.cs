using Assets.Scripts.Models;
using Assets.Scripts.Services;
using Common.Data;
using SkillBridge.Message;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.MemoryProfiler;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterCreate : MonoBehaviour
{
    // 角色创建界面
    public Text charInfo; // 角色信息
    public GameObject[] buttons; // 选择角色
    public Text charName;

    public Button confirmCreate;

    public GameObject uiSelectPanel;
    public GameObject uiCreatePanel;

    private CharacterClass charClass;

    


    private void Start()
    {
        CharacterService.Instance.OnCharacterCreate += this.OnResponse;
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[index].GetComponent<Button>().onClick.AddListener(() => OnClickCharacterButton(index + 1));
        }
        confirmCreate.onClick.AddListener(OnClickConfirmCreate);
    }


    private void OnResponse(Result res, string msg)
    {
        if (res == Result.Success)
        {
            MessageBox.Show(MessageBoxType.Info, "角色创建", "角色创建成功");
            uiCreatePanel.gameObject.SetActive(false);
            UICharacterSelect uiSelect = uiSelectPanel.GetComponent<UICharacterSelect>();
            uiSelect.InitCharacterList();
            uiSelectPanel.gameObject.SetActive(true);
            
        }
        else
        {
            MessageBox.Show(MessageBoxType.Error, "角色创建", string.Format("角色创建失败：{0}", msg));
        }
    }

    private void OnClickCharacterButton(int key)
    {
        CharacterDefine define;
        DataManager.Instance.Characters.TryGetValue(key, out define);
        if (define != null)
        {
            charInfo.text = define.Description;
            charClass = define.Class;
        }
    }
    private void OnClickConfirmCreate()
    {
        if (charName.text == "")
        {
            MessageBox.Show(MessageBoxType.Info, "角色创建", "请输入角色名称");
            return;
        }
        CharacterService.Instance.SendCharacterCreateRequest(charName.text, charClass);
        charName.text = "";
    }


}
