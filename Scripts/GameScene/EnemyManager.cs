using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyManager : MonoBehaviour
{
    public float Hp;
    public float MaxHp;
    public Image Hpbar;
    public Canvas HpCanvas;
    private EnemySpawner enemySpawner;
    // Start is called before the first frame update
    void Awake()
    {
        Hp = MaxHp;
        HpCanvas.enabled = false;
        enemySpawner = GameObject.Find("SceneManager").GetComponent<EnemySpawner>();
    }

    // Update is called once per frame
    void Update()
    {
        Hpbar.fillAmount = (float)Hp / (float)MaxHp;
        if (Hp <= 0)
        {
            Die();
        }
        if(HpCanvas.enabled == false && Hp < MaxHp)
        {
            HpCanvas.enabled = true;
        }
    }
    public void Damage(float Damage)
    {
        Hp -= Damage;
    }
    private void Die()
    {
        GameObject.Find("SceneManager").GetComponent<EnemySpawner>().EnemyCount -= 1;
        Destroy(this.gameObject);
    }
}
