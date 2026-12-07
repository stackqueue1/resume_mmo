using Assets.Scripts.Services;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    public GameObject UITips;
    public GameObject UILoading;
    public GameObject UILogin;

    public Slider sliderBar;
    public Text sliderNumber;
    IEnumerator Start()
    {
        log4net.Config.XmlConfigurator.ConfigureAndWatch(new System.IO.FileInfo("log4net.xml"));
        UnityLogger.Init();
        Common.Log.Init("Unity");
        Common.Log.Info("LoadingManager Start");

        UITips.SetActive(true);
        UILoading.SetActive(false);
        UILogin.SetActive(false);

        yield return new WaitForSeconds(1);

        this.SetSliderNumber(0);
        UILoading.SetActive(true);

        yield return new WaitForSeconds(1);
        UITips.SetActive(false);



        // 初始化所有的Manager
        yield return DataManager.Instance.LoadData();

        // 初始化所有的Service
        UserService.Instance.Init();
        CharacterService.Instance.Init();

        
        for (float i = 50; i < 100; i ++)
        {
            i += UnityEngine.Random.Range(0.5f, 1.5f);
            this.SetSliderNumber((int)i);
            yield return new WaitForEndOfFrame();
        }
        this.SetSliderNumber(100);
        yield return new WaitForEndOfFrame();

        UILoading.SetActive(false);
        UILogin.SetActive(true);
        yield return null;

    }
    void SetSliderNumber(float value)
    {
        this.sliderBar.value = value / 100.0f;
        this.sliderNumber.text = value.ToString() + "%";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
