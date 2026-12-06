using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public bool isEnemy;
    public bool isPlayer;
    private GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        if(isEnemy)
        {
            Player = GameObject.Find("Player");
            transform.LookAt(Player.transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime,Space.Self); // 총알이 앞으로 나가게 하는거
        Destroy(this.gameObject,5f);
        if (isEnemy && Player.GetComponent<PlayerManagement>().isDie == true)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        
        if(collision.gameObject.tag == "Player")
        {
            if (isPlayer)
            {
                return;
            }
            else if(isEnemy)
            {
                Damage(collision.transform);
                Destroy(this.gameObject);
            }
        }
        if(collision.gameObject.tag == "Enemy")
        {
            if (isPlayer)
            {
                Debug.Log("Damage");
                Damage(collision.transform);
                Destroy(this.gameObject);
            }
            else if (isEnemy)
            {
                return;
            }
        }
       
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (isPlayer)
        {
            if (collision.gameObject.tag == "Missile")
            {
                Destroy(collision.gameObject);
                Destroy(this.gameObject);
            }
            if (collision.gameObject.tag == "Enemy")
            {
               
                Damage(collision.transform);
                Destroy(this.gameObject);
            }
            if(collision.gameObject.tag == "Building")
            {
                Damage(collision.transform);
                Destroy(this.gameObject);
            }
        }
    }
    private void Damage(Transform target)
    {
        if (target.tag == "Player")
        {
            GameObject.Find("Player").GetComponent<PlayerManagement>().Damage(25);
        }
        if(target.tag == "Enemy")
        {
            target.GetComponent<EnemyManager>().Damage(10);
        }
        if(target.tag == "Building")
        {
            target.GetComponent<Building>().Damage(1);
        }
    }
    
}
