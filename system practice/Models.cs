using System;
using System.Collections.Generic;
using System.Text;

public enum damageTypes
{ physical, magic, poison }

public abstract class Item
{
    public int Id { get; }
    public string Name { get; }
    public string Desc { get; }
    public double Weight { get; }
    public int Value { get; }

    public Item(int id, string name, string desc, double weight, int value)
    {
        Id = id;
        Name = name;
        Desc = desc;
        Weight = weight;
        Value = value;
    }
}

public class Inventory<T> where T : Item
{
    private List<T> Items = new List<T>();
    public double MaxWeight { get; }

    public Inventory(double maxWeight)
    {
        MaxWeight = maxWeight;
    }

    public double CurrentWeight()
    { return Items.Sum(item => item.Weight); }

    public bool Add(T item)
    {
        bool canAdd = CurrentWeight() + item.Weight <= MaxWeight;

        if (canAdd) Items.Add(item);

        return canAdd;
    }

    public bool Remove(int id)
    {
        T? itemToRemove = Items.FirstOrDefault(item => item.Id == id);
        if (itemToRemove == null) return false;

        return Items.Remove(itemToRemove);
    }

    public List<T> FilterByType<U>() where U : T
    { return Items.OfType<U>().Cast<T>().ToList(); }

    public IEnumerator<T> GetEnumerator()
    {
        return Items.GetEnumerator();
    }
}

public enum PromptChoices
{
    Attack,
    Drink_Potion,
    Inventory,
    Shop,
    To_Battle,
}