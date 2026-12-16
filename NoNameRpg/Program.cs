using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class Program
{
    static void Intermission(Player player)
    {
        UI.Typewrite("\n=== INTERMISSION (Safe Camp) ===");

        var intermissionOptions = new List<PromptChoices>
    {
        PromptChoices.Drink_Potion,
        PromptChoices.Inventory,
        PromptChoices.Shop,
        PromptChoices.Change_Equipment,
        PromptChoices.To_Battle,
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
                    Actions.HandleInventory(player);
                    break;

                case PromptChoices.Shop:
                    Actions.HandleShop(player);
                    break;

                case PromptChoices.Change_Equipment:
                    Actions.ChangeEquipment(player);
                    break;

                case PromptChoices.To_Battle:
                    UI.Pause();
                    UI.Typewrite("Heading back into battle...");
                    return;
            }
        }
    }

    static void Main()
    {
        Console.Write("What is your name warrior: ");
        string? input = Console.ReadLine();
        string playerName = string.IsNullOrWhiteSpace(input) ? "Arthur" : input.Trim();

        Console.WriteLine("\n");

        //Creating startig items
        Weapon rustySword = new Weapon(1, "Rusty Sword", "Old iron blade", 4.5, 15, 12, DamageTypes.physical, 0.15);
        Potion smallPotion = new Potion(3, "Health Potion", "Restores 30 HP", 0.5, 10, 30);
        Potion bigPotion = new Potion(4, "Greater Potion", "Restores 60 HP", 1.0, 25, 60);

        //Loot items for enemies
        Weapon fireStaff = new Weapon(5, "Ember Staff", "Deals magic damage", 3.0, 50, 20, DamageTypes.magic, 0.25);
        Weapon venomDagger = new Weapon(6, "Venom Dagger", "Ignores armor", 1.5, 45, 14, DamageTypes.poison, 0.35);
        Armor rustyArmor = new Armor(2, "Rusty Armor", "Gives slight defense", 3.0, 15, 3, ArmorTypes.physical, 0);
        Armor ironArmor = new Armor(7, "Iron Armor", "Gives moderate defense", 4.0, 25, 5, ArmorTypes.physical, 0);
        Armor mageRobe = new Armor(8, "Mage Robe", "Less defense for a magic damage increase", 1.5, 30, 2, ArmorTypes.magic, 10);

        //Creating player and subscribing to event
        Player player = new Player(playerName, 100, rustySword);
        player.OnFightEvent += Console.WriteLine;

        player.PlayerInventory.Add(rustySword);
        player.PlayerInventory.Add(smallPotion);
        player.PlayerInventory.Add(bigPotion);

        UI.Init(player);

        //Enemy list
        List<Enemy> enemies = new List<Enemy>
        {
            new Enemy("Skeleton", 45, new Weapon(10, "Bone Club", "", 3.0, 5, 10, DamageTypes.physical, 0.1), 15, new List<Item> { smallPotion, venomDagger, rustyArmor }, rustyArmor),
            new Enemy("Dark Mage", 60, new Weapon(11, "Shadow Wand", "", 2.0, 10, 16, DamageTypes.magic, 0.2), 35, new List<Item> { fireStaff, bigPotion, mageRobe }, mageRobe),
            new Enemy("Swamp Viper", 50, new Weapon(12, "Fangs", "", 0, 0, 11, DamageTypes.poison, 0.3), 25, new List<Item>()) // Prazan loot test
        };

        var combatOptions = new List<PromptChoices>
        {
            PromptChoices.Attack,
            PromptChoices.Drink_Potion,
            PromptChoices.Inventory
        };

        //Main loop
        foreach (Enemy enemy in enemies)
        {
            if (!player.IsAlive) break;

            enemy.OnFightEvent += Console.WriteLine;
            UI.Typewrite($"\n=== {enemy.Name} appears! HP: {enemy.CurrentHP} ===");

            while (player.IsAlive && enemy.IsAlive)
            {
                Console.Write($"\n[{player.Name} {UI.DrawHealthBar(player.CurrentHP, player.MaxHP)}]");
                Console.ResetColor();
                Console.Write(" vs ");
                Console.Write($"[{enemy.Name} {UI.DrawHealthBar(enemy.CurrentHP, enemy.MaxHP)}]\n");
                Console.ResetColor();

                PromptChoices action = Actions.ChoicePrompt(combatOptions);

                switch (action)
                {
                    case PromptChoices.Attack:
                        player.Attack(enemy);
                        break;
                    case PromptChoices.Drink_Potion:
                        if (!Actions.HandleDrinkPotion(player)) continue;
                        UI.RefreshTopBar();
                        break;
                    case PromptChoices.Inventory:
                        Actions.HandleInventory(player);
                        UI.RefreshTopBar();
                        continue;
                }

                if (enemy.IsAlive)
                {
                    enemy.Attack(player);
                    UI.RefreshTopBar();
                }
            }

            //End of a fight and loot
            if (!enemy.IsAlive)
            {
                player.ChangeGold(enemy.GoldAward);
                Console.WriteLine($"You gained {enemy.GoldAward} gold! (Total: {player.Gold})");
                
                Item? loot = enemy.DropLoot();
                if (loot != null)
                {
                    Console.WriteLine($"\n{enemy.Name} dropped: {loot.Name} ({loot.Weight} kg). Pick up? (y/n)\n");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        if (player.PlayerInventory.Add(loot))
                        { 
                            Console.WriteLine($"\nAdded {loot.Name} to inventory."); }
                        else
                        { Console.WriteLine("Inventory is too heavy!"); }
                        UI.RefreshTopBar();
                    }
                }
                else
                {
                    Console.WriteLine($"{enemy.Name} dropped no items.");
                }
                UI.Pause();
            }


            if (player.IsAlive && enemy != enemies.Last())
            { Intermission(player); }
        }

        UI.Typewrite(player.IsAlive ? "\nVICTORY! All enemies defeated." : "\nGAME OVER.");
    }
}