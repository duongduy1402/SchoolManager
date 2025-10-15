using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banshee.StudentManager.DAL.Entities
{
    // DAL: DATA ACCESS LAYER, NHỮNG CLASS CHƠI TRỰC TÍP VS TABLE
    public class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Yob { get; set; }
        public double Gpa { get; set; }

        // ko nên thêm TOSTRING vì data student sẽ đưa vào cái GRID/ lưới

        public override string ToString()
        {
            return $"{Id} {Name} {Yob} {Gpa}";
        }

    }
}
