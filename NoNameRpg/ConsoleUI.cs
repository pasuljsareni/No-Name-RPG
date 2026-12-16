using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

static class UI
{
    private static Player? _player;

    public static void Init(Player player)
    {
        _player = player;
        ClearScreen();
    }

    public static void ClearScreen()
    {
        Console.Clear();
        RefreshTopBar();
    }

    public static void RefreshTopBar()
    {
        if (_player == null) return;

        var (savedLeft, savedTop) = Console.GetCursorPosition();
        int topRow = Console.WindowTop;

        string text = $"{_player.Name} ({_player.CurrentHP}/{_player.MaxHP}) | Weapon: {_player.EquippedWeapon.Name}" +
                      $" | Armor: {_player.Armor?.Name ?? "None"}" +
                      $" | Weight: {_player.PlayerInventory.CurrentWeight()}/{_player.PlayerInventory.MaxWeight} kg";

        string border = new string('─', text.Length + 2);
        int width = Console.WindowWidth;

        Console.SetCursorPosition(0, topRow);
        Console.Write($"┌{border}┐".PadRight(width));
        Console.SetCursorPosition(0, topRow + 1);
        Console.Write($"│ {text} │".PadRight(width));
        Console.SetCursorPosition(0, topRow + 2);
        Console.Write($"└{border}┘".PadRight(width));

        int safeTop = Math.Max(savedTop, topRow + 4);
        Console.SetCursorPosition(savedLeft, safeTop);
    }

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

    public static void Pause()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\nPress any key to continue...\n");
        Console.ResetColor();
        Console.ReadKey(true);
        ClearScreen();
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