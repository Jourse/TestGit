using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataMgr
{
    /// <summary>
    /// 这个是游戏数据管理类 是一个单例模式对象
    /// </summary>
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance { get => instance; }

    //音效数据对象
    public MusicData musicData;
    //排行榜数据对象
    public RankList rankData;

    private GameDataMgr() 
    {
        //初始化 游戏数据
        musicData = PlayerPrefsDataMgr.Instance.LoadData(typeof(MusicData), "Music") as MusicData;
        if (!musicData.notFirst)
        {
            musicData.notFirst = true;
            musicData.isOpenBk = true;
            musicData.isOpenSound = true;
            musicData.bkValue = 1;
            musicData.soundValue = 1;
            PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
        }

        rankData = PlayerPrefsDataMgr.Instance.LoadData(typeof(RankList), "Rank") as RankList;
        
    }

    //提供API给外部 方便数据的改变存储
    public void AddRankInfo(string name,int score,float time)
    {
        rankData.list.Add(new RankInfo(name, score, time));

        rankData.list.Sort((a, b) => a.time < b.time ? -1 : 1);

        //排序过后 移除10条以后的数据
        for(int i = rankData.list.Count - 1; i >= 10; i--)
        {
            rankData.list.RemoveAt(i);
        }
        PlayerPrefsDataMgr.Instance.SaveData(rankData, "Rank");
    }

    //开启或者关闭背景音乐
    public void OpenOrCloseBKMusic(bool isOPen)
    {
        musicData.isOpenBk = isOPen;

        BKMusic.Instance.ChangeOpen(isOPen);

        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    public void OpenOrCloseSound(bool isOpen)
    {
        musicData.isOpenSound = isOpen;
        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    public void ChangBkValue(float value)
    {
        musicData.bkValue = value;

        BKMusic.Instance.ChangValue(value);
        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }
    public void ChangSoundValue(float value)
    {
        musicData.soundValue = value;
        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }
}
