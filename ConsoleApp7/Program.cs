namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("please enter your grade");

            int grade= Convert.ToInt32(Console.ReadLine());
            if (grade <= 100 && grade >= 90)
            {
                Console.WriteLine(" your grade is A ");
            }

            else if (grade < 90 && grade >= 80)
            {
                Console.WriteLine(" your grade is B ");
            }
            else if (grade < 80 && grade >= 70)
            {
                Console.WriteLine(" your grade is C ");
            }
            else if (grade < 70 && grade >= 60)
            {
                Console.WriteLine(" your grade is D ");
            }
            else if (grade < 60 && grade >= 0)
            {
                Console.WriteLine(" your grade is F ");
            }
            else {

                Console.WriteLine("please enter valid number");
            }


        }
    }
}
