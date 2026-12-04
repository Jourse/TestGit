using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;
    public static BKMusic Instance => instance;

    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
        //得到自己的游戏对象上 挂在 音频源脚本
        audioSource = this.GetComponent<AudioSource>();

        ChangValue(GameDataMgr.Instance.musicData.bkValue);
        ChangeOpen(GameDataMgr.Instance.musicData.isOpenBk);
    }
    /// <summary>
    /// 改变背景音乐大小
    /// </summary>
    /// <param name="Value"></param>
    public void ChangValue(float Value)
    {
        audioSource.volume = Value;
    }

    public void ChangeOpen(bool isOpen )
    {
        audioSource.mute = isOpen;
    }
}
