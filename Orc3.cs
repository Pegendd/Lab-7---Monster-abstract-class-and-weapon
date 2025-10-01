using UnityEngine;

public class Orc3 : Monster
{
    public override int LootReward => 100;
    public void InitializeOrc3(string name)
    {
        base.Init(name, 40, 8);
    }
    public override void Roar()
    {
        Debug.Log("Augha Arghh 3");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} attack {target.Name} Attack3 {AttackPower} damage");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
