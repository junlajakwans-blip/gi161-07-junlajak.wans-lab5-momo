using UnityEngine;

public class Monster : Character
{
    //  Attributes 
    private int lootReward;

    //  Properties
    public int LootReward
    {
        get { return lootReward; }
        set
        {
            if (value < 0) lootReward = 0;
            else lootReward = value;
        }
    }

    private bool defeated = false;
    //  Constructor (ใช้ Init แทน) 
    public void Init(string newName, int newHP, int newAttackPower, int newLootReward)
    {
        base.Init(newName, newHP, newAttackPower);
        LootReward = newLootReward;
    }


    //  Methods 
    public override void ShowStat()
    {
        base.ShowStat();
        Debug.Log($"Monster Loot : {LootReward}");
    }

    public int DropReward()
    {
        return LootReward;
    }
}
