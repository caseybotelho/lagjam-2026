using UnityEngine.Video;
using UnityEngine;

public class OnVideoEnd : MonoBehaviour
{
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
    }

}
