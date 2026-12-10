using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] RectTransform title;
    [SerializeField] List<Text> menuItems;
    [SerializeField] Color highlightedColor = Color.blue;
    [SerializeField] Color normalColor = Color.black;
    [SerializeField] Color disabledColor = new Color(0.6f, 0.6f, 0.6f);
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioClip titleMusic;
    [SerializeField, Range(0f, 1f)] float musicVolume = 0.6f;

    public event Action OnContinue;
    public event Action OnNewGame;
    public event Action OnQuit;

    int selected;
    bool hasSave;
    Vector2 titleBasePos;
    Tween titleTween;
    Tween musicTween;

    void Awake()
    {
        titleBasePos = title.anchoredPosition;
    }

    public void Open(bool hasSave)
    {
        this.hasSave = hasSave;
        selected = hasSave ? 0 : 1;
        gameObject.SetActive(true);

        titleTween?.Kill();
        title.anchoredPosition = titleBasePos;
        titleTween = title.DOAnchorPosY(titleBasePos.y + 10f, 1.2f)
                          .SetEase(Ease.InOutSine)
                          .SetLoops(-1, LoopType.Yoyo);
        PlayMusic();
        UpdateSelection();
    }

    public void Close()
    {
        titleTween?.Kill();
        StopMusicImmediate();
        gameObject.SetActive(false);
    }

    public void HandleUpdate()
    {
        int min = hasSave ? 0 : 1;
        int count = menuItems.Count;

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selected = selected + 1 >= count ? min : selected + 1;
            UpdateSelection();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selected = selected - 1 < min ? count - 1 : selected - 1;
            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Return))
        {
            if (selected == 0) OnContinue?.Invoke();
            else if (selected == 1) OnNewGame?.Invoke();
            else if (selected == 2) OnQuit?.Invoke();
        }
    }

    void UpdateSelection()
    {
        for (int i = 0; i < menuItems.Count; i++)
        {
            if (i == 0 && !hasSave)
                menuItems[i].color = disabledColor;
            else
                menuItems[i].color = (i == selected) ? highlightedColor : normalColor;
        }
    }
    void PlayMusic()
    {
        if (musicSource == null || titleMusic == null) return;
        musicTween?.Kill();
        musicSource.clip = titleMusic;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        if (!musicSource.isPlaying) musicSource.Play();
    }
    public Tween FadeOutMusic(float duration)
    {
        if (musicSource == null || !musicSource.isPlaying) return null;
        musicTween?.Kill();
        musicTween = musicSource.DOFade(0f, duration).OnComplete(() => musicSource.Stop());
        return musicTween;
    }
    void StopMusicImmediate()
    {
        musicTween?.Kill();
        if (musicSource != null) musicSource.Stop();
    }
}