
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : BasePanel<RankPanel>
{
    //关联控件对象
    public CustomGUIButton btnClose;

    //通过List集合，将控件集合在一起
    //private List<CustomGUILabel> TopText = new List<CustomGUILabel>();
    private List<CustomGUILabel> NameText = new List<CustomGUILabel>();
    private List<CustomGUILabel> ScoreText = new List<CustomGUILabel>();
    private List<CustomGUILabel> TimeText = new List<CustomGUILabel>();
    void Start()
    {
        for(int i = 1; i <= 5; i++)
        {
            //TopText.Add(this.transform.Find("TopText/Top" + i).GetComponent<CustomGUILabel>());
            NameText.Add(this.transform.Find("NameText/Name" + i).GetComponent<CustomGUILabel>());
            ScoreText.Add(this.transform.Find("ScoreText/Score" + i).GetComponent<CustomGUILabel>());
            TimeText.Add(this.transform.Find("TimeText/Time" + i).GetComponent<CustomGUILabel>());
        }
        //处理事件逻辑
        btnClose.clickEvent += () =>
        {
            HideMe();
            BeginPanel.Instance.ShowMe();
        };

        //GameDataMgr.Instance.AddRankInfo("测试数据",100,8432);
        HideMe();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }

    public void UpdatePanelInfo()
    {
        //处理数据更新
        //获取GameDataMgr中的排行榜列表 用于这里更新
        List<RankInfo> list = GameDataMgr.Instance.rankData.list;

        for(int i = 0; i < list.Count; i++)
        {
            NameText[i].content.text = list[i].name;

            ScoreText[i].content.text = list[i].score.ToString();

            int time = (int)list[i].time;
            TimeText[i].content.text = "";

            if(time/3600 > 0)
            {
                TimeText[i].content.text += time / 3600 + "时";
            }
            if(time % 3600 / 60 > 0 || TimeText[i].content.text != "")
            {
                TimeText[i].content.text += time % 3600 / 60 + "分";
            }
            TimeText[i].content.text += time % 60 + "秒";
        }
    }
}
