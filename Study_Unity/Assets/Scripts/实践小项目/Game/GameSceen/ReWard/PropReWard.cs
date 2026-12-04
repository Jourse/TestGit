using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum E_PropType
{
    Atk,
    Def,
    MaxHp,
    Hp
}

public class PropReWard : MonoBehaviour
{
    public E_PropType type = E_PropType.Atk;

    public int ChangValue = 2;

    public GameObject getEff;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //得到对应的玩家脚本
            PlayerObj player = other.GetComponent<PlayerObj>();
            //根据类型来加属性
            switch (type)
            {
                case E_PropType.Atk:
                    player.atk += ChangValue;
                    break;
                case E_PropType.Def:
                    player.def += ChangValue;
                    break;
                case E_PropType.MaxHp:
                    player.maxHp += ChangValue;
                    //更新血条
                    GamePanel.Instance.UpdateHP(player.maxHp, player.hp);
                    break;
                case E_PropType.Hp:
                    player.hp += ChangValue;
                    if(player.hp > player.maxHp)
                    {
                        player.hp = player.maxHp;
                    }
                    //更新血条
                    GamePanel.Instance.UpdateHP(player.maxHp, player.hp);
                    break;
            }
            //播放奖励对象
            GameObject eff = Instantiate(getEff, this.transform.position, this.transform.rotation);
            //控制 获取音效
            AudioSource audioS = eff.GetComponent<AudioSource>();
            audioS.volume = GameDataMgr.Instance.musicData.soundValue;

            audioS.mute = GameDataMgr.Instance.musicData.isOpenSound;

            Destroy(this.gameObject);
        }    }
}
