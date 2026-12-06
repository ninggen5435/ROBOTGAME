using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player; // 바라볼 플레이어 오브젝트입니다.
    public float xmove = 0;  // X축 누적 이동량
    public float ymove = 0;  // Y축 누적 이동량
    public Vector3 distance;
    public LayerMask CamMask;
    private Vector3 dir;
    private PlayerManagement playerManagement;
  
    public float rotateSpeed = 50.0f;
    // Start is called before the first frame update
    void Start()
    {
        playerManagement = GameObject.Find("Player").GetComponent<PlayerManagement>();
    }
    // Update is called once per frame
    void Update()
    {
        dir = (this.transform.position - player.transform.position);
        if (playerManagement.isDie == false)
        {
            xmove += Input.GetAxis("Mouse X") * Time.deltaTime * rotateSpeed; // 마우스의 좌우 이동량을 xmove 에 누적합니다.
            ymove -= Input.GetAxis("Mouse Y") * Time.deltaTime * rotateSpeed; // 마우스의 상하 이동량을 ymove 에 누적합니다.
            if (player == null)
            {
                player = null;
            }
        }
        else if (playerManagement.isDie == true)
        {
            this.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            this.transform.position = new Vector3(player.transform.position.x, 50f, player.transform.position.z);
        }
    }
    private void LateUpdate()
    {
        if (playerManagement.isDie == false)
        {
            ymove = Mathf.Clamp(ymove, -30f, 30f);
            transform.rotation = Quaternion.Euler(ymove, xmove, 0); // 이동량에 따라 카메라의 바라보는 방향을 조정합니다.
            Vector3 reverseDistance = distance; // 카메라가 바라보는 앞방향은 Z 축입니다. 이동량에 따른 Z 축방향의 벡터를 구합니다.
            if (player != null)
            {
                transform.position = player.transform.position - transform.rotation * reverseDistance;// 플레이어의 위치에서 카메라가 바라보는 방향에 벡터값을 적용한 상대 좌표를 차감합니다.
                
            
            }
        }
    }
}
