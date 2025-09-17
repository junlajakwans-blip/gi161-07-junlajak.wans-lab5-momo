using UnityEngine;

public abstract class Character : MonoBehaviour
{
    // === Attributes ===
    private string name;
    private int health;
    private int attackPower;

    // === Properties ===
    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrEmpty(value))
                name = "Unknown Hero";
            else
                name = value;
        }
    }

    public int Health
    {
        get { return health; }
        set
        {
            if (value >= 0)
                health = value;
            else
                health = 0;
        }
    }

    public int AttackPower
    {
        get; set;
    }

    // === Constructor (ใช้ Init แทน) ===
    public virtual void Init(string newName, int newHP, int newAttackPower)
    {
        Name = newName;
        Health = newHP;
        AttackPower = newAttackPower;
    }

    // === Methods ===
    public virtual void ShowStat()
    {
        Debug.Log($"Character name: {Name} | Health: {Health} | Attack Power: {AttackPower}");
    }

    public void TakeDamage(int damageValue)
    {
        Health -= damageValue;
    }
}
