using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuizApplication.Models;

namespace QuizApplication.Repositories
{
    internal class StudentsRepo
    {
        public static List<Student> students;
        static StudentsRepo()
        {
            students = new List<Student>();
            students.Add(new Student("krishna","1234"));
            students.Add(new Student("vaibhavi", "1234"));
            students.Add(new Student("ram", "1234"));
            students.Add(new Student("virat", "1234"));
            students.Add(new Student("avishka", "1234"));
        }
    }
}
