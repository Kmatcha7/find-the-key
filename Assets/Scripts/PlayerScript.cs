using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerScript: MonoBehaviour 
{
	public static float cleartime;
	public int playerHP = 3;
	public Text HPLabel;
	public static string scenename;
	//public static int cleartime;
	// ゲームの1フレームごとに呼ばれるメソッド
	void Update () 
	{
		HPLabel.text = "PlayerHP:" + playerHP.ToString();
	}

	// ダメージを与えられた時に行いたい命令を書く
	void Damage()
	{
        playerHP--;
		if(playerHP == 0)
		{
			scenename = SceneManager.GetActiveScene().name;
			SceneManager.LoadScene("GameOver");
		}	
	}
	void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.tag == "clear")
        {
			//cleartime = TimeScript.timer
		 	scenename = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene("GameClear");
			cleartime = TimerScript.timer;
        }
        
    }
}

