using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnipeCameraController : MonoBehaviour
{
    public GameObject player;
    private PlayerManagement playerManagement;
    private float xRotate, yRotate, xRotateMove, yRotateMove;
    public float rotateSpeed = 50.0f;
    // Start is called before the first frame update
    void Start()
    {
        playerManagement = GameObject.Find("Player").GetComponent<PlayerManagement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerManagement.isDie == false)
        {
            xRotateMove = -Input.GetAxis("Mouse Y") * Time.deltaTime * rotateSpeed;
            yRotateMove = Input.GetAxis("Mouse X") * Time.deltaTime * rotateSpeed;

            yRotate = transform.eulerAngles.y + yRotateMove;

            xRotate = xRotate + xRotateMove;
            if (player == null)
            {
                player = null;
            }
            xRotate = Mathf.Clamp(xRotate, -30f, 30f); 
        }
    }
    private void LateUpdate()
    {
        transform.eulerAngles = new Vector3(xRotate, yRotate, 0);
    }
}
