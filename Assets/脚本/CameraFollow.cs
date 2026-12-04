using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;



public class CameraFollow : MonoBehaviour
{
    public Transform target;//获取角色坐标
    public float smoothSpeed = 0.08f;//镜头移动的平滑程度

    public Vector3 offset;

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
        float cameraposy = Mathf.Clamp(target.position.y,0f,8.0f);
        Vector3 targetPos = new Vector3(transform.position.x,cameraposy,-10.0f);//镜头移动的坐标
        transform.position = targetPos + offset;
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed);//镜头平滑移动的方法
    }
    public void Init()
    {
        transform.position = local;//回归原来位置
    }
 
}
