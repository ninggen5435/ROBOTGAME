using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("PlayerMove")]
    public GameObject Cam; // 제어할 캐릭터 컨트롤러
    public Transform CamView;
    public CharacterController SelectPlayer; // 제어할 캐릭터 컨트롤러
    public bool isGoround;
    public PlayerMove playerMove; // 애니메이션
    public float turnspeed;

    [Header("AimSet")]
    public LayerMask aimSet;

    [Header("Target")]
    public List<GameObject> Foundtargets;
    [HideInInspector]
    public GameObject target;
    
    [Header("BulletFire")]
    public float firecool; // 발사 쿨타임
    public float range;
    public GameObject crosshair;
    public GameObject BulletFactory;
    public Transform Fireposition;
    RaycastHit ray;
    public PlayerManagement playerManagement;
    // Start is called before the first frame update
    private GameObject BulletAmmoUI;
    public GameObject FireEffect;
    public GameObject nomalAim;

    [Header("BeamFire")]
    private GameObject LaserAmmoUI;
    public Image[] LaserAmmoImages;
    public float Reloadtime = 5f;
    public bool isMashinGun;
    public bool isLaserRifle;
    public float LaserReloading;
    public int LaserRifleAmmo;
    private float FillAmount;
    private LineRenderer Beam;
    public LayerMask Beamlayer;
    public Camera mainCam;
    public Camera snipeCam;
    public bool isSnipe;
    RaycastHit snipeRay;
    public GameObject scopeUI;

    [Header("Audio")]
    public Audiomixer audiomixer;

    void Start()
    {
        range = 50f;
        crosshair.SetActive(false);
        BulletAmmoUI = GameObject.Find("BulletAmmo");
        LaserAmmoUI = GameObject.Find("LaserAmmo");
        isMashinGun = true;
        isLaserRifle = false;
        LaserRifleAmmo = 3;
        Beam =GameObject.Find("FireMashinegun").GetComponent<LineRenderer>();
        Beam.enabled = false;
        playerMove = GetComponent<PlayerMove>();
        audiomixer = GetComponent<Audiomixer>();
        scopeUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
     
        if (playerManagement.isDie == false)
        {
            LaserReloading += Time.deltaTime;

            firecool += Time.deltaTime;
            if (firecool > 1.0f)
            {
                firecool = 1.0f;
            }
            else if (firecool > 0.5f)
            {
                Beam.enabled = false;
            }
            WeaponChange();

            // 캐릭터가 바닥에 붙어 있는 경우만 작동

            if (SelectPlayer.isGrounded)
            {
                if (isLaserRifle)
                {
                    ChangeSnipeMode();
                }
                AimSet();
              /*  if (Physics.Raycast(new Vector3(CamView.position.x, CamView.position.y + 6f, CamView.position.z), Cam.transform.forward * 500f, out ray)) // 카메라의 위치에서 카메라가 바라보는 정면으로 레이를 쏴서 충돌확인
                {
                    Fireposition.LookAt(ray.point); // 충돌이 검출되면 총알의 리스폰포인트(firePos)가 충돌이 발생한위치를 바라보게 만든다. 
                    Shoot();  // 이 상태에서 발사입력이 들어오면 총알은 충돌점으로 날아가게 된다.
                }*/
            }
            //  BeamWidth();
            LaserRifleReload();
            Debug.DrawRay(new Vector3(CamView.position.x, CamView.position.y, CamView.position.z), Cam.transform.forward * 500f, Color.red);
            Debug.DrawRay(snipeCam.gameObject.transform.position, snipeCam.gameObject.transform.forward * 1000f, Color.blue);
            Debug.DrawRay(Fireposition.position, Fireposition.forward * 500f, Color.green);
        }
    }
   private void AimSet()
    {
        if (isSnipe)
        {
            if (Physics.Raycast(snipeCam.gameObject.transform.position, snipeCam.gameObject.transform.forward * 1000f, out snipeRay, aimSet))
            {
                Fireposition.LookAt(snipeRay.point);
                Shoot();
            }
        }
        else
        {
            if (Physics.Raycast(/*new Vector3(CamView.position.x, CamView.position.y, CamView.position.z)*/
        CamView.position, Cam.transform.forward * 500f, out ray, aimSet)) // 카메라의 위치에서 카메라가 바라보는 정면으로 레이를 쏴서 충돌확인
            {
                Fireposition.LookAt(ray.point); // 충돌이 검출되면 총알의 리스폰포인트(firePos)가 충돌이 발생한위치를 바라보게 만든다. 
                Shoot();  // 이 상태에서 발사입력이 들어오면 총알은 충돌점으로 날아가게 된다.
            }
        }
        /*if (!isSnipe)
        {
            if (Physics.Raycast(new Vector3(CamView.position.x, CamView.position.y, CamView.position.z)
        CamView.position, Cam.transform.forward * 500f, out ray, aimSet)) // 카메라의 위치에서 카메라가 바라보는 정면으로 레이를 쏴서 충돌확인
            {
                Fireposition.LookAt(ray.point); // 충돌이 검출되면 총알의 리스폰포인트(firePos)가 충돌이 발생한위치를 바라보게 만든다. 
                Shoot();  // 이 상태에서 발사입력이 들어오면 총알은 충돌점으로 날아가게 된다.
            }
        }
        if (isLaserRifle)
        {

            if (isSnipe)
            {
                if (Physics.Raycast(snipeCam.gameObject.transform.position, snipeCam.gameObject.transform.forward * 1000f, out snipeRay, aimSet))
                {
                    Fireposition.LookAt(snipeRay.point);
                    Shoot();
                }
            }
        }*/
    }
    private void ChangeSnipeMode()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (isSnipe)
            {
                isSnipe = false;
                scopeUI.SetActive(false);
                nomalAim.SetActive(true);
                mainCam.enabled = true;
                snipeCam.enabled = false;
            }
            else if (!isSnipe)
            {
                isSnipe = true;
                nomalAim.SetActive(false);
                scopeUI.SetActive(true);
                mainCam.enabled = false;
                snipeCam.enabled = true;
            }
        }
    }
    private void Shoot() // 총 쏜다
    {
        if (isMashinGun)
        {
            if (Input.GetMouseButton(0) && firecool > 0.1f && playerManagement.MashinegunBulletCount > 0 && playerManagement.isReload == false) // 슈팅 애니메이션 나중에 따로 클래스 빼서 스위치문을 쓰면 될거 같다. 1이면 머신건 2면 바주카
            {
                playerMove.animator.Play("MashinegunShoot");
                MashinGunAttack();
                ShootDir();
                audiomixer.AudioSet("AttackMachingun");
                /*    if (target != null)
                    {
                        this.transform.LookAt(new Vector3(target.transform.position.x, this.transform.position.y, target.transform.position.z));
                    }
                    else if (target == null)
                    {
                        Vector3 lookForward = new Vector3(Cam.transform.forward.x, 0f, Cam.transform.forward.z).normalized;
                        SelectPlayer.transform.forward = lookForward;
                    }*/

            }
        }
        if (isLaserRifle)
        {
            if (Input.GetMouseButton(0) && firecool == 1f && LaserRifleAmmo > 0) // 슈팅 애니메이션 나중에 따로 클래스 빼서 스위치문을 쓰면 될거 같다. 1이면 머신건 2면 바주카
            {
                playerMove.animator.Play("LaserRifleShoot");
                LaserRifleAttack();
                ShootDir();
                audiomixer.AudioSet("AttackBeam");
                if (isSnipe)
                {
                    RayTag(snipeRay);
                  
                }
                else
                {
                    RayTag(ray);
                }
            }
        }
    }
    private void RayTag(RaycastHit ray)
    {
        if (ray.transform.tag == "Enemy")
        {
            ray.transform.GetComponent<EnemyManager>().Damage(50);
        }
        else if (ray.transform.tag == "Missile")
        {
            Destroy(ray.transform);
        }
        else
        {
            return;
        }
    }
    private void MashinGunAttack()
    {
        GameObject Bullet = Instantiate(BulletFactory);
        Bullet.transform.position = Fireposition.position;
        GameObject fireEffect = Instantiate(FireEffect, Fireposition);
        //  FireEffect.transform.position = Fireposition.position;
        Destroy(fireEffect, 0.1f);
        //Bullet bullet = Bullet.GetComponent<Bullet>();
        Bullet.transform.LookAt(ray.point);
        playerManagement.MashinegunBulletCount -= 1;
        /* if (target != null)
         {
             bullet.SetTarget(target.transform);
             if (bullet != null)
             {
                 bullet.SetTarget(target.transform);
             }
         }*/
    }
    private void LaserRifleAttack()
    {
        switch (LaserRifleAmmo)
        {
            case 1:
                UseLaserAmmo(1);
               /* FillAmount = LaserAmmoImages[1].fillAmount;
                LaserAmmoImages[0].fillAmount = FillAmount;
                LaserAmmoImages[1].fillAmount = 0;*/
                // LaserReloading = FillAmount * Reloadtime;
                break;
            case 2:
                UseLaserAmmo(2);
                //    LaserReloading = FillAmount * Reloadtime;
                /* FillAmount -= 1;
                 if (FillAmount < 0)
                 {
                     LaserAmmoImages[0].fillAmount += FillAmount;
                 }*/
                break;
            case 3:
               // FillAmount = LaserAmmoImages[2].fillAmount;
                LaserAmmoImages[2].fillAmount = 0;
                LaserReloading = 0;
                /* FillAmount -= 1;
                  if (FillAmount < 0)
                  {
                      LaserAmmoImages[1].fillAmount += FillAmount;
                  }*/
                break;
            default:
                break;
        }
        Beam.enabled = true;
        if (isSnipe)
        {
            BeamSetPosition(snipeRay);
            RayTag(snipeRay);
        }
        else
        {
            BeamSetPosition(ray);
            RayTag(ray);
        }
        /* Beam.SetPosition(0, new Vector3(0, 0, 0));
         float dir = Vector3.Distance(Beam.GetPosition(0), ray.point);
         Beam.SetPosition(1, new Vector3(0, 0, dir * 30));*/
        //Beam.SetPosition(1, new Vector3(0, 0, ray.point.z * 30));
        LaserRifleAmmo -= 1;
    }
    private void BeamSetPosition(RaycastHit ray)
    {
            Beam.SetPosition(0, new Vector3(0, 0, 0));
        float dir = Vector3.Distance(Beam.GetPosition(0), ray.point);
        Beam.SetPosition(1, new Vector3(0, 0, dir * 30));
    }
    private void UseLaserAmmo(int LaserAmmoImageNumber)
    {
        FillAmount = LaserAmmoImages[LaserAmmoImageNumber].fillAmount;
        LaserAmmoImages[LaserAmmoImageNumber - 1].fillAmount = FillAmount;
        LaserAmmoImages[LaserAmmoImageNumber].fillAmount = 0;
    }
    private void ShootDir()
    {
        Vector3 lookForward = new Vector3(Cam.transform.forward.x, 0f, Cam.transform.forward.z).normalized;
        SelectPlayer.transform.forward = lookForward;
        firecool = 0f;
    }
    private void WeaponChange()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1) && !isSnipe)
        {
            BulletAmmoUI.GetComponent<CanvasGroup>().alpha = 1f;
            isMashinGun = true;
            LaserAmmoUI.GetComponent<CanvasGroup>().alpha = 0.3f;
            isLaserRifle = false;

        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            BulletAmmoUI.GetComponent<CanvasGroup>().alpha = 0.3f;
            isMashinGun = false;
            LaserAmmoUI.GetComponent<CanvasGroup>().alpha = 1f;
            isLaserRifle = true;
        }
    }
    private void LaserRifleReload()
    {
       /* LaserAmmoImages[LaserAmmo].fillAmount = LaserReloading / Reloadtime;
        if (LaserAmmoImages[0].fillAmount == 1)
        {
            LaserRifieAmmo++;
        }*/
       switch (LaserRifleAmmo)
        {
            case 0:
                LaserUIReload(0);
                break;
            case 1:
                LaserUIReload(1);
                break;
            case 2:
                LaserUIReload(2);
                break;
            default:
                break;
        }

    }
    private void LaserUIReload(int ImageNumber)
    {
        LaserAmmoImages[ImageNumber].fillAmount = LaserReloading / Reloadtime;
        if (LaserAmmoImages[ImageNumber].fillAmount == 1)
        {
            LaserRifleAmmo += 1;
            LaserReloading = 0;
        }
    }

   
    private void BeamWidth()
    {
        float endwidth = (firecool < 1f) ? 1 : 0;
        float beamwidth = 0.5f;
        beamwidth = Mathf.Lerp(beamwidth, endwidth, Time.deltaTime);
        Beam.startWidth = beamwidth;
        Beam.endWidth = beamwidth;
    }
}
