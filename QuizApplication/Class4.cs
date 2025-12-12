using QuizApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace QuizApplication.Repositories
{
    public class QuestionsRepo
    {
        public static List<Question> questions = new List<Question>();

        static QuestionsRepo()
        {
            questions.Add(new Question(1, "Who invented Java?", "James Gosling", "Dennis Ritchie", "Bjarne Stroustrup", "Guido van Rossum", "James Gosling", "Java", "Easy"));
            questions.Add(new Question(2, "Which company originally developed Java?", "Sun Microsystems", "Oracle", "Microsoft", "IBM", "Sun Microsystems", "Java", "Easy"));
            questions.Add(new Question(3, "Java is a ___ language.", "Compiled", "Interpreted", "Both", "None", "Both", "Java", "Easy"));
            questions.Add(new Question(4, "Which extension is used for Java source files?", ".java", ".class", ".jar", ".exe", ".java", "Java", "Easy"));
            questions.Add(new Question(5, "Which keyword is used to inherit a class in Java?", "extends", "implements", "inherits", "super", "extends", "Java", "Easy"));

            questions.Add(new Question(6, "Which method is the entry point of any Java program?", "main()", "start()", "init()", "run()", "main()", "Java", "Medium"));
            questions.Add(new Question(7, "Which of these is not a Java feature?", "Platform Independent", "Object Oriented", "Pointer Arithmetic", "Automatic Memory Management", "Pointer Arithmetic", "Java", "Medium"));
            questions.Add(new Question(8, "Which collection class allows key-value pairs and null keys?", "HashMap", "Hashtable", "TreeMap", "Vector", "HashMap", "Java", "Medium"));
            questions.Add(new Question(9, "Which keyword is used to prevent inheritance?", "final", "const", "sealed", "abstract", "final", "Java", "Medium"));
            questions.Add(new Question(10, "Which package contains Scanner class?", "java.util", "java.io", "java.lang", "java.sql", "java.util", "Java", "Medium"));

            questions.Add(new Question(11, "Which garbage collection algorithm is default in Java 8?", "Parallel GC", "CMS GC", "G1 GC", "Serial GC", "Parallel GC", "Java", "Hard"));
            questions.Add(new Question(12, "Which of these is not part of Java Memory Model?", "Heap", "Stack", "Registers", "Method Area", "Registers", "Java", "Hard"));
            questions.Add(new Question(13, "Which classloader loads classes from JRE lib directory?", "Bootstrap", "Extension", "System", "Custom", "Bootstrap", "Java", "Hard"));
            questions.Add(new Question(14, "What is the maximum value of a Java int?", "2^31 - 1", "2^32 - 1", "2^63 - 1", "2^15 - 1", "2^31 - 1", "Java", "Hard"));
            questions.Add(new Question(15, "Which keyword is used for thread synchronization?", "synchronized", "lock", "threadsafe", "atomic", "synchronized", "Java", "Hard"));

            questions.Add(new Question(16, "JavaScript is ___ side scripting.", "Client", "Server", "Both", "None", "Both", "JavaScript", "Easy"));
            questions.Add(new Question(17, "Which symbol is used for comments in JavaScript?", "//", "#", "/* */", "--", "//", "JavaScript", "Easy"));
            questions.Add(new Question(18, "Which keyword declares a variable in ES6?", "let", "var", "const", "All of the above", "All of the above", "JavaScript", "Easy"));
            questions.Add(new Question(19, "Which method converts JSON to object?", "JSON.parse()", "JSON.stringify()", "toObject()", "parseJSON()", "JSON.parse()", "JavaScript", "Easy"));
            questions.Add(new Question(20, "What is the default type of 'undefined'?", "undefined", "null", "object", "string", "undefined", "JavaScript", "Easy"));

            questions.Add(new Question(21, "Which company developed JavaScript?", "Netscape", "Sun", "Microsoft", "Oracle", "Netscape", "JavaScript", "Medium"));
            questions.Add(new Question(22, "Which operator is used to check value and type?", "==", "===", "=", "!=", "===", "JavaScript", "Medium"));
            questions.Add(new Question(23, "Which object is the root of all objects in JS?", "Object", "Window", "Global", "Root", "Object", "JavaScript", "Medium"));
            questions.Add(new Question(24, "Which keyword is used to define a class in JS?", "class", "object", "def", "function", "class", "JavaScript", "Medium"));
            questions.Add(new Question(25, "Which function is used to schedule code after a delay?", "setTimeout", "setInterval", "sleep", "wait", "setTimeout", "JavaScript", "Medium"));

            questions.Add(new Question(26, "Which of these is a JavaScript engine?", "V8", "JVM", "CLR", "CPython", "V8", "JavaScript", "Hard"));
            questions.Add(new Question(27, "What does 'use strict' do?", "Enforces stricter parsing", "Makes code faster", "Ignores errors", "None", "Enforces stricter parsing", "JavaScript", "Hard"));
            questions.Add(new Question(28, "Which feature was introduced in ES6 for async?", "Promises", "Callbacks", "Async/Await", "Generators", "Async/Await", "JavaScript", "Hard"));
            questions.Add(new Question(29, "Which symbol is used for rest operator?", "...", "*", "&", "%", "...", "JavaScript", "Hard"));
            questions.Add(new Question(30, "Which JS framework uses Virtual DOM?", "React", "Angular", "Vue", "Ember", "React", "JavaScript", "Hard"));

            questions.Add(new Question(31, "C# was developed by?", "Microsoft", "Sun", "Google", "IBM", "Microsoft", "C#", "Easy"));
            questions.Add(new Question(32, "Which extension is used for C# files?", ".cs", ".c", ".cpp", ".csharp", ".cs", "C#", "Easy"));
            questions.Add(new Question(33, "Which keyword defines a class in C#?", "class", "struct", "define", "object", "class", "C#", "Easy"));
            questions.Add(new Question(34, "Which keyword is used to handle exceptions?", "try", "catch", "throw", "finally", "try", "C#", "Easy"));
            questions.Add(new Question(35, "Which collection is index-based?", "Array", "HashSet", "Dictionary", "Queue", "Array", "C#", "Easy"));

            questions.Add(new Question(36, "Which keyword prevents method overriding?", "sealed", "final", "abstract", "const", "sealed", "C#", "Medium"));
            questions.Add(new Question(37, "Which access modifier allows access only within class?", "private", "public", "internal", "protected", "private", "C#", "Medium"));
            questions.Add(new Question(38, "Which interface is implemented by collections?", "IEnumerable", "IList", "ICollection", "IDictionary", "IEnumerable", "C#", "Medium"));
            questions.Add(new Question(39, "Which statement is used for resource cleanup?", "using", "finalize", "dispose", "delete", "using", "C#", "Medium"));
            questions.Add(new Question(40, "Which keyword defines async method?", "async", "await", "task", "future", "async", "C#", "Medium"));

            questions.Add(new Question(41, "Which of these is not a value type?", "String", "int", "double", "bool", "String", "C#", "Hard"));
            questions.Add(new Question(42, "Which feature provides late binding?", "Reflection", "Generics", "Delegates", "Events", "Reflection", "C#", "Hard"));
            questions.Add(new Question(43, "Which C# feature supports functional programming?", "LINQ", "Delegates", "Events", "Attributes", "LINQ", "C#", "Hard"));
            questions.Add(new Question(44, "Which keyword is used to implement interfaces?", ":", "implements", "inherits", "interface", ":", "C#", "Hard"));
            questions.Add(new Question(45, "Which CLR component performs garbage collection?", "GC", "JIT", "CTS", "CLS", "GC", "C#", "Hard"));
        }
        public static List<Question> GetRandomQuestions(string language, string level)
        {
            Random rand = new Random();
            return questions
                .Where(q => q.Language.Equals(language, StringComparison.OrdinalIgnoreCase)
                         && q.Level.Equals(level, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => rand.Next())
                .Take(5)
                .ToList();
        }

    }
}
