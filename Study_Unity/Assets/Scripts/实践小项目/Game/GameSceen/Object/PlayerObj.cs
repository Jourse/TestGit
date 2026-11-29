using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObj : TankBaseObj
{
    //当前装备的武器
    public WeaponObj NowWeapon;

    //武器父对象位置
    public Transform weaponPos;

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Input.GetAxis("Vertical") * Vector3.forward * MoveSpeed * Time.deltaTime);
        this.transform.Rotate(Input.GetAxis("Horizontal") * Vector3.up * RoundSpeed * Time.deltaTime);

        tankHead.transform.Rotate(Input.GetAxis("Mouse X") * Vector3.up * headRoundSpeed * Time.deltaTime);

        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }
    
    public override void Fire()
    {
        if(NowWeapon != null)
        {
            NowWeapon.Fire();
        }
    }

    public override void Dead()
    {
        //这里不执行 父类的死亡 因为 玩家坦克 摄像机 是他的子对象

        //base.Dead();

        //处理失败逻辑 显示失败面板
        Time.timeScale = 0;
        LosePanel.Instance.ShowMe();
    }

    public override void Wound(TankBaseObj other)
    {
        base.Wound(other);

        GamePanel.Instance.UpdateHP(this.maxHp, this.hp);
    }

    public void ChangWeapon(GameObject weapon)
    {
        if (NowWeapon != null)
        {
            Destroy(NowWeapon.gameObject);
            NowWeapon = null;
        }

        //切换武器
        //创建出武器 设置它的父对象 并且保证缩放没什么问题
        GameObject weaponObj = Instantiate(weapon, weaponPos, false);
        NowWeapon = weaponObj.GetComponent<WeaponObj>();

        //设置武器拥有者
        NowWeapon.SetFather(this);
    }
}
