using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public GameObject nomalCam; // 제어할 캐릭터 컨트롤러
    public GameObject snipeCam;
    public CharacterController SelectPlayer; // 제어할 캐릭터 컨트롤러
    public float Speed;  // 이동속도
    public float JumpPow;
    private float Gravity; // 중력   
    private Vector3 Movedir; // 캐릭터의 움직이는 방향.
    public bool isJumpButton;  //  최종 점프 버튼 눌림 상태
    private PlayerController playerController;
    public bool isGoround;
    public float Jumpcool; // 점프 쿨타임
    Vector3 offset; // 방향 조절
    public Animator animator;
    public BoxCollider boxCollider;
    public PlayerManagement playerManagement;
    public Audiomixer audiomixer;

    // Start is called before the first frame update
    void Start()
    {
        Speed = 50.0f;
        Gravity = 9.8f;
        Movedir = Vector3.zero;
        JumpPow = 80.0f;
        isJumpButton = false;
        Jumpcool = 1.5f;
        playerController = GetComponent<PlayerController>();
        animator = GameObject.Find("PolyartCharacter").GetComponent<Animator>();
        boxCollider = GameObject.Find("PolyartCharacter").GetComponent<BoxCollider>();
        audiomixer = GetComponent<Audiomixer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerManagement.isDie == false)
        {
            Jumpcool += Time.deltaTime;
            if (Jumpcool > 1.5f)
            {
                Jumpcool = 1.5f;
            }
            Mathf.Clamp(boxCollider.center.y, 1.0f, 1.7f);
            if (SelectPlayer == null) 
                return;

            if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            {
                MoveAnime();
                audiomixer.AudioSet("Move");
                /* if (playerController.target != null) // 타겟 방향으로 고정
                 {
                     offset = -(playerController.crosshair.transform.forward);
                 }
                 else
                 {
                     offset = Cam.transform.forward;
                 }*/
                if (nomalCam.GetComponent<Camera>().enabled == true)
                {
                    offset = nomalCam.transform.forward;
                 
                }
                else if(snipeCam.GetComponent<Camera>().enabled == true)
                {
                    offset = snipeCam.transform.forward;
                }
                offset.y = 0;
                transform.LookAt(SelectPlayer.transform.position + offset);

            }
            else
            {
               animator.SetFloat("LeftMove", 0);
               animator.SetFloat("RightMove", 0);
                animator.SetFloat("BackMove", 0);
               animator.SetFloat("FrontMove", 0);
               animator.SetTrigger("Stop");
            }
            // 캐릭터가 바닥에 붙어 있는 경우만 작동
            if (SelectPlayer.isGrounded)
            {
                Movedir = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));  // 키보드에 따른 X, Z 축 이동방향을 새로 결정
                Movedir = SelectPlayer.transform.TransformDirection(Movedir);   // 오브젝트가 바라보는 앞방향으로 이동방향을 돌려서 조정
                Movedir *= Speed;
                isGoround = true;
                isJumpButton = false;
                Jump();
                if (playerController.isMashinGun)
                {
                    MashinGunReload();
                }
            }
            // 캐릭터가 바닥에 붙어 있지 않다면
            else
            {
                Movedir.y -= Gravity * 20 * Time.deltaTime;//아래쪽으로 하강   
            }


            // 실제 캐릭터의 이동 계산
            SelectPlayer.Move(Movedir * Time.deltaTime);
        }
       
    }
    private void MoveAnime() // 움직이는 애니메이션 재생
    {

        if (Input.GetAxis("Vertical") > 0)
        {
           animator.SetFloat("FrontMove", 1);
        }
        else if (Input.GetAxis("Vertical") < 0)
        {
           animator.SetFloat("BackMove", 1);
        }
        else if (Input.GetAxis("Horizontal") < 0)
        {
          animator.SetFloat("LeftMove", 1);
        }
        else if (Input.GetAxis("Horizontal") > 0)
        {
           animator.SetFloat("RightMove", 1);
        }

    }
    private void Jump() // 점프 인스턴스
    {
        // 스페이스 버튼에 따른 점프 : 최종 점프버튼이 눌려있지 않았던 경우만 작동
        if (isJumpButton == false && Input.GetButton("Jump") && Jumpcool == 1.5f && playerManagement.isReload == false)
        {
            isJumpButton = true;
            isGoround = false;
            Movedir.y = JumpPow;
         animator.Play("Jump");
            boxCollider.center = new Vector3(0f, 1.7f, 0f);
            Jumpcool = 0f;
        }
        else
        {
           boxCollider.center = new Vector3(0f, 1.0f, 0f);
        }
    }
    private void MashinGunReload()
    {
        if(Input.GetKeyDown(KeyCode.R) && playerManagement.MashinegunBulletCount < playerManagement.MaxMashinegunBulletCount && playerManagement.isReload == false)
        {
            StartCoroutine(Reloading());
        }
    }
    IEnumerator Reloading()
    {
        playerManagement.isReload = true;
       animator.Play("Reload");
        yield return new WaitForSeconds(2.5f);
        playerManagement.Reload();
        playerManagement.isReload = false;
    }
    public void Die()
    {
        animator.Play("Die");
    }
}

