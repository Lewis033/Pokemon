using System.Collections;
using UnityEngine;

public class NPCHealer : MonoBehaviour, IInteractable
{
    [SerializeField] PokemonParty party;

    bool isTalking;

    public void Interact(PlayerController player)
    {
        if (!isTalking)
            StartCoroutine(Talk());
    }

    IEnumerator Talk()
    {
        isTalking = true;
        DialogManager dm = DialogManager.Instance;
        dm.Open();

        yield return dm.Say("Te revoilà ! Tu as l'air fatigué.");
        yield return dm.Say("Veux-tu que je soigne tes Pokémon ?", false);

        bool wantsHeal = false;
        yield return dm.AskYesNo(result => wantsHeal = result);

        if (wantsHeal)
        {
            foreach (Pokemon p in party.Pokemons)
            {
                p.Heal();
                foreach (Move m in p.Moves)
                    m.PP = m.Base.PP;
            }

            yield return dm.Say("Voilà, tes Pokémon sont en pleine forme !");
        }
        else
        {
            yield return dm.Say("D'accord. Reviens me voir si tu changes d'avis !");
        }

        dm.Close();
        isTalking = false;
    }
}