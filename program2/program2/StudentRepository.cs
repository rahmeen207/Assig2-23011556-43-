using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace program2
{
    internal class StudentRepository
    {
        // Students ki list store karne ke liye
        public static BindingList<Student> Students { get; } = new BindingList<Student>();
        private static int nextId = 1;

        // Student add karne ka method
        public static void Add(string name, int age, string className)
        {
            Students.Add(new Student
            {
                Id = nextId++,
                Name = name,
                Age = age,
                ClassName = className
            });
        }

        // Student delete karne ka method
        public static void Delete(int id)
        {
            var s = Students.FirstOrDefault(x => x.Id == id);
            if (s != null)
                Students.Remove(s);
        }
    }
}
    

