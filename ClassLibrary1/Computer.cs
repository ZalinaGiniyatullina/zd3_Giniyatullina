using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // Базовый класс "Компьютер"
    public class Computer
    {
        // Статические коллекции для хранения всех объектов
        private static List<Computer> computers = new List<Computer>();
        private static Dictionary<string, Computer> computerDict = new Dictionary<string, Computer>();

        // Поля
        public string ProcessorName { get; set; }// наименование процессора
        public double Frequency { get; set; }// тактовая частота (МГц)
        public int Ram { get; set; }// объем оперативной памяти (Мб)

        // Дополнительные поля
        public string Manufacturer { get; set; }// производитель
        public int Price { get; set; }// цена

        // Конструктор
        public Computer(string processorName, double frequency, int ram, string manufacturer, int price)
        {
            ProcessorName = processorName;
            Frequency = frequency;
            Ram = ram;
            Manufacturer = manufacturer;
            Price = price;
        }

        // Функция качества Q = (0.3 * частота) + память
        public virtual double GetQuality()
        {
            return (0.3 * Frequency) + Ram;
        }

        // Вывод информации об объекте
        public virtual string GetInfo()
        {
            return $"Процессор: {ProcessorName}, Частота: {Frequency} МГц, ОЗУ: {Ram} Мб, " +
                   $"Производитель: {Manufacturer}, Цена: {Price} руб., Качество Q: {GetQuality():F2}";
        }

        // Статический метод для получения списка компьютеров
        public static List<Computer> GetComputers()
        {
            return computers;
        }

        // ДОБАВЛЕНИЕ
        public static void AddComputer(Computer comp)
        {
            computers.Add(comp);
            string key = comp.ProcessorName + "_" + DateTime.Now.Ticks;
            computerDict[key] = comp;
        }

        // ДОБАВЛЕНИЕ перегрузка
        public static void AddComputer(string name, double freq, int ram, string manuf, int price)
        {
            AddComputer(new Computer(name, freq, ram, manuf, price));
        }

        // УДАЛЕНИЕ по индексу
        public static void RemoveComputer(int index)
        {
            if (index >= 0 && index < computers.Count)
            {
                var toRemove = computerDict.FirstOrDefault(x => x.Value == computers[index]);
                if (toRemove.Key != null) computerDict.Remove(toRemove.Key);
                computers.RemoveAt(index);
            }
        }

        // УДАЛЕНИЕ по имени (перегрузка 1)
        public static void RemoveComputer(string name)
        {
            var toDelete = computers.Where(c => c.ProcessorName == name).ToList();
            foreach (var comp in toDelete)
            {
                var dictItem = computerDict.FirstOrDefault(x => x.Value == comp);
                if (dictItem.Key != null) computerDict.Remove(dictItem.Key);
                computers.Remove(comp);
            }
        }

        // УДАЛЕНИЕ по производителю (перегрузка 2)
        public static void RemoveComputerByManufacturer(string manufacturer)
        {
            var toDelete = computers.Where(c => c.Manufacturer == manufacturer).ToList();
            foreach (var comp in toDelete)
            {
                var dictItem = computerDict.FirstOrDefault(x => x.Value == comp);
                if (dictItem.Key != null) computerDict.Remove(dictItem.Key);
                computers.Remove(comp);
            }
        }

        // Сортировка через LINQ
        public static void SortByQuality()
        {
            computers = computers.OrderByDescending(c => c.GetQuality()).ToList();
        }

        // Фильтрация через LINQ
        public static List<Computer> FilterByRam(int minRam)
        {
            return computers.Where(c => c.Ram > minRam).ToList();
        }

        // Получить все компьютеры
        public static List<Computer> GetAllComputers()
        {
            return computers.ToList();
        }
    }
}
