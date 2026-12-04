using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestory : MonoBehaviour
{
    public float time = 2;
    //ÑÓ³ÙÊ±¼äÒÆ³ý
    void Start()
    {
        Destroy(this.gameObject, time);
    }

    
}
