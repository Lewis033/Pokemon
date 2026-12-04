using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] List<Text> menuItems;
    [SerializeField] Color highlightedColor;
    [SerializeField] Color normalColor = Color.black;

    public event Action OnClosed;

    int selected;

    public void Open()
    {
        selected = 0;
        gameObject.SetActive(true);
        UpdateSelection();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        OnClosed?.Invoke();
    }

    public void HandleUpdate()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
            selected = (selected + 1) % menuItems.Count;
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            selected = (selected - 1 + menuItems.Count) % menuItems.Count;

        UpdateSelection();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (selected == 0) //Pokémon
            {
                
            }
            if (selected == 1) //Sauvegarder
            {

            }
            if (selected == 2) // Quitter
            {
                Close();
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    void UpdateSelection()
    {
        for (int i = 0; i < menuItems.Count; i++)
            menuItems[i].color = (i == selected) ? highlightedColor : normalColor;
    }
}