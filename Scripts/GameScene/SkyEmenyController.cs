using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SkyEmenyController : MonoBehaviour
{
    public Transform target;
    private PlayerManagement playerManagement;
    Vector3 dir;
    float distance;
    float speed = 10f;
    float Fly;
    public bool isPlane;
    public bool isDrone;
    public GameObject RightBombPrefab;
    public GameObject LeftBombPrefab;
    public Transform RightBombPosition;
    public Transform LeftBombPosition;
    public bool isAttack;
    public float AttackTime;
    private float AttackRange;
    private GameObject rightbomb;
    private GameObject leftbomb;
    public GameObject Bomb;
    public Transform FireRightBombPosition;
    public Transform FireLeftBombPosition;
    public GameObject bullet;
    public Transform FireBulletPosition;
    public GameObject FireEffect;
    void Start()
    {
        target = GameObject.Find("Player").transform;
        playerManagement = GameObject.Find("Player").GetComponent<PlayerManagement>();
        Fly = 70f;
        AttackTime = 0f;
        AttackRange = 90f;
        this.transform.position = new Vector3(this.transform.position.x, Fly, this.transform.position.z);
      // rightbomb = Instantiate(RightBombPrefab, RightBombPosition);
      // leftbomb = Instantiate(LeftBombPrefab, LeftBombPosition);
        isAttack = true;
    }

    // Update is called once per frame
    void Update()
    {
     if(this.transform.position.y != Fly)
        {
            this.transform.position = new Vector3(this.transform.position.x, Fly, this.transform.position.z);
        }
        if (playerManagement.isDie == false && target != null)
        {
            AttackTime += Time.deltaTime;
            transform.LookAt(new Vector3(target.position.x, this.transform.position.y, target.position.z));
            Move();
            if (isPlane)
            {
                CreateMissile();
                MissileAttack();
            }
            if (isDrone)
            {
                BulletAttack();
            }
        }
    }
    private void Move()
    {
        distance = Vector3.Distance(this.transform.position, new Vector3(target.position.x, this.transform.position.y, target.position.z));
        dir = new Vector3(target.position.x, this.transform.position.y, target.position.z) - this.transform.position;
        if (distance > 90f)
        {
            speed = 5f;
            transform.position = Vector3.Lerp(this.transform.position, new Vector3(target.position.x, this.transform.position.y, target.position.z), Time.deltaTime / 4);
        }
        else
        {
            transform.LookAt(new Vector3(target.position.x, this.transform.position.y, target.position.z));
            speed = 0f;
        }
    }
    private void CreateMissile()
    {
       if(isAttack == true && AttackTime > 6)
        {
          rightbomb = Instantiate(RightBombPrefab, RightBombPosition);
          leftbomb = Instantiate(LeftBombPrefab, LeftBombPosition);
          isAttack = false;
        }
    }
    private void MissileAttack()
    {
        if(isAttack == false && distance < AttackRange && AttackTime > 8)
        {
            Destroy(rightbomb);
            Destroy(leftbomb);
            GameObject RightBomb = Instantiate(Bomb);
            RightBomb.transform.position = FireRightBombPosition.position;
            GameObject LeftBomb = Instantiate(Bomb);
            LeftBomb.transform.position = FireLeftBombPosition.position;
            isAttack = true;
            AttackTime = 0;
        }
    }
    private void BulletAttack()
    {
        if (AttackTime > 3)
        {
            GameObject Bullet = Instantiate(bullet);
            Bullet.transform.position = FireBulletPosition.position;
            GameObject fireEffect = Instantiate(FireEffect, FireBulletPosition);
            //  FireEffect.transform.position = Fireposition.position;
            Destroy(fireEffect, 0.1f);
            AttackTime = 0;
        }
    }
}
