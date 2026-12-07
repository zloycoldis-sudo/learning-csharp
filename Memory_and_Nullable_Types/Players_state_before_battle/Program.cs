using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
namespace ConsoleApp1
{
    class Program
    {
        enum weaponSelection
        {
            Кулаки = 1,
            Ніж = 2,
            Пістолет = 3,
            Автомат = 4,
            Гранатомет = 5
        }
        enum armorSelection
        {
            Без_броні = 1,
            Легка_броня = 2,
            Середня_броня = 3,
            Важка_броня = 4,
            Екзоскелет = 5
        }
        static weaponSelection selectedWeapon = weaponSelection.Кулаки;
        static armorSelection selectedArmor = armorSelection.Без_броні;
        static int? weaponDamage = null;
        static int? protectionUnits = null;
        static double? bestTime = null;
        static int[]? lootDrops = null;
        static List<string>? inv = null;
        //адмінка для входу в гру, або збереження нового акаунта
        static string? playerName = "Admin";
        static string? playerPassword = "Zese1090Vq";
        static bool isSuccess = false;
        static void Main(string[] args)
        {
            Console.Clear();
            PlayerVerification();
            Thread.Sleep(2000);
            GameMenu();
            Thread.Sleep(2000);
            PlayerStatistic();
        }
        static void PlayerVerification()
        {
            do
            {
                Console.Clear();
                Console.Write("\nОберіть дію (0 - Вихід, 1 - Вхід, 2 - Реєстрація): ");
                char actionChoice = Console.ReadKey().KeyChar;
                if (actionChoice == '0') ExitGame();
                else if (actionChoice == '1') LoginPlayer();
                else if (actionChoice == '2') RegisterPlayer();
                else ShowError("Невірний вибір. Спробуйте ще раз.");
            }
            while(!isSuccess);
        }
        static void ExitGame()
        {
            Console.Clear();
            Console.WriteLine("Вихід з гри...");
            Thread.Sleep(2000);
            Console.Clear();
            Environment.Exit(0);
        }
        static void LoginPlayer()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("===Вхід в аккаунт(q для повернення назад)===");
                string? inputName = InputPlayerName();
                if (inputName == null) return;
                if (!string.Equals(inputName, playerName, StringComparison.OrdinalIgnoreCase))
                {
                    ShowError("Невірне ім'я гравця. Спробуйте ще раз.");
                    continue;
                }
                break;
            }
            while (true);
            do
            {
                Console.Clear();
                Console.WriteLine("===Вхід в аккаунт(q для повернення назад)===");
                string? inputPassword = InputPlayerPassword();
                if (inputPassword == null) return;
                if (inputPassword != playerPassword)
                {
                    ShowError("Невірний пароль. Спробуйте ще раз.");
                    continue;
                }
                break;
            }
            while (true);
            isSuccess = true;
            Success($"Вітаємо, {playerName}! Ви успішно увійшли в аккаунт.");
        }
        static void RegisterPlayer()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("===Реєстрація нового аккаунта(q для повернення назад)===");
                string? inputName = InputPlayerName();
                if (inputName == null) return;
                if (inputName.ToLower() == playerName.ToLower())
                {
                    ShowError("Це ім'я вже використовується. Спробуйте ще раз.");
                    continue;
                }
                playerName = inputName;
                break;
            }
            while (true);
            do
            {
                Console.Clear();
                Console.WriteLine("===Реєстрація нового аккаунта(q для повернення назад)===");
                string? inputPassword = InputPlayerPassword();
                if (inputPassword == null) return;
                playerPassword = inputPassword;
                break;
            }
            while (true);
            isSuccess = true;
            Success($"Вітаємо, {playerName}! Ви успішно зареєстрували новий аккаунт.");
        }
        static string? InputPlayerName()
        {
            do
            {
                Console.Clear();
                Console.Write("\nВведіть ім'я гравця(2-20 символів): ");
                string? inputName = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(inputName))
                {
                    ShowError("Ім'я гравця не може бути порожнім. Спробуйте ще раз.");
                    continue;
                }
                if (inputName.ToLower() == "q") return null;
                if (inputName.Length < 2 || inputName.Length > 20)
                {
                    ShowError("Невірна довжина імені гравця. Спробуйте ще раз.");
                    continue;
                }
                return inputName;
            }
            while (true);
        }
        static string? InputPlayerPassword()
        {
            do
            {
                Console.Clear();
                Console.Write("\nВведіть пароль(6-20 символів): ");
                string? inputPassword = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(inputPassword))
                {
                    ShowError("Пароль не може бути порожнім. Спробуйте ще раз.");
                    continue;
                }
                if (inputPassword.ToLower() == "q") return null;
                if (inputPassword.Length < 6 || inputPassword.Length > 20)
                {
                    ShowError("Невірна довжина пароля. Спробуйте ще раз.");
                    continue;
                }
                return inputPassword;
            }
            while (true);
        }
        static void GameMenu()
        {
            WeaponSelection();
            ArmorSelection();
        }
        static void WeaponSelection()
        {
            int countErrorsChoice = 0;
            bool isSuccessChoice = false;
            while (countErrorsChoice < 10 && !isSuccessChoice)
            {
                Console.Clear();
                Console.WriteLine("===Вибір зброї===");
                OutputWeaponEnum();
                ChoiceWeapon(ref countErrorsChoice, ref isSuccessChoice);
            }
            if (countErrorsChoice >= 10 && !isSuccessChoice) 
            {
                ShowError($"Ви перевищили кількість спроб вибору зброї({countErrorsChoice}). Зброя за замовчуванням буде встановлена на {selectedWeapon}.");
                return;
            }
            SetWeaponDamage();
            Success($"Ви обрали зброю: {selectedWeapon}. Урон {weaponDamage} од.");
        }
        static void OutputWeaponEnum()
        {
            Console.WriteLine("Доступні види зброї:");
            foreach (var weapon in Enum.GetValues<weaponSelection>())
            {
                Console.WriteLine($"{(int)weapon} - {weapon}");
            }
        }
        static void ChoiceWeapon(ref int countErrorsChoice, ref bool isSuccessChoice)
        {
                char weaponChoice = Console.ReadKey().KeyChar;
                if (!int.TryParse(weaponChoice.ToString(), out int choice) || !Enum.IsDefined(typeof(weaponSelection), choice))
                {
                    ShowError("Невірний вибір зброї. Спробуйте ще раз.");
                    countErrorsChoice++;
                    return;
                }
                selectedWeapon = (weaponSelection)choice;
                isSuccessChoice = true;
        }
        static void SetWeaponDamage()
        {
            weaponDamage = selectedWeapon switch
            {
                weaponSelection.Кулаки => 10,
                weaponSelection.Ніж => 25,
                weaponSelection.Пістолет => 40,
                weaponSelection.Автомат => 60,
                weaponSelection.Гранатомет => 90
            };
        }
        static void ArmorSelection()
        {
            int countErrorsChoice = 0;
            bool isSuccessChoice = false;
            while (countErrorsChoice < 10 && !isSuccessChoice)
            {
                Console.Clear();
                Console.WriteLine("===Вибір броні===");
                OutputArmorEnum();
                ChoiceArmor(ref countErrorsChoice, ref isSuccessChoice);
            }
            if (countErrorsChoice >= 10 && !isSuccessChoice) 
            {
                ShowError($"Ви перевищили кількість спроб вибору броні({countErrorsChoice}). Броня за замовчуванням буде встановлена на {selectedArmor}.");
                return;
            }
            ProtectionUnitsArmor();
            Success($"Ви обрали броню: {selectedArmor}. Захист від {protectionUnits} од. урону.");
        }
        static void OutputArmorEnum()
        {
            Console.WriteLine("Доступні види броні:");
            foreach (var armor in Enum.GetValues<armorSelection>())
            {
                Console.WriteLine($"{(int)armor} - {armor}");
            }
        }
        static void ChoiceArmor(ref int countErrorsChoice, ref bool isSuccessChoice)
        {
                char armorChoice = Console.ReadKey().KeyChar;
                if (!int.TryParse(armorChoice.ToString(), out int choice) || !Enum.IsDefined(typeof(armorSelection), choice))
                {
                    ShowError("Невірний вибір броні. Спробуйте ще раз.");
                    countErrorsChoice++;
                    return;
                }
                selectedArmor = (armorSelection)choice;
                isSuccessChoice = true;
        }
        static void ProtectionUnitsArmor()
        {
            protectionUnits = selectedArmor switch
            {
                armorSelection.Без_броні => 0,
                armorSelection.Легка_броня => 25,
                armorSelection.Середня_броня => 50,
                armorSelection.Важка_броня => 100,
                armorSelection.Екзоскелет => 150
            };
        }
        static void PlayerStatistic()
        {
            string lootText = lootDrops is { Length: > 0 } ? string.Join(", ", lootDrops) : "Немає дропів";
            string invText = inv is { Count: > 0 } ? string.Join(", ", inv) : "Інвентарь пустий";
            Console.Clear();
            Console.WriteLine($"""
            ===Статистика гравця перед боєм===
            Ім'я гравця: {playerName}
            Зброя: {selectedWeapon} (Урон: {weaponDamage ?? 10} од.)
            Броня: {selectedArmor} (Захист від урону: {protectionUnits ?? 0} од.)
            Рекордний час: {bestTime?.ToString() ?? "Немає рекорду"}
            Дропи: {lootText}
            Інвентарь: {invText}
            """);
        }
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: {message}");
            Thread.Sleep(1500);
            Console.ResetColor();
            Console.Clear();
        }
        static void Success(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nSuccess: {message}");
            Thread.Sleep(1500);
            Console.ResetColor();
            Console.Clear();
        }
    }
}