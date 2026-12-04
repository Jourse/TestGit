using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeObj : MonoBehaviour
{
    public GameObject[] rewardObjects;

    public GameObject DeadEff;
    private void OnTriggerEnter(Collider other)
    {
        int rangeInt = Random.Range(0, 100);

        //90%能触发奖励掉落
        if(rangeInt < 90)
        {
            //随机创建一个 奖励预设体
            rangeInt = Random.Range(0, rewardObjects.Length);
            //创建奖励预设体
            Instantiate(rewardObjects[rangeInt], this.transform.position, this.transform.rotation);
        }

        //创建销毁特效
        GameObject effobj = Instantiate(DeadEff, this.transform.position, this.transform.rotation);
        //音频
        AudioSource audioS = effobj.GetComponent<AudioSource>();
        audioS.volume = GameDataMgr.Instance.musicData.soundValue;
        audioS.mute = GameDataMgr.Instance.musicData.isOpenSound;

        Destroy(this.gameObject);
    }
}
