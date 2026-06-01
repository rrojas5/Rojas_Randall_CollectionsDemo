// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File Name: Program.cs
// Date: May 2026
// Program: Collections Demo

namespace Rojas_Randall_CollectionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            names.Add("Linus Torvalds");
            names.Add("Donald Knuth");
            names.Add("Grace Hopper");
            names.Add("Donald Knuth");
            names.Add("Jean Bartik");

            names.TrimExcess();

            string doAnother;

            do
            {
                DisplayNames(names);

                Console.Write("(A)dd, (R)emove, (S)earch: ");
                string operation = Console.ReadLine().ToUpper();

                switch (operation)
                {
                    case "A":
                        Console.Write("Name: ");
                        names.Add(Console.ReadLine());
                        break;

                    case "R":
                        Console.Write("Index or name: ");
                        string nameOrIndex = Console.ReadLine();

                        if (int.TryParse(nameOrIndex, out int index))
                        {
                            if (index > 0 && index <= names.Count)
                            {
                                names.RemoveAt(index - 1);
                            }
                            else
                            {
                                Console.WriteLine("Invalid index.");
                            }
                        }
                        else
                        {
                            bool removed = names.Remove(nameOrIndex);

                            if (!removed)
                            {
                                Console.WriteLine("Name not found.");
                            }
                        }
                        break;

                    case "S":
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        int foundIndex = names.IndexOf(name);

                        if (foundIndex >= 0)
                        {
                            Console.WriteLine("Index is " + (foundIndex + 1));
                        }
                        else
                        {
                            Console.WriteLine("Name not found.");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                Console.WriteLine("Count of list: " + names.Count);
                Console.WriteLine("Capacity of list: " + names.Capacity);

                Console.Write("Do another (y/n)? ");
                doAnother = Console.ReadLine().ToLower();

            } while (doAnother == "y");

            Console.WriteLine("Goodbye!");
        }

        private static void DisplayNames(List<string> names)
        {
            Console.WriteLine("\nNames:");
            Console.WriteLine("---------------------------");

            for (int i = 0; i < names.Count; ++i)
            {
                Console.WriteLine((i + 1) + ": " + names[i]);
            }

            Console.WriteLine();
        }
    }
}