using System;
using System.Collections.Generic;

namespace Day3_4_OOP
{
    // 介面定義
    interface IVehicle
    {
        string Brand { get; set; }
        string Model { get; set; }
        void Start();
        void Stop();
        void DisplayInfo();
    }

    interface IElectric
    {
        int BatteryCapacity { get; set; }
        void Charge();
        double GetRemainingRange();
    }

    interface IFuelVehicle
    {
        double FuelCapacity { get; set; }
        void Refuel(double liters);
        double GetFuelLevel();
    }

    // 實作 IVehicle 和 IFuelVehicle
    class Car : IVehicle, IFuelVehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public double FuelCapacity { get; set; }
        private double currentFuel;

        public Car(string brand, string model, double fuelCapacity)
        {
            Brand = brand;
            Model = model;
            FuelCapacity = fuelCapacity;
            currentFuel = fuelCapacity / 2; // 初始一半油量
        }

        public void Start()
        {
            Console.WriteLine($"{Brand} {Model} 引擎啟動!");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} {Model} 引擎熄火!");
        }

        public void Refuel(double liters)
        {
            currentFuel += liters;
            if (currentFuel > FuelCapacity)
                currentFuel = FuelCapacity;
            Console.WriteLine($"加油 {liters} 公升，目前油量: {currentFuel:F1}/{FuelCapacity} 公升");
        }

        public double GetFuelLevel()
        {
            return currentFuel;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n車輛: {Brand} {Model}");
            Console.WriteLine($"油箱容量: {FuelCapacity} 公升");
            Console.WriteLine($"目前油量: {currentFuel:F1} 公升 ({currentFuel / FuelCapacity * 100:F0}%)");
        }
    }

    // 實作 IVehicle 和 IElectric
    class ElectricCar : IVehicle, IElectric
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int BatteryCapacity { get; set; }
        private int currentBattery;

        public ElectricCar(string brand, string model, int batteryCapacity)
        {
            Brand = brand;
            Model = model;
            BatteryCapacity = batteryCapacity;
            currentBattery = batteryCapacity / 2;
        }

        public void Start()
        {
            Console.WriteLine($"{Brand} {Model} 電動馬達啟動 (無聲)");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} {Model} 電動馬達關閉");
        }

        public void Charge()
        {
            currentBattery = BatteryCapacity;
            Console.WriteLine($"充電完成！電量: {currentBattery}%");
        }

        public double GetRemainingRange()
        {
            return currentBattery * 5; // 假設每 1% 電量可行駛 5 公里
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n電動車: {Brand} {Model}");
            Console.WriteLine($"電池容量: {BatteryCapacity} kWh");
            Console.WriteLine($"目前電量: {currentBattery}%");
            Console.WriteLine($"續航里程: {GetRemainingRange()} 公里");
        }
    }

    // 實作 IVehicle
    class Motorcycle : IVehicle, IFuelVehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public double FuelCapacity { get; set; }
        private double currentFuel;

        public Motorcycle(string brand, string model, double fuelCapacity)
        {
            Brand = brand;
            Model = model;
            FuelCapacity = fuelCapacity;
            currentFuel = fuelCapacity;
        }

        public void Start()
        {
            Console.WriteLine($"{Brand} {Model} 機車發動!");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} {Model} 機車熄火!");
        }

        public void Refuel(double liters)
        {
            currentFuel += liters;
            if (currentFuel > FuelCapacity)
                currentFuel = FuelCapacity;
            Console.WriteLine($"加油 {liters} 公升");
        }

        public double GetFuelLevel()
        {
            return currentFuel;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n機車: {Brand} {Model}");
            Console.WriteLine($"油箱: {currentFuel:F1}/{FuelCapacity} 公升");
        }
    }

    class Interfaces
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 介面 (Interface) ===\n");

            // 建立不同類型的交通工具
            Car car = new Car("Toyota", "Camry", 60);
            ElectricCar tesla = new ElectricCar("Tesla", "Model 3", 75);
            Motorcycle bike = new Motorcycle("Yamaha", "MT-07", 14);

            // 使用介面參考
            Console.WriteLine("--- IVehicle 介面操作 ---");
            List<IVehicle> vehicles = new List<IVehicle> { car, tesla, bike };

            foreach (IVehicle vehicle in vehicles)
            {
                vehicle.Start();
                vehicle.DisplayInfo();
                vehicle.Stop();
                Console.WriteLine();
            }

            // 燃油車輛操作
            Console.WriteLine("--- 燃油車輛操作 ---");
            List<IFuelVehicle> fuelVehicles = new List<IFuelVehicle> { car, bike };

            foreach (IFuelVehicle vehicle in fuelVehicles)
            {
                Console.WriteLine($"加油前: {vehicle.GetFuelLevel():F1} 公升");
                vehicle.Refuel(10);
            }

            // 電動車輛操作
            Console.WriteLine("\n--- 電動車輛操作 ---");
            if (tesla is IElectric electric)
            {
                Console.WriteLine($"充電前續航: {electric.GetRemainingRange()} 公里");
                electric.Charge();
                Console.WriteLine($"充電後續航: {electric.GetRemainingRange()} 公里");
            }

            // 介面的優點示範
            Console.WriteLine("\n--- 介面優點：相同行為，不同實作 ---");
            StartAllVehicles(vehicles);

            Console.ReadLine();
        }

        // 接受介面參數的方法
        static void StartAllVehicles(List<IVehicle> vehicles)
        {
            Console.WriteLine("啟動所有車輛:");
            foreach (IVehicle vehicle in vehicles)
            {
                vehicle.Start();
            }
        }
    }
}
