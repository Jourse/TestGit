using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    public float moveSpeed = 50;

    public TankBaseObj fatherObj;

    public GameObject EffObj;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        //这里是 子弹的销毁逻辑 当判定Cube的时候 就会被销毁
        //Tips：如果未设置Cube的话，子弹就不会被销毁，只会触碰到Cube才会销毁
        if (other.CompareTag("Cube") ||
            other.CompareTag("Player") && fatherObj.CompareTag("MosterTower") ||
            other.CompareTag("MosterTower") && fatherObj.CompareTag("Player"))
        {
            TankBaseObj obj = other.GetComponent<TankBaseObj>();
            //这里判断当前
            if(obj != null)
                obj.Wound(fatherObj);

            if(EffObj != null)
            {
                GameObject eff = Instantiate(EffObj, this.transform.position, this.transform.rotation);
                //改音效的音量和开启状态
                AudioSource audios = eff.GetComponent<AudioSource>();
                audios.volume = GameDataMgr.Instance.musicData.soundValue;
                audios.mute = GameDataMgr.Instance.musicData.isOpenSound;
            }
            Destroy(this.gameObject);
        }
    }

    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }
}
