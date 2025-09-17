
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    public Hero hero;                          // ตัวละครหลัก
    public List<Monster> monsterPrefabs;       // Prefab ของ Monster
    public Monster currentMonster;             // Monster ที่ Spawn ปัจจุบัน
    public List<Monster> monsters = new List<Monster>(); // เก็บ Monster ทั้งหมด

    void Start()
    {
        // ===== Hero =====
        hero.Init("The Knight", 20, 10);
        hero.ShowStat();

        // ===== Spawn Dragon =====
        currentMonster = Instantiate(monsterPrefabs[0]);
        currentMonster.Init("Dragon", 200, 15, 100);
        monsters.Add(currentMonster);

        // ===== Spawn Goblin =====
        currentMonster = Instantiate(monsterPrefabs[1]);
        currentMonster.Init("Goblin", 10, 3, 5);
        monsters.Add(currentMonster);

        // ===== Spawn Orc =====
        currentMonster = Instantiate(monsterPrefabs[2]);
        currentMonster.Init("Orc", 50, 10, 15);
        monsters.Add(currentMonster);

        // ===== Show Stats =====
        foreach (var monster in monsters)
        {
            monster.ShowStat();
        }
    }
}
