using System;
using System.Collections.Generic;


abstract class Person
{
    public string Name { get; set; }

    public int Age { get; set; }

    public int Id { get; set; }


    public Person(string name, int age, int id)
    {
        Name = name;
        Age = age;
        Id = id;
    }


    public abstract void ShowInfo();
}



class Student : Person
{
    public int StudentNumber { get; set; }

    public double Score { get; set; }


    public Student(string name, int age, int id, int studentNumber, double score)
        : base(name, age, id)
    {
        StudentNumber = studentNumber;
        Score = score;
    }


    public override void ShowInfo()
    {
        Console.WriteLine("Student Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Student Number: " + StudentNumber);
        Console.WriteLine("Score: " + Score);
    }


    public string GetStatus()
    {
        if (Score >= 10)
            return "Passed";

        return "Failed";
    }
}



class Teacher : Person
{
    public string Specialty { get; set; }

    public double Salary { get; set; }


    public Teacher(string name, int age, int id, string specialty, double salary)
        : base(name, age, id)
    {
        Specialty = specialty;
        Salary = salary;
    }


    public override void ShowInfo()
    {
        Console.WriteLine("Teacher Name: " + Name);
        Console.WriteLine("Specialty: " + Specialty);
        Console.WriteLine("Salary: " + Salary);
    }
}



enum CourseLevel
{
    Beginner,
    Intermediate,
    Advanced
}



class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; }

    public string TeacherName { get; set; }

    public CourseLevel Level { get; set; }


    public List<Student> Students { get; set; }


    public Course(int id, string name, string teacher, CourseLevel level)
    {
        CourseId = id;
        CourseName = name;
        TeacherName = teacher;
        Level = level;

        Students = new List<Student>();
    }


    public void AddStudent(Student student)
    {
        Students.Add(student);
    }


    public void ShowStudents()
    {
        foreach (Student student in Students)
        {
            student.ShowInfo();
            Console.WriteLine("----------------");
        }
    }
}



class Academy
{

    public Dictionary<int, Student> Students { get; set; }

    public List<Course> Courses { get; set; }



    public Academy()
    {
        Students = new Dictionary<int, Student>();

        Courses = new List<Course>();
    }



    public void AddStudent(Student student)
    {
        Students.Add(student.StudentNumber, student);
    }



    public void FindStudent(int studentNumber)
    {
        if (Students.ContainsKey(studentNumber))
        {
            Student student = Students[studentNumber];

            student.ShowInfo();
        }
        else
        {
            Console.WriteLine("Student not found");
        }
    }



    public void AddCourse(Course course)
    {
        Courses.Add(course);
    }



    public void RegisterStudent(int studentNumber, Course course)
    {
        if (Students.ContainsKey(studentNumber))
        {
            Student student = Students[studentNumber];

            course.AddStudent(student);

            Console.WriteLine(
                student.Name +
                " registered in " +
                course.CourseName
            );
        }
    }

}



class Program
{

    static void Main()
    {

        Academy academy = new Academy();



        Student s1 = new Student(
            "Ali",
            20,
            1,
            1001,
            18
        );


        Student s2 = new Student(
            "Reza",
            22,
            2,
            1002,
            8
        );



        academy.AddStudent(s1);

        academy.AddStudent(s2);



        Teacher t1 = new Teacher(
            "Ahmad",
            35,
            10,
            "C#",
            50000000
        );



        Course c1 = new Course(
            1,
            "Advanced C#",
            t1.Name,
            CourseLevel.Advanced
        );



        academy.AddCourse(c1);



        academy.RegisterStudent(1001, c1);

        academy.RegisterStudent(1002, c1);



        Console.WriteLine("Find Student:");
        academy.FindStudent(1001);



        Console.WriteLine("\nCourse Students:");

        c1.ShowStudents();



        Console.WriteLine("\nStatus:");

        Console.WriteLine(s1.GetStatus());

        Console.WriteLine(s2.GetStatus());



        Console.ReadKey();

    }

}