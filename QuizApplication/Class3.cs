using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizApplication.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option4 { get; set; }
        public string CorrectOption { get; set; }
        public string Language {  get; set; }
        public string Level { get; set; }
        public Question(int id, string title, string option1, string option2, string option3, string option4, string correctOption, string language, string level)
        {
            Id = id;
            Title = title;
            Option1 = option1;
            Option2 = option2;
            Option3 = option3;
            Option4 = option4;
            CorrectOption = correctOption;
            Language = language;
            Level = level;
        }
    }
}
