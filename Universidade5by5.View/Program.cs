using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");

var s = new Student(54321, "John Doe", "12345678900");

StudentRepository studentRepository = new StudentRepository();

studentRepository.InsertStudent(s);