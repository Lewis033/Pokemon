using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public Vector2 playerPosition;
    public Vector2 facing;
    public List<PokemonSaveData> party = new List<PokemonSaveData>();
    public List<PokemonSaveData> storage = new List<PokemonSaveData>();
}

[Serializable]
public class PokemonSaveData
{
    public string baseName;
    public int level;
    public int hp;
    public int exp;
    public List<MoveSaveData> moves = new List<MoveSaveData>();
}

[Serializable]
public class MoveSaveData
{
    public string moveName;
    public int pp;
}