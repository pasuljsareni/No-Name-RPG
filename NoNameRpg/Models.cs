using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public enum DamageTypes
{ physical, magic, poison }

public enum ArmorTypes
{ physical, magic }

public abstract class Item
{
    public int Id { get; }
    public string Name { get; }
    public string Description { get; }
    public double Weight { get; }
    public int Value { get; }

    public Item(int id, string name, string description, double weight, int value)
    {
        Id = id;
        Name = name;
        Description = description;
        Weight = weight;
        Value = value;
    }
}

public class Weapon : Item
{
    public int BaseDamage { get; }
    public DamageTypes DamageType { get; }
    public double CritChance { get; }

    public Weapon(int id, string name, string description, double weight, int value,
        int baseDamage, DamageTypes damageType, double critChance)
        : base(id, name, description, weight, value)
    {
        BaseDamage = baseDamage;
        DamageType = damageType;
        CritChance = critChance;
    }
}

public class Potion : Item, IUsable
{
    public int HealAmount { get; }

    public Potion(int id, string name, string description, double weight, int value, int healAmount)
        : base(id, name, description, weight, value)
    { HealAmount = healAmount; }

    public void Use(Entity user, Entity meta) => user.Heal(HealAmount);
}

public class Armor : Item //for now its whole set at once
{
    public int Resistance { get; }
    public ArmorTypes ArmorType { get; }
    public int DamageBoost { get; }

    public Armor(int id, string name, string description, double weight, int value, int resistance, ArmorTypes armorType, int damageBoost)
        : base(id, name, description, weight, value)
    { 
        Resistance = resistance;
        ArmorType = armorType;
        DamageBoost = damageBoost;
    }
}

public class Inventory<T> : IEnumerable<T> where T : Item
{
    private List<T> _items = new List<T>();
    public double MaxWeight { get; }
    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

    public Inventory(double maxWeight)
    {
        MaxWeight = maxWeight;
    }

    public double CurrentWeight()
    { return _items.Sum(item => item.Weight); }

    public bool Add(T item)
    {
        bool canAdd = CurrentWeight() + item.Weight <= MaxWeight;

        if (canAdd) _items.Add(item);

        return canAdd;
    }

    public bool Remove(int id)
    {
        T? itemToRemove = _items.FirstOrDefault(item => item.Id == id);
        if (itemToRemove == null) return false;

        return _items.Remove(itemToRemove);
    }

    public List<U> FilterByType<U>() where U : T => _items.OfType<U>().ToList();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public enum PromptChoices
{
    Attack,
    Drink_Potion,
    Inventory,
    Shop,
    To_Battle,
    Change_Equipment,
}