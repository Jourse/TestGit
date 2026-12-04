using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonSterObj : TankBaseObj
{
    //要让坦克 在两个点之间 来回的移动
    //当前目标点
    private Transform targetPos;
    //随机用的点 外面去关联
    public Transform[] randomPos;

    //坦克要一直盯着自己的目标
    public Transform LookAtTarget;

    //当目标到达一定范围内过后 间隔一段时间 攻击一下目标
    public float fireDis = 5;
    //为了避免 太难 攻击间隔时间
    public float fireoffsetTime = 1;
    private float nowTime = 0;

    //开火点
    public Transform[] shootPos;
    //子弹预设体
    public GameObject bullectObj;

    public Texture maxHPBk;
    public Texture hpBk;

    //血条计时时间
    private float showTime;

    private Rect maxHpRect;
    private Rect hpRect;

    // Start is called before the first frame update
    void Start()
    {
        RandomPos();
    }

    // Update is called once per frame
    void Update()
    {
        #region 多点的随机移动
        this.transform.LookAt(targetPos);

        this.transform.Translate(Vector3.forward * MoveSpeed * Time.deltaTime);

        if (Vector3.Distance(this.transform.position, targetPos.position) < 0.05f)
        {
            RandomPos();
        }
        #endregion
        #region 看向自己的目标
        if(LookAtTarget != null)
        {
            tankHead.LookAt(LookAtTarget);
            if (Vector3.Distance(this.transform.position,LookAtTarget.position)<= fireDis)
            {
                nowTime += Time.deltaTime;
                if (nowTime >= fireoffsetTime)
                {
                    Fire();
                    nowTime = 0;
                }
            }
        }
        #endregion
    }

    private void RandomPos()
    {
        if (randomPos.Length == 0)
            return;

        if (randomPos.Length == 1)
        {
            targetPos = randomPos[0];
            return;
        }

        Transform newTarget;
        do
        {
            newTarget = randomPos[Random.Range(0, randomPos.Length)];
        } while (newTarget == targetPos);

        targetPos = newTarget;
    }
    public override void Fire()
    {
         for(int i = 0; i < shootPos.Length; i++)
        {
            GameObject obj = Instantiate(bullectObj, shootPos[i].position, shootPos[i].rotation);
            BulletObj bulletObj = obj.GetComponent<BulletObj>();
            bulletObj.SetFather(this);
        }
    }

    public override void Dead()
    {
        base.Dead();
        
        //移动怪物死亡时，需要加分
        GamePanel.Instance.AddScore(10);
    }

    private void OnGUI()
    {

        if(showTime > 0)
        {
            //不停计时
            showTime -= Time.deltaTime;

            //画图 画血条

            //1、把怪物当前位置 转换成 屏幕位置
            Vector3 screenPos = Camera.main.WorldToScreenPoint(this.transform.position);
            //2、屏幕位置 转换为 
            screenPos.y = Screen.height - screenPos.y;
            //然后再绘制
            maxHpRect.x = screenPos.x - 50;
            maxHpRect.y = screenPos.y - 50;

            maxHpRect.width = 100;
            maxHpRect.height = 15;
            //画血条底图
            GUI.DrawTexture(maxHpRect, maxHPBk);

            hpRect.x = screenPos.x - 50;
            hpRect.y = screenPos.y - 50;

            hpRect.width = (float)hp / maxHp * 100f;
            hpRect.height = 15;

            //画血条
            GUI.DrawTexture(hpRect, hpBk);
        }
    }

    public override void Wound(TankBaseObj other)
    {
        base.Wound(other);

        showTime = 3;
    }
}
 