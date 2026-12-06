using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : MonoBehaviour
{
    float Hp = 5;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Hp<0)
        {
            Destroy(this.gameObject);
        }
    }

    public void Damage(int Damage)
    {
        Hp -= Damage;
    }
}
