using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Pokemon", menuName = "Pokemon/Create new pokemon")]
public class PokemonBase : ScriptableObject
{
    [SerializeField] string pokemonName;

    [TextArea]
    [SerializeField] string description;

    [SerializeField] Sprite frontSprite;
    [SerializeField] Sprite backSprite;
    [SerializeField] Sprite iconSprite;

    [SerializeField] PokemonType type1;
    [SerializeField] PokemonType type2;

    // STATS DE BASE
    [SerializeField] int maxHp;
    [SerializeField] int attack;
    [SerializeField] int defense;
    [SerializeField] int spAttack;
    [SerializeField] int spDefense;
    [SerializeField] int speed;

    [SerializeField] List<LearnableMove> learnableMoves;

    [SerializeField] int expYield;
    [SerializeField] GrowthRate growthRate;

    [SerializeField] List<Evolution> evolutions;

    [SerializeField] int catchRate = 255;

    public string PokemonName 
    { 
        get { return pokemonName; }
    }

    public string Description
    {
        get { return description; }
    }

    public Sprite FrontSprite
    {
        get { return frontSprite; }
    }

    public Sprite BackSprite
    {
        get { return backSprite; }
    }

    public Sprite IconSprite
    {
        get { return iconSprite; }
    }

    public PokemonType Type1
    {
        get { return type1; }
    }

    public PokemonType Type2
    {
        get { return type2; }
    }

    public int MaxHp
    {
        get { return maxHp; }
    }

    public int Attack
    {
        get { return attack; }
    }

    public int Defense
    {
        get { return defense; }
    }

    public int SpAttack
    {
        get { return spAttack; }
    }

    public int SpDefense
    {
        get { return spDefense; }
    }

    public int Speed
    {
        get { return speed; }
    }

    public List<LearnableMove> LearnableMoves
    {
        get { return learnableMoves; }
    }
    public int ExpYield
    {
        get { return expYield; }
    }
    public GrowthRate GrowthRate
    {
        get { return growthRate; }
    }
    public List<Evolution> Evolutions
    {
        get { return evolutions; }
    }
    public int CatchRate 
    { 
        get { return catchRate; } 
    }

    

    public int GetExpForLevel(int level)
    {
        int n3 = level * level * level;
        int xp = 0;

        switch (growthRate)
        {
            case GrowthRate.Fast: xp = 4 * n3 / 5; break;
            case GrowthRate.MediumFast: xp = n3; break;
            case GrowthRate.MediumSlow: xp = 6 * n3 / 5 - 15 * level * level + 100 * level - 140; break;
            case GrowthRate.Slow: xp = 5 * n3 / 4; break;
        }

        return Mathf.Max(0, xp);
    }
}

[System.Serializable]
public class LearnableMove
{
    [SerializeField] MoveBase moveBase;
    [SerializeField] int level;

    public MoveBase Base
    {
        get
        {
            return moveBase;
        }
    }

    public int Level
    {
        get
        {
            return level;
        }
    }
}


public enum PokemonType
{
    None,
    Normal,
    Fire,
    Water,
    Electric,
    Grass,
    Ice,
    Fighting,
    Poison,
    Ground,
    Flying,
    Psychic,
    Bug,
    Rock,
    Ghost,
    Dragon
}
public enum GrowthRate 
{
    Fast, 
    MediumFast, 
    MediumSlow, 
    Slow 
}

[System.Serializable]
public class Evolution
{
    [SerializeField] PokemonBase evolvesInto;
    [SerializeField] int requiredLevel;

    public PokemonBase EvolvesInto
    {
        get { return evolvesInto; }
    }
    public int RequiredLevel
    {
        get { return requiredLevel; }
    }

}

public class TypeChart
{
    // Ordre : NOR FIR WAT ELE GRA ICE FIG POI GRO FLY PSY BUG ROC GHO DRA
    static float[][] chart =
    {
        /*NOR*/ new float[] { 1f, 1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   0.5f, 0f, 1f },
        /*FIR*/ new float[] { 1f, 0.5f, 0.5f, 1f,   2f,   2f,   1f,   1f,   1f,   1f,   1f,   2f,   0.5f, 1f, 0.5f },
        /*WAT*/ new float[] { 1f, 2f,   0.5f, 1f,   0.5f, 1f,   1f,   1f,   2f,   1f,   1f,   1f,   2f,   1f, 0.5f },
        /*ELE*/ new float[] { 1f, 1f,   2f,   0.5f, 0.5f, 1f,   1f,   1f,   0f,   2f,   1f,   1f,   1f,   1f, 0.5f },
        /*GRA*/ new float[] { 1f, 0.5f, 2f,   1f,   0.5f, 1f,   1f,   0.5f, 2f,   0.5f, 1f,   0.5f, 2f,   1f, 0.5f },
        /*ICE*/ new float[] { 1f, 0.5f, 0.5f, 1f,   2f,   0.5f, 1f,   1f,   2f,   2f,   1f,   1f,   1f,   1f, 2f },
        /*FIG*/ new float[] { 2f, 1f,   1f,   1f,   1f,   2f,   1f,   0.5f, 1f,   0.5f, 0.5f, 0.5f, 2f,   0f, 1f },
        /*POI*/ new float[] { 1f, 1f,   1f,   1f,   2f,   1f,   1f,   0.5f, 0.5f, 1f,   1f,   1f,   0.5f, 0.5f, 1f },
        /*GRO*/ new float[] { 1f, 2f,   1f,   2f,   0.5f, 1f,   1f,   2f,   1f,   0f,   1f,   0.5f, 2f,   1f, 1f },
        /*FLY*/ new float[] { 1f, 1f,   1f,   0.5f, 2f,   1f,   2f,   1f,   1f,   1f,   1f,   2f,   0.5f, 1f, 1f },
        /*PSY*/ new float[] { 1f, 1f,   1f,   1f,   1f,   1f,   2f,   2f,   1f,   1f,   0.5f, 1f,   1f,   1f, 1f },
        /*BUG*/ new float[] { 1f, 0.5f, 1f,   1f,   2f,   1f,   0.5f, 0.5f, 1f,   0.5f, 2f,   1f,   1f,   0.5f, 1f },
        /*ROC*/ new float[] { 1f, 2f,   1f,   1f,   1f,   2f,   0.5f, 1f,   0.5f, 2f,   1f,   2f,   1f,   1f, 1f },
        /*GHO*/ new float[] { 0f, 1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   2f,   1f,   1f,   2f, 1f },
        /*DRA*/ new float[] { 1f, 1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f,   1f, 2f },
    };

    public static float GetEffectiveness(PokemonType attackType, PokemonType defenseType)
    {
        if (attackType == PokemonType.None || defenseType == PokemonType.None)
            return 1f;

        int row = (int)attackType - 1;
        int col = (int)defenseType - 1;

        return chart[row][col];
    }
}
