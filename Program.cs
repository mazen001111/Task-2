List<int> List = [];
bool quit = false;
do
{

    Console.WriteLine("Main Menu:");
    Console.WriteLine("P - Print numbers");
    Console.WriteLine("A - add a number");
    Console.WriteLine("M - Display the mean of the numbers");
    Console.WriteLine("S - Display the smallest number");
    Console.WriteLine("L - Display the largest number");
    Console.WriteLine("F - Find a number");
    Console.WriteLine("C - Clear the whole list");
    Console.WriteLine("Q- Quit");
    string input = Console.ReadLine();
    switch (input)
    {
        case "P":
            {
                if (List.Count() == 0)
                {
                    Console.WriteLine("The List is empty : []");
                    break;
                }
                else if(List.Count() == 1)
                {
                    Console.WriteLine($"[ {List[0]} ]");
                    break;
                }
                else if(List.Count() == 2)
                {
                    Console.WriteLine($"[ {List[0]} , {List[1]} ]");
                    break;
                }
                for (int i = 0; i < List.Count; i++)
                {
                    if (i == 0)
                    {
                        Console.Write($"[ {List[i]} ");
                    }
                    else if (i == List.Count() - 1)
                    {
                        Console.Write($" {List[i]} ]");
                    }
                    else
                    {
                        Console.Write($", {List[i]} ," );

                    }
                }
                Console.WriteLine();
            }
            break;
        case "A":
            {
                Console.WriteLine("Enter a number to add:");
                int num=Convert.ToInt32(Console.ReadLine());
                List.Add(num);
            }
            break;
        case "M":
            {
                int sum=0;
                for(int i = 0; i < List.Count(); i++)
                {
                    sum += List[i];
                }

                double mean = (double)sum / List.Count();
                Console.WriteLine($"The mean is : {mean}");
            }
            break;

        case "S":
            {
                int smallest = List[0];
                for (int i = 1; i < List.Count(); i++)
                {
                    if (List[i] < smallest)
                    {
                        smallest = List[i];
                    }
                }
                Console.WriteLine($"The smallest number is: {smallest}");
            }
            break;

        case "L":
            {
                int largest = List[0];
                for (int i = 1; i < List.Count(); i++)
                {
                    if (List[i] > largest)
                    {
                        largest = List[i];
                    }
                }
                Console.WriteLine($"The largest number is: {largest}");
            }
            break;

        case "F":
            {
                Console.WriteLine("Enter the number :");
                int num=Convert.ToInt32(Console.ReadLine());
                bool found = false;
                for (int i = 0; i < List.Count(); i++)
                {
                    if (List[i] == num)
                    {
                        Console.WriteLine($"the index is : {i}");
                        found = true;
                        break;
                    }
                }
                if(!found)
                Console.WriteLine("Not Found!");
            }
            break;

        case "C":
            {
                List.Clear();
                Console.WriteLine("Cleared");
            }
            break;

        case "Q":
            {
                quit = true;
                Console.WriteLine("End of the task");

            }
            break;

        default:
            {
                Console.WriteLine("Please Enter a Valid input \"Ensure it is Capital letter\" ");
            }
            break;
    }
} while (!quit);