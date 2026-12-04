using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{

    // Start is called before the first frame update
    public float speed;//角色速度设置
    public float repairspeed;//修理速度
    public float Jumppower;//跳跃程度
    public float offset;//偏移量

    public GameObject flashlight;//手电筒组件
    public GameObject Door;//安全出口
    public GameObject props;//手电筒道具

    public Animator playeranimator;//角色动画

    public Sprite repairsprite;//修理贴图


    //public LoadingTest loading;
    public GameTest gameui;//UI文本
    public Light2D selflight;//角色光照
    public CameraFollow cameras;//相机文本
    public PressureZone pressure;//压力源文本
   
    private Rigidbody2D rg;//刚体
    
    private SpriteRenderer sprite;//库俄色贴图
    
    private CapsuleCollider2D capsuleCollider;//角色碰撞体

    private GameObject lightobj;//初始化的空物体

    public LayerMask whatIsGround;//用来给射线判断地面的

    public List<RepairTest> repairs;//修理点列表
    private float slopecheckDistance = 0.5f;//射线长度

    private bool isground = false;//地面初始判断为否
    private Vector2 hitnormal;
    private Vector2 collidersize;//计算角色碰撞体的大小
    private Vector2 dir;//用于移动的名字
    private Vector2 local;//用于储存初始坐标

    private Vector3 localpos = new Vector3(-0.5f,-3.04f,0);//第一关的初始化坐标
    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        collidersize = capsuleCollider.size;
        local = transform.localPosition;//定位初始坐标
    }

    // Update is called once per frame
    void Update()
    {
        float a = Input.GetAxis("Horizontal")*speed;
        dir = new Vector2(a, 0);
        transform.Translate(dir*Time.deltaTime);//a和d键控制角色
        Vector2 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);//鼠标坐标
        Vector2 flashpos = new Vector2(flashlight.transform.position.x, flashlight.transform.position.y);//手电筒坐标
        float flashangle = Angle(flashpos,mousepos);//手电筒和鼠标形成的夹角
        float flashditance = Vector2.Distance(mousepos,flashpos);
        selflight.pointLightInnerRadius = flashditance;
       flashlight.transform.rotation = Quaternion.Euler(0,0,flashangle+90);//手电筒跟随鼠标
        if (a < 0 || (flashangle <90 &&flashangle > -90))
        {
            sprite.flipX = true;
         }
        else
        {
            sprite.flipX=false;
        }//角色翻转
        SlopCheck();
        if (Input.GetKeyDown(KeyCode.Space) && isground)
        {
            rg.AddForce(Vector2.up*Jumppower);//角色跳跃
            
        }
        if (a!=0)
        {
            playeranimator.SetBool("Walk",true);//a和d键位触发进行行走动画
        }
        if (a==0)
        {
            playeranimator.SetBool("Walk", false);//没有则不触发
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playeranimator.SetBool("Jump", true);//空格键按下就触发跳跃动画
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            playeranimator.SetBool("Jump", false);//空格键弹起就结束动画
        }
    }
    public void Init()
    {
        flashlight.gameObject.SetActive(false);//灯光关闭
        transform.position = local;//回归原来位置
        if (SceneManager.GetActiveScene().name == "sky ladder1")
        {
            lightobj = Instantiate(props.gameObject, localpos, Quaternion.identity);//第一关初始化手电筒道具 

        }
        else
        {
            lightobj = Instantiate(props.gameObject);
        }
    }
    public float Angle(Vector2 a,Vector2 b)
    {

        return Mathf.Atan2( a.y-b.y, a.x - b.x) *Mathf.Rad2Deg;//计算夹角的方法
    }
   
    private void SlopCheck()
    {
        Vector2 checkPos = transform.position - new Vector3(0f,collidersize.y/2);
        if (SlopCheckVertical(checkPos))
        {
            dir = dir -hitnormal*Vector2.Dot(dir,hitnormal);//将平面坐标改为斜面坐标
        }
    }
    
    private bool SlopCheckVertical(Vector2 checkPos) 
    {
       RaycastHit2D hit = Physics2D.Raycast(checkPos,Vector2.down,slopecheckDistance,whatIsGround);//判断是否在地面，是否给出射线
        if (hit)
        {
            hitnormal = hit.normal;
           Vector2 slopdown = Vector2.Perpendicular(hit.normal);//X射线
            float slopeangle = Vector2.Angle(hit.normal, Vector2.up);//Y射线
            Debug.DrawRay(hit.point,slopdown,Color.blue);
            Debug.DrawRay(hit.point,hit.normal,Color.red);
        }
        return true;
    }
   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "LightProp")//拾取手电筒道具
        {
            flashlight.gameObject.SetActive(true);//产生光照
            pressure.Eable();//压力移动
            Destroy(lightobj);//销毁道具
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.tag == "Repair")
        {
            RepairTest target = collision.GetComponent<RepairTest>();//修理点位列表
            target.StartRead();//开始进行修理读条
            flashlight.gameObject.SetActive(false);//角色灯光消失
            if (Input.GetKey(KeyCode.E))//E键进行读条
            {
                sprite.sprite = repairsprite;
                target.ReadLine(repairspeed * Time.deltaTime);//进行读条
            }
           
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Repair")
        {
            RepairTest target = collision.GetComponent<RepairTest>();
            target.FinishRead();//结束读条
            flashlight.gameObject.SetActive(true);//开启角色灯光
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ground")
        {
            isground = true;
        }//判断是否在楼梯，地面或者平台
        if (collision.transform.tag == "Door")//安全出口
        {
            Time.timeScale = 0;//时间暂停
            gameui.GameWin();//触发游戏胜利UI

        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ground")
        {
            isground = false;
        }// 判断是否在楼梯，地面或者平台
    }
    public void Repair(RepairTest repair)
    {
        repairs.Remove(repair);//移除修理点
        if (repairs.Count == 0)//判断修理点是否全部完成
        {
            Door.gameObject.SetActive(true);//安全出口显现
        }
    }
 
}
