using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public int Wave;
    public int EnemyCount;
    public GameObject Enemy1Prefab;
    public GameObject Enemy2Prefab;
    public GameObject Enemy3Prefab;
    private bool isSpawn;
    private int RandomNumber;
    public UIManagement uIManagement;
    public GameObject Clear;
    // Start is called before the first frame update
    void Start()
    {
        Wave = 1;
        uIManagement = GetComponent<UIManagement>();
        isSpawn = true;
        RandomNumber = 0;
        Clear.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
       /* if (EnemyCount == 0)
        {
            Wave++;
            isSpawn = true;
        }*/
        WaveSpawn();
           
    }
    private void WaveSpawn()
    {
        switch (Wave)
        {
            case 1:


                if (isSpawn == true)
                {
                    EnemyCount = 1;
                    SpawnNumber(Enemy1Prefab, 0,1);
                   //SpawnNumber(Enemy2Prefab, 1,2);
                   // SpawnNumber(Enemy3Prefab, 2,5);
                    //  StartCoroutine(Enemy(Enemy1Prefab, 1));
                    //  StartCoroutine(Enemy(Enemy2Prefab, 2));
                    //  StartCoroutine(Enemy(Enemy3Prefab, 3));
                    //  StartCoroutine(Enemy(Enemy3Prefab, 4));
                    //  StartCoroutine(Enemy(Enemy3Prefab, 5));

                    isSpawn = false;
                }

                if (EnemyCount == 0)
                {
                    Wave++;
                    isSpawn = true;
                }
                break;
            case 2:
                if (isSpawn == true)
                {
                    EnemyCount = 2;
                    SpawnNumber(Enemy1Prefab, 0,1);
                    SpawnNumber(Enemy2Prefab,1,2);
                 //   SpawnNumber(Enemy3Prefab,5,8);
                    isSpawn = false;
                }

                if (EnemyCount == 0)
                {
                    Wave++;
                    isSpawn = true;
                }

                break;
                case 3:
               
                if (isSpawn == true)
                {
                    EnemyCount = 3;
                   SpawnNumber(Enemy1Prefab, 0,1);
                   SpawnNumber(Enemy2Prefab,1,2);
                   SpawnNumber(Enemy3Prefab,2,3);
                    isSpawn = false;
                }
                if (EnemyCount == 0)
                {
                    Clear.SetActive(true);
                    uIManagement.aimUI.SetActive(false);
                    uIManagement.isMouseLock = false;
                    uIManagement.isPause = true;
                }
                //for문을 써서 최대치를 정하고 스폰할수 있지 않을까 
                break;
            default:

                break;
        }
    }
    private void SpawnNumber(GameObject EnemyPrefab,int nowSpawn, int SpawnNumber)
    {
        for (int i = nowSpawn; i < SpawnNumber; i++)
        {
            StartCoroutine(Enemy(EnemyPrefab, i));
        }
    }
    IEnumerator Enemy(GameObject EnemyPrefab , float WaitTime)
    {
        yield return new WaitForSeconds(WaitTime);
        EnemySpawn(EnemyPrefab);
    }
    private void EnemySpawn(GameObject EnemyPrefab)
    {
        
            GameObject enemy = Instantiate(EnemyPrefab);
            int spawnpoint = Random.Range(1, 5);
            while (spawnpoint == RandomNumber)
            {
                spawnpoint = Random.Range(1, 5);
            }
            EnemySpawnPosition(enemy, spawnpoint);
            RandomNumber = spawnpoint;
        
    }
    
    private void EnemySpawnPosition(GameObject enemy,int spawnpoint)
    {
        switch (spawnpoint)
        {
            case 1:
                enemy.transform.position = new Vector3(475f, 17f, 475f);
                
                break;
            case 2:
                enemy.transform.position = new Vector3(-475f, 17f, 475f);
                break;
            case 3:
                enemy.transform.position = new Vector3(475f, 17f, -475f);
                break;
            case 4:
                enemy.transform.position = new Vector3(-475f, 17f, -475f);
                break;
            default:
                enemy.transform.position = new Vector3(0f, 17f, 475f);
                break;
        }
    }
}
