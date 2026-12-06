using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManagement : MonoBehaviour
{
    public float Hp;
    public float MaxHp;
    public float MashinegunBulletCount;
    public float MaxMashinegunBulletCount;
    public Image Hpbar;
    public TextMeshProUGUI bulletCountText;
    public bool isReload;
    public bool isDie;
    

    // Start is called before the first frame update
    void Awake()
    {
        MaxHp = 100f;
        MaxMashinegunBulletCount = 30f;
        Hp = MaxHp;
        MashinegunBulletCount = MaxMashinegunBulletCount;
        isReload = false;
        isDie = false;
      
    }

    // Update is called once per frame
    void Update()
    {
        Hpbar.fillAmount = (float)Hp / (float)MaxHp;
        bulletCountText.text = MashinegunBulletCount.ToString();
       if(Hp <= 0)
        {
            Die();
        }
    }


    public void Reload()
    {
        MashinegunBulletCount = MaxMashinegunBulletCount;
       // CancelInvoke("playerManagement.Reload");
    }
   
    public void Damage(float Damage)
    {
        Hp -= Damage;
    }
    private void Die()
    {
        GameObject.Find("PolyartCharacter").GetComponent<Animator>().Play("Die");
        isDie = true;
        //Destroy(this.gameObject);
    }
}
