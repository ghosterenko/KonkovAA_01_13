using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceLib
{
    public class DeviceP : Device
    {
        private double P; // приватное поле - оценка по отзывам потребитиля (число с плавающей точкой)

        public DeviceP(string name, double cost, double procent, double p) : base(name, cost, procent)
        {
            P = p;
        }
        // метод расчета с новым полем
        public double Qp()
        {
            double res = 0;
            if (P < 5)
                res = (Q() * P) / 10;
            if (P >= 5 || P > 8)
                res = (Q() * P) / 9;

            return Math.Round(res);
        }
        // метод перегрузка проверка на валидность данных
        public override bool isValid()
        {
            bool f = true;
            f = base.isValid();
            if (P < 0 && P > 10)
                f = false;

            return f;
        }
    }
}
