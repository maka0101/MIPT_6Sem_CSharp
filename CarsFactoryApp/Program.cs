using System;
using System.Collections.Generic;

namespace CarsFactoryApp
{
    public enum CarType
    {
        Tesla,
        BMW,
        Lada,
        Toyota,
        NissanLeaf
    }

    public interface ICar
    {
        string Brand { get; }
        int Seats { get; }
        string Multimedia { get; }
        string GetDescription();
    }

    public interface IElectricCar
    {
        int BatteryCapacity { get; }
    }

    public interface IMechanicalCar
    {
        string FuelType { get; }
    }

    public interface IAutomaticalTransmission
    {
    }

    public interface IManualTransmission
    {
    }

    public abstract class ACar : ICar
    {
        public string Brand { get; protected set; }
        public int Seats { get; protected set; }
        public string Multimedia { get; protected set; }

        protected ACar(string brand, int seats, string multimedia)
        {
            Brand = brand;
            Seats = seats;
            Multimedia = multimedia;
        }

        protected string GetCarTypeDescription()
        {
            if (this is IElectricCar electric)
            {
                return $"электрокар (батарея {electric.BatteryCapacity} кВт·ч)";
            }

            if (this is IMechanicalCar mechanical)
            {
                return $"обычный автомобиль на {mechanical.FuelType}";
            }

            return "автомобиль";
        }

        protected string GetTransmissionDescription()
        {
            if (this is IAutomaticalTransmission)
                return "автоматической коробкой передач";

            if (this is IManualTransmission)
                return "механической коробкой передач";

            return "неизвестной коробкой передач";
        }

        public virtual string GetDescription()
        {
            return $"{Brand}: {GetCarTypeDescription()} с {GetTransmissionDescription()}, {Seats} местами, {Multimedia} на борту";
        }
    }

    public abstract class ElectricAutomaticCar : ACar, IElectricCar, IAutomaticalTransmission
    {
        public int BatteryCapacity { get; protected set; }

        protected ElectricAutomaticCar(string brand, int seats, string multimedia, int batteryCapacity)
            : base(brand, seats, multimedia)
        {
            BatteryCapacity = batteryCapacity;
        }
    }

    public abstract class MechanicalManualCar : ACar, IMechanicalCar, IManualTransmission
    {
        public string FuelType { get; protected set; }

        protected MechanicalManualCar(string brand, int seats, string multimedia, string fuelType)
            : base(brand, seats, multimedia)
        {
            FuelType = fuelType;
        }
    }

    public abstract class MechanicalAutomaticCar : ACar, IMechanicalCar, IAutomaticalTransmission
    {
        public string FuelType { get; protected set; }

        protected MechanicalAutomaticCar(string brand, int seats, string multimedia, string fuelType)
            : base(brand, seats, multimedia)
        {
            FuelType = fuelType;
        }
    }

    public class TeslaCar : ElectricAutomaticCar
    {
        public TeslaCar() : base("Tesla", 5, "Android", 75)
        {
        }
    }

    public class BMWCar : MechanicalAutomaticCar
    {
        public BMWCar() : base("BMW", 5, "iDrive", "бензине")
        {
        }
    }

    public class LadaCar : MechanicalManualCar
    {
        public LadaCar() : base("Lada", 5, "базовая мультимедиа", "бензине")
        {
        }
    }

    public class ToyotaCar : MechanicalAutomaticCar
    {
        public ToyotaCar() : base("Toyota", 5, "Toyota Touch", "бензине")
        {
        }
    }

    public class NissanLeafCar : ElectricAutomaticCar
    {
        public NissanLeafCar() : base("Nissan Leaf", 5, "Nissan Connect", 40)
        {
        }
    }

    public static class CarFactory
    {
        public static ICar CreateCar(CarType carType)
        {
            return carType switch
            {
                CarType.Tesla => new TeslaCar(),
                CarType.BMW => new BMWCar(),
                CarType.Lada => new LadaCar(),
                CarType.Toyota => new ToyotaCar(),
                CarType.NissanLeaf => new NissanLeafCar(),
                _ => throw new ArgumentException("Неизвестный тип автомобиля")
            };
        }
    }

    class Program
    {
        static void Main()
        {
            var carMap = new Dictionary<string, CarType>(StringComparer.OrdinalIgnoreCase)
            {
                { "tesla", CarType.Tesla },
                { "bmw", CarType.BMW },
                { "lada", CarType.Lada },
                { "toyota", CarType.Toyota },
                { "nissanleaf", CarType.NissanLeaf },
                { "nissan leaf", CarType.NissanLeaf }
            };

            while (true)
            {
                Console.Write("Введите марку автомобиля или done для остановки ввода: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустой ввод. Попробуйте ещё раз.");
                    continue;
                }

                if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Программа завершена.");
                    break;
                }

                if (carMap.TryGetValue(input.Trim(), out CarType carType))
                {
                    ICar car = CarFactory.CreateCar(carType);
                    Console.WriteLine(car.GetDescription());
                }
                else
                {
                    Console.WriteLine("Такая марка не найдена.");
                }
            }
        }
    }
}