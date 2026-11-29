using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class CameraFollow : MonoBehaviour
{
    public Transform target;//获取角色坐标
    public float smoothSpeed = 0.08f;//镜头移动的平滑程度

    private Vector3 local;//用于储存初始坐标
    void Start()
    {
        local = transform.localPosition;//定位初始坐标
    }
    void Update()
    {
        Camera camsize = Camera.main;//获取镜头尺寸
        float cameraheight = camsize.orthographicSize;//获取镜头高度
        //Debug.Log(cameraheight);
        Vector3 targetPos = new Vector3(transform.position.x,transform.position.y+cameraheight*2f-3f,-10.0f);//镜头移动的坐标
        if (target.position.y >= transform.position.y + cameraheight )//判断角色是否超出镜头
        {
            transform.position = targetPos;//镜头移动到需要的坐标
        }
        else
        {
            return;//镜头不移动
        }
            transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed);//镜头平滑移动的方法
         
    }
    public void Init()
    {
        transform.position = local;//回归原来位置
    }
 
}
