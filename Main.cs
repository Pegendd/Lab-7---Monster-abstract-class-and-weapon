using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{

    public Hero hero;
    public List<Monster> monstersPrefabs;
    public Monster currenMonster;
    public List<Monster> monsters = new List<Monster>();

    void Start()
    {
        hero.Init("VIG", 20, 10);
        hero.ShowStat();

        Monster orcObj = Instantiate(monstersPrefabs[0]);
        Orc orc1 = orcObj.GetComponent<Orc>();
        if (orc1 != null)
        {
            orc1.InitializeOrc("Gorash Orc");
        }
        monsters.Add(orcObj);

        Monster orc2Obj = Instantiate(monstersPrefabs[1]);
        Orc2 orc2 = orc2Obj.GetComponent<Orc2>();
        if (orc2 != null)
        {
            orc2.InitializeOrc2("Gorash Orc2");
        }
        monsters.Add(orc2Obj);

        Monster orc3Obj = Instantiate(monstersPrefabs[2]);
        Orc3 orc3 = orc3Obj.GetComponent<Orc3>();
        if (orc3 != null)
        {
            orc3.InitializeOrc3("Gorash Orc3");
        }
        monsters.Add(orc3Obj);


        foreach (var monster in monsters)
        {
            monster.ShowStat();
        }

        Debug.Log("Battle");

        currenMonster = monsters[0];

        hero.Attack(currenMonster);
        currenMonster.ShowStat();

        currenMonster.Attack(hero);
        hero.ShowStat();
    }
}
