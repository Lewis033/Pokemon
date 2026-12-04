using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartyScreen : MonoBehaviour
{
    [SerializeField] Text messageText;

    PartyMemberUI[] memberSlots;
    List<Pokemon> pokemons;

    public void Init()
    {
        memberSlots = GetComponentsInChildren<PartyMemberUI>(true);
    }

    public void SetPartyData(List<Pokemon> pokemons)
    {
        this.pokemons = pokemons;

        for (int i = 0; i < memberSlots.Length; i++)
        {
            if (i < pokemons.Count)
            {
                memberSlots[i].gameObject.SetActive(true);
                memberSlots[i].SetData(pokemons[i]);
            }
            else
            {
                memberSlots[i].gameObject.SetActive(false);
            }
        }

        messageText.text = "Choisissez votre Pokémon";

    }
    public void UpdateMemberSelection(int selectedMember, int swapSource = -1)
    {
        for (int i = 0; i < pokemons.Count; i++)
        {
            memberSlots[i].SetSelected(i == selectedMember, i == swapSource);
        }
    }

    public void SetMessageText(string message)
    {
        messageText.text = message;
    }
}
