using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceLib
{
    public class Device
    {
        private string _name; // Приватное поле - название устройства (строковый формат)
        private double _cost; // Приватное поле - цена устройства (число с плавающей точкой)

        private double _procent; // Приватное поле - процент поломок (число с плавающей точкой)

        private static List<Device> devices = new List<Device>(); // Приватное список с валидными устройствами

        public Device(string name, double cost, double procent)
        {
            _name = name;
            _cost = cost;
            _procent = procent;
        }

        // метод получения списка
        public static List<Device> printList()
        {
            return devices;
        }

        // метод расчет качества
        public virtual double Q()
        {
            return Math.Round(_cost * (100 - _procent) / 12);
        }
        // метод вывода информации об объекте
        public void Print()
        {
            Console.WriteLine($"{_name} - {_cost} руб. - {_procent}%");
        }

        // метод проверки валдиных данных
        public virtual bool isValid()
        {
            bool f = true;
            if (string.IsNullOrEmpty(_name))
            {
                f = false;
            }
            else
            {
                if (_cost < 0)
                {
                    f = false;
                }
                else
                {
                    if (_procent < 0)
                    {
                        f = false;
                    }
                }
            }
            return f;
        }
        // метод добавления объекта в список с валидацией
        public void addDeviceOnList()
        {
            if (isValid() == true)
                devices.Add(this);
            else
            {
                Console.WriteLine("Невалидный объект");
            }
        }
        // метод удаления из списка одного объекта по индексу
        public static void RemoveAt(int index)
        {
            devices.RemoveAt(index);
        }
        // метод перегрузка удаления из списка нескольких объекта от стартового индекса до конечного
        public static void RemoveAt(int a, int b)
        {
            devices.RemoveRange(a, b);
        }
        // метод расчета среднего значения качества
        public static double CQ()
        {
            double sum = 0;
            foreach (var item in devices)
            {
                sum += item.Q();
            }
            return sum / devices.Count;
        }
    }
}
