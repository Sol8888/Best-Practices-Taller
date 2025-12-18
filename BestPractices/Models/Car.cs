using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Models
{
    public class Car : Vehicle
    {
        public override int Tires { get => 4; }
        public int Year { get; set; }  

        public Car(string color, string brand, string model) : base(color, brand, model)
        {
            Year = DateTime.Now.Year;
        }
    }
}
