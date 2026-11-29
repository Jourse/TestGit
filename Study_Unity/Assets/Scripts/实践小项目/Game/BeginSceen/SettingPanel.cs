using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingPanel : BasePanel<SettingPanel>
{
    //首先声明公共的成员变量，来关联各个控件
    public CustomGUIButton btnClose;

    public CustomGUISlider sliderMusic;
    public CustomGUISlider sliderSound;

    public CustomGUIToggle togMusic;
    public CustomGUIToggle togSound;
    // Start is called before the first frame update
    void Start()
    {
        //监听对应的时间，处理逻辑
        //背景音乐
        togMusic.changeValue += (value) => GameDataMgr.Instance.OpenOrCloseBKMusic(value);
        //背景音效
        togSound.changeValue += (value) => GameDataMgr.Instance.OpenOrCloseSound(value);

        sliderMusic.changeValue += (value) => GameDataMgr.Instance.ChangBkValue(value);

        sliderSound.changeValue += (value) => GameDataMgr.Instance.ChangSoundValue(value);
        

        btnClose.clickEvent += () =>
        {
            //隐藏自己
            HideMe();
            //当点击设置的时候展示自己
            //判断当前所在的场景，依据场景名字的判定，展示当前的设置面板
            if(SceneManager.GetActiveScene().name == "BeginScenes")
            {
                BeginPanel.Instance.ShowMe();
            }
        };
        HideMe();
    }


    public void UpdataPanelInfo()
    {
        MusicData data = GameDataMgr.Instance.musicData;
        sliderMusic.nowValue = data.bkValue;
        sliderSound.nowValue = data.soundValue;
        togMusic.isSel = data.isOpenBk;
        togSound.isSel = data.isOpenSound;
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //每次显示 面板时，顺便将内容也更新
        UpdataPanelInfo();
    }

    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }
}
