using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class RepairTest : MonoBehaviour
{
    public Player player;//获取角色文本

    public GameObject finshrepair;//获取完成修理的物体
    public GameObject loading;//获取读条的物体

    private float b = 0;//用于表示读条的数值
    private Vector2 local;//用于储存初始坐标
    // Start is called before the first frame update
    void Start()
    {
        loading.gameObject.SetActive(false);//读条的物体不显示
        local = transform.position;//定位初始坐标

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void StartRead()
    {
        loading.gameObject.SetActive(true);//显示读条物体
    }
    public void ReadLine(float a)//读条方法
    {
        b += a;//持续按下E的按键数值
        loading.gameObject.transform.localScale = new Vector3(b, 0.1f, 1);//扩展读条物体
        if (b >= 0.9f)//判断是否修理完成
        {
            b = 0;//返回0值
            Dead();//修理完成的方法
            
        }

    }
    public void FinishRead()
    {
        loading.gameObject.SetActive(false);//隐藏读条物体
        b = 0;//返回0值
    }
    public void Dead()
    {
        player.Repair(this);//调用修理物体的移除方法
        gameObject.SetActive(false);//隐藏修理物体，你可以试着用Destroy方法来取代，不知道重新加载场景的时候物体能继续出现么。
        finshrepair.SetActive(true);//显示修理完的物体
    }

}
