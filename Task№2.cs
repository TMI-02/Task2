using System;
using System.Collections.Generic;

namespace ZooProgram
{
    // Базовый класс Animal
    abstract class Animal
    {
        public string Name;
        public int Age;
        public string Habitat;
        public string Diet;

        public Animal(string name, int age, string habitat, string diet)
        {
            Name = name;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }

        public virtual string GetInfo()
        {
            return "Кличка: " + Name + ", Возраст: " + Age + ", Среда: " + Habitat + ", Питание: " + Diet;
        }
    }

    // Класс Млекопитающее
    class Mammal : Animal
    {
        public bool HasFur;

        public Mammal(string name, int age, string habitat, string diet, bool hasFur)
            : base(name, age, habitat, diet)
        {
            HasFur = hasFur;
        }

        public override string GetInfo()
        {
            string furInfo;
            if (HasFur == true)
            {
                furInfo = "есть";
            }
            else
            {
                furInfo = "нет";
            }

            return base.GetInfo() + ", Тип: Млекопитающее, Шерсть: " + furInfo;
        }
    }

    // Класс Птица
    class Bird : Animal
    {
        public double WingSpan;

        public Bird(string name, int age, string habitat, string diet, double wingSpan)
            : base(name, age, habitat, diet)
        {
            WingSpan = wingSpan;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Тип: Птица, Размах крыльев: " + WingSpan + " м";
        }
    }

    // Класс Рыба
    class Fish : Animal
    {
        public string WaterType;

        public Fish(string name, int age, string habitat, string diet, string waterType)
            : base(name, age, habitat, diet)
        {
            WaterType = waterType;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Тип: Рыба, Тип воды: " + WaterType;
        }
    }

    // Класс Пресмыкающееся
    class Reptile : Animal
    {
        public bool IsVenomous;

        public Reptile(string name, int age, string habitat, string diet, bool isVenomous)
            : base(name, age, habitat, diet)
        {
            IsVenomous = isVenomous;
        }

        public override string GetInfo()
        {
            string venomInfo;
            if (IsVenomous == true)
            {
                venomInfo = "ядовит";
            }
            else
            {
                venomInfo = "неядовит";
            }

            return base.GetInfo() + ", Тип: Пресмыкающееся, Ядовитость: " + venomInfo;
        }
    }

    // Класс Земноводное
    class Amphibian : Animal
    {
        public string SkinMoisture;

        public Amphibian(string name, int age, string habitat, string diet, string skinMoisture)
            : base(name, age, habitat, diet)
        {
            SkinMoisture = skinMoisture;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Тип: Земноводное, Влажность кожи: " + SkinMoisture;
        }
    }

    // Класс-менеджер (Singleton)
    class AnimalManager
    {
        private static AnimalManager instance;
        private List<Animal> animals;

        private AnimalManager()
        {
            animals = new List<Animal>();
        }

        public static AnimalManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new AnimalManager();
                }
                return instance;
            }
        }

        public void AddAnimal(Animal animal)
        {
            animals.Add(animal);
            Console.WriteLine("Животное успешно добавлено!");
        }

        public void ShowAllAnimals()
        {
            if (animals.Count == 0)
            {
                Console.WriteLine("В зоопарке пока нет животных.");
                return;
            }

            Console.WriteLine("\n=== Список всех животных ===");
            for (int i = 0; i < animals.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + animals[i].GetInfo());
            }
        }

        public void ShowAnimalByIndex(int index)
        {
            if (index < 0 || index >= animals.Count)
            {
                Console.WriteLine("Ошибка! Животное с таким индексом не найдено.");
                return;
            }

            Console.WriteLine("\n=== Информация о животном ===");
            Console.WriteLine(animals[index].GetInfo());
        }

        public void ShowAnimalByName(string name)
        {
            bool found = false;

            for (int i = 0; i < animals.Count; i++)
            {
                if (animals[i].Name == name)
                {
                    Console.WriteLine("\n=== Информация о животном по кличке '" + name + "' ===");
                    Console.WriteLine(animals[i].GetInfo());
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("Животное с кличкой '" + name + "' не найдено.");
            }
        }

        public int GetAnimalCount()
        {
            return animals.Count;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Получаем экземпляр менеджера
            AnimalManager manager = AnimalManager.Instance;

            // Создаем тестовых животных
            Console.WriteLine("=== Создание тестовых животных ===");

            Mammal lion = new Mammal("Симба", 5, "саванна", "хищник", true);
            Bird eagle = new Bird("Орлан", 3, "горы", "хищник", 2.5);
            Fish shark = new Fish("Акула", 8, "океан", "хищник", "морская");
            Reptile snake = new Reptile("Кобра", 4, "пустыня", "хищник", true);
            Amphibian frog = new Amphibian("Квакша", 2, "болото", "насекомоядное", "высокая");
            Mammal rabbit = new Mammal("Пушок", 2, "степь", "травоядное", true);

            // Добавляем животных в менеджер
            manager.AddAnimal(lion);
            manager.AddAnimal(eagle);
            manager.AddAnimal(shark);
            manager.AddAnimal(snake);
            manager.AddAnimal(frog);
            manager.AddAnimal(rabbit);

            Console.WriteLine("\nДобавлено " + manager.GetAnimalCount() + " животных для демонстрации.");

            // Главное меню
            while (true)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("       ДОБРО ПОЖАЛОВАТЬ В ЗООПАРК!");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Показать всех животных");
                Console.WriteLine("2. Найти животное по индексу");
                Console.WriteLine("3. Найти животное по кличке");
                Console.WriteLine("4. Добавить новое животное");
                Console.WriteLine("5. Выйти");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.ShowAllAnimals();
                }
                else if (choice == "2")
                {
                    manager.ShowAllAnimals();
                    Console.Write("\nВведите номер животного: ");
                    string input = Console.ReadLine();
                    int index = Convert.ToInt32(input);
                    manager.ShowAnimalByIndex(index - 1);
                }
                else if (choice == "3")
                {
                    Console.Write("Введите кличку животного: ");
                    string name = Console.ReadLine();
                    manager.ShowAnimalByName(name);
                }
                else if (choice == "4")
                {
                    AddNewAnimal(manager);
                }
                else if (choice == "5")
                {
                    Console.WriteLine("До свидания! Спасибо за посещение зоопарка!");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    Console.WriteLine("Ошибка! Выберите действие от 1 до 5.");
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void AddNewAnimal(AnimalManager manager)
        {
            Console.WriteLine("\n=== Добавление нового животного ===");
            Console.WriteLine("Выберите тип животного:");
            Console.WriteLine("1. Млекопитающее");
            Console.WriteLine("2. Птица");
            Console.WriteLine("3. Рыба");
            Console.WriteLine("4. Пресмыкающееся");
            Console.WriteLine("5. Земноводное");
            Console.Write("Ваш выбор: ");

            string typeChoice = Console.ReadLine();

            Console.Write("Введите кличку: ");
            string name = Console.ReadLine();

            Console.Write("Введите возраст (целое число): ");
            string ageInput = Console.ReadLine();
            int age = Convert.ToInt32(ageInput);

            Console.Write("Введите среду обитания (лес, водоём, пустыня и т.д.): ");
            string habitat = Console.ReadLine();

            Console.Write("Введите тип питания (хищник, травоядное, всеядное): ");
            string diet = Console.ReadLine();

            if (typeChoice == "1")
            {
                Console.Write("Есть ли шерсть? (да/нет): ");
                string furInput = Console.ReadLine();
                bool hasFur;

                if (furInput == "да")
                {
                    hasFur = true;
                }
                else
                {
                    hasFur = false;
                }

                Mammal newAnimal = new Mammal(name, age, habitat, diet, hasFur);
                manager.AddAnimal(newAnimal);
            }
            else if (typeChoice == "2")
            {
                Console.Write("Введите размах крыльев (в метрах): ");
                string wingInput = Console.ReadLine();
                double wingSpan = Convert.ToDouble(wingInput);

                Bird newAnimal = new Bird(name, age, habitat, diet, wingSpan);
                manager.AddAnimal(newAnimal);
            }
            else if (typeChoice == "3")
            {
                Console.Write("Введите тип воды (пресная/морская): ");
                string waterType = Console.ReadLine();

                Fish newAnimal = new Fish(name, age, habitat, diet, waterType);
                manager.AddAnimal(newAnimal);
            }
            else if (typeChoice == "4")
            {
                Console.Write("Ядовитое? (да/нет): ");
                string venomInput = Console.ReadLine();
                bool isVenomous;

                if (venomInput == "да")
                {
                    isVenomous = true;
                }
                else
                {
                    isVenomous = false;
                }

                Reptile newAnimal = new Reptile(name, age, habitat, diet, isVenomous);
                manager.AddAnimal(newAnimal);
            }
            else if (typeChoice == "5")
            {
                Console.Write("Введите влажность кожи (низкая, средняя, высокая): ");
                string skinMoisture = Console.ReadLine();

                Amphibian newAnimal = new Amphibian(name, age, habitat, diet, skinMoisture);
                manager.AddAnimal(newAnimal);
            }
            else
            {
                Console.WriteLine("Ошибка! Неверный тип животного.");
            }
        }
    }
}