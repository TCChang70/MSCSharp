using System;

namespace Day3_4_OOP
{
    // 基底類別 (Base Class / Parent Class)
    class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} 正在吃東西...");
        }

        public void Sleep()
        {
            Console.WriteLine($"{Name} 正在睡覺...");
        }

        // 虛擬方法 - 可被子類別覆寫
        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} 發出聲音...");
        }

        public virtual void Move()
        {
            Console.WriteLine($"{Name} 正在移動...");
        }
    }

    // 衍生類別 1: Dog (繼承自 Animal)
    class Dog : Animal
    {
        public string Breed { get; set; }

        // 呼叫基底類別建構子
        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        // 覆寫父類別的虛擬方法
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (狗): 汪汪汪!");
        }

        public override void Move()
        {
            Console.WriteLine($"{Name} 正在奔跑...");
        }

        // 子類別特有的方法
        public void Fetch()
        {
            Console.WriteLine($"{Name} 正在撿球!");
        }
    }

    // 衍生類別 2: Cat (繼承自 Animal)
    class Cat : Animal
    {
        public bool IsIndoor { get; set; }

        public Cat(string name, int age, bool isIndoor) : base(name, age)
        {
            IsIndoor = isIndoor;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (貓): 喵喵喵~");
        }

        public override void Move()
        {
            Console.WriteLine($"{Name} 正在優雅地走動...");
        }

        public void Scratch()
        {
            Console.WriteLine($"{Name} 正在磨爪子!");
        }
    }

    // 衍生類別 3: Bird (繼承自 Animal)
    class Bird : Animal
    {
        public double WingSpan { get; set; }

        public Bird(string name, int age, double wingSpan) : base(name, age)
        {
            WingSpan = wingSpan;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (鳥): 啾啾啾!");
        }

        public override void Move()
        {
            Console.WriteLine($"{Name} 正在飛翔...");
        }

        public void Fly()
        {
            Console.WriteLine($"{Name} 展開 {WingSpan}公分的翅膀飛行!");
        }
    }

    class Inheritance
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 繼承 (Inheritance) ===\n");

            // 建立不同的動物物件
            Dog dog = new Dog("小黑", 3, "拉布拉多");
            Cat cat = new Cat("小花", 2, true);
            Bird bird = new Bird("小白", 1, 30.5);

            // Dog 的行為
            Console.WriteLine("--- 狗的行為 ---");
            dog.Eat();          // 繼承自 Animal
            dog.Sleep();        // 繼承自 Animal
            dog.MakeSound();    // 覆寫的方法
            dog.Move();         // 覆寫的方法
            dog.Fetch();        // Dog 特有的方法
            Console.WriteLine($"品種: {dog.Breed}\n");

            // Cat 的行為
            Console.WriteLine("--- 貓的行為 ---");
            cat.Eat();
            cat.Sleep();
            cat.MakeSound();
            cat.Move();
            cat.Scratch();
            Console.WriteLine($"室內貓: {cat.IsIndoor}\n");

            // Bird 的行為
            Console.WriteLine("--- 鳥的行為 ---");
            bird.Eat();
            bird.Sleep();
            bird.MakeSound();
            bird.Move();
            bird.Fly();

            // 多型 - 使用基底類別參考
            Console.WriteLine("\n--- 多型示範 ---");
            Animal[] animals = { dog, cat, bird };

            foreach (Animal animal in animals)
            {
                Console.WriteLine($"\n{animal.Name} ({animal.GetType().Name}):");
                animal.MakeSound();  // 呼叫各自覆寫的版本
                animal.Move();
            }

            Console.ReadLine();
        }
    }
}
