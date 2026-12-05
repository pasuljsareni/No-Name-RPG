using System.Collections;
using System.ComponentModel.Design;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

public abstract class Entity : IDamageable
{
    public string Name { get; }
    public int CurrentHP { get; protected set; }
    public int MaxHP { get; protected set; }
    public bool IsAlive => CurrentHP > 0;
    public Armor Armor { get; protected set; }
    public Weapon EquippedWeapon { get; protected set; }
    public event Action<string> OnFightEvent;
    
    public Entity(string name, int currentHP, int maxHP, Weapon equippedWeapon, Armor armor = null)
    { 
        Name = name;
        CurrentHP = currentHP;
        MaxHP = maxHP;
        Armor = armor;
        EquippedWeapon = equippedWeapon;
    }

    public void TakeDamage(int amount, damageTypes damageType)
    {
        int armorProtection = damageType == damageTypes.physical ? Armor.Resistance : 0;
        int magicBoost = damageType == damageTypes.magic && Armor.ArmorType == ArmorTypes.magic ? Armor.DamageBoost : 0;
        int finalDamage = Math.Max(amount * (1 + Armor.DamageBoost) - armorProtection, 0);

        CurrentHP = Math.Max(CurrentHP - finalDamage, 0);

        OnFightEvent?.Invoke($"{Name} takes {finalDamage} {damageType.ToString()} damage!");
        if (!IsAlive) OnFightEvent?.Invoke($"{Name} has been defeated!");
    }

    public void Heal(int amount)
    { CurrentHP = Math.Clamp(CurrentHP + amount, 0, MaxHP); }

    public virtual void Attack(Entity target)
    {
        bool isCrit = Random.Shared.NextDouble() < EquippedWeapon.CritChance;
        int damage = isCrit ? EquippedWeapon.BaseDamage * 2 : EquippedWeapon.BaseDamage;
        if (isCrit) OnFightEvent?.Invoke($"{Name} lands a CRITICAL hit!");
        target.TakeDamage(damage, EquippedWeapon.DamageType);
    }
}

public class Player : Entity
{
    public Inventory<Item> PlayerInventory = new Inventory<Item>(20);

    public Player(string name, int currentHP, int maxHP, Weapon equippedWeapon, Armor armor = null)
        : base(name, currentHP, maxHP, equippedWeapon, armor) { }

    public void EquipWeapon(Weapon newWeapon)
        { this.EquippedWeapon = newWeapon; }

    public void EquipArmor(Armor newArmor)
        { this.Armor = newArmor; }

    public void UsePotion(int itemId)
    {
        foreach (Item item in PlayerInventory)
        {
            if (item is Potion potion && potion.Id == itemId)
            {
                potion.Use(this, this);
                PlayerInventory.Remove(itemId);
                return;
            }
        }
    }
}

public class Enemy : Entity
{
    public int GoldAward { get; }
    public List<Item> LootTable = new List<Item>();

    public Enemy(string name, int currentHP, int maxHP, Weapon equippedWeapon, int goldAward, List<Item> lootTable, Armor armor = null)
    : base(name, currentHP, maxHP, equippedWeapon, armor)
    {
        GoldAward = goldAward;
        LootTable = lootTable;
    }

    public Item? DropLoot()
    {
        if (LootTable == null || LootTable.Count == 0)
        { return null; }

        int index = Random.Shared.Next(0, LootTable.Count);
        return LootTable[index];
    }
}