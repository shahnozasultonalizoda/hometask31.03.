// try
// {
//     double a = Convert.ToDouble(Console.ReadLine());

//     double b = Convert.ToDouble(Console.ReadLine());

//     if (b == 0)
//     {
//         Console.WriteLine("Ошибка: деление на ноль невозможно.");
//     }
//     else
//     {
//         double result = a / b;
//         Console.WriteLine("Результат деления: " + result);
//     }
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введены некорректные данные. Нужно число!");
// }
// finally
// {
//     Console.WriteLine("Программа завершена.");
//}

//Task2

// DateTime dateTime = DateTime.Now;
// Console.WriteLine(dateTime.ToString("yyyy-MM-dd")); 
// Console.WriteLine(dateTime.ToString("hh:mm:ss")); 
// Console.WriteLine(dateTime.ToString("HH:mm:ss")); 


//Task3

// DateTime dateTime1 = new DateTime(2026, 03, 29);
// DateTime dateTime2 = DateTime.Now;
// TimeSpan raznica = dateTime2 - dateTime1;
// Console.WriteLine(raznica);


//Task4

// Console.WriteLine("Adadhoi az 1 to 12 vorid kuned: ");
// int raqam = Convert.ToInt32(Console.ReadLine());
// if (raqam >= 1 && raqam <= 12)
// {
//     Month month = (Month) raqam;
//     Console.WriteLine($"Month: {month}");
// }
// else
// {
//     Console.WriteLine("tanho az 1 to 12 dohil kuned.");
// }

// enum Month
// {
//     January = 1,
//     February,
//     March,
//     April,
//     May,
//     June,
//     July,
//     August,
//     September,
//     October,
//     November,
//     December
// }




// Task5

// Console.Write("Namudi rangro doxil kuned: (red, green, blue): ");
// string color1 = Console.ReadLine().ToLower();

// if (Enum.TryParse(color1, true, out Color color))
// {
//     switch (color)
//     {
//         case Color.Red:
//             Console.WriteLine("RGB: (255, 0, 0)");
//             break;

//         case Color.Green:
//             Console.WriteLine("RGB: (0, 255, 0)");
//             break;

//         case Color.Blue:
//             Console.WriteLine("RGB: (0, 0, 255)");
//             break;
        
//         default:
//         Console.WriteLine("In rang vujud nadorad!");
//         break;
//     }
// }
// else
// {
//     Console.WriteLine("In rang vujud nadorad!");
// }

// enum Color
// {
//     Red,
//     Green,
//     Blue
// }
