using HomeWork2.Task1_ClassDesign;

class Program
{
    static void Main()
    {
        Student s1 = new Student("Ali", 21);
        s1.Introduce();

        s1.Name = "Sina";
        s1.Age = 26;
        s1.Introduce();
    }
}