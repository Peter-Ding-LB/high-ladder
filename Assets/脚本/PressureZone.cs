using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;


public class PressureZone : MonoBehaviour
{
    [Header("是否正在受压（只读）")]
    public bool isPressed;//是否受压的判断值

    public float speed;//压力源的速度

    public Light2D targetlight;//获取角色的灯光

    public GameObject player;//获取角色物体

    public GameTest gameui;//获取UI文本
    private bool isstoped = true;//判断压力源是否停止的值
    private Vector2 local;//用于储存初始坐标
    public void Start()
    {
        local = transform.localPosition;//定位初始坐标
    }
    public void Update()
    {
        float dir = Vector2.Distance(player.transform.position,transform.position);//计算角色和压力源的距离
        //Debug.Log(dir);
        if (isstoped||Time.time< 1.0f)//根据游戏时间和布尔值来判断
        {
            return;//压力源停止
        }
        else
        {
            transform.position += new Vector3(0, speed, 0) * Time.deltaTime;//压力源移动
        }
            
    }
    public void Init()
    {
        transform.position = local;//初始坐标
        isstoped = true;//压力源开局停止
    }
    // 有标签Player的物体进入触发器
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPressed = true;//压力触发
            Debug.Log("压力触发！");
            Time.timeScale = 0;//时间暂停
            gameui.Gamelose();//启动失败UI
        }
        if (other.CompareTag("Light"))
        {
            isstoped = true;//压力源停止
            Debug.Log("停止");
        }
    }

    // Player离开触发器
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPressed = false;//压力不触发
            Debug.Log("压力解除！");
        }
        if (other.CompareTag("Light"))
        {
            isstoped = false;//压力源不停止
            Debug.Log("继续移动");
        }
    }
    public void Stop()//压力源停止的方法
    {
        isstoped = true;
    }
    public void Eable()//压力源继续的方法
    {
        isstoped =false;
    }
}
