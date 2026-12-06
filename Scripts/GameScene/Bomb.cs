using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    private GameObject Player;
    private float speed;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.Find("Player");
        speed = 20f;
        transform.LookAt(Player.transform);
    }

    // Update is called once per frame
    void Update()
    {
       // transform.LookAt(Player.transform);
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self); // 총알이 앞으로 나가게 하는거
        Destroy(this.gameObject, 5f);
        if(Player.GetComponent<PlayerManagement>().isDie == true)
        {
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter(Collider collision)
    {

        if (collision.gameObject.tag == "Enemy")
        {
            return;
        }
        if (collision.gameObject.tag == "Player")
        {
            Damage(collision.transform);
            Destroy(this.gameObject);
        }

    }
    private void Damage(Transform Player)
    {
        GameObject.Find("Player").GetComponent<PlayerManagement>().Damage(100);
    }

}
