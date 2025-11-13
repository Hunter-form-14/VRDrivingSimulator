using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CarCollisionManager : MonoBehaviour
{
    [SerializeField] AudioClip crashSound;
    [SerializeField] AudioClip trapSound;
    [SerializeField] AudioSource audioSource1;
    [SerializeField] AudioSource audioSource2;
    [SerializeField] CarAromaManager carAromaManager;
    [SerializeField] GameObject sceneEnderObj;
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] CapsuleCollider sceneEnderCollider;

    Rigidbody rb;
    string[] scene = { "Forest", "Ocean", "Universe" };
    int count = 0;

    void Start()
    {
        DontDestroyOnLoad(this);
        DontDestroyOnLoad(sceneEnderObj);

        videoPlayer.loopPointReached += LoopPointReached;

        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision other)
    {
        audioSource1.PlayOneShot(crashSound);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("AromaTrap1") || other.CompareTag("AromaTrap2") || other.CompareTag("AromaTrap3"))
        {
            audioSource2.PlayOneShot(trapSound);
            carAromaManager.AromaSpread(other);
        }
        if (other.gameObject == sceneEnderObj)
        {
            count++;
            videoPlayer.Play();
            SceneManager.LoadSceneAsync(scene[count]);
        }
    }

    public void LoopPointReached(VideoPlayer vp)
    {
        videoPlayer.enabled = false;
        rb.velocity = Vector3.zero;
        if (count == 1)
        {
            sceneEnderObj.transform.position = new Vector3(12f, 15f, 5f);
            sceneEnderCollider.radius = 5;
            transform.position = new Vector3(0f, 15f, 10f);
            transform.eulerAngles = new Vector3(0f, 180f, 0f);
            videoPlayer.playbackSpeed = 3;
        }
        else if (count == 2)
        {
            transform.position = new Vector3(0f, 0f, 0f);
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            rb.isKinematic = true;
        }
        videoPlayer.enabled = true;
    }
}
