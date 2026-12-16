
using System;

class Belikov
{
    static void Main()
    {
        bool exit = false;

        while (exit == false)
        {
            Console.Clear();
            Console.WriteLine("=== МИНИ-ИГРЫ ===");
            Console.WriteLine("1 - Викторина");
            Console.WriteLine("2 - Виселица");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите игру: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Quiz();
            }
            else if (choice == "2")
            {
                Hangman();
            }
            else if (choice == "0")
            {
                exit = true;
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
                Console.ReadLine();
            }
        }
    }

    static void Quiz()
    {
        string[] questions =
        {
            "Какой язык программирования мы изучаем?",
            "Сколько бит в одном байте?",
            "Столица Франции?",
            "Как называется главный метод в C#-программе?",
            "Что выведет Console.WriteLine(2 + 2)?"
        };

        string[,] options =
        {
            { "1) Python", "2) C#", "3) Java", "4) C++" },
            { "1) 4", "2) 8", "3) 16", "4) 32" },
            { "1) Берлин", "2) Рим", "3) Париж", "4) Мадрид" },
            { "1) Start", "2) Begin", "3) Main", "4) Run" },
            { "1) 4", "2) 22", "3) Ошибку", "4) 44" }
        };

        int[] correct = { 2, 2, 3, 3, 1 };

        int score = 0;

        Console.Clear();
        Console.WriteLine("=== ВИКТОРИНА ===");
        Console.WriteLine("Вам предстоит ответить на 5 вопросов.");
        Console.WriteLine("Выберите правильный ответ от 1 до 4.");
        Console.WriteLine("Нажмите Enter, чтобы начать.");
        Console.ReadLine();

        for (int i = 0; i < questions.Length; i++)
        {
            Console.Clear();

            Console.WriteLine("Вопрос " + (i + 1) + " из " + questions.Length);
            Console.WriteLine();
            Console.WriteLine(questions[i]);
            Console.WriteLine();

            for (int j = 0; j < 4; j++)
            {
                Console.WriteLine(options[i, j]);
            }

            int answer = 0;
            bool validAnswer = false;

            do
            {
                Console.WriteLine();
                Console.Write("Ваш ответ (1-4): ");

                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out answer) && answer >= 1 && answer <= 4)
                {
                    validAnswer = true;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число от 1 до 4.");
                }

            } while (validAnswer == false);

            if (answer == correct[i])
            {
                Console.WriteLine("Верно!");
                score++;
            }
            else
            {
                Console.WriteLine("Неверно!");
                Console.WriteLine("Правильный ответ: " + options[i, correct[i] - 1]);
            }

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для следующего вопроса.");
            Console.ReadLine();
        }

        Console.Clear();

        double percentage = (double)score / questions.Length * 100;

        Console.WriteLine("=== РЕЗУЛЬТАТ ВИКТОРИНЫ ===");
        Console.WriteLine("Правильных ответов: " + score + " из " + questions.Length);
        Console.WriteLine("Процент правильных ответов: " + percentage + "%");

        if (percentage < 40)
        {
            Console.WriteLine("Ваш титул: Новичок");
        }
        else if (percentage < 70)
        {
            Console.WriteLine("Ваш титул: Знаток");
        }
        else if (percentage < 90)
        {
            Console.WriteLine("Ваш титул: Мастер");
        }
        else
        {
            Console.WriteLine("Ваш титул: Гений");
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для возврата в меню.");
        Console.ReadLine();
    }

    static void Hangman()
    {
        Random random = new Random();

        string[] words =
        {
            "программа",
            "массив",
            "компьютер",
            "монитор",
            "клавиатура",
            "разработка",
            "переменная",
            "алгоритм"
        };

        string[] gallows =
        {
            "",

            @" +---+
 |   |
 O   |
     |
     |
     |
=========",

            @" +---+
 |   |
 O   |
 |   |
     |
     |
=========",

            @" +---+
 |   |
 O   |
/|   |
     |
     |
=========",

            @" +---+
 |   |
 O   |
/|\  |
     |
     |
=========",

            @" +---+
 |   |
 O   |
/|\  |
/    |
     |
=========",

            @" +---+
 |   |
 O   |
/|\  |
/ \  |
     |
========="
        };

        string word = words[random.Next(0, words.Length)].ToUpper();

        char[] usedLetters = new char[33];
        int usedCount = 0;

        bool[] opened = new bool[word.Length];

        int errors = 0;
        int openedCount = 0;

        Console.Clear();
        Console.WriteLine("=== ВИСЕЛИЦА ===");
        Console.WriteLine("Отгадайте загаданное слово по буквам.");
        Console.WriteLine("За каждую неправильную букву добавляется ошибка.");
        Console.WriteLine("Максимум ошибок: 6.");
        Console.WriteLine("Нажмите Enter, чтобы начать.");
        Console.ReadLine();

        while (errors < 6 && openedCount < word.Length)
        {
            Console.Clear();

            Console.WriteLine("=== ВИСЕЛИЦА ===");
            Console.WriteLine(gallows[errors]);
            Console.WriteLine();

            for (int i = 0; i < word.Length; i++)
            {
                if (opened[i] == true)
                {
                    Console.Write(word[i] + " ");
                }
                else
                {
                    Console.Write("_ ");
                }
            }

            Console.WriteLine();
            Console.WriteLine();

            Console.Write("Использованные буквы: ");

            for (int i = 0; i < usedCount; i++)
            {
                Console.Write(usedLetters[i] + " ");
            }

            Console.WriteLine();
            Console.WriteLine("Осталось ошибок: " + (6 - errors));

            char letter = '\0';
            bool validInput = false;

            do
            {
                Console.WriteLine();
                Console.Write("Введите одну русскую букву: ");

                string input = Console.ReadLine() ?? "";

                if (input.Length != 1)
                {
                    Console.WriteLine("Введите ровно одну букву!");
                }
                else
                {
                    char enteredLetter = char.ToUpper(input[0]);

                    if ((enteredLetter >= 'А' && enteredLetter <= 'Я') || enteredLetter == 'Ё')
                    {
                        bool alreadyUsed = false;

                        for (int i = 0; i < usedCount; i++)
                        {
                            if (usedLetters[i] == enteredLetter)
                            {
                                alreadyUsed = true;
                            }
                        }

                        if (alreadyUsed == true)
                        {
                            Console.WriteLine("Эта буква уже была!");
                        }
                        else
                        {
                            letter = enteredLetter;
                            validInput = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Нужно ввести русскую букву!");
                    }
                }

            } while (validInput == false);

            usedLetters[usedCount] = letter;
            usedCount++;

            bool letterFound = false;

            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == letter)
                {
                    opened[i] = true;
                    openedCount++;
                    letterFound = true;
                }
            }

            if (letterFound == true)
            {
                Console.WriteLine("Такая буква есть в слове!");
            }
            else
            {
                Console.WriteLine("Такой буквы нет!");
                errors++;
            }

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для продолжения.");
            Console.ReadLine();
        }

        Console.Clear();

        Console.WriteLine("=== РЕЗУЛЬТАТ ИГРЫ ===");
        Console.WriteLine(gallows[errors]);

        if (openedCount == word.Length)
        {
            Console.WriteLine("Победа!");
        }
        else
        {
            Console.WriteLine("Проигрыш!");
        }

        Console.WriteLine("Загаданное слово: " + word);
        Console.WriteLine("Количество ошибок: " + errors);

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для возврата в меню.");
        Console.ReadLine();
    }
}
