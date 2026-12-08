using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

static class Actions
{
    public static PromptChoices ChoicePrompt(List<PromptChoices> choices)
    {
        while (true)
        {
            string query = "";
            for (int i = 0; i < choices.Count; i++)
            {
                string label = choices[i].ToString().Replace("_", " ");
                query += $"{i + 1}. {label}" + (i == choices.Count - 1 ? "" : " | ");
            }
            UI.MakeBox(query);
            //Console.WriteLine(query);
            Console.Write("Choice: ");

            if (int.TryParse(Console.ReadLine(), out int input) && input >= 1 && input <= choices.Count)
            {
                return choices[input - 1];
            }

            Console.WriteLine("Invalid input, try again.");
        }
    }

    public static bool HandleDrinkPotion(Player player)
    {
        var potions = player.PlayerInventory.FilterByType<Potion>();
        if (potions.Count == 0)
        {
            Console.WriteLine("No potions left!");
            return false;
        }

        var groupedPotions = potions.Cast<Potion>().GroupBy(p => p.Id).ToList();

        Console.WriteLine("Choose a potion:");
        for (int i = 0; i < groupedPotions.Count; i++)
        {
            var first = groupedPotions[i].First();
            Console.WriteLine($"{i + 1}. {first.Name} (x{groupedPotions[i].Count()}) | {first.Desc}");
        }
        Console.WriteLine($"{groupedPotions.Count + 1}. Exit");

        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > groupedPotions.Count + 1)
        {
            Console.WriteLine("Invalid choice.");
            return false;
        }

        if (choice == groupedPotions.Count + 1) return false;

        Potion selected = groupedPotions[choice - 1].First();
        player.UsePotion(selected.Id);
        Console.WriteLine($"Used {selected.Name}. Current HP: {player.CurrentHP}/{player.MaxHP}");
        return true;
    }

    public static void HandleInventory(Player player, int gold)
    {
        Console.WriteLine($"--- Inventory ({player.PlayerInventory.CurrentWeight():F1}/{player.PlayerInventory.MaxWeight:F1} kg) | Gold: {gold} ---");
        foreach (Item item in player.PlayerInventory)
        {
            Console.WriteLine($"- {item.Name} ({item.Weight} kg)");
        }
    }

    public static void HandleShop(Player player, ref int gold)
    {
        Console.WriteLine($"Welcome to the Shop! Your gold: {gold}");
    }

    private static void ChangeOnInput(Player player, List<Item> items)
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int choice) || choice < 1 || choice > items.Count + 1)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        if (choice == items.Count + 1) return;

        Item selectedItem = items[choice - 1];

        if (selectedItem is Weapon weapon)
        {
            player.EquipWeapon(weapon);
            Console.WriteLine($"Equipped {weapon.Name}!");
        }
        else if (selectedItem is Armor armor)
        {
            player.EquipArmor(armor);
            Console.WriteLine($"Equipped {armor.Name}!");
        }
    }

    public static void ChangeEquipment(Player player)
    {
        int counter = 1;
        List<Item> items = new List<Item>();

        var weapons = player.PlayerInventory.FilterByType<Weapon>();
        var armors = player.PlayerInventory.FilterByType<Armor>();

        if (weapons.Count == 0 && armors.Count == 0)
        {
            Console.WriteLine("You have no weapons or armor in your inventory.");
            return;
        }

        Console.WriteLine("--- Weapons ---");
        foreach (var item in weapons)
        {
            string equippedTag = item == player.EquippedWeapon ? " [Equipped]" : "";
            Console.WriteLine($"{counter}. {item.Name}{equippedTag}");
            items.Add(item);
            counter++;
        }

        Console.WriteLine("--- Armor ---");
        foreach (var item in armors)
        {
            string equippedTag = item == player.Armor ? " [Equipped]" : "";
            Console.WriteLine($"{counter}. {item.Name}{equippedTag}");
            items.Add(item);
            counter++;
        }
        Console.WriteLine($"{counter}. Exit");

        Console.Write("\nWhat would you like to equip: ");

        ChangeOnInput(player, items);
    }
}