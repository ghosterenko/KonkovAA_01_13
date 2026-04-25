using DeviceLib;
namespace test
{
    public class UnitTest1
    {
        [Fact]
        public void DeviceQTest() // проверка метода Q класса Device
        {
            Device device = new Device("Устройство", 100, 2);
            Assert.Equal(817, device.Q());
        }

        [Fact]
        public void DevicePQTest() // проверка метода Qp класса DeviceP
        {
            DeviceP deviceP = new DeviceP("Устройство", 100, 2, 6);
            Assert.Equal(545, deviceP.Qp());
        }

        [Fact]
        public void DeviceIsNotValid() // проверка метода isValid - класс Device - неккоректная работа
        {
            Device device = new Device("Устройство", -100, 2);
            Assert.False(device.isValid());
        }

        [Fact]
        public void DeviceIsValid() // проверка метода isValid - класс Device - корректная работа
        {
            Device device = new Device("Устройство", 100, 2);
            Assert.True(device.isValid());
        }

        [Fact]
        public void DevicePIsValid() // проверка метода isValid - класс DeviceP - корректная работа
        {
            DeviceP device = new DeviceP("Устройство", 100, 2, 2);
            Assert.True(device.isValid());
        }
        [Fact]
        public void DevicePIsNotValid() // проверка метода isValid - класс DeviceP - неккоректная работа
        {
            DeviceP device = new DeviceP("Устройство", -100, 2, -1);
            Assert.False(device.isValid());
        }

    }
}