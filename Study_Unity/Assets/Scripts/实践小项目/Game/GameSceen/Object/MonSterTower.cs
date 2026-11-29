using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonSterTower : TankBaseObj
{
    //间隔时间
    public float fireOffsetTime = 1;

    //记录累加时间 用于 间隔判断
    public float nowTime = 0;

    //发射位置
    public Transform[] shootPos;

    //子弹预设体,关联
    public GameObject bulletobj;

    // Update is called once per frame
    void Update()
    {
        nowTime += Time.deltaTime;

        if(nowTime >= fireOffsetTime)
        {
            Fire();
            nowTime = 0;
        }
    }

    public override void Fire()
    {
        for(int i = 0; i < shootPos.Length; i++)
        {
            GameObject obj = Instantiate(bulletobj, shootPos[i].position, shootPos[i].rotation);
            //这里是设置子弹的拥有者 方便之后 属性计算
            BulletObj bullet = obj.GetComponent<BulletObj>();
            bullet.SetFather(this);
            

        }
    }

    public override void Wound(TankBaseObj other)
    {
        //目的就是 让这个 固定不动的坦克 它可以不被伤害
    }
}
