using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class Program
{
    static void Intermission(Player player, ref int gold)
    {
        Console.WriteLine("\n=== INTERMISSION (Safe Camp) ===");

        var intermissionOptions = new List<PromptChoices>
    {
        PromptChoices.Drink_Potion,
        PromptChoices.Inventory,
        PromptChoices.Shop,
        PromptChoices.To_Battle
    };

        while (true)
        {
            PromptChoices choice = Actions.ChoicePrompt(intermissionOptions);

            switch (choice)
            {
                case PromptChoices.Drink_Potion:
                    Actions.HandleDrinkPotion(player);
                    break;

                case PromptChoices.Inventory:
                    Actions.HandleInventory(player, gold);
                    break;

                case PromptChoices.Shop:
                    Actions.HandleShop(player, ref gold);
                    break;

                case PromptChoices.To_Battle:
                    Console.WriteLine("Heading back into battle...");
                    return;
            }
        }
    }

    static void Main()
    {
        Console.Write("What is your name warrior: ");
        string playerName = Console.ReadLine() ?? "Arthur";

        Console.WriteLine("\n");

        // 1. Kreiranje pocetnih predmeta
        Weapon rustySword = new Weapon(1, "Rusty Sword", "Old iron blade", 4.5, 15, 12, damageTypes.physical, 0.15);
        Armor rustyArmor = new Armor(2, "Rusty Armor", "Gives slight defense", 3.0, 15, 3, ArmorTypes.physical, 0);
        Potion smallPotion = new Potion(3, "Health Potion", "Restores 30 HP", 0.5, 10, 30);
        Potion bigPotion = new Potion(4, "Greater Potion", "Restores 60 HP", 1.0, 25, 60);

        // Loot predmeti za neprijatelje
        Weapon fireStaff = new Weapon(5, "Ember Staff", "Deals magic damage", 3.0, 50, 20, damageTypes.magic, 0.25);
        Weapon venomDagger = new Weapon(6, "Venom Dagger", "Ignores armor", 1.5, 45, 14, damageTypes.poison, 0.35);
        Armor ironArmor = new Armor(7, "Iron Armor", "Gives moderate defense", 4.0, 25, 5, ArmorTypes.physical, 0);
        Armor mageRobe = new Armor(8, "Mage Robe", "Less defense for a magic damage increase", 1.5, 30, 2, ArmorTypes.magic, 10);

        // 2. Kreiranje igraca i pretplata na event
        Player player = new Player(playerName, 100, 100, rustySword, rustyArmor);
        player.OnFightEvent += Console.WriteLine;

        player.PlayerInventory.Add(smallPotion);
        player.PlayerInventory.Add(bigPotion);

        int totalGold = 0;

        // 3. Lista neprijatelja
        List<Enemy> enemies = new List<Enemy>
        {
            new Enemy("Skeleton", 45, 45, new Weapon(10, "Bone Club", "", 3.0, 5, 10, damageTypes.physical, 0.1), 15, new List<Item> { smallPotion, venomDagger, rustyArmor }, rustyArmor),
            new Enemy("Dark Mage", 60, 60, new Weapon(11, "Shadow Wand", "", 2.0, 10, 16, damageTypes.magic, 0.2), 35, new List<Item> { fireStaff, bigPotion, mageRobe }, mageRobe),
            new Enemy("Swamp Viper", 50, 50, new Weapon(12, "Fangs", "", 0, 0, 11, damageTypes.poison, 0.3), 25, new List<Item>()) // Prazan loot test
        };

        var combatOptions = new List<PromptChoices>
        {
            PromptChoices.Attack,
            PromptChoices.Drink_Potion,
            PromptChoices.Inventory
        };

        // 4. Glavna borbena petlja
        foreach (Enemy enemy in enemies)
        {
            if (!player.IsAlive) break;

            enemy.OnFightEvent += Console.WriteLine;
            Console.WriteLine($"\n=== {enemy.Name} appears! (HP: {enemy.CurrentHP}/{enemy.MaxHP}) ===");

            while (player.IsAlive && enemy.IsAlive)
            {
                Console.WriteLine($"\n[{player.Name} HP: {player.CurrentHP}/{player.MaxHP}] vs [{enemy.Name} HP: {enemy.CurrentHP}/{enemy.MaxHP}]");

                PromptChoices action = Actions.ChoicePrompt(combatOptions);

                switch (action)
                {
                    case PromptChoices.Attack:
                        player.Attack(enemy);
                        break;
                    case PromptChoices.Drink_Potion:
                        if (!Actions.HandleDrinkPotion(player)) continue;
                        break;
                    case PromptChoices.Inventory:
                        Actions.HandleInventory(player, totalGold);
                        continue;
                }

                if (enemy.IsAlive)
                {
                    enemy.Attack(player);
                }
            }

            // 5. Kraj borbe i Loot
            if (!enemy.IsAlive)
            {
                totalGold += enemy.GoldAward;
                Console.WriteLine($"You gained {enemy.GoldAward} gold! (Total: {totalGold})");

                Item? loot = enemy.DropLoot();
                if (loot != null)
                {
                    Console.WriteLine($"{enemy.Name} dropped: {loot.Name} ({loot.Weight} kg). Pick up? (y/n)");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        if (player.PlayerInventory.Add(loot))
                        {
                            Console.WriteLine($"Added {loot.Name} to inventory.");
                            if (loot is Weapon newWeapon)
                            {
                                player.EquipWeapon(newWeapon);
                                Console.WriteLine($"Equipped {newWeapon.Name}!");
                            }
                            else if (loot is Armor newArmor)
                            {
                                player.EquipArmor(newArmor);
                                Console.WriteLine($"Equipped {newArmor.Name}!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Inventory is too heavy!");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"{enemy.Name} dropped no items.");
                }
            }

            if (player.IsAlive && enemy != enemies.Last())
            { Intermission(player, ref totalGold); }
        }

        Console.WriteLine(player.IsAlive ? "\nVICTORY! All enemies defeated." : "\nGAME OVER.");
    }
}