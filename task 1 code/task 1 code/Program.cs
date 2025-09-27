
//Task-1



//int summa = 0;
//for (int i = 0; i < 100; i++)
//{
//    if (i % 2 == 0)
//    {
//        summa += i;
//    }
//}
//Console.WriteLine("сумма четных чисел:" + summa);



//Task-3



//Console.Write("Введите число: ");
//int num = int.Parse(Console.ReadLine());
//int floor;
//if (num == 0)
//{
//    Console.WriteLine("пустое значение");
//}
//else
//{
//    while (num > 0)
//    {

//        floor = num % 10;
//        Console.WriteLine(floor);
//        num = num / 10;   // tersine cixartdigini bilirem amma esas odu cixardir
//    }
//}


//Task-4


//Console.Write("Введите число: ");
//int n = int.Parse(Console.ReadLine());
//if (n <= 0)

//{
//    Console.WriteLine("число не явл степенью двойки!!");

//}
//else
//{
//    while (n % 2 == 0)
//    {
//        n /= 2;
//    }
//    if (n == 1)
//    {
//        Console.WriteLine("число явл степенью двойки!!");
//    }
//    else
//    {
//        Console.WriteLine("число не явл степенью двойки!!");
//    }
//}



//Task-2

//Console.Write("Введите число: ");
//int num = int.Parse(Console.ReadLine());

//if (num < 2)
//{
//    Console.WriteLine("ни простое ни составное число");
//}
//else
//{
//    bool isPrime = true;
//    for (int i = 2; i <= Math.Sqrt(num); i++)
//    {
//        if (num % i == 0)
//        {
//            isPrime = false;
//            break;
//        }
//    }
//    if (isPrime)
//    {
//        Console.WriteLine("число является простым");
//    }
//    else
//    {
//        Console.WriteLine("число cоставное");
//    }
//}
