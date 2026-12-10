using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    FreeRoam,
    Battle,
    PC,
    Dialog,
    Menu,
    Title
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
    [SerializeField] TitleScreen titleScreen;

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

        pauseMenu.OnSaveRequested += RequestSave;
        titleScreen.OnContinue += ContinueGame;
        titleScreen.OnNewGame += NewGame;

        state = GameState.Title;
        titleScreen.Open(SaveSystem.HasSave());

        pauseMenu.OnQuitRequested += QuitToTitle;
        titleScreen.OnQuit += QuitGame;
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

    IEnumerator StartGameSequence(SaveData data)
    {
        state = GameState.Dialog;
        titleScreen.FadeOutMusic(1f);
        yield return fadeController.Fade(1f);

        titleScreen.Close();
        if (data != null)
            ApplySaveData(data);

        yield return fadeController.Fade(0f);
        state = GameState.FreeRoam;
    }

    IEnumerator SaveSequence()
    {
        DialogManager dm = DialogManager.Instance;
        dm.Open();                             

        yield return dm.Say("Voulez-vous sauvegarder la partie ?", false);

        bool yes = false;
        yield return dm.AskYesNo(r => yes = r);

        if (yes)
        {
            bool ok = true;
            try { SaveSystem.Save(BuildSaveData()); }
            catch (System.Exception e) { Debug.LogError(e); ok = false; }

            yield return dm.Say(ok ? "Partie sauvegardée !" : "La sauvegarde a échoué...");
        }

        dm.Close();
    }
    IEnumerator QuitToTitleSequence()
    {
        state = GameState.Dialog;
        yield return fadeController.Fade(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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

        else if (state == GameState.Title)
        {
            titleScreen.HandleUpdate();
        }
    }

    private void OnDestroy()
    {
        playerController.OnEncountered -= StartBattle;
        battleSystem.OnBattleOver -= EndBattle;
        PCTerminal.OnPCOpened -= OpenPC;
        pauseMenu.OnClosed -= ClosePauseMenu;
        pcScreen.OnClosed -= ClosePC;
        pauseMenu.OnSaveRequested -= RequestSave;
        titleScreen.OnContinue -= ContinueGame;
        titleScreen.OnNewGame -= NewGame;
        pauseMenu.OnQuitRequested -= QuitToTitle;
        titleScreen.OnQuit -= QuitGame;
        if (DialogManager.Instance != null)
        {
            DialogManager.Instance.OnShowDialog -= OpenDialog;
            DialogManager.Instance.OnCloseDialog -= CloseDialog;
        }
    }

    SaveData BuildSaveData()
    {
        SaveData data = new SaveData
        {
            playerPosition = playerController.transform.position,
            facing = playerController.FacingDir
        };

        foreach (Pokemon p in playerParty.Pokemons) data.party.Add(p.GetSaveData());
        foreach (Pokemon p in playerParty.Storage) data.storage.Add(p.GetSaveData());

        return data;
    }

    void ApplySaveData(SaveData data)
    {
        List<Pokemon> party = LoadPokemonList(data.party);
        if (party.Count == 0)
        {
            Debug.LogWarning("Sauvegarde sans Pokémon valide : nouvelle partie.");
            return;
        }
        playerParty.Restore(party, LoadPokemonList(data.storage));

        playerController.StopMoving();
        Vector3 pos = playerController.transform.position;
        playerController.transform.position = new Vector3(data.playerPosition.x, data.playerPosition.y, pos.z);
        playerController.SetFacing(data.facing);
    }

    List<Pokemon> LoadPokemonList(List<PokemonSaveData> list)
    {
        List<Pokemon> result = new List<Pokemon>();
        foreach (PokemonSaveData d in list)
        {
            Pokemon p = Pokemon.FromSaveData(d);
            if (p != null) result.Add(p);
        }
        return result;
    }

    void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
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

    void ContinueGame()
    {
        StartCoroutine(StartGameSequence(SaveSystem.Load()));
    }

    void NewGame()
    {
        StartCoroutine(StartGameSequence(null));
    }

    void RequestSave()
    {
        StartCoroutine(SaveSequence());
    }

    void QuitToTitle()
    {
        StartCoroutine(QuitToTitleSequence());
    }


}
