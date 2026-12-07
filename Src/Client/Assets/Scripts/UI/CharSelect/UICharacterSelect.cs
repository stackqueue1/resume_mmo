using Assets.Scripts.Models;
using Assets.Scripts.Services;
using Common.Data;
using SkillBridge.Message;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor.IMGUI.Controls;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class UICharacterSelect : MonoBehaviour
{


    // 已有角色选择界面
    public GameObject[] chars;
    public GameObject content;
    public GameObject characterListPrefab;
    public Button enterGame;
    private int selectedCharacterId = -1;
    private NCharacterInfo selectedCharInfo;

    private List<GameObject> uiChars = new List<GameObject>();


    void Start()
    {
        CharacterService.Instance.OnCharacterEnter += this.OnEnterResponse;
        CharacterService.Instance.OnCharacterDelete += this.OnDeleteResponse;
        InitCharacterList();
        enterGame.onClick.AddListener(OnClickEnterGame);
    }

    private void OnEnterResponse(Result res, string msg)
    {
        if (res == Result.Success)
        {
            MessageBox.Show(MessageBoxType.Info, "进入游戏", "进入游戏成功");
        }
        else
        {
            MessageBox.Show(MessageBoxType.Error, "进入游戏", string.Format("进入游戏失败：{0}", msg));
        }
    }
    private void OnDeleteResponse(Result res, string msg)
    {
        if (res == Result.Success)
        {
            InitCharacterList();
            MessageBox.Show(MessageBoxType.Info, "删除角色", "删除成功");
        }
        else
        {
            MessageBox.Show(MessageBoxType.Error, "删除角色", msg);
        }
    }

    // 初始化角色列表
    public void InitCharacterList()
    {
        foreach(var old in uiChars)
        {
            Destroy(old);
        }
        uiChars.Clear();
        User.Instance.Info.Player.Characters.ForEach(c =>
        {
            GameObject go = Instantiate(characterListPrefab, content.transform);
            UICharInfo info = go.GetComponent<UICharInfo>();
            info.InitCharacterView(c);
            Button btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() => OnClickCharacterItem(c));
            uiChars.Add(go);
            go.SetActive(true);
        });

    }

    private void OnClickCharacterItem(NCharacterInfo info)
    {
        selectedCharacterId = info.Id;
        selectedCharInfo = info;
        for (int i = 0; i < chars.Length; i++)
            chars[i].SetActive((int)info.Class == i + 1);
    }
    public void OnClickEnterGame()
    {
        if(selectedCharacterId >= 0)
        {
            UIMessageBox box = MessageBox.Show(MessageBoxType.Question, "进入游戏", "进入游戏？");
            box.OnYes += () =>
            {
                CharacterService.Instance.SendCharacterEnterRequest(selectedCharInfo);
            };
        }
    }
}

