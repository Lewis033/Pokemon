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

    public event Action OnContinue;
    public event Action OnNewGame;

    int selected;
    bool hasSave;
    Vector2 titleBasePos;
    Tween titleTween;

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

        UpdateSelection();
    }

    public void Close()
    {
        titleTween?.Kill();
        gameObject.SetActive(false);
    }

    public void HandleUpdate()
    {
        if (hasSave && (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)))
        {
            selected = 1 - selected;
            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Return))
        {
            if (selected == 0) OnContinue?.Invoke();
            else OnNewGame?.Invoke();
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
}