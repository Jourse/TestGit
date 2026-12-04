using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeginPanel : BasePanel<BeginPanel>
{
    //首先声明公共的成员变量，来关联各个控件
    public CustomGUIButton btnBegin;
    public CustomGUIButton btnSetting;
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnRank;

    // Start is called before the update
    void Start()
    {
        //目的是因为方便控制坦克的头部转向 所以锁定鼠标在窗口内 避免鼠标出去不好控制 
        Cursor.lockState = CursorLockMode.Confined;
        btnBegin.clickEvent += () =>
        {
            //切换场景
            SceneManager.LoadScene("GameScene");
        };
        btnSetting.clickEvent += () =>
        {
            //设置按钮
            SettingPanel.Instance.ShowMe();
            //隐藏自己
            HideMe();
        };
        btnRank.clickEvent += () =>
        {
            //排行榜按钮
            RankPanel.Instance.ShowMe();
            HideMe();
        };
        btnQuit.clickEvent += () =>
        {
            //退出按钮
            Application.Quit();
        };
    }
}
