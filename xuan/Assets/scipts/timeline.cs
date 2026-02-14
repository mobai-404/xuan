using UnityEngine;
using UnityEngine.Playables;

public class TimelineController : MonoBehaviour
{
    public PlayableDirector director;
    public bool isPlaying;

    void Awake()
    {
        director = GetComponent<PlayableDirector>();
        director.stopped += OnTimelineFinished;
    }

    // 主动播放
    public void Play()
    {
        if (isPlaying) return;
        isPlaying = true;
        director.Play();
    }

    // 暂停
    public void Pause()
    {
        director.Pause();
    }

    // 继续
    public void Resume()
    {
        director.Resume();
    }

    // 跳过（直接结束）
    public void Skip()
    {
        if (!isPlaying) return;
        director.Stop();
        isPlaying = false;
    }

    // 播放完成回调
    void OnTimelineFinished(PlayableDirector pd)
    {
        isPlaying = false;
        Debug.Log("过场播放完毕");
        // 这里写后续逻辑：加载场景、恢复玩家控制、激活UI等
    }
}