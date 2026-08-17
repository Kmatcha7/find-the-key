using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerScript : MonoBehaviour
{
    public static float timer = 0f;
    //public Text cleartime;
    // Start is called before the first frame update
    void Start()
    {
        //cleartime.text = "クリアタイム:" + timer.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
    }
}
