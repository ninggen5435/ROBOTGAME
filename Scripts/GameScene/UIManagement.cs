using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class UIManagement : MonoBehaviour
{
    public GameObject aimUI;
    public GameObject minimapUI;
    public GameObject hPUI;
    public GameObject laserAmmoUI;
    public GameObject bulletAmmoUI;
    public GameObject pauseScreen;
    public PlayerManagement playerManagement;
    public GameObject Died;
    private EnemySpawner enemySpawner;
    public TextMeshProUGUI enemyCountUI;
    public TextMeshProUGUI waveCountUI;
    public bool isMouseLock;
    public bool isPause;
    public Audiomixer audiomixer;
   
    // Start is called before the first frame update
    void Start()
    {
        aimUI.SetActive(true);
        minimapUI.SetActive(true);
        hPUI.SetActive(true);
        laserAmmoUI.SetActive(true);
        bulletAmmoUI.SetActive(true);
        Died.SetActive(false);
        pauseScreen.SetActive(false);
        enemySpawner = GetComponent<EnemySpawner>();
         isMouseLock = true;
    }

    // Update is called once per frame
    void Update()
    {
        MouseCursor();
        EnemyUI();

        if(isPause)
        {
            
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        if (playerManagement.isDie == true)
        {
            aimUI.SetActive(false);
            minimapUI.SetActive(false);
            hPUI.SetActive(false);
            laserAmmoUI.SetActive(false);
            bulletAmmoUI.SetActive(false);
            Died.SetActive(true);
            isMouseLock = false;
        }
        if (Input.GetKeyDown(KeyCode.Escape) && isMouseLock == true)
        {

            pauseScreen.SetActive(true);
            isMouseLock = false;
            isPause = true;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isMouseLock == false)
        {
            pauseScreen.SetActive(false);
            isMouseLock = true;
            isPause = false;

        }
    }
    public void MainMenuBtn()
    {
        SceneManager.LoadScene("Title");
    }
 private void MouseCursor()
    {
        if(isMouseLock == true)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if(isMouseLock == false)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    private void EnemyUI()
    {
        waveCountUI.text = enemySpawner.Wave.ToString() + "/ 3";
        enemyCountUI.text = enemySpawner.EnemyCount.ToString();
    }
}
