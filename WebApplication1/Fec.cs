namespace WebApplication1
{
    public class Fec
    {
        int id;
        string name;

        int age;
         double weight;

        double hight;

        public void GetFacultyDetails(int id, string name, int age, double weight, double hight)
        {
           this.id = id;
            this.name = name;
            this.age = age;
            this.weight = weight;
            this.hight = hight;
        }

        public void DisplayFacultyDetails()
        {
            Console.WriteLine("Faculty ID: " + id);
            Console.WriteLine("Faculty Name: " + name);
            Console.WriteLine("Faculty Age: " + age);
            Console.WriteLine("Faculty Weight: " + weight);
            Console.WriteLine("Faculty Hight: " + hight);
        }

        public static void Run()
        {
            Fec faculty = new Fec();
            Console.WriteLine("Enter Faculty ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Faculty Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Faculty Age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Faculty Weight: ");
            double weight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter Faculty Height: ");
            double hight = Convert.ToDouble(Console.ReadLine());
            faculty.GetFacultyDetails(id, name, age, weight, hight);
            faculty.DisplayFacultyDetails();
            //comment add 
        }

    }
}
