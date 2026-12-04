using UnityEngine;
using System.Collections;

public enum GameState
{
    FreeRoam,
    Battle,
    PC,
    Dialog,
    Menu
}

public class GameController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] Camera worldCamera;
    [SerializeField] PokemonParty playerParty;
    [SerializeField] MapArea mapArea;
    [SerializeField] PCScreen pcScreen;
    [SerializeField] PauseMenu pauseMenu;
    [SerializeField] Transform defeatSpawn;
    [SerializeField] NPCHealer mother;
    [SerializeField] FadeController fadeController;

    GameState state;

    private void Start()
    {
        playerController.OnEncountered += StartBattle;
        battleSystem.OnBattleOver += EndBattle;
        PCTerminal.OnPCOpened += OpenPC;
        pauseMenu.OnClosed += ClosePauseMenu;
        pcScreen.OnClosed += ClosePC;
        DialogManager.Instance.OnShowDialog += OpenDialog;
        DialogManager.Instance.OnCloseDialog += CloseDialog;
    }

    void StartBattle()
    {
        StartCoroutine(StartBattleSequence());
    }

    IEnumerator StartBattleSequence()
    {
        state = GameState.Dialog;

        yield return fadeController.Fade(1f);

        battleSystem.gameObject.SetActive(true);
        worldCamera.gameObject.SetActive(false);

        Pokemon wildPokemon = mapArea.GetRandomWildPokemon();

        battleSystem.SetupBattle(playerParty, wildPokemon);

        yield return fadeController.Fade(0f);

        yield return battleSystem.StartBattle();

        state = GameState.Battle;
    }

    void EndBattle(bool won)
    {
        StartCoroutine(EndBattleSequence(won));
    }

    IEnumerator EndBattleSequence(bool won)
    {
        state = GameState.Dialog;

        yield return fadeController.Fade(1f);

        battleSystem.gameObject.SetActive(false);
        worldCamera.gameObject.SetActive(true);

        bool teamDefeated = !won && playerParty.GetHealthyPokemon() == null;

        if (teamDefeated)
        {
            playerController.transform.position = defeatSpawn.position;
            playerController.FaceUp();
        }

        yield return fadeController.Fade(0f);

        if (teamDefeated)
        {
            mother.HealAfterDefeat();
        }
        else
        {
            state = GameState.FreeRoam;
        }
    }

    private void Update()
    {
        if (state == GameState.FreeRoam)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OpenPauseMenu();
                return;
            }
            playerController.HandleUpdate();
        }

        else if (state == GameState.Battle)
        {
            battleSystem.HandleUpdate();
        }

        else if (state == GameState.PC)
        {
            pcScreen.HandleUpdate();
        }

        else if (state == GameState.Menu)
        {
            pauseMenu.HandleUpdate();
        }
    }

    private void OnDestroy()
    {
        playerController.OnEncountered -= StartBattle;
        battleSystem.OnBattleOver -= EndBattle;
        PCTerminal.OnPCOpened -= OpenPC;
        pauseMenu.OnClosed -= ClosePauseMenu;
        pcScreen.OnClosed -= ClosePC;
        if (DialogManager.Instance != null)
        {
            DialogManager.Instance.OnShowDialog -= OpenDialog;
            DialogManager.Instance.OnCloseDialog -= CloseDialog;
        }
    }

    void OpenPC()
    {
        state = GameState.PC;
        pcScreen.Open(playerParty);
    }

    void ClosePC()
    {
        state = GameState.FreeRoam;
    }

    void OpenDialog()
    {
        state = GameState.Dialog;
    }

    void CloseDialog()
    {
        if (state == GameState.Dialog)
            state = GameState.FreeRoam;
    }

    public void BeginTransition()
    {
        state = GameState.Dialog;
    }

    public void EndTransition()
    {
        state = GameState.FreeRoam;
    }
    void OpenPauseMenu()
    {
        state = GameState.Menu;
        pauseMenu.Open(playerParty);
    }
    void ClosePauseMenu()
    {
        state = GameState.FreeRoam;
    }
}
