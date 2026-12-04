using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class Program
{
    static void Main()
    {
        // 1. Kreiranje početnih predmeta
        Weapon rustySword = new Weapon(1, "Rusty Sword", "Old iron blade", 4.5, 15, 12, damageTypes.physical, 0.15);
        Potion smallPotion = new Potion(2, "Health Potion", "Restores 30 HP", 0.5, 10, 30);
        Potion bigPotion = new Potion(3, "Greater Potion", "Restores 60 HP", 1.0, 25, 60);

        // Loot predmeti za neprijatelje
        Weapon fireStaff = new Weapon(4, "Ember Staff", "Deals magic damage", 3.0, 50, 20, damageTypes.magic, 0.25);
        Weapon venomDagger = new Weapon(5, "Venom Dagger", "Ignores armor", 1.5, 45, 14, damageTypes.poison, 0.35);

        // 2. Kreiranje igrača i pretplata na event
        Player player = new Player("Arthur", 100, 100, 3, rustySword);
        player.OnFightEvent += Console.WriteLine;

        player.PlayerInventory.Add(smallPotion);
        player.PlayerInventory.Add(bigPotion);

        int totalGold = 0;

        // 3. Lista neprijatelja
        List<Enemy> enemies = new List<Enemy>
        {
            new Enemy("Skeleton", 45, 45, 2, new Weapon(10, "Bone Club", "", 3.0, 5, 10, damageTypes.physical, 0.1), 15, new List<Item> { smallPotion, venomDagger }),
            new Enemy("Dark Mage", 60, 60, 1, new Weapon(11, "Shadow Wand", "", 2.0, 10, 16, damageTypes.magic, 0.2), 35, new List<Item> { fireStaff, bigPotion }),
            new Enemy("Swamp Viper", 50, 50, 0, new Weapon(12, "Fangs", "", 0, 0, 11, damageTypes.poison, 0.3), 25, new List<Item>()) // Prazan loot test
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
                Console.WriteLine("1. Attack | 2. Drink Potion | 3. Inventory");
                Console.Write("Choice: ");
                string? input = Console.ReadLine();

                if (input == "1")
                {
                    player.Attack(enemy);
                }
                else if (input == "2")
                {
                    var potions = player.PlayerInventory.FilterByType<Potion>();

                    if (potions.Count == 0)
                    {
                        Console.WriteLine("No potions left!");
                        continue;
                    }

                    var groupedPotions = potions
                        .Cast<Potion>()
                        .GroupBy(p => p.Id)
                        .ToList();

                    Potion potionToUse;

                    if (groupedPotions.Count == 1)
                    { potionToUse = groupedPotions[0].First(); }
                    else
                    {
                        Console.WriteLine("Choose a potion:");
                        for (int i = 0; i < groupedPotions.Count; i++)
                        {
                            var first = groupedPotions[i].First();
                            int count = groupedPotions[i].Count();
                            Console.WriteLine($"{i + 1}. {first.Name} (x{count}) | {first.Desc}");
                        }

                        Console.WriteLine($"{groupedPotions.Count + 1}. Exit");

                        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > groupedPotions.Count + 1)
                        {
                            Console.WriteLine("Invalid choice.");
                            continue;
                        }

                        if (choice == groupedPotions.Count + 1)
                        { continue; }
                        potionToUse = groupedPotions[choice - 1].First();
                    }


                    player.UsePotion(potionToUse.Id);
                    Console.WriteLine($"Used {potionToUse.Name}. Current HP: {player.CurrentHP}/{player.MaxHP}");
                }
                else if (input == "3")
                {
                    Console.WriteLine($"--- Inventory ({player.PlayerInventory.CurrentWeight():F1}/{player.PlayerInventory.MaxWeight:F1} kg) | Gold: {totalGold} ---");
                    foreach (Item item in player.PlayerInventory)
                    {
                        Console.WriteLine($"- {item.Name} ({item.Weight} kg)");
                    }
                    continue;
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                // Potez neprijatelja ako je preživeo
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
        }

        Console.WriteLine(player.IsAlive ? "\nVICTORY! All enemies defeated." : "\nGAME OVER.");
    }
}