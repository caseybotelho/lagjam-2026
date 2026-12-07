using System;
using UnityEngine.Video;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OnVideoEndIntro : MonoBehaviour
{
    /* 
    VideoPlayer video;
    [SerializeField] public GameObject videoSystem;

    private void Start()
    {
        video = GetComponent<VideoPlayer>();
        video.loopPointReached += HideVideo;
    }
    private void HideVideo(VideoPlayer vp)
    {
        video.Stop();
        video.gameObject.SetActive(false);
        videoSystem.SetActive(false);
        SceneManager.LoadScene("Act 1");
    }
    */
    private void Awake()
    {
        SceneManager.LoadScene("Act 1");
    }


}
