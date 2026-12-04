using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public enum BattleState { Start, PlayerAction, PlayerMove, EnemyMove, Busy, PartyScreen, MoveToForget }

public class BattleSystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleHud playerHud;
    [SerializeField] BattleHud enemyHud;
    [SerializeField] BattleDialogBox dialogBox;
    [SerializeField] PartyScreen partyScreen;

    [SerializeField] GameObject pokeballSprite;

    public event Action<bool> OnBattleOver;

    BattleState state;
    int currentAction;
    int currentMove;
    int currentMember;
    int moveToForget = -1;

    PokemonParty playerParty;
    Pokemon wildPokemon;

    public IEnumerator StartBattle()
    {
        yield return dialogBox.TypeDialog(
            $"Un {enemyUnit.Pokemon.Base.PokemonName} sauvage apparait!"
        );

        yield return PlayerActionRoutine();
    }

    public void HandleUpdate()
    {
        if (state == BattleState.PlayerAction)
        {
            HandleActionSelection();
        }
        else if (state == BattleState.PlayerMove)
        {
            HandleMoveSelection();
        }
        else if (state == BattleState.PartyScreen)
        {
            HandlePartySelection();
        }
        else if (state == BattleState.MoveToForget)
        {
            HandleForgetSelection();
        }
    }

    public void SetupBattle(PokemonParty playerParty, Pokemon wildPokemon)
    {
        this.playerParty = playerParty;
        this.wildPokemon = wildPokemon;

        currentAction = 0;
        currentMove = 0;

        playerUnit.Setup(playerParty.GetHealthyPokemon());
        enemyUnit.Setup(wildPokemon);

        playerHud.SetData(playerUnit.Pokemon);
        enemyHud.SetData(enemyUnit.Pokemon);

        partyScreen.Init();

        dialogBox.ClearDialog();
        dialogBox.SetMoveNames(playerUnit.Pokemon.Moves);

        dialogBox.EnableActionSelector(false);
        dialogBox.EnableMoveSelector(false);
        dialogBox.EnableDialogText(true);
    }

    void PlayerAction()
    {
        StartCoroutine(PlayerActionRoutine());
    }

    void OpenPartyScreen()
    {
        state = BattleState.PartyScreen;
        partyScreen.SetPartyData(playerParty.Pokemons);
        partyScreen.gameObject.SetActive(true);
    }

    IEnumerator PlayerActionRoutine()
    {
        state = BattleState.Busy;
        yield return dialogBox.TypeDialog("Choisir une action", false);
        dialogBox.EnableActionSelector(true);
        state = BattleState.PlayerAction;
    }

    void PlayerMove()
    {
        state = BattleState.PlayerMove;
        dialogBox.EnableActionSelector(false);
        dialogBox.EnableDialogText(false);
        dialogBox.EnableMoveSelector(true);
    }

    IEnumerator PerformPlayerMove()
    {
        state = BattleState.Busy;

        Move move = playerUnit.Pokemon.Moves[currentMove];
        move.PP--;

        yield return dialogBox.TypeDialog($"{playerUnit.Pokemon.Base.PokemonName} utilise {move.Base.MoveName}!");

        playerUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);

        enemyUnit.PlayHitAnimation();

        DamageDetails damageDetails = enemyUnit.Pokemon.TakeDamage(move, playerUnit.Pokemon);
        yield return enemyHud.UpdateHP();
        yield return ShowDamageDetails(damageDetails);

        if (damageDetails.Fainted)
        {
            yield return dialogBox.TypeDialog($"{enemyUnit.Pokemon.Base.PokemonName} est KO.");
            enemyUnit.PlayFaintAnimation();
            yield return new WaitForSeconds(2f);

            yield return GainExp(enemyUnit.Pokemon);

            OnBattleOver?.Invoke(true);
        }
        else
        {
            StartCoroutine(EnemyMove());
        }
    }

    IEnumerator EnemyMove()
    {
        state = BattleState.EnemyMove;

        Move move = enemyUnit.Pokemon.GetRandomMove();
        move.PP = Mathf.Max(0, move.PP - 1);

        yield return dialogBox.TypeDialog($"{enemyUnit.Pokemon.Base.PokemonName} utilise {move.Base.MoveName}!");

        enemyUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);

        playerUnit.PlayHitAnimation();

        DamageDetails damageDetails = playerUnit.Pokemon.TakeDamage(move, enemyUnit.Pokemon);
        yield return playerHud.UpdateHP();
        yield return ShowDamageDetails(damageDetails);

        if (damageDetails.Fainted)
        {
            yield return dialogBox.TypeDialog($"{playerUnit.Pokemon.Base.PokemonName} est KO.");
            playerUnit.PlayFaintAnimation();

            yield return new WaitForSeconds(2f);

            Pokemon nextPokemon = playerParty.GetHealthyPokemon();
            if (nextPokemon is not null)
            {
                OpenPartyScreen();
            }
            else
            {
                OnBattleOver?.Invoke(false);
            }
        }
        else
        {
            PlayerAction();
        }
    }

    IEnumerator ShowDamageDetails(DamageDetails damageDetails)
    {
        if (damageDetails.Critical > 1f)
        {
            yield return dialogBox.TypeDialog("C'est un coup critique!");
        }

        if (damageDetails.TypeEffectiveness > 1f)
        {

            yield return dialogBox.TypeDialog("C'est super efficace!");
        }

        else if (damageDetails.TypeEffectiveness < 1f)
        {
            yield return dialogBox.TypeDialog("Ce n'est pas très efficace...");
        }
            
    }

    void HandleActionSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentAction++;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentAction--;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentAction += 2;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentAction -= 2;
        }

        currentAction = Mathf.Clamp(currentAction, 0, 3);

        dialogBox.UpdateActionSelection(currentAction);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentAction == 0)
            {
                // Combat
                PlayerMove();
            }
            else if (currentAction == 1)
            {
                // Sac
                StartCoroutine(ThrowPokeball());
            }
            else if (currentAction == 2)
            {
                // Pokemon
                OpenPartyScreen();
            }
            else if (currentAction == 3)
            {
                // Fuite
                StartCoroutine(RunAway());
            }
        }
    }

    IEnumerator RunAway()
    {
        state = BattleState.Busy;
        dialogBox.EnableActionSelector(false);

        yield return dialogBox.TypeDialog("Vous prenez la fuite!");
        yield return new WaitForSeconds(1f);

        OnBattleOver?.Invoke(false);
    }

    IEnumerator ThrowPokeball()
    {
        state = BattleState.Busy;
        dialogBox.EnableActionSelector(false);

        Pokemon wild = enemyUnit.Pokemon;

        yield return dialogBox.TypeDialog("Vous lancez une Pokéball!");

        Transform parent = enemyUnit.transform.parent;
        GameObject ball = Instantiate(pokeballSprite, parent);
        RectTransform parentRect = (RectTransform)parent;
        float startX = parentRect.rect.xMin - 50f;
        float startY = parent.InverseTransformPoint(playerUnit.transform.position).y;
        ball.transform.localPosition = new Vector3(startX, startY, 0f);

        Vector3 target = enemyUnit.transform.localPosition + new Vector3(0f, 75f, 0f);
        ball.transform.DORotate(new Vector3(0, 0, 360f * 2), 1f, RotateMode.FastBeyond360);
        // (cible, hauteur, nbSauts, durée)
        yield return ball.transform.DOLocalJump(target, 150f, 1, 1f).WaitForCompletion();

        yield return enemyUnit.PlayCaptureAnimation().WaitForCompletion();

        yield return ball.transform
            .DOLocalMoveY(enemyUnit.transform.localPosition.y - 30f, 0.5f)
            .SetEase(Ease.OutBounce)
            .WaitForCompletion();

        int shakes = TryCatch(wild);
        for (int i = 0; i < Mathf.Min(shakes, 3); i++)
        {
            yield return new WaitForSeconds(0.5f);
            yield return ball.transform.DOPunchRotation(new Vector3(0, 0, 10f), 0.8f).WaitForCompletion();
        }

        Image ballImage = ball.GetComponent<Image>();

        if (shakes == 4)
        {
            yield return ballImage.DOColor(Color.grey, 0.3f).WaitForCompletion();
            yield return ballImage.DOFade(0f, 0.5f).WaitForCompletion();
            Destroy(ball);

            bool inParty = playerParty.AddPokemon(wild);
            yield return dialogBox.TypeDialog($"{wild.Base.PokemonName} est capturé!");
            yield return dialogBox.TypeDialog(inParty
                ? $"{wild.Base.PokemonName} rejoint votre équipe!"
                : $"{wild.Base.PokemonName} est envoyé au stockage.");

            OnBattleOver?.Invoke(true);
        }
        else
        {
            yield return ballImage.DOFade(0f, 0.2f).WaitForCompletion();
            Destroy(ball);

            yield return enemyUnit.PlayBreakOutAnimation().WaitForCompletion();
            yield return dialogBox.TypeDialog($"Oh non! {wild.Base.PokemonName} s'est libéré!");
            StartCoroutine(EnemyMove());
        }
    }

    int TryCatch(Pokemon wild)
    {
        float hpRatio = (float)wild.HP / wild.MaxHp;
        float chance = (1f - (2f / 3f) * hpRatio) * (wild.Base.CatchRate / 255f);

        float shakeProb = MathF.Pow(chance, 0.25f);

        int shakes = 0;
        while (shakes < 4 && UnityEngine.Random.value <= shakeProb)
        {
            shakes++;
        }

        return shakes;
    }

    void HandleMoveSelection()
    {
        if(Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentMove++;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentMove--;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentMove += 2;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentMove -= 2;
        }

        currentMove = Mathf.Clamp(currentMove, 0, playerUnit.Pokemon.Moves.Count - 1);

        dialogBox.UpdateMoveSelection(currentMove, playerUnit.Pokemon.Moves[currentMove]);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Move selectedMove = playerUnit.Pokemon.Moves[currentMove];
            if (selectedMove.PP == 0)
                return;

            dialogBox.EnableMoveSelector(false);
            dialogBox.EnableDialogText(true);
            StartCoroutine(PerformPlayerMove());
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            dialogBox.EnableMoveSelector(false);
            dialogBox.EnableDialogText(true);
            PlayerAction();
        }
    }

    void HandleForgetSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) currentMove++;
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) currentMove--;
        else if (Input.GetKeyDown(KeyCode.DownArrow)) currentMove += 2;
        else if (Input.GetKeyDown(KeyCode.UpArrow)) currentMove -= 2;

        currentMove = Mathf.Clamp(currentMove, 0, playerUnit.Pokemon.Moves.Count - 1);
        dialogBox.UpdateMoveSelection(currentMove, playerUnit.Pokemon.Moves[currentMove]);

        if (Input.GetKeyDown(KeyCode.Z))
            moveToForget = currentMove;
        else if (Input.GetKeyDown(KeyCode.X))
            moveToForget = -2;
    }

    void HandlePartySelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentMember++;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentMember--;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentMember += 2;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentMember -= 2;
        }

        currentMember = Mathf.Clamp(currentMember, 0, playerParty.Pokemons.Count - 1);

        partyScreen.UpdateMemberSelection(currentMember);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Pokemon selectedMember = playerParty.Pokemons[currentMember];
            if (selectedMember.HP <= 0)
            {
                partyScreen.SetMessageText("Vous ne pouvez pas envoyer un Pokémon KO");
                return;
            }
            if (selectedMember == playerUnit.Pokemon)
            {
                partyScreen.SetMessageText("Vous ne pouvez pas changer avec le même Pokémon");
                return;
            }

            partyScreen.gameObject.SetActive(false);
            state = BattleState.Busy;
            StartCoroutine(SwitchPokemon(selectedMember));
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            if (playerUnit.Pokemon.HP <= 0)
            {
                partyScreen.SetMessageText("Vous devez choisir un Pokémon pour continuer");
                return;
            }
            partyScreen.gameObject.SetActive(false);
            PlayerAction();
        }
    }
    IEnumerator SwitchPokemon(Pokemon newPokemon)
    {
        dialogBox.EnableActionSelector(false);

        bool wasFainted = playerUnit.Pokemon.HP <= 0;

        if (playerUnit.Pokemon.HP > 0)
        {
            yield return dialogBox.TypeDialog($"{playerUnit.Pokemon.Base.PokemonName}, reviens !");
            playerUnit.PlayFaintAnimation();
            yield return new WaitForSeconds(2f);
        }

        playerUnit.Setup(newPokemon);
        playerHud.SetData(newPokemon);
        dialogBox.SetMoveNames(newPokemon.Moves);

        yield return dialogBox.TypeDialog($"Va ! {newPokemon.Base.PokemonName} !");

        if (wasFainted)
            PlayerAction();
        else
            StartCoroutine(EnemyMove());
    }
    IEnumerator GainExp(Pokemon faintedPokemon)
    {
        Pokemon pokemon = playerUnit.Pokemon;
        string name = pokemon.Base.PokemonName;
        bool leveledUp = false;

        float trainerBonus = 1f; // 1.5f pour un combat de dresseur
        int expGain = Mathf.FloorToInt(faintedPokemon.Base.ExpYield * faintedPokemon.Level * trainerBonus / 7f) * 200; //À enlever

        pokemon.Exp += expGain;
        yield return dialogBox.TypeDialog($"{name} gagne {expGain} points d'expérience!");
        yield return playerHud.SetExpSmooth();

        // gère plusieurs niveaux gagnés d'un coup
        while (pokemon.CheckForLevelUp())
        {
            leveledUp = true;
            playerHud.SetLevel();
            yield return dialogBox.TypeDialog($"{name} monte au niveau {pokemon.Level}!");

            yield return TryLearnMove(pokemon);

            yield return playerHud.SetExpSmooth(true); // la barre repart de 0 et se remplit
        }

        if (leveledUp)
            yield return TryEvolve(pokemon);

        yield return new WaitForSeconds(1f);
    }

    IEnumerator TryEvolve(Pokemon pokemon)
    {
        Evolution evolution = pokemon.CheckForEvolution();
        if (evolution == null)
            yield break;

        string oldName = pokemon.Base.PokemonName;

        yield return dialogBox.TypeDialog($"Quoi ? {oldName} évolue !");
        yield return new WaitForSeconds(1f);

        pokemon.Evolve(evolution);
        playerUnit.Setup(pokemon); //MAJ sprite
        playerHud.SetData(pokemon); //MAJ nom et PV

        yield return dialogBox.TypeDialog($"{oldName} a évolué en {pokemon.Base.PokemonName} !");
        yield return TryLearnMove(pokemon);
    }

    IEnumerator TryLearnMove(Pokemon pokemon)
    {
        LearnableMove newMove = pokemon.GetLearnableMoveAtCurrLevel();
        if (newMove == null || pokemon.KnowsMove(newMove.Base))
        {
            yield break;
        }

        string name = pokemon.Base.PokemonName;

        if (pokemon.Moves.Count < 4)
        {
            pokemon.LearnMove(newMove);
            dialogBox.SetMoveNames(pokemon.Moves);
            yield return dialogBox.TypeDialog($"{name} apprend {newMove.Base.MoveName}!");
        }
        else
        {
            yield return dialogBox.TypeDialog($"{name} veut apprendre {newMove.Base.MoveName}.");
            yield return dialogBox.TypeDialog("Mais il connaît déjà 4 capacités.");
            yield return dialogBox.TypeDialog("Oublier une capacité pour la remplacer ?", false);

            bool wantsToForget = false;
            yield return dialogBox.AskYesNo(result => wantsToForget = result);

            if (wantsToForget)
            {
                currentMove = 0;
                moveToForget = -1;

                dialogBox.SetMoveNames(pokemon.Moves);
                dialogBox.EnableDialogText(false);
                dialogBox.EnableMoveSelector(true);
                state = BattleState.MoveToForget;

                yield return new WaitUntil(() => moveToForget != -1);

                dialogBox.EnableMoveSelector(false);
                dialogBox.EnableDialogText(true);
                state = BattleState.Busy;
            }
            else
            {
                moveToForget = -2;
            }

            if (moveToForget == -2)
            {
                yield return dialogBox.TypeDialog($"{name} n'a pas appris {newMove.Base.MoveName}.");
            }
            else
            {
                string oldName = pokemon.Moves[moveToForget].Base.MoveName;
                pokemon.Moves[moveToForget] = new Move(newMove.Base);
                dialogBox.SetMoveNames(pokemon.Moves);

                yield return dialogBox.TypeDialog($"{name} oublie {oldName}...");
                yield return dialogBox.TypeDialog($"... et apprend {newMove.Base.MoveName}!");
            }
        }
    }
}
