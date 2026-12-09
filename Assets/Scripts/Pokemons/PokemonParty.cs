using System.Collections.Generic;
using UnityEngine;

public class PokemonParty : MonoBehaviour
{
    [SerializeField] List<PokemonData> initialPokemons;

    public List<Pokemon> Pokemons { get; private set; }

    public List<Pokemon> Storage { get; private set; } = new List<Pokemon>();

    void Start()
    {
        Pokemons = new List<Pokemon>();
        foreach (PokemonData pData in initialPokemons)
        {
            Pokemons.Add(new Pokemon(pData.pokemonBase, pData.level));
        }
    }

    public Pokemon GetHealthyPokemon()
    {
        return Pokemons.Find(p => p.HP > 0);
    }

    public bool AddPokemon(Pokemon newPokemon)
    {
        if (Pokemons.Count < 6)
        {
            Pokemons.Add(newPokemon);
            Debug.Log($"{newPokemon.Base.PokemonName} a été ajouté à l'équipe !");
            return true;
        }
        else
        {
            Storage.Add(newPokemon);
            Debug.Log($"L'équipe est pleine : {newPokemon.Base.PokemonName} va au stockage ({Storage.Count})");
            return false;
        }
    }

    public bool DepositPokemon(int partyIndex)
    {
        if (Pokemons.Count <= 1) return false;

        Pokemon p = Pokemons[partyIndex];
        Pokemons.RemoveAt(partyIndex);
        Storage.Add(p);
        return true;
    }

    public bool WithdrawPokemon(int storageIndex)
    {
        if (Pokemons.Count >= 6) return false;

        Pokemon p = Storage[storageIndex];
        Storage.RemoveAt(storageIndex);
        Pokemons.Add(p);
        return true;
    }

    public void SwapPokemon(int a, int b)                                                                           
    {                                                                                                               
        if (a == b) return;                                                                                         
        (Pokemons[a], Pokemons[b]) = (Pokemons[b], Pokemons[a]);                                                    
    }

    public void Restore(List<Pokemon> party, List<Pokemon> storage)
    {
        Pokemons = party;
        Storage = storage;
    }
}

[System.Serializable]
public class PokemonData
{
    public PokemonBase pokemonBase;
    public int level;
}