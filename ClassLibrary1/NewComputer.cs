using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // Класс-потомок с простым названием
    public class NewComputer : Computer
    {
        // Дополнительное поле P
        public double HardDisk { get; set; }// объём винчестера (Гб)

        // Дополнительные свойства
        public string GraphicsCard { get; set; }// видеокарта
        public bool HasSSD { get; set; }// наличие SSD

        // Конструктор потомка
        public NewComputer(string processorName, double frequency, int ram, string manufacturer,
                          int price, double hardDisk, string graphicsCard, bool hasSSD)
            : base(processorName, frequency, ram, manufacturer, price)
        {
            HardDisk = hardDisk;
            GraphicsCard = graphicsCard;
            HasSSD = hasSSD;
        }

        // Перекрытие функции качества Qp = Q + 0.5 * P
        public override double GetQuality()
        {
            double baseQuality = base.GetQuality();// Q базового класса
            return baseQuality + (0.5 * HardDisk);// Qp = Q + 0.5*P
        }

        // Переопределение вывода информации
        public override string GetInfo()
        {
            return base.GetInfo() +
                   $", Винчестер: {HardDisk} Гб, Видеокарта: {GraphicsCard}, SSD: {(HasSSD ? "Да" : "Нет")}, " +
                   $"Качество Qp: {GetQuality():F2}";
        }
    }
}
