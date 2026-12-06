using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapController : MonoBehaviour
{
    
    public Transform Player;
    public Transform Cam;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = new Vector3(Player.position.x, 200f, Player.position.z);
        this.transform.rotation = Quaternion.Euler(90f, 0f, -(Player.rotation.y * 120));
    }
}
