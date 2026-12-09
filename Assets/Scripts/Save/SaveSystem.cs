using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    static string TempPath => SavePath + ".tmp";

    static Dictionary<string, PokemonBase> pokemonDb;
    static Dictionary<string, MoveBase> moveDb;

    public static bool HasSave() => File.Exists(SavePath);

    public static void Save(SaveData data)
    {
        File.WriteAllText(TempPath, JsonUtility.ToJson(data, true));

        if (File.Exists(SavePath))
            File.Replace(TempPath, SavePath, null);
        else
            File.Move(TempPath, SavePath);

        Debug.Log($"Partie sauvegardée : {SavePath}");
    }

    public static SaveData Load()
    {
        if (!HasSave()) return null;

        try
        {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        }
        catch (Exception e)
        {
            Debug.LogError($"Sauvegarde illisible : {e.Message}");
            return null;
        }
    }

    public static PokemonBase GetPokemonBase(string name)
    {
        InitDatabases();
        pokemonDb.TryGetValue(name, out PokemonBase p);
        return p;
    }

    public static MoveBase GetMoveBase(string name)
    {
        InitDatabases();
        moveDb.TryGetValue(name, out MoveBase m);
        return m;
    }

    static void InitDatabases()
    {
        if (pokemonDb != null) return;

        pokemonDb = new Dictionary<string, PokemonBase>();
        foreach (PokemonBase p in Resources.LoadAll<PokemonBase>("Pokemons")) 
            pokemonDb[p.name] = p;

        moveDb = new Dictionary<string, MoveBase>();
        foreach (MoveBase m in Resources.LoadAll<MoveBase>("Moves"))
            moveDb[m.name] = m;
    }
}
