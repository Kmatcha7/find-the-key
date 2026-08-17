using UnityEngine;
using System.Collections;

public class GunScript : MonoBehaviour 
{
	public AudioClip gunSound;//音
	public GameObject explosion;//爆発
	public GameObject sparks;//火花
	AudioSource audioSource;//音源
	RaycastHit hit;
	// ゲームが始まった時に1回呼ばれるメソッド
	void Start () 
	{
        audioSource = gameObject.AddComponent<AudioSource>();//AudioSourceを取得
		audioSource.clip = gunSound;//音自体を音声に設定する

	}

	// ゲームの1フレームごとに呼ばれるメソッド
	void Update () 
	{
       if(Input.GetMouseButtonDown(0))
	   {
			audioSource.Play();
			Shot();
			Instantiate(explosion,transform.position,Quaternion.identity);
	   }	
	}

	// 武器を使う時に行いたいことをこの中に書く
	void Shot()
	{
    	Vector3 center = new Vector3(Screen.width / 2, Screen.height / 2, 0);
		Ray ray = Camera.main.ScreenPointToRay(center);
		float distance = 100;
		if(Physics.Raycast(ray,out hit, distance))
		{
			Instantiate(sparks, hit.point, Quaternion.identity);
			if(hit.collider.tag == "Enemy")
			{
				hit.collider.SendMessage("Damage");
			}		



		}





	}
}
