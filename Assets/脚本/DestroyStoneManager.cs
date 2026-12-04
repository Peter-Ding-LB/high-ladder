using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyStoneManager : MonoBehaviour
{
    // Start is called before the first frame update
    public float hidetime;

    private float timer = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            timer += Time.deltaTime;
            if (timer > hidetime)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
