namespace Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name, eyeColor, hairColor;
            int age, height, weight;

            name = "John Smith";
            age = 35;
            height = 74;
            weight = 180;
            eyeColor = "Blue";
            hairColor = "Brown";

            Console.WriteLine("Let's talk about" + name + ".");
            Console.WriteLine("He's" + height + " inches or (" + (height * 2.54) + " cm) tall.");
            Console.WriteLine("He's" + weight + " pounds heavy.");
            Console.WriteLine("Actually, that's not too heavy.");
            Console.WriteLine("His eyes are " + eyeColor + " and hair is" + hairColor);

            Console.WriteLine("If I add " + age + ", " + height + ", and " + weight + " I get " + (age + height + weight) + ".");
        }
    }
}
