class Program
{
    static void Main()
    {
        string name = "";
        Console.WriteLine("Hello World!");
        Console.WriteLine("What is your name?");
        name = Console.ReadLine();
        Console.WriteLine("Hello " + name + " make a choice.");
        showMenu();

        static void showMenu()
        {
            int choice = 0;
            int num1 = 0;
            int num2 = 0;
            int total = 0;

            Console.WriteLine("******MENU******");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Choice 1 - Add!");
                    Console.WriteLine("Enter first number to add:");
                    num1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter second number to add:");
                    num2 = int.Parse(Console.ReadLine());
                    total = mathAdd(num1, num2);
                    Console.WriteLine("Total: " +total);
                    showMenu();
                    break;
                case 2:
                    Console.WriteLine("Choice 2 - Subtract!");
                    Console.WriteLine("Enter first number to subtract:");
                    num1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter second number to subtract:");
                    num2 = int.Parse(Console.ReadLine());
                    total = mathSubtract(num1, num2);
                    Console.WriteLine("Total: " + total);
                    showMenu();
                    break;
                case 3:
                    Console.WriteLine("Choice 3!");
                    break;
                case 4:
                    Console.WriteLine("Choice 4!");
                    break;
                default:
                    break;
            }
        }

        static int mathAdd(int num1, int num2)
        {
            int num = 0;
            num = num1 + num2;
            return num;
        }

        static int mathSubtract(int num1, int num2)
        {
            int num = 0;
            num = num1 - num2;
            return num;
        }
    }
}
