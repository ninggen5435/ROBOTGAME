using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public Animator animator;
    private PlayerController playerController;
    public BoxCollider boxCollider;
   // private bool isJump;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        boxCollider = GetComponent<BoxCollider>();
      //  isJump = false;
    }

    // Update is called once per frame
  /*  void Update()
    {
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            if (Input.GetAxis("Vertical") > 0)
            {
                animator.SetFloat("FrontMove", 1);
            }
            if (Input.GetAxis("Vertical") < 0)
            {
                animator.SetFloat("BackMove", 1);
            }
            if (Input.GetAxis("Horizontal") < 0)
            {
                animator.SetFloat("LeftMove", 1);
            }
            if (Input.GetAxis("Horizontal") > 0)
            {
                animator.SetFloat("RightMove", 1);
            }
           
        }
        else
        {
            animator.SetFloat("LeftMove", 0);
            animator.SetFloat("RightMove", 0);
            animator.SetFloat("BackMove", 0);
            animator.SetFloat("FrontMove", 0);
        }
      
      /*  if (playerController.SelectPlayer.isGrounded)
        {
            if (playerController.isJumpButton == false && Input.GetButton("Jump") && playerController.Jumpcool > 1.5f)
            {
                animator.Play("Jump");
                boxCollider.center = new Vector3(0f, 1.7f, 0f);
            }
            else
            {
               
                boxCollider.center = new Vector3(0f, 1.0f, 0f);
            }
            if (Input.GetMouseButton(0)) // 슈팅 애니메이션 나중에 따로 클래스 빼서 스위치문을 쓰면 될거 같다. 1이면 머신건 2면 바주카
            {
                animator.Play("Shoot_Autoshot_AR");
            }
        }
        
        
    }
    private void MoveAnime()
    {
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            if (Input.GetAxis("Vertical") > 0)
            {
                animator.SetFloat("FrontMove", 1);
            }
            if (Input.GetAxis("Vertical") < 0)
            {
                animator.SetFloat("BackMove", 1);
            }
            if (Input.GetAxis("Horizontal") < 0)
            {
                animator.SetFloat("LeftMove", 1);
            }
            if (Input.GetAxis("Horizontal") > 0)
            {
                animator.SetFloat("RightMove", 1);
            }

        }
    }*/
}
