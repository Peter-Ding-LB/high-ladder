using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameTest : MonoBehaviour
{
    public GameObject player;//获取角色物体
    public GameObject presszone;//获取压力源物体
    public GameObject panelwin;//获取胜利UI
    public GameObject panellose;//获取失败UI

    public Player gamepalyer;//获取角色文本
    public PressureZone zone;//获取压力源文本
    public CameraFollow cameraFollow;//获取镜头文本

    public Slider press;//获取压力源和角色距离的UI条

    public Button restart1;//获取失败的重启按钮
    public Button restart2;//获取胜利的重启按钮
    public Button next;
    public Button winback;
    public Button loseback;
    
    public Collider2D presszone2;//获取压力源的碰撞体
    private float playerpos;//角色向下的距离
    private float presspos; //压力源向上的距离
 
    void Start()
    {
        Gameready();//初始话开局
    }

    // Update is called once per frame
    void Update()
    {
        playerpos =  player.transform.position.y - player.transform.localScale.y/2;//计算角色向下的距离
        presspos = presszone.transform.position.y + presszone2.bounds.size.y/2;//计算压力源向上的距离
        GameStart();//游戏开始方法
    }
    public void Gameready()
    {
        Time.timeScale = 1.0f;//时间开始
        panelwin.SetActive(false);//隐藏胜利UI
        panellose.SetActive(false);//隐藏失败UI
        zone.Init();//压力源初始化
        gamepalyer.Init();//玩家初始化
        cameraFollow.Init();//镜头初始化
       

    }
    public void GameStart()
    {
        float distance = playerpos - presspos;//玩家和压力源的距离
        Debug.Log(distance);//输出坐标数值方便改数值
        press.value = distance;//给读条UI赋值
    }
    public void GameWin()
    {
        panelwin.SetActive(true);//显示胜利UI
        restart2.onClick.AddListener(GameRestart);//重启游戏
        next.onClick.AddListener(NextGame);
        winback.onClick.AddListener(ExitGame);
    }
    public void Gamelose()
    {
        panellose.SetActive(true);//显示失败UI
        restart1.onClick.AddListener(GameRestart);//重启游戏
        loseback.onClick.AddListener(ExitGame);
    }
    public void GameRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);//重新加载场景恢复到原来的样子
    }
    public void NextGame()
    {
        
       
        if (SceneManager.GetActiveScene().buildIndex >= 5)
        {
            ExitGame();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void ExitGame()
    {
        SceneManager.LoadScene("Menu");
    }
}
