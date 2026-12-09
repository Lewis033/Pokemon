using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pokemon
{
    public PokemonBase Base { get; set; }
    public int Level { get; set; }

    public int HP { get; set; }
    public List<Move> Moves { get; set; }

    public int Exp { get; set; }

    public Pokemon(PokemonBase pBase, int pLevel)
    {
        Base = pBase;
        Level = pLevel;
        Exp = Base.GetExpForLevel(Level);
        HP = MaxHp;

        Moves = new List<Move>();
        foreach(LearnableMove move in Base.LearnableMoves)
        {
            if (move.Level <= Level)
                Moves.Add(new Move(move.Base));

            if (Moves.Count > 4) 
                Moves.RemoveAt(0);
        }
    }
    public bool CheckForLevelUp()
    {
        if (Level >= 100)
            return false;

        if (Exp >= Base.GetExpForLevel(Level + 1))
        {
            int oldMaxHp = MaxHp;
            Level++;
            HP += MaxHp - oldMaxHp;
            return true;
        }
        return false;
    }

    public LearnableMove GetLearnableMoveAtCurrLevel()
    {
        return Base.LearnableMoves.Find(m => m.Level == Level);
    }

    public bool KnowsMove(MoveBase moveBase)
    {
        return Moves.Exists(m => m.Base == moveBase);
    }

    public void LearnMove(LearnableMove moveToLearn)
    {
        if (Moves.Count >= 4)
            return;
        Moves.Add(new Move(moveToLearn.Base));
    }

    public int Attack
    {
        get { return Mathf.FloorToInt((Base.Attack * Level) / 100f) + 5; }
    }

    public int Defense
    {
        get { return Mathf.FloorToInt((Base.Defense * Level) / 100f) + 5; }
    }

    public int SpAttack
    {
        get { return Mathf.FloorToInt((Base.SpAttack * Level) / 100f) + 5; }
    }

    public int SpDefense
    {
        get { return Mathf.FloorToInt((Base.SpDefense * Level) / 100f) + 5; }
    }

    public int Speed
    {
        get { return Mathf.FloorToInt((Base.Speed * Level) / 100f) + 5; }
    }

    public int MaxHp
    {
        get { return Mathf.FloorToInt((Base.MaxHp * Level) / 100f) + Level + 10; }
    }

    public DamageDetails TakeDamage(Move move, Pokemon attacker)
    {
        float critical = 1f;
        if (Random.value * 100f <= 6.25f)
            critical = 2f;

        float type = TypeChart.GetEffectiveness(move.Base.Type, this.Base.Type1) * TypeChart.GetEffectiveness(move.Base.Type, this.Base.Type2);

        DamageDetails damageDetails = new DamageDetails()
        {
            TypeEffectiveness = type,
            Critical = critical,
            Fainted = false
        };

        float attack = (move.Base.IsSpecial) ? attacker.SpAttack : attacker.Attack;
        float defense = (move.Base.IsSpecial) ? SpDefense : Defense;

        float modifiers = Random.Range(0.85f, 1f) * type * critical;
        float a = (2 * attacker.Level + 10) / 250f;
        float d = a * move.Base.Power * ((float) attack / defense) + 2;
        int damage = Mathf.FloorToInt(d * modifiers);

        HP -= damage;
        if (HP <= 0)
        {
            HP = 0;
            damageDetails.Fainted = true;
        }

        return damageDetails;
    }

    public void Heal()
    {
        HP = MaxHp;
        foreach (Move m in Moves)
            m.PP = m.Base.PP;
    }

    public Move GetRandomMove()
    {
        List<Move> usableMoves = Moves.FindAll(m => m.PP > 0);

        if (usableMoves.Count == 0)
            usableMoves = Moves;

        int r = Random.Range(0, usableMoves.Count);
        return usableMoves[r];
    }

    public Evolution CheckForEvolution()
    {
        if (Base.Evolutions == null)
            return null;

        return Base.Evolutions.Find(e => e.EvolvesInto != null && Level >= e.RequiredLevel);
    }

    public void Evolve(Evolution evolution)
    {
        int oldMaxHp = MaxHp;
        Base = evolution.EvolvesInto;
        HP += MaxHp - oldMaxHp;
    }

    public float GetNormalizedExp()
    {
        int currLevelExp = Base.GetExpForLevel(Level);
        int nextLevelExp = Base.GetExpForLevel(Level + 1);

        if (nextLevelExp <= currLevelExp)
            return 1f;

        return Mathf.Clamp01((float)(Exp - currLevelExp) / (nextLevelExp - currLevelExp));
    }

    public PokemonSaveData GetSaveData()
    {
        PokemonSaveData data = new PokemonSaveData
        {
            baseName = Base.name,
            level = Level,
            hp = HP,
            exp = Exp
        };

        foreach (Move m in Moves)
            data.moves.Add(new MoveSaveData { moveName = m.Base.name, pp = m.PP });

        return data;
    }

    public static Pokemon FromSaveData(PokemonSaveData data)
    {
        PokemonBase pBase = SaveSystem.GetPokemonBase(data.baseName);
        if (pBase == null)
        {
            Debug.LogWarning($"Pokémon introuvable : {data.baseName}");
            return null;
        }
        return new Pokemon(pBase, data);
    }

    Pokemon(PokemonBase pBase, PokemonSaveData data)
    {
        Base = pBase;
        Level = data.level;
        HP = data.hp;
        Exp = data.exp;

        Moves = new List<Move>();
        foreach (MoveSaveData m in data.moves)
        {
            MoveBase mBase = SaveSystem.GetMoveBase(m.moveName);
            if (mBase != null)
                Moves.Add(new Move(mBase, m.pp));
        }
    }
}

public class DamageDetails
{
    public bool Fainted { get; set; }
    public float Critical { get; set; }
    public float TypeEffectiveness { get; set; }
}
