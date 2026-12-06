using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashSwitch : MonoBehaviour
{
    public GameObject Splash;
    public GameObject Switch;

    public Button startgame;
    public Button exitgame;
    public Button Backgame;
    public Button First;
    public Button Second;
    public Button Third;
    public Button Forth;
    public Button Fifth;

    // Start is called before the first frame update
    void Start()
    {
        GameReady();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void GameReady()
    {
        Splash.SetActive(true);
        Switch.SetActive(false);
        startgame.onClick.RemoveAllListeners();
        startgame.onClick.AddListener(GameSwitch);
        exitgame.onClick.AddListener(GameExit);

    }
    public void GameSwitch()
    {
        Splash.SetActive(false);
        Switch.SetActive(true);
        Backgame.onClick.AddListener(GameReady);
        First.onClick.AddListener(FirstGame);
        Second.onClick.AddListener(SecondGame);
        Third.onClick.AddListener(ThirdGame);
        Forth.onClick.AddListener(ForthGame);
        Fifth.onClick.AddListener(FifthGame);
     
    }
    public void GameExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void FirstGame()
    {
        SceneManager.LoadScene("sky ladder1");
    }
    public void SecondGame()
    {
        SceneManager.LoadScene("sky ladder2");
    }
    public void ThirdGame()
    {
        SceneManager.LoadScene("sky ladder3");
    }
    public void ForthGame()
    {
        SceneManager.LoadScene("sky ladder4");
    }
    public void FifthGame()
    {
        SceneManager.LoadScene("sky ladder5");
    }
}
