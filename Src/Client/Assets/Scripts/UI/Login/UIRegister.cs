using Assets.Scripts.Services;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRegister : MonoBehaviour
{
    public Text usernameText;
    public Text passwordText;
    public Text confirmPasswordText;

    public Button btnRegister;

    void Start()
    {
        UserService.Instance.OnRegister += this.OnResponse;
        btnRegister.onClick.AddListener(OnRegisterClick);
    }
    void OnResponse(SkillBridge.Message.Result result, string msg)
    {
        if(result == SkillBridge.Message.Result.Failed)
        {
            MessageBox.Show(MessageBoxType.Info, "注册", "注册失败，用户已存在");
        }
        else
        {
            MessageBox.Show(MessageBoxType.Info, "注册", "注册成功！");
        }
    }

    void OnRegisterClick()
    {
        string username = usernameText.text;
        string password = passwordText.text;
        string confirmPassword = confirmPasswordText.text;
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            MessageBox.Show(MessageBoxType.Info, "注册", "账号或密码不能为空");
            return;
        }
        if (password != confirmPassword)
        {
            MessageBox.Show(MessageBoxType.Info, "注册", "两次输入的密码不一致");
            return;
        }
        // 注册逻辑
        UserService.Instance.SendRegister(username, password);
    }
}
