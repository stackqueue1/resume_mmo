using Assets.Scripts.Services;
using SkillBridge.Message;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class UILogin : MonoBehaviour
{

    public Text usernameText;
    public Text passwordText;

    public Button btnLogin;
    
    public Toggle rememberPasswordToggle;
    public Toggle agreeToggle;


    void Start()
    {
        UserService.Instance.OnLogin += this.OnResponse;
        btnLogin.onClick.AddListener(OnLoginClick);
    }

    private void OnResponse(Result res, string msg)
    {
        if (res == Result.Failed)
        {
            MessageBox.Show(MessageBoxType.Info, "登录", "登录失败");
        }
        else
        {
            // 进入角色选择界面
            SceneManager.Instance.LoadScene("CharSelect");
        }
    }

    void OnLoginClick()
    {
        string username = usernameText.text;
        string password = passwordText.text;
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show(MessageBoxType.Info, "登录", "账号或密码不能为空");
            return;
        }
        if (!agreeToggle.isOn)
        {
            MessageBox.Show(MessageBoxType.Info, "登录", "请勾选同意用户协议");
            return;
        }
        // 登录逻辑
        UserService.Instance.SendLogin(username, password);
    }
}
