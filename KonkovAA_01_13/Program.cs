using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DeviceLib;
namespace KonkovAA_01_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Device device1 = new Device("Устройство1", 1000.2, 10);
            Device device2 = new Device("Устройство2", 100, 12);
            Device device3 = new Device("Устройство3", -203.2, 4);

            DeviceP deviceP1 = new DeviceP("Устройство4", 1000.2, 10, 2);
            DeviceP deviceP2 = new DeviceP("Устройство5", 1040.2, 1, 3);
            DeviceP deviceP3 = new DeviceP("Устройство6", -1, -6, 11);

            Console.WriteLine(device1.Q());
            Console.WriteLine(device2.Q());
            Console.WriteLine(device3.Q());

            Console.WriteLine(deviceP1.Qp());
            Console.WriteLine(deviceP2.Qp());
            Console.WriteLine(deviceP3.Qp());

            device1.addDeviceOnList();
            device2.addDeviceOnList();
            device3.addDeviceOnList();

            deviceP1.addDeviceOnList();
            deviceP2.addDeviceOnList();
            deviceP3.addDeviceOnList();

            foreach (var item in Device.printList())
            {
                item.Print();
            }
            Console.WriteLine();
            Device.RemoveAt(0);
            foreach (var item in Device.printList())
            {
                item.Print();
            }
            Console.WriteLine();
            Device.RemoveAt(0, 1);
            foreach (var item in Device.printList())
            {
                item.Print();
            }
            Console.WriteLine();
            Console.WriteLine(Device.CQ() + " - среднее величина Q устройств");

        }
    }
}
