using Univerdade5by5.Models;
using Universidade5by5.Repository;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Hello, World!");

var s1 = new Student(41253, "Raul", "51245");

var p1 = new Phone(12345678, "Celular");

s1.Phones.Add(p1);

var s2 = new Student(14125, "Pestana", "2115");

StudentRepository studentRepository = new StudentRepository();

studentRepository.ExecInsererirStudent(s1);
