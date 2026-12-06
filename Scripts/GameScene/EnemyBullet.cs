using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 20f;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self); // 총알이 앞으로 나가게 하는거
        Destroy(this.gameObject, 10f);
    }
     private void OnTriggerEnter(Collider collision)
     {

         if (collision.gameObject.tag == "Enemy")
         {
             return;
         }
         if (collision.gameObject.tag == "Player")
         {
             Debug.Log("Damage");
             Destroy(this.gameObject);
         }

     }
   /* private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            return;
        }
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Damage");
            Destroy(this.gameObject);
        }
    }*/
    public void LockOn(Transform target)
    {
        transform.LookAt(target);
    }
}
