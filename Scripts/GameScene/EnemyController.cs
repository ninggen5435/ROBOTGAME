using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform target;
    private PlayerManagement playerManagement;
    Vector3 Offset;
    NavMeshAgent agent;
    [Header("Weapon")]
    private float Weapon1Range;
    private float Weapon2Range;
    float distance;
    float dir;
    public Animator animator;
    float Weapon1Time;
    float Weapon2Time;
    bool Weapon1Shoot;
    bool Weapon2Shoot;
    public GameObject BulletFactory;
    public GameObject[] BulletFirePosition;
    public GameObject BulletFireEffect;
    public GameObject MissileFactory;
    public GameObject[] MissileFirePosition;
    public GameObject MissileFireEffect;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Player").transform;
        playerManagement = GameObject.Find("Player").GetComponent<PlayerManagement>();
        agent = GetComponent<NavMeshAgent>();
        this.transform.position = new Vector3(this.transform.position.x, 17f, this.transform.position.z);
        Weapon1Range = 100f;
        Weapon2Range = 180f;
     
        agent.SetDestination(target.position);
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null && playerManagement.isDie == false)
        {
            Move();
            Attack();
        }
        else if(playerManagement.isDie == true)
        {
            animator.SetFloat("Move", 0);
            agent.speed = 0f;
        }
    }
    void Move()
    {
        distance = Vector3.Distance(this.transform.position, target.position);
        dir = (target.position - this.transform.position).magnitude;
        if (distance > Weapon1Range - 20f)
        {
            agent.SetDestination(target.position);
            animator.SetFloat("Move", 1f);
            agent.speed = 15f;
        }
        else
        {
            agent.speed = 0f;
            animator.SetFloat("Move", 0);
        }
    }
    void Attack()
    {
        Weapon1Time += Time.deltaTime;
        Weapon2Time += Time.deltaTime;
        Offset = this.transform.forward;
        Offset.y = 0;
        if (dir < Weapon2Range && Weapon2Time > 10f && Weapon1Shoot == false)
        {
            this.transform.LookAt(target.position + Offset);
            animator.SetTrigger("Attackweapon2");
            StartCoroutine(Shooting(Weapon2Shoot,MissileFactory,MissileFireEffect));
            Weapon2Time = 0;
        }
        if (dir < Weapon1Range && Weapon1Time > 4f && Weapon2Shoot == false)
        {
            this.transform.LookAt(target.position + Offset);
            animator.SetTrigger("Attackweapon1");
            StartCoroutine(Shooting(Weapon1Shoot, BulletFactory, BulletFireEffect));
            Weapon1Time = 0;
        }
    }
    IEnumerator Shooting(bool WeaponShoot, GameObject FirePrefab, GameObject FireEffectPrefab)
    {
        WeaponShoot = true;
        Fire(FirePrefab, 0, FireEffectPrefab);
        Fire(FirePrefab, 1, FireEffectPrefab);
        yield return new WaitForSeconds(0.5f);
        Fire(FirePrefab, 2, FireEffectPrefab);
        Fire(FirePrefab, 3, FireEffectPrefab);
        WeaponShoot = false;
        /*GameObject Bullet1 = Instantiate(BulletFactory);
        Bullet1.transform.position = BulletFirePosition[0].transform.position;
        Bullet1.GetComponent<EnemyBullet>().LockOn(target);
        GameObject Bullet2 = Instantiate(BulletFactory);
        Bullet2.transform.position = BulletFirePosition[1].transform.position;
        Bullet2.GetComponent<EnemyBullet>().LockOn(target);
        yield return new WaitForSeconds(0.1f);
        GameObject Bullet3 = Instantiate(BulletFactory);
        Bullet3.transform.position = BulletFirePosition[2].transform.position;
        Bullet3.GetComponent<EnemyBullet>().LockOn(target);
        GameObject Bullet4 = Instantiate(BulletFactory);
        Bullet4.transform.position = BulletFirePosition[3].transform.position;
        Bullet4.GetComponent<EnemyBullet>().LockOn(target);*/
    }
    private void Fire(GameObject FirePrefab,int FirePositionnumber ,GameObject FireEffectPrefab)
    {
        GameObject firePrefab = Instantiate(FirePrefab);
        firePrefab.transform.position = BulletFirePosition[FirePositionnumber].transform.position;
        GameObject fireEffect = Instantiate(FireEffectPrefab, BulletFirePosition[FirePositionnumber].transform);
        Destroy(fireEffect, 0.1f);
    }
  
}
