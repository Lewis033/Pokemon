using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    enum MenuState { Main, Party }

    [SerializeField] List<Text> menuItems;
    [SerializeField] Color highlightedColor;
    [SerializeField] Color normalColor = Color.black;

    [SerializeField] PartyScreen partyScreen;

    public event Action OnClosed;

    public event Action OnSaveRequested;
    public event Action OnQuitRequested;

    int selected;

    MenuState state;
    PokemonParty party;
    int currentMember;
    int swapSource = -1;

    public void Open(PokemonParty party)
    {
        this.party = party;
        selected = 0;
        state = MenuState.Main;
        partyScreen.gameObject.SetActive(false);
        gameObject.SetActive(true);
        UpdateSelection();
    }

    private void Awake()
    {
        partyScreen.Init();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        OnClosed?.Invoke();
    }

    public void HandleUpdate()
    {
        if (state == MenuState.Main)
            HandleMainUpdate();
        else if (state == MenuState.Party)
            HandlePartyUpdate();
    }

    public void HandleMainUpdate()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
            selected = (selected + 1) % menuItems.Count;
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            selected = (selected - 1 + menuItems.Count) % menuItems.Count;

        UpdateSelection();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (selected == 0) // Résumer
            {
                Close();
                return;
            }
            if (selected == 1) //Pokémon
            {
                OpenParty();
            }
            if (selected == 2) //Sauvegarder
            {
                gameObject.SetActive(false);
                OnSaveRequested?.Invoke();
                return;
            }
            if (selected == 3) // Quitter
            {
                gameObject.SetActive(false);
                OnQuitRequested?.Invoke();
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    void HandlePartyUpdate()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) currentMember++;
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) currentMember--;
        else if (Input.GetKeyDown(KeyCode.DownArrow)) currentMember += 2;
        else if (Input.GetKeyDown(KeyCode.UpArrow)) currentMember -= 2;

        currentMember = Mathf.Clamp(currentMember, 0, party.Pokemons.Count - 1);

        partyScreen.UpdateMemberSelection(currentMember, swapSource);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (swapSource == -1)
            {
                swapSource = currentMember;
                partyScreen.SetMessageText("Avec quel Pokémon échanger ?");
            }
            else
            {
                party.SwapPokemon(swapSource, currentMember);
                swapSource = -1;
                partyScreen.SetPartyData(party.Pokemons);
                partyScreen.SetMessageText("Choisissez un Pokémon à déplacer");
            }
        }
        else if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (swapSource != -1)
            {
                swapSource = -1;
                partyScreen.SetMessageText("Choisissez un Pokémon à déplacer");
            }
            else
            {
                partyScreen.gameObject.SetActive(false);
                state = MenuState.Main;
            }
        }
    }

    void UpdateSelection()
    {
        for (int i = 0; i < menuItems.Count; i++)
            menuItems[i].color = (i == selected) ? highlightedColor : normalColor;
    }

    void OpenParty()
    {
        state = MenuState.Party;
        currentMember = 0;
        swapSource = -1;
        partyScreen.SetPartyData(party.Pokemons);
        partyScreen.SetMessageText("Choisissez un Pokémon à déplacer");
        partyScreen.gameObject.SetActive(true);
    }
}