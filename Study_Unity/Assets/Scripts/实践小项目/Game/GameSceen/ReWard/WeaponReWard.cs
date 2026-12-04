using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponReWard : MonoBehaviour
{
    public GameObject[] weaponObj;
    //获取奖励特效
    public GameObject getEff;

    private void OnTriggerEnter(Collider other)
    {

        //当触碰或者被触碰到对应Tag后，移除自己
        if (other.CompareTag("Player"))
        {
            int index = Random.Range(0, weaponObj.Length);

            //得到撞到玩家身上挂在的脚本 命令它切换武器
            PlayerObj player = other.GetComponent<PlayerObj>();
            player.ChangWeapon(weaponObj[index]);

            //播放奖励对象
            GameObject eff = Instantiate(getEff, this.transform.position, this.transform.rotation);
            //控制 获取音效
            AudioSource audioS = eff.GetComponent<AudioSource>();
            audioS.volume = GameDataMgr.Instance.musicData.soundValue;

            audioS.mute = GameDataMgr.Instance.musicData.isOpenSound;

            //获取到自己后 移除自己
            Destroy(this.gameObject);
        }
    }
}
