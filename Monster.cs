using UnityEngine;
public enum MonsterType
{
    Orc,
    Orc2,
    Orc3,
}

public abstract class Monster : Character
{
    public abstract int LootReward { get; }

    private bool defeated = false;

    public abstract void Roar();

    public override void ShowStat()
    {
        base.ShowStat();
        Debug.Log($"Monster Loot {LootReward}");
    }

    public override void Attack(Character target)
    {
        target.TakeDamage(AttackPower);
    }

    public override void Attack(Character target, int bonusDamage)
    {
        target.TakeDamage((AttackPower * 2) + (bonusDamage / 2));
        Debug.Log($"{Name} bites {target.Name} for {AttackPower} damage");
    }

    public int DropReward()
    {
        return LootReward;
    }
}