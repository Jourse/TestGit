using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    //退出按钮
    public CustomGUIButton btnQuit;
    //设置按钮
    public CustomGUIButton btnSetting;
    //得分显示
    public CustomGUILabel labelSocer;
    //时间显示
    public CustomGUILabel labelTime;
    //血量显示
    public CustomGUITexture TextHP;

    //血条控件的宽
    public float hpw = 300;

    [HideInInspector]
    public int nowScore = 0;
    [HideInInspector]
    public float nowTime= 0;

    private int time;


    void Start()
    {
        btnQuit.clickEvent += () =>
        {
            QuitPanel.Instance.ShowMe();

            //改变时间 缩放值 为0就是时间停止
            Time.timeScale = 0;
        };

        btnSetting.clickEvent += () =>
        {
            SettingPanel.Instance.ShowMe();

            //改变时间 缩放值 为0就是时间停止
            Time.timeScale = 0;
        };
    }

    // Update is called once per frame
    void Update()
    {
        //通过帧间隙时间 进行累加 会比较准确
        nowTime += Time.deltaTime;

        //把秒 转换成 时 分 秒
        int time = (int)nowTime;
        labelTime.content.text = "";

        if (time / 3600 > 0)
        {
            labelTime.content.text += time / 3600 + "时";
        }
        if (time % 3600 / 60 > 0 || labelTime.content.text != "")
        {
            labelTime.content.text += time % 3600 / 60 + "分";
        }
        labelTime.content.text += time % 60 + "秒";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="score"></param>
    public void AddScore(int score)
    {
        nowScore += score;
        
        //更新界面的显示
        labelSocer.content.text = nowScore.ToString();
    }

    public void UpdateHP(int maxHP,int HP){
        TextHP.guiPos.width = (float) HP / maxHP * hpw;
    }
}
