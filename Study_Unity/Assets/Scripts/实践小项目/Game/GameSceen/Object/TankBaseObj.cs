using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TankBaseObj : MonoBehaviour
{
    public int atk;
    public int def;
    public int maxHp;
    public int hp;

    //移转速度的相关
    public float MoveSpeed = 10;
    public float RoundSpeed = 100;
    public float headRoundSpeed = 100;

    public Transform tankHead;

    //死亡特效 关联对应预设体 死亡的时候 动态创建出来 设置位置即可
    public GameObject deadEff;
    /// <summary>
    /// 开火抽象方法，子类重写
    /// </summary>
    public abstract void Fire();

    public virtual void Wound(TankBaseObj other)
    {
        //伤害 = 造成的伤害 - 防御
        int dmg = other.atk - this.def;
        if (dmg <= 0) 
            return;
        this.hp -= dmg;

        if(this.hp <= 0)
        {
            this.hp = 0;
            this.Dead();
        }
    }

    /// <summary>
    /// 死亡行为 当自己血量小于等于0，就应该死亡
    /// </summary>
    public virtual void Dead()
    {
        //对象死亡 无非就是在场景上移除对象
        Destroy(this.gameObject);
        //死亡的时候 可能所有坦克 对象 都应该播放一个对象的特效
        if(deadEff != null)
        {
            //就是实例化对象时 顺便 把位置和角度 都一起设置了
            GameObject effobj = Instantiate(deadEff,this.transform.position,this.transform.rotation);
        
            //由于特效对象身上 直接关联了音效 所以完美可以在此处 把音效播放相关的也控制了
            AudioSource audioSource = effobj.GetComponent<AudioSource>();
            //根据音效数据 设置 音效 大小 和是否播放
            //音效大小
            audioSource.volume = GameDataMgr.Instance.musicData.soundValue;
            //音乐大小
            audioSource.mute = GameDataMgr.Instance.musicData.isOpenSound;
            //避免没有勾选 Play on Awake
            audioSource.Play();
        }
    }
}
