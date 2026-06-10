using NUnit.Framework;
using zd3_Giniyatullina;
using System.Linq;

namespace ComputerTests
{
    [TestFixture]
    public class SimpleTests
    {
        // Очищаем список перед каждым тестом
        [SetUp]
        public void ClearList()
        {
            var list = Computer.GetComputers();
            list.Clear();
        }

        //ТЕСТ 1: Создание компьютера
        [Test]
        public void Test1_CreateComputer()
        {
            Computer comp = new Computer("Intel", 3000, 8192, "Asus", 50000);

            Assert.AreEqual("Intel", comp.ProcessorName);
            Assert.AreEqual(3000, comp.Frequency);
            Assert.AreEqual(8192, comp.Ram);
            Assert.AreEqual("Asus", comp.Manufacturer);
            Assert.AreEqual(50000, comp.Price);
        }

        //ТЕСТ 2: Формула качества
        [Test]
        public void Test2_QualityFormula()
        {
            Computer comp = new Computer("Test", 3000, 8192, "Test", 10000);
            // 0.3 * 3000 = 900, 900 + 8192 = 9092
            Assert.AreEqual(9092, comp.GetQuality(), 0.01);
        }

        //ТЕСТ 3: Добавление компьютера
        [Test]
        public void Test3_AddComputer()
        {
            Computer.AddComputer("CPU1", 2000, 4096, "Brand1", 10000);

            Assert.AreEqual(1, Computer.GetComputers().Count);
            Assert.AreEqual("CPU1", Computer.GetComputers()[0].ProcessorName);
        }

        //ТЕСТ 4: Добавление нескольких
        [Test]
        public void Test4_AddMultiple()
        {
            Computer.AddComputer("CPU1", 1000, 1024, "B1", 10000);
            Computer.AddComputer("CPU2", 2000, 2048, "B2", 20000);

            Assert.AreEqual(2, Computer.GetComputers().Count);
        }

        //ТЕСТ 5: Удаление по индексу
        [Test]
        public void Test5_RemoveByIndex()
        {
            Computer.AddComputer("CPU1", 1000, 1024, "B1", 10000);
            Computer.AddComputer("CPU2", 2000, 2048, "B2", 20000);
            Computer.AddComputer("CPU3", 3000, 4096, "B3", 30000);

            Computer.RemoveComputer(1); // удаляем CPU2

            Assert.AreEqual(2, Computer.GetComputers().Count);
            Assert.AreEqual("CPU1", Computer.GetComputers()[0].ProcessorName);
            Assert.AreEqual("CPU3", Computer.GetComputers()[1].ProcessorName);
        }

        //ТЕСТ 6: Удаление по имени
        [Test]
        public void Test6_RemoveByName()
        {
            Computer.AddComputer("Intel", 3000, 8192, "Asus", 50000);
            Computer.AddComputer("Intel", 3200, 16384, "Dell", 60000);
            Computer.AddComputer("AMD", 3500, 16384, "HP", 55000);

            Computer.RemoveComputer("Intel");

            Assert.AreEqual(1, Computer.GetComputers().Count);
            Assert.AreEqual("AMD", Computer.GetComputers()[0].ProcessorName);
        }

        //ТЕСТ 7: Удаление по производителю
        [Test]
        public void Test7_RemoveByManufacturer()
        {
            Computer.AddComputer("CPU1", 1000, 1024, "Asus", 10000);
            Computer.AddComputer("CPU2", 2000, 2048, "Asus", 20000);
            Computer.AddComputer("CPU3", 3000, 4096, "Dell", 30000);

            Computer.RemoveComputerByManufacturer("Asus");

            Assert.AreEqual(1, Computer.GetComputers().Count);
            Assert.AreEqual("Dell", Computer.GetComputers()[0].Manufacturer);
        }

        //ТЕСТ 8: Сортировка
        [Test]
        public void Test8_SortByQuality()
        {
            Computer.AddComputer("Low", 1000, 1024, "T", 10000);
            Computer.AddComputer("Medium", 3000, 8192, "T", 20000);
            Computer.AddComputer("High", 5000, 16384, "T", 30000);

            Computer.SortByQuality();

            Assert.AreEqual("High", Computer.GetComputers()[0].ProcessorName);
            Assert.AreEqual("Low", Computer.GetComputers()[2].ProcessorName);
        }

        //ТЕСТ 9: Фильтрация
        [Test]
        public void Test9_FilterByRam()
        {
            Computer.AddComputer("Low", 1000, 512, "T", 10000);
            Computer.AddComputer("Medium", 2000, 8192, "T", 20000);
            Computer.AddComputer("High", 3000, 16384, "T", 30000);

            var filtered = Computer.FilterByRam(1024);

            Assert.AreEqual(2, filtered.Count);
        }

        //ТЕСТ 10: Создание потомка
        [Test]
        public void Test10_CreateNewComputer()
        {
            NewComputer comp = new NewComputer("Intel i9", 3800, 32768, "MSI", 120000,
                                                2000, "RTX 4090", true);

            Assert.AreEqual("Intel i9", comp.ProcessorName);
            Assert.AreEqual(2000, comp.HardDisk);
            Assert.AreEqual("RTX 4090", comp.GraphicsCard);
            Assert.IsTrue(comp.HasSSD);
        }

        //ТЕСТ 11: Качество потомка
        [Test]
        public void Test11_NewComputerQuality()
        {
            NewComputer comp = new NewComputer("Test", 3200, 16384, "T", 70000,
                                                1000, "GPU", true);
            // Q = 0.3*3200 + 16384 = 17344
            // Qp = 17344 + 0.5*1000 = 17844
            Assert.AreEqual(17844, comp.GetQuality(), 0.01);
        }

        //ТЕСТ 12: Добавление потомка
        [Test]
        public void Test12_AddNewComputer()
        {
            NewComputer adv = new NewComputer("Advanced", 4000, 32768, "Adv", 100000,
                                              2000, "GPU", true);
            Computer.AddComputer(adv);

            Assert.AreEqual(1, Computer.GetComputers().Count);
        }

        //ТЕСТ 13: Качество
        [Test]
        public void Test13_Polymorphism()
        {
            Computer baseComp = new Computer("Base", 3000, 8192, "T", 50000);
            Computer advComp = new NewComputer("Adv", 3000, 8192, "T", 50000,
                                               500, "GPU", true);

            // У продвинутого качество должно быть выше
            Assert.Greater(advComp.GetQuality(), baseComp.GetQuality());
        }

        //ТЕСТ 14: GetInfo не пустая
        [Test]
        public void Test14_GetInfoNotEmpty()
        {
            Computer comp = new Computer("Test", 3000, 8192, "Test", 50000);
            string info = comp.GetInfo();

            Assert.IsNotEmpty(info);
            Assert.IsTrue(info.Contains("Test"));
        }

        //ТЕСТ 15: Пустой список в начале
        [Test]
        public void Test15_EmptyListAtStart()
        {
            Assert.AreEqual(0, Computer.GetComputers().Count);
        }
    }
}