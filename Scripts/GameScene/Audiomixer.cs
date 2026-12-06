using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
public class Audiomixer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioSource moveAudioSource;
    public AudioClip audioJump;
    public AudioClip audioMove;
    public AudioClip audioAttackMachingun;
    public AudioClip audioAttackBeam;
    public AudioMixer audioMixer;
    public UIManagement uIManagement;
    [Range(-80, 0)]
    public float master = 0;

    [Range(-80, 0)]
    public float bgm = 0;

    [Range(-80, 0)]
    public float se = 0;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        moveAudioSource = GameObject.Find("MoveAudio").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(uIManagement.isPause)
        {
            AudioPause();
            return;
        }
        Mixer();
    }
    public void Mixer()
    {
        audioMixer.SetFloat("master", master);
        audioMixer.SetFloat("bgm", bgm);
        audioMixer.SetFloat("se", se);
    }
    public void AudioSet(string Action)
    {
        switch(Action)
        {
            case "Jump" :
                audioSource.clip = audioJump;
                break;
            case "Move":
                moveAudioSource.clip = audioMove;
                if (!moveAudioSource.isPlaying)
                {
                    moveAudioSource.Play();
                }
                break;
            case "AttackMachingun" :
                audioSource.clip = audioAttackMachingun;
                break;
            case "AttackBeam":
                audioSource.clip = audioAttackBeam;
                break;
        }
        if (Action != "Move")
        {
            audioSource.Play();
        }

    }

    public void AudioPause()
    {
        audioSource.Pause();
        moveAudioSource.Pause();
    }
}
