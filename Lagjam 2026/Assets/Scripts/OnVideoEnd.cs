using System;
using UnityEditor.Rendering;
using UnityEngine.Video;
using UnityEngine;

public class OnVideoEnd : MonoBehaviour
{
    VideoPlayer video;
    private void Start()
    {
        video = GetComponent<VideoPlayer>();
        video.loopPointReached += HideVideo;
    }
    private void HideVideo(VideoPlayer vp)
    {
        video.Stop();
    }

}
