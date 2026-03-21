using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ConsoleRPG
{
    // ==================== НАСТРОЙКИ КОНСОЛИ ====================
    static class UI
    {
        public const int Width = 60;

        public static void Init()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "⚔ Хроники Забытых Земель";
            try
            {
                Console.WindowWidth = Math.Max(Console.WindowWidth, 65);
                Console.WindowHeight = Math.Max(Console.WindowHeight, 35);
            }
            catch { }
            Console.CursorVisible = false;
        }

        // ═══ РАМКИ ═══
        public static void TopBorder(ConsoleColor color = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = color;
            Console.WriteLine("  ╔" + new string('═', Width) + "╗");
            Console.ResetColor();
        }

        public static void BottomBorder(ConsoleColor color = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = color;
            Console.WriteLine("  ╚" + new string('═', Width) + "╝");
            Console.ResetColor();
        }

        public static void MidBorder(ConsoleColor color = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = color;
            Console.WriteLine("  ╠" + new string('═', Width) + "╣");
            Console.ResetColor();
        }

        public static void Line(string text, ConsoleColor color = ConsoleColor.White,
                                ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = borderColor;
            Console.Write("  ║ ");
            Console.ForegroundColor = color;

            if (text.Length > Width - 2)
                text = text.Substring(0, Width - 2);

            Console.Write(text);
            int padding = Width - text.Length - 1;
            Console.Write(new string(' ', Math.Max(0, padding)));
            Console.ForegroundColor = borderColor;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        public static void EmptyLine(ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            Line("", ConsoleColor.White, borderColor);
        }

        public static void CenteredLine(string text, ConsoleColor color = ConsoleColor.White,
                                         ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            int totalPad = Width - 2 - text.Length;
            int left = Math.Max(0, totalPad / 2);
            int right = Math.Max(0, totalPad - left);
            string padded = new string(' ', left) + text + new string(' ', right);

            Console.ForegroundColor = borderColor;
            Console.Write("  ║ ");
            Console.ForegroundColor = color;
            Console.Write(padded);
            Console.ForegroundColor = borderColor;
            Console.WriteLine(" ║");
            Console.ResetColor();
        }

        // ═══ ПОЛОСКИ HP / МАНЫ ═══
        public static string Bar(int current, int max, int width = 25, char filled = '█', char empty = '░')
        {
            double ratio = max > 0 ? (double)current / max : 0;
            int fill = (int)(ratio * width);
            return new string(filled, fill) + new string(empty, width - fill);
        }

        public static void HPBar(string label, int current, int max, int barWidth = 25,
                                  ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            double ratio = max > 0 ? (double)current / max : 0;
            ConsoleColor barColor = ratio > 0.6 ? ConsoleColor.Green
                                  : ratio > 0.3 ? ConsoleColor.Yellow
                                  : ConsoleColor.Red;

            Console.ForegroundColor = borderColor;
            Console.Write("  ║ ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"{label}: ");
            Console.ForegroundColor = barColor;
            Console.Write("[" + Bar(current, max, barWidth) + "]");
            string nums = $" {current}/{max}";
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(nums);

            int used = label.Length + 2 + barWidth + 2 + nums.Length + 1;
            int pad = Width - used;
            Console.Write(new string(' ', Math.Max(0, pad)));
            Console.ForegroundColor = borderColor;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        public static void ManaBar(string label, int current, int max, int barWidth = 25,
                                    ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = borderColor;
            Console.Write("  ║ ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"{label}: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("[" + Bar(current, max, barWidth) + "]");
            string nums = $" {current}/{max}";
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(nums);

            int used = label.Length + 2 + barWidth + 2 + nums.Length + 1;
            int pad = Width - used;
            Console.Write(new string(' ', Math.Max(0, pad)));
            Console.ForegroundColor = borderColor;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        public static void ExpBar(int current, int max, ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = borderColor;
            Console.Write("  ║ ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("EXP: ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("[" + Bar(current, max, 25, '▓', '░') + "]");
            string nums = $" {current}/{max}";
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write(nums);

            int used = 5 + 25 + 2 + nums.Length + 1;
            int pad = Width - used;
            Console.Write(new string(' ', Math.Max(0, pad)));
            Console.ForegroundColor = borderColor;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        // ═══ ПУНКТ МЕНЮ ═══
        public static void MenuItem(string key, string text, ConsoleColor keyColor = ConsoleColor.Yellow,
                                     ConsoleColor textColor = ConsoleColor.White,
                                     ConsoleColor borderColor = ConsoleColor.DarkGray)
        {
            Console.ForegroundColor = borderColor;
            Console.Write("  ║   ");
            Console.ForegroundColor = keyColor;
            Console.Write($"[{key}]");
            Console.ForegroundColor = textColor;
            Console.Write($" {text}");

            int used = key.Length + 2 + 1 + text.Length + 3;
            int pad = Width - used;
            Console.Write(new string(' ', Math.Max(0, pad)));
            Console.ForegroundColor = borderColor;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        // ═══ ВВОД ═══
        public static string Input(string prompt = ">")
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  {prompt} ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.CursorVisible = true;
            string result = Console.ReadLine() ?? "";
            Console.CursorVisible = false;
            Console.ResetColor();
            return result;
        }

        // ═══ АНИМИРОВАННЫЙ ТЕКСТ ═══
        public static void TypeWrite(string text, int delay = 20, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.ResetColor();
        }

        public static void Pause(string msg = "  Нажмите любую клавишу...")
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(msg);
            Console.ResetColor();
            Console.ReadKey(true);
        }

        // ═══ АНИМАЦИЯ УДАРА ═══
        public static void AttackAnimation()
        {
            string[] frames = { "  .", "  ..", "  ...", "  ...✦", "  ...✦ !" };
            foreach (var f in frames)
            {
                Console.Write("\r" + f);
                Thread.Sleep(100);
            }
            Console.WriteLine();
        }

        public static void FlashScreen(ConsoleColor color, int times = 2)
        {
            for (int i = 0; i < times; i++)
            {
                Console.BackgroundColor = color;
                Console.Clear();
                Thread.Sleep(80);
                Console.BackgroundColor = ConsoleColor.Black;
                Console.Clear();
                Thread.Sleep(80);
            }
        }
    }

    // ==================== ПЕРЕЧИСЛЕНИЯ ====================
    enum HeroClass { Воин = 1, Маг = 2, Лучник = 3 }
    enum ItemType { ЗельеHP, ЗельеМаны, Бомба, Щит }

    // ==================== ПРЕДМЕТ ====================
    class Item
    {
        public string Name { get; set; }
        public ItemType Type { get; set; }
        public int Power { get; set; }
        public int Price { get; set; }
        public string Icon { get; set; }

        public Item(string name, ItemType type, int power, int price, string icon = "*")
        {
            Name = name; Type = type; Power = power; Price = price; Icon = icon;
        }
    }

    // ==================== НАВЫК ====================
    class Skill
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public int ManaCost { get; set; }
        public string Desc { get; set; }
        public bool IsBuff { get; set; }

        public Skill(string name, int dmg, int mana, string desc, bool buff = false)
        {
            Name = name; Damage = dmg; ManaCost = mana; Desc = desc; IsBuff = buff;
        }
    }

    // ==================== СУЩЕСТВО ====================
    abstract class Creature
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }

        public bool IsAlive => HP > 0;

        public int TakeDamage(int dmg)
        {
            int actual = Math.Max(1, dmg - Def);
            HP = Math.Max(0, HP - actual);
            return actual;
        }
    }

    // ==================== ГЕРОЙ ====================
    class Hero : Creature
    {
        public HeroClass Class { get; set; }
        public int Mana { get; set; }
        public int MaxMana { get; set; }
        public int Exp { get; set; }
        public int ExpNext { get; set; }
        public int Level { get; set; }
        public int Gold { get; set; }
        public int Kills { get; set; }
        public List<Item> Inventory { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();

        public Hero(string name, HeroClass cls)
        {
            Name = name; Class = cls; Level = 1; Exp = 0; ExpNext = 100; Gold = 50;

            switch (cls)
            {
                case HeroClass.Воин:
                    MaxHP = 150; Atk = 18; Def = 10; MaxMana = 30;
                    Skills.Add(new Skill("Мощный удар", 35, 10, "Удар с размаху"));
                    Skills.Add(new Skill("Вихрь клинка", 25, 8, "Круговая атака"));
                    Skills.Add(new Skill("Боевой клич", 0, 15, "Атака +5", true));
                    break;
                case HeroClass.Маг:
                    MaxHP = 90; Atk = 10; Def = 5; MaxMana = 100;
                    Skills.Add(new Skill("Огненный шар", 45, 20, "Огненная магия"));
                    Skills.Add(new Skill("Ледяная стрела", 30, 12, "Ледяная магия"));
                    Skills.Add(new Skill("Молния", 55, 30, "Удар молнии"));
                    break;
                case HeroClass.Лучник:
                    MaxHP = 110; Atk = 22; Def = 7; MaxMana = 50;
                    Skills.Add(new Skill("Тройной выстрел", 38, 15, "Три стрелы"));
                    Skills.Add(new Skill("Ядовитая стрела", 28, 10, "Стрела с ядом"));
                    Skills.Add(new Skill("Град стрел", 50, 25, "Шквал стрел"));
                    break;
            }

            HP = MaxHP; Mana = MaxMana;
            Inventory.Add(new Item("Малое зелье HP", ItemType.ЗельеHP, 30, 15, "+"));
            Inventory.Add(new Item("Малое зелье HP", ItemType.ЗельеHP, 30, 15, "+"));
        }

        public string ClassIcon => Class switch
        {
            HeroClass.Воин => "[WAR]",
            HeroClass.Маг => "[MAG]",
            HeroClass.Лучник => "[ARC]",
            _ => "[???]"
        };

        public bool GainExp(int exp)
        {
            Exp += exp;
            bool up = false;
            while (Exp >= ExpNext)
            {
                Exp -= ExpNext;
                LevelUp();
                up = true;
            }
            return up;
        }

        void LevelUp()
        {
            Level++;
            ExpNext = (int)(ExpNext * 1.5);

            int hpG = Class == HeroClass.Воин ? 20 : Class == HeroClass.Маг ? 10 : 15;
            int atkG = Class == HeroClass.Лучник ? 4 : 3;
            int defG = Class == HeroClass.Воин ? 3 : 1;
            int manaG = Class == HeroClass.Маг ? 15 : 5;

            MaxHP += hpG; HP = MaxHP;
            Atk += atkG; Def += defG;
            MaxMana += manaG; Mana = MaxMana;

            if (Level % 3 == 0)
                Skills.Add(new Skill($"Ульта Ур.{Level / 3}", 30 + Level * 8, 20 + Level * 3, "Мощная способность"));
        }

        public void DrawPanel(ConsoleColor border = ConsoleColor.Cyan)
        {
            UI.TopBorder(border);
            UI.CenteredLine($"{ClassIcon} {Name}  --  Уровень {Level}", ConsoleColor.White, border);
            UI.MidBorder(border);
            UI.HPBar("HP  ", HP, MaxHP, 22, border);
            UI.ManaBar("МАНА", Mana, MaxMana, 22, border);
            UI.ExpBar(Exp, ExpNext, border);
            UI.MidBorder(border);
            UI.Line($"  ATK: {Atk}    DEF: {Def}    GOLD: {Gold}", ConsoleColor.Gray, border);
            UI.BottomBorder(border);
        }

        public void UseItem(int idx, Enemy target = null)
        {
            if (idx < 0 || idx >= Inventory.Count) return;
            var item = Inventory[idx];

            switch (item.Type)
            {
                case ItemType.ЗельеHP:
                    HP = Math.Min(MaxHP, HP + item.Power);
                    UI.Line($"  + Восстановлено {item.Power} HP!", ConsoleColor.Green);
                    break;
                case ItemType.ЗельеМаны:
                    Mana = Math.Min(MaxMana, Mana + item.Power);
                    UI.Line($"  + Восстановлено {item.Power} маны!", ConsoleColor.Cyan);
                    break;
                case ItemType.Бомба:
                    if (target != null)
                    {
                        int d = target.TakeDamage(item.Power);
                        UI.Line($"  * БОМБА! {d} урона по {target.Name}!", ConsoleColor.Red);
                    }
                    break;
                case ItemType.Щит:
                    Def += item.Power;
                    UI.Line($"  + Защита +{item.Power}! (DEF: {Def})", ConsoleColor.Yellow);
                    break;
            }
            Inventory.RemoveAt(idx);
        }
    }

    // ==================== ВРАГ ====================
    class Enemy : Creature
    {
        public int ExpR { get; set; }
        public int GoldR { get; set; }
        public bool IsBoss { get; set; }
        public string Art { get; set; }

        public Enemy(string name, int hp, int atk, int def, int exp, int gold,
                     bool boss = false, string art = "")
        {
            Name = name; MaxHP = hp; HP = hp; Atk = atk; Def = def;
            ExpR = exp; GoldR = gold; IsBoss = boss;
            Art = string.IsNullOrEmpty(art) ? GetDefaultArt(name) : art;
        }

        static string GetDefaultArt(string name)
        {
            if (name.Contains("Слизень")) return @"
       .-~~~-.
     .'       '.
     |  O   O  |
      '.  ~  .'
        '---'";
            if (name.Contains("Скелет")) return @"
        .-.
       (o.o)
        |=|
       __|__
      //.=|=.\\
     // .=|=. \\
     \\ .=|=. //
      \\(___)//";
            if (name.Contains("Дракон") || name.Contains("ДРАКОН")) return @"
            __        _
           / /\      | \
          / /  \     |  \
         / / /\ \   / /\ \
        / / /__\ \ / /  \ \
       /_/  ____\_V_/    \_\
            \  DRAGON  /
             '--------'";
            if (name.Contains("Крыса")) return @"
          ()()
         ( --)
          \  |
          /  \
         /|  |\";
            if (name.Contains("Орк")) return @"
         ___
        / _ \
       | / \ |
       ||   ||
       |  O  |
        \___/";
            if (name.Contains("Демон") || name.Contains("ТЬМЫ") || name.Contains("НЕЖИТИ")) return @"
        /\  /\
       /  \/  \
      | (__)  |
      |  \/   |
       \ /\ /
        V  V";
            return @"
        .---.
       / o o \
      |   ^   |
       \ --- /
        '---'";
        }

        public void DrawPanel(ConsoleColor border = ConsoleColor.Red)
        {
            UI.TopBorder(border);

            if (IsBoss)
                UI.CenteredLine("*** B O S S ***", ConsoleColor.DarkRed, border);

            UI.CenteredLine(Name, IsBoss ? ConsoleColor.Red : ConsoleColor.Magenta, border);
            UI.MidBorder(border);

            // ASCII арт врага
            foreach (var line in Art.Split('\n'))
            {
                if (!string.IsNullOrWhiteSpace(line))
                    UI.CenteredLine(line.TrimEnd(), IsBoss ? ConsoleColor.DarkRed : ConsoleColor.DarkMagenta, border);
            }

            UI.MidBorder(border);
            UI.HPBar("HP  ", HP, MaxHP, 22, border);
            UI.Line($"  ATK: {Atk}    DEF: {Def}", ConsoleColor.Gray, border);
            UI.BottomBorder(border);
        }
    }

    // ==================== ФАБРИКА ВРАГОВ ====================
    static class EnemyFactory
    {
        static Random rng = new();

        public static Enemy Create(int level)
        {
            int s = level * 3;
            int tier = Math.Min(level / 2, 4);

            var pool = tier switch
            {
                0 => new List<Enemy> {
                    new("Слизень", 30+s, 8, 2, 25, 10),
                    new("Крыса", 25+s, 10, 1, 20, 8),
                    new("Гоблин", 40+s, 12, 3, 35, 15),
                },
                1 => new List<Enemy> {
                    new("Скелет", 50+s, 15, 5, 45, 20),
                    new("Волк", 45+s, 18, 4, 40, 18),
                    new("Бандит", 60+s, 16, 6, 50, 25),
                },
                2 => new List<Enemy> {
                    new("Орк", 80+s, 20, 8, 65, 30),
                    new("Тёмный маг", 60+s, 25, 5, 70, 35),
                    new("Минотавр", 100+s, 22, 10, 80, 40),
                },
                3 => new List<Enemy> {
                    new("Демон", 120+s, 28, 12, 100, 50),
                    new("Виверна", 110+s, 30, 10, 95, 45),
                },
                _ => new List<Enemy> {
                    new("Древний дракон", 150+s, 35, 15, 150, 70),
                    new("Архидемон", 180+s, 38, 14, 170, 75),
                },
            };
            return pool[rng.Next(pool.Count)];
        }

        public static Enemy CreateBoss(int level)
        {
            int s = level * 5;
            var bosses = new List<Enemy>
            {
                new("КОРОЛЬ НЕЖИТИ", 250+s, 30, 15, 300, 200, true),
                new("ДРАКОН ХАОСА", 300+s, 35, 12, 350, 250, true),
                new("ПОВЕЛИТЕЛЬ ТЬМЫ", 350+s, 40, 18, 500, 300, true),
            };
            return bosses[rng.Next(bosses.Count)];
        }
    }

    // ==================== МАГАЗИН ====================
    class Shop
    {
        readonly List<Item> goods = new()
        {
            new("Малое зелье HP",     ItemType.ЗельеHP,   30,  15, "+"),
            new("Среднее зелье HP",   ItemType.ЗельеHP,   60,  30, "+"),
            new("Большое зелье HP",   ItemType.ЗельеHP,   100, 50, "+"),
            new("Зелье маны",         ItemType.ЗельеМаны, 40,  20, "~"),
            new("Большое зелье маны", ItemType.ЗельеМаны, 80,  40, "~"),
            new("Бомба",              ItemType.Бомба,     50,  35, "*"),
            new("Мощная бомба",       ItemType.Бомба,     100, 60, "*"),
            new("Свиток защиты +3",   ItemType.Щит,       3,   45, "#"),
        };

        public void Open(Hero hero)
        {
            bool open = true;
            while (open)
            {
                Console.Clear();
                Console.WriteLine();

                UI.TopBorder(ConsoleColor.Yellow);
                UI.CenteredLine("МАГАЗИН ПРИКЛЮЧЕНЦА", ConsoleColor.Yellow, ConsoleColor.Yellow);
                UI.MidBorder(ConsoleColor.Yellow);

                for (int i = 0; i < goods.Count; i++)
                {
                    var g = goods[i];
                    string line = $"  [{i + 1}] {g.Icon} {g.Name,-22} Сила:{g.Power,-4} {g.Price}g";
                    bool canBuy = hero.Gold >= g.Price;
                    UI.Line(line, canBuy ? ConsoleColor.White : ConsoleColor.DarkGray, ConsoleColor.Yellow);
                }

                UI.MidBorder(ConsoleColor.Yellow);
                UI.Line($"  Ваше золото: {hero.Gold}", ConsoleColor.Yellow, ConsoleColor.Yellow);
                UI.Line($"  Предметов:   {hero.Inventory.Count}", ConsoleColor.Gray, ConsoleColor.Yellow);
                UI.MidBorder(ConsoleColor.Yellow);
                UI.Line("  [0] Выйти из магазина", ConsoleColor.DarkGray, ConsoleColor.Yellow);
                UI.BottomBorder(ConsoleColor.Yellow);

                string input = UI.Input("Купить");

                if (int.TryParse(input, out int c))
                {
                    if (c == 0) { open = false; continue; }
                    if (c >= 1 && c <= goods.Count)
                    {
                        var item = goods[c - 1];
                        if (hero.Gold >= item.Price)
                        {
                            hero.Gold -= item.Price;
                            hero.Inventory.Add(new Item(item.Name, item.Type, item.Power, item.Price, item.Icon));
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"  ✓ Куплено: {item.Name}!");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("  ✗ Недостаточно золота!");
                        }
                        Console.ResetColor();
                        Thread.Sleep(800);
                    }
                }
            }
        }
    }

    // ==================== БОЙ ====================
    class Battle
    {
        static Random rng = new();

        public static bool Start(Hero hero, Enemy enemy)
        {
            // Вступление
            Console.Clear();
            Console.WriteLine();

            if (enemy.IsBoss)
            {
                UI.FlashScreen(ConsoleColor.DarkRed, 3);
                Console.Clear();
                Console.WriteLine();
                UI.TopBorder(ConsoleColor.Red);
                UI.CenteredLine("! ! !  В Н И М А Н И Е  ! ! !", ConsoleColor.Red, ConsoleColor.Red);
                UI.CenteredLine("ПОЯВИЛСЯ БОСС!", ConsoleColor.DarkRed, ConsoleColor.Red);
                UI.BottomBorder(ConsoleColor.Red);
            }

            Thread.Sleep(500);

            int turn = 1;

            while (hero.IsAlive && enemy.IsAlive)
            {
                // ═══ ОТРИСОВКА ПОЛЯ БОЕВКИ ═══
                Console.Clear();
                Console.WriteLine();

                // Заголовок хода
                UI.TopBorder(ConsoleColor.DarkYellow);
                UI.CenteredLine($"--- ХОД {turn} ---", ConsoleColor.DarkYellow, ConsoleColor.DarkYellow);
                UI.BottomBorder(ConsoleColor.DarkYellow);

                Console.WriteLine();

                // Панель врага
                enemy.DrawPanel(enemy.IsBoss ? ConsoleColor.Red : ConsoleColor.Magenta);

                Console.WriteLine();

                // Панель героя
                hero.DrawPanel(ConsoleColor.Cyan);

                Console.WriteLine();

                // Меню действий
                UI.TopBorder(ConsoleColor.DarkGray);
                UI.CenteredLine("ДЕЙСТВИЯ", ConsoleColor.White, ConsoleColor.DarkGray);
                UI.MidBorder(ConsoleColor.DarkGray);
                UI.MenuItem("1", "Атаковать", ConsoleColor.Red, ConsoleColor.White);
                UI.MenuItem("2", "Способность", ConsoleColor.Magenta, ConsoleColor.White);
                UI.MenuItem("3", $"Предмет ({hero.Inventory.Count})", ConsoleColor.Green, ConsoleColor.White);
                if (!enemy.IsBoss)
                    UI.MenuItem("4", "Бежать", ConsoleColor.DarkGray, ConsoleColor.DarkGray);
                UI.BottomBorder(ConsoleColor.DarkGray);

                string input = UI.Input("Действие");
                bool acted = false;

                switch (input)
                {
                    case "1": // Атака
                        acted = true;
                        bool crit = rng.Next(100) < 15;
                        int dmg = hero.Atk + rng.Next(-3, 6);
                        if (crit) dmg = (int)(dmg * 1.8);

                        UI.AttackAnimation();
                        int dealt = enemy.TakeDamage(dmg);

                        Console.ForegroundColor = crit ? ConsoleColor.Yellow : ConsoleColor.White;
                        if (crit)
                            Console.WriteLine($"  *** КРИТИЧЕСКИЙ УДАР! {dealt} урона! ***");
                        else
                            Console.WriteLine($"  >> {hero.Name} атакует! {dealt} урона!");
                        Console.ResetColor();
                        break;

                    case "2": // Способности
                        Console.Clear();
                        Console.WriteLine();
                        UI.TopBorder(ConsoleColor.Magenta);
                        UI.CenteredLine("СПОСОБНОСТИ", ConsoleColor.Magenta, ConsoleColor.Magenta);
                        UI.MidBorder(ConsoleColor.Magenta);

                        for (int i = 0; i < hero.Skills.Count; i++)
                        {
                            var s = hero.Skills[i];
                            bool canUse = hero.Mana >= s.ManaCost;
                            string line = $"  [{i + 1}] {s.Name,-20} DMG:{s.Damage,-4} MP:{s.ManaCost}";
                            UI.Line(line, canUse ? ConsoleColor.White : ConsoleColor.DarkGray, ConsoleColor.Magenta);
                        }

                        UI.MidBorder(ConsoleColor.Magenta);
                        UI.Line("  [0] Назад", ConsoleColor.DarkGray, ConsoleColor.Magenta);
                        UI.BottomBorder(ConsoleColor.Magenta);

                        string sk = UI.Input("Способность");
                        if (int.TryParse(sk, out int si) && si >= 1 && si <= hero.Skills.Count)
                        {
                            var skill = hero.Skills[si - 1];
                            if (hero.Mana >= skill.ManaCost)
                            {
                                hero.Mana -= skill.ManaCost;
                                acted = true;

                                if (skill.IsBuff)
                                {
                                    hero.Atk += 5;
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"\n  >> {skill.Name}! ATK -> {hero.Atk}!");
                                }
                                else
                                {
                                    int sd = skill.Damage + rng.Next(0, hero.Level * 2);
                                    UI.AttackAnimation();
                                    int sdmg = enemy.TakeDamage(sd);
                                    Console.ForegroundColor = ConsoleColor.Magenta;
                                    Console.WriteLine($"\n  >> {skill.Name}! {sdmg} урона!");
                                }
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\n  Недостаточно маны!");
                                Console.ResetColor();
                                Thread.Sleep(600);
                            }
                        }
                        break;

                    case "3": // Предметы
                        if (hero.Inventory.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("\n  Инвентарь пуст!");
                            Console.ResetColor();
                            Thread.Sleep(600);
                            break;
                        }

                        Console.Clear();
                        Console.WriteLine();
                        UI.TopBorder(ConsoleColor.Green);
                        UI.CenteredLine("ИНВЕНТАРЬ", ConsoleColor.Green, ConsoleColor.Green);
                        UI.MidBorder(ConsoleColor.Green);

                        for (int i = 0; i < hero.Inventory.Count; i++)
                        {
                            var it = hero.Inventory[i];
                            UI.Line($"  [{i + 1}] {it.Icon} {it.Name} (Сила: {it.Power})",
                                ConsoleColor.White, ConsoleColor.Green);
                        }

                        UI.MidBorder(ConsoleColor.Green);
                        UI.Line("  [0] Назад", ConsoleColor.DarkGray, ConsoleColor.Green);
                        UI.BottomBorder(ConsoleColor.Green);

                        string ii2 = UI.Input("Предмет");
                        if (int.TryParse(ii2, out int ix) && ix >= 1 && ix <= hero.Inventory.Count)
                        {
                            Console.WriteLine();
                            UI.TopBorder(ConsoleColor.Green);
                            hero.UseItem(ix - 1, enemy);
                            UI.BottomBorder(ConsoleColor.Green);
                            acted = true;
                        }
                        break;

                    case "4": // Побег
                        if (enemy.IsBoss)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n  От босса нельзя сбежать!");
                            Console.ResetColor();
                            Thread.Sleep(600);
                        }
                        else if (rng.Next(100) < 40)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("\n  >> Вы сбежали!");
                            Console.ResetColor();
                            Thread.Sleep(800);
                            return true;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n  >> Побег не удался!");
                            Console.ResetColor();
                            acted = true;
                        }
                        break;
                }

                if (!acted)
                {
                    Thread.Sleep(400);
                    continue;
                }

                Thread.Sleep(600);

                // Враг мёртв?
                if (!enemy.IsAlive)
                {
                    Console.WriteLine();
                    UI.TopBorder(ConsoleColor.Green);
                    UI.CenteredLine("П О Б Е Д А !", ConsoleColor.Green, ConsoleColor.Green);
                    UI.MidBorder(ConsoleColor.Green);
                    UI.Line($"  {enemy.Name} повержен!", ConsoleColor.White, ConsoleColor.Green);
                    UI.Line($"  + {enemy.GoldR} золота", ConsoleColor.Yellow, ConsoleColor.Green);
                    UI.Line($"  + {enemy.ExpR} опыта", ConsoleColor.Cyan, ConsoleColor.Green);

                    hero.Gold += enemy.GoldR;
                    hero.Kills++;

                    // Лут
                    if (rng.Next(100) < 30)
                    {
                        var loot = new Item("Трофейное зелье", ItemType.ЗельеHP, 20 + hero.Level * 5, 0, "+");
                        hero.Inventory.Add(loot);
                        UI.Line($"  ! Дроп: {loot.Name}!", ConsoleColor.Magenta, ConsoleColor.Green);
                    }

                    if (hero.GainExp(enemy.ExpR))
                    {
                        UI.MidBorder(ConsoleColor.Yellow);
                        UI.CenteredLine($"УРОВЕНЬ ПОВЫШЕН! -> {hero.Level}", ConsoleColor.Yellow, ConsoleColor.Yellow);
                        UI.Line($"  HP:{hero.MaxHP} ATK:{hero.Atk} DEF:{hero.Def} MP:{hero.MaxMana}",
                            ConsoleColor.White, ConsoleColor.Yellow);
                        UI.BottomBorder(ConsoleColor.Yellow);
                    }
                    else
                    {
                        UI.BottomBorder(ConsoleColor.Green);
                    }

                    UI.Pause();
                    return true;
                }

                // Ход врага
                Thread.Sleep(300);
                Console.WriteLine();

                int eDmg = enemy.Atk + rng.Next(-2, 5);
                bool eCrit = rng.Next(100) < 10;
                if (eCrit) eDmg = (int)(eDmg * 1.5);
                if (enemy.IsBoss && rng.Next(100) < 25)
                    eDmg = (int)(eDmg * 1.3);

                int eTaken = hero.TakeDamage(eDmg);

                Console.ForegroundColor = ConsoleColor.Red;
                if (eCrit)
                    Console.WriteLine($"  << {enemy.Name} КРИТ! {eTaken} урона!");
                else
                    Console.WriteLine($"  << {enemy.Name} атакует! {eTaken} урона!");
                Console.ResetColor();

                if (!hero.IsAlive)
                {
                    UI.FlashScreen(ConsoleColor.DarkRed, 2);
                    Console.Clear();
                    Console.WriteLine();
                    UI.TopBorder(ConsoleColor.DarkRed);
                    UI.CenteredLine("ВЫ ПОГИБЛИ...", ConsoleColor.Red, ConsoleColor.DarkRed);
                    UI.BottomBorder(ConsoleColor.DarkRed);
                    UI.Pause();
                    return false;
                }

                turn++;
                Thread.Sleep(500);
            }

            return hero.IsAlive;
        }
    }

    // ==================== ЛОКАЦИЯ ====================
    class Location
    {
        public string Name, Desc;
        public int MinLvl;
        public bool HasShop, HasBoss;
        public Location(string n, string d, int l, bool s, bool b)
        { Name = n; Desc = d; MinLvl = l; HasShop = s; HasBoss = b; }
    }

    // ==================== ОСНОВНАЯ ИГРА ====================
    class Game
    {
        Hero hero;
        Shop shop = new();
        Random rng = new();
        int locIdx = 0;

        List<Location> locs = new()
        {
            new("Тёмный лес",          "Мрачный лес, полный тварей",       1, true,  false),
            new("Горный перевал",       "Каменистые ущелья",                3, true,  false),
            new("Заброшенные руины",    "Древние руины с нежитью",          5, true,  false),
            new("Огненные пустоши",     "Выжженная земля, демоны",          7, false, false),
            new("Крепость Тьмы",        "Логово финального босса",          9, true,  true),
        };

        public void Run()
        {
            UI.Init();
            Title();
            CreateHero();
            GameLoop();
        }

        void Title()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"

      ██╗  ██╗██████╗  ██████╗ ███╗   ██╗██╗██╗  ██╗██╗
      ██║  ██║██╔══██╗██╔═══██╗████╗  ██║██║██║ ██╔╝██║
      ███████║██████╔╝██║   ██║██╔██╗ ██║██║█████╔╝ ██║
      ██╔══██║██╔══██╗██║   ██║██║╚██╗██║██║██╔═██╗ ██║
      ██║  ██║██║  ██║╚██████╔╝██║ ╚████║██║██║  ██╗██║
      ╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═══╝╚═╝╚═╝  ╚═╝╚═╝
            ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("          ====  ХРОНИКИ ЗАБЫТЫХ ЗЕМЕЛЬ  ====\n");
            Console.ResetColor();

            UI.TopBorder(ConsoleColor.DarkGray);
            UI.CenteredLine("Тьма поглощает мир.", ConsoleColor.Gray, ConsoleColor.DarkGray);
            UI.CenteredLine("Только герой может спасти его.", ConsoleColor.Gray, ConsoleColor.DarkGray);
            UI.CenteredLine("Сражайся. Становись сильнее. Победи зло.", ConsoleColor.DarkYellow, ConsoleColor.DarkGray);
            UI.BottomBorder(ConsoleColor.DarkGray);

            Console.WriteLine();
            UI.Pause();
        }

        void CreateHero()
        {
            Console.Clear();
            Console.WriteLine();

            UI.TopBorder(ConsoleColor.Yellow);
            UI.CenteredLine("СОЗДАНИЕ ГЕРОЯ", ConsoleColor.Yellow, ConsoleColor.Yellow);
            UI.BottomBorder(ConsoleColor.Yellow);

            Console.WriteLine();
            string name = UI.Input("Имя героя");
            if (string.IsNullOrWhiteSpace(name)) name = "Безымянный";

            Console.WriteLine();

            UI.TopBorder(ConsoleColor.DarkGray);
            UI.CenteredLine("ВЫБОР КЛАССА", ConsoleColor.White, ConsoleColor.DarkGray);
            UI.MidBorder(ConsoleColor.DarkGray);
            UI.EmptyLine();

            UI.Line("  [1] ВОИН", ConsoleColor.Red);
            UI.Line("      HP: ████████  ATK: ████    DEF: ████████", ConsoleColor.DarkRed);
            UI.Line("      Много HP и защиты, средняя атака", ConsoleColor.Gray);
            UI.EmptyLine();

            UI.Line("  [2] МАГ", ConsoleColor.Blue);
            UI.Line("      HP: ███       ATK: ██████  DEF: ██", ConsoleColor.DarkBlue);
            UI.Line("      Мало HP, мощная магия, много маны", ConsoleColor.Gray);
            UI.EmptyLine();

            UI.Line("  [3] ЛУЧНИК", ConsoleColor.Green);
            UI.Line("      HP: █████     ATK: ██████  DEF: ████", ConsoleColor.DarkGreen);
            UI.Line("      Баланс, высокая атака, ловкость", ConsoleColor.Gray);
            UI.EmptyLine();

            UI.BottomBorder(ConsoleColor.DarkGray);

            HeroClass cls = HeroClass.Воин;
            while (true)
            {
                string inp = UI.Input("Класс (1-3)");
                if (int.TryParse(inp, out int c) && c >= 1 && c <= 3)
                {
                    cls = (HeroClass)c;
                    break;
                }
            }

            hero = new Hero(name, cls);

            Console.Clear();
            Console.WriteLine();
            UI.TopBorder(ConsoleColor.Green);
            UI.CenteredLine("ГЕРОЙ СОЗДАН!", ConsoleColor.Green, ConsoleColor.Green);
            UI.BottomBorder(ConsoleColor.Green);
            Console.WriteLine();
            hero.DrawPanel();
            Console.WriteLine();
            UI.Pause();
        }

        void GameLoop()
        {
            bool running = true;

            while (running && hero.IsAlive)
            {
                Console.Clear();
                Console.WriteLine();

                var loc = locs[locIdx];

                // Заголовок локации
                UI.TopBorder(ConsoleColor.DarkYellow);
                UI.CenteredLine(loc.Name, ConsoleColor.Yellow, ConsoleColor.DarkYellow);
                UI.Line($"  {loc.Desc}", ConsoleColor.DarkGray, ConsoleColor.DarkYellow);
                UI.BottomBorder(ConsoleColor.DarkYellow);

                Console.WriteLine();

                // Панель героя
                hero.DrawPanel();

                Console.WriteLine();

                // Меню
                UI.TopBorder(ConsoleColor.DarkGray);
                UI.CenteredLine("ЧТО ДЕЛАТЬ?", ConsoleColor.White, ConsoleColor.DarkGray);
                UI.MidBorder(ConsoleColor.DarkGray);
                UI.MenuItem("1", "Искать врагов", ConsoleColor.Red);
                UI.MenuItem("2", $"Инвентарь [{hero.Inventory.Count}]", ConsoleColor.Green);

                if (loc.HasShop)
                    UI.MenuItem("3", "Магазин", ConsoleColor.Yellow);

                UI.MenuItem("4", "Отдохнуть (HP + Мана)", ConsoleColor.Cyan);
                UI.MenuItem("5", "Карта мира", ConsoleColor.DarkYellow);

                if (loc.HasBoss && hero.Level >= loc.MinLvl)
                    UI.MenuItem("6", ">>> СРАЗИТЬСЯ С БОССОМ <<<", ConsoleColor.Red, ConsoleColor.Red);

                UI.MenuItem("7", "Статистика", ConsoleColor.DarkCyan);
                UI.MenuItem("0", "Выйти", ConsoleColor.DarkGray, ConsoleColor.DarkGray);
                UI.BottomBorder(ConsoleColor.DarkGray);

                string input = UI.Input("Действие");

                switch (input)
                {
                    case "1":
                        if (hero.Level < loc.MinLvl)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\n  Нужен {loc.MinLvl} уровень!");
                            Console.ResetColor();
                            Thread.Sleep(800);
                            break;
                        }
                        var enemy = EnemyFactory.Create(hero.Level);
                        bool survived = Battle.Start(hero, enemy);
                        if (!hero.IsAlive) { GameOver(); running = false; }
                        break;

                    case "2":
                        ShowInventory();
                        break;

                    case "3":
                        if (loc.HasShop) shop.Open(hero);
                        break;

                    case "4":
                        Rest();
                        break;

                    case "5":
                        ChangeLocation();
                        break;

                    case "6":
                        if (loc.HasBoss && hero.Level >= loc.MinLvl)
                        {
                            var boss = EnemyFactory.CreateBoss(hero.Level);
                            bool won = Battle.Start(hero, boss);
                            if (won && hero.IsAlive) { Victory(); running = false; }
                            else if (!hero.IsAlive) { GameOver(); running = false; }
                        }
                        break;

                    case "7":
                        ShowStats();
                        break;

                    case "0":
                        running = false;
                        Console.Clear();
                        Console.WriteLine();
                        UI.TopBorder(ConsoleColor.DarkGray);
                        UI.CenteredLine("До встречи, герой!", ConsoleColor.Gray, ConsoleColor.DarkGray);
                        UI.BottomBorder(ConsoleColor.DarkGray);
                        break;
                }
            }
        }

        void ShowInventory()
        {
            Console.Clear();
            Console.WriteLine();

            UI.TopBorder(ConsoleColor.Green);
            UI.CenteredLine("ИНВЕНТАРЬ", ConsoleColor.Green, ConsoleColor.Green);
            UI.MidBorder(ConsoleColor.Green);

            if (hero.Inventory.Count == 0)
            {
                UI.CenteredLine("( пусто )", ConsoleColor.DarkGray, ConsoleColor.Green);
            }
            else
            {
                for (int i = 0; i < hero.Inventory.Count; i++)
                {
                    var it = hero.Inventory[i];
                    UI.Line($"  [{i + 1}] {it.Icon} {it.Name} (Сила: {it.Power})",
                        ConsoleColor.White, ConsoleColor.Green);
                }
            }

            UI.MidBorder(ConsoleColor.Green);
            UI.Line("  [0] Назад", ConsoleColor.DarkGray, ConsoleColor.Green);
            UI.BottomBorder(ConsoleColor.Green);

            string inp = UI.Input("Использовать");
            if (int.TryParse(inp, out int c) && c >= 1 && c <= hero.Inventory.Count)
            {
                Console.WriteLine();
                UI.TopBorder(ConsoleColor.Green);
                hero.UseItem(c - 1);
                UI.BottomBorder(ConsoleColor.Green);
                Thread.Sleep(800);
            }
        }

        void Rest()
        {
            int hpR = (int)(hero.MaxHP * 0.3);
            int mpR = (int)(hero.MaxMana * 0.5);
            hero.HP = Math.Min(hero.MaxHP, hero.HP + hpR);
            hero.Mana = Math.Min(hero.MaxMana, hero.Mana + mpR);

            Console.WriteLine();
            UI.TopBorder(ConsoleColor.DarkCyan);
            UI.CenteredLine("~ ОТДЫХ У КОСТРА ~", ConsoleColor.DarkYellow, ConsoleColor.DarkCyan);
            UI.MidBorder(ConsoleColor.DarkCyan);

            // Костёр ASCII
            UI.CenteredLine(@"        (  )", ConsoleColor.Yellow, ConsoleColor.DarkCyan);
            UI.CenteredLine(@"       (    )", ConsoleColor.DarkYellow, ConsoleColor.DarkCyan);
            UI.CenteredLine(@"        )  (", ConsoleColor.Red, ConsoleColor.DarkCyan);
            UI.CenteredLine(@"       /|  |\", ConsoleColor.DarkRed, ConsoleColor.DarkCyan);
            UI.CenteredLine(@"      /_|__|_\", ConsoleColor.DarkGray, ConsoleColor.DarkCyan);

            UI.MidBorder(ConsoleColor.DarkCyan);
            UI.Line($"  HP  +{hpR}  ->  {hero.HP}/{hero.MaxHP}", ConsoleColor.Green, ConsoleColor.DarkCyan);
            UI.Line($"  MP  +{mpR}  ->  {hero.Mana}/{hero.MaxMana}", ConsoleColor.Cyan, ConsoleColor.DarkCyan);
            UI.BottomBorder(ConsoleColor.DarkCyan);

            Thread.Sleep(1500);
            UI.Pause();
        }

        void ChangeLocation()
        {
            Console.Clear();
            Console.WriteLine();

            UI.TopBorder(ConsoleColor.DarkYellow);
            UI.CenteredLine("КАРТА МИРА", ConsoleColor.Yellow, ConsoleColor.DarkYellow);
            UI.MidBorder(ConsoleColor.DarkYellow);

            for (int i = 0; i < locs.Count; i++)
            {
                var l = locs[i];
                bool here = i == locIdx;
                bool available = hero.Level >= l.MinLvl;
                string marker = here ? " << ВЫ ЗДЕСЬ" : "";
                string extra = "";
                if (l.HasShop) extra += " [Магазин]";
                if (l.HasBoss) extra += " [БОСС]";

                string line = $"  [{i + 1}] {l.Name} (Ур.{l.MinLvl}+){extra}{marker}";
                ConsoleColor c = here ? ConsoleColor.Green :
                                 available ? ConsoleColor.White : ConsoleColor.DarkGray;
                UI.Line(line, c, ConsoleColor.DarkYellow);
            }

            UI.MidBorder(ConsoleColor.DarkYellow);
            UI.Line("  [0] Остаться", ConsoleColor.DarkGray, ConsoleColor.DarkYellow);
            UI.BottomBorder(ConsoleColor.DarkYellow);

            string inp = UI.Input("Куда");
            if (int.TryParse(inp, out int ch) && ch >= 1 && ch <= locs.Count)
            {
                if (hero.Level >= locs[ch - 1].MinLvl)
                {
                    locIdx = ch - 1;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n  >> Перемещение в: {locs[locIdx].Name}");
                    Console.ResetColor();

                    if (rng.Next(100) < 25)
                    {
                        Thread.Sleep(500);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  !! Засада по пути!");
                        Console.ResetColor();
                        Thread.Sleep(800);
                        Battle.Start(hero, EnemyFactory.Create(hero.Level));
                    }
                    else
                    {
                        Thread.Sleep(800);
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n  Нужен {locs[ch - 1].MinLvl} уровень!");
                    Console.ResetColor();
                    Thread.Sleep(800);
                }
            }
        }

        void ShowStats()
        {
            Console.Clear();
            Console.WriteLine();

            UI.TopBorder(ConsoleColor.Cyan);
            UI.CenteredLine("ПОДРОБНАЯ СТАТИСТИКА", ConsoleColor.Cyan, ConsoleColor.Cyan);
            UI.MidBorder(ConsoleColor.Cyan);
            UI.Line($"  Имя:       {hero.Name}", ConsoleColor.White, ConsoleColor.Cyan);
            UI.Line($"  Класс:     {hero.Class} {hero.ClassIcon}", ConsoleColor.White, ConsoleColor.Cyan);
            UI.Line($"  Уровень:   {hero.Level}", ConsoleColor.Yellow, ConsoleColor.Cyan);
            UI.MidBorder(ConsoleColor.Cyan);
            UI.HPBar("HP  ", hero.HP, hero.MaxHP, 22, ConsoleColor.Cyan);
            UI.ManaBar("МАНА", hero.Mana, hero.MaxMana, 22, ConsoleColor.Cyan);
            UI.ExpBar(hero.Exp, hero.ExpNext, ConsoleColor.Cyan);
            UI.MidBorder(ConsoleColor.Cyan);
            UI.Line($"  Атака:     {hero.Atk}", ConsoleColor.Red, ConsoleColor.Cyan);
            UI.Line($"  Защита:    {hero.Def}", ConsoleColor.Blue, ConsoleColor.Cyan);
            UI.Line($"  Золото:    {hero.Gold}", ConsoleColor.Yellow, ConsoleColor.Cyan);
            UI.Line($"  Убийств:   {hero.Kills}", ConsoleColor.DarkRed, ConsoleColor.Cyan);
            UI.MidBorder(ConsoleColor.Cyan);
            UI.CenteredLine("СПОСОБНОСТИ", ConsoleColor.Magenta, ConsoleColor.Cyan);
            UI.MidBorder(ConsoleColor.Cyan);

            foreach (var s in hero.Skills)
            {
                UI.Line($"  * {s.Name,-22} DMG:{s.Damage,-4} MP:{s.ManaCost}",
                    ConsoleColor.White, ConsoleColor.Cyan);
            }

            UI.BottomBorder(ConsoleColor.Cyan);
            UI.Pause();
        }

        void GameOver()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"

           ___    _    __  __ ___    _____   _____ ___
          / __|  /_\  |  \/  | __|  / _ \ \ / / __| _ \
         | (_ | / _ \ | |\/| | _|  | (_) \ V /| _||   /
          \___|/_/ \_\|_|  |_|___|  \___/ \_/ |___|_|_\

            ");
            Console.ResetColor();

            UI.TopBorder(ConsoleColor.DarkRed);
            UI.CenteredLine("Тьма поглотила этот мир...", ConsoleColor.Red, ConsoleColor.DarkRed);
            UI.MidBorder(ConsoleColor.DarkRed);
            UI.Line($"  Герой:    {hero.Name} (Ур.{hero.Level})", ConsoleColor.Gray, ConsoleColor.DarkRed);
            UI.Line($"  Класс:    {hero.Class}", ConsoleColor.Gray, ConsoleColor.DarkRed);
            UI.Line($"  Убийств:  {hero.Kills}", ConsoleColor.Gray, ConsoleColor.DarkRed);
            UI.Line($"  Золото:   {hero.Gold}", ConsoleColor.Yellow, ConsoleColor.DarkRed);
            UI.BottomBorder(ConsoleColor.DarkRed);
        }

        void Victory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"

         __   _____ ____ _____ ___  ______   __
         \ \ / /_ _/ ___|_   _/ _ \|  _ \ \ / /
          \ V / | | |     | || | | | |_) \ V /
           | |  | | |___  | || |_| |  _ < | |
           |_| |___\____| |_| \___/|_| \_\|_|

            ");
            Console.ResetColor();

            UI.TopBorder(ConsoleColor.Yellow);
            UI.CenteredLine("МИР СПАСЁН!", ConsoleColor.Yellow, ConsoleColor.Yellow);
            UI.MidBorder(ConsoleColor.Yellow);
            UI.Line($"  Герой:    {hero.Name}", ConsoleColor.White, ConsoleColor.Yellow);
            UI.Line($"  Класс:    {hero.Class} {hero.ClassIcon}", ConsoleColor.White, ConsoleColor.Yellow);
            UI.Line($"  Уровень:  {hero.Level}", ConsoleColor.Cyan, ConsoleColor.Yellow);
            UI.Line($"  Убийств:  {hero.Kills}", ConsoleColor.Red, ConsoleColor.Yellow);
            UI.Line($"  Золото:   {hero.Gold}", ConsoleColor.Yellow, ConsoleColor.Yellow);
            UI.BottomBorder(ConsoleColor.Yellow);
        }
    }

    // ==================== ЗАПУСК ====================
    class Program
    {
        static void Main()
        {
            new Game().Run();
            Console.CursorVisible = true;
            UI.Pause("\n  Нажмите клавишу для выхода...");
        }
    }
}