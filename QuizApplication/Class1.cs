using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizApplication.Models
{
    public class Student
    {
        public string username
        { get; set; }
        public string password
        { get; set; }
        public Student(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
    }
}
