using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

static class UI
{
    public static void MakeBox(string text)
    {
        string border = new string('─', text.Length + 2);
        Console.WriteLine($"┌{border}┐");
        Console.WriteLine($"│ {text} │");
        Console.WriteLine($"└{border}┘");
    }

    public static string DrawHealthBar(int currentHP, int maxHP, bool changeColor = true)
    {
        int numberOfBlocks = 20;
        double ratio = maxHP > 0 ? (double)currentHP / maxHP : 0;

        if (changeColor)
        {
            if (ratio >= 0.50) Console.ForegroundColor = ConsoleColor.Green;
            else if (ratio >= 0.25) Console.ForegroundColor = ConsoleColor.DarkYellow;
            else Console.ForegroundColor = ConsoleColor.Red;
        }

        int fullBlocks = currentHP > 0 ? (int)Math.Ceiling(ratio * numberOfBlocks) : 0;

        string bar = new string('█', fullBlocks) + new string('░', numberOfBlocks - fullBlocks);
        return $"HP: [{bar}] {currentHP}/{maxHP}";
    }

    public static void Pause(Player player)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\nPress any key to continue...\n");
        Console.ResetColor();
        Console.ReadKey();
        Console.Clear();
        DrawTopBar(player);
    }

    public static void Typewrite(string text, int effectLength = 35)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (Console.KeyAvailable)
                effectLength = 0;
            Console.Write(text[i]);
            Thread.Sleep(effectLength);
        }
        Console.WriteLine();
    }

    public static void DrawTopBar(Player player)
    {
        MakeBox($"{player.Name} ({player.CurrentHP}/{player.MaxHP}) | Weapon: {player.EquippedWeapon.Name}" +
            $" | Armor: {player.Armor?.Name ?? "None"} " +
            $" | Weight: {player.PlayerInventory.CurrentWeight()}/{player.PlayerInventory.MaxWeight} kg");
    }
}