
string[] movies = { "movie1", "movie2" };
int[] prices = { 300, 400 };

List<string> cart = new List<string>();
int total = 0;

Console.WriteLine("КИНОТЕАТР под названием 'я третий раз переписываю проект'");
Console.WriteLine();
Console.WriteLine("Доступные фильмы:");
Console.WriteLine("1. movie1 - 300 рублей");
Console.WriteLine("2. movie2 - 400 рублей");

Console.WriteLine();
Console.Write("Выберите фильм (1 или 2): ");
int movieChoice = int.Parse(Console.ReadLine());

if (movieChoice == 1)
{
    Console.WriteLine("Вы выбрали movie1");
}
else if (movieChoice == 2)
{
    Console.WriteLine("Вы выбрали movie2");
}
else
{
    Console.WriteLine("Неверный номер фильма");
}

Console.Write("Сколько билетов купить?");
int ticketCount = int.Parse(Console.ReadLine());

if (movieChoice == 1)
{
    for (int i = 0; i < ticketCount; i++)
    {
        cart.Add("movie1 - 300 рублей");
        total = total + 300;
    }
}
else if (movieChoice == 2)
{
    for (int i = 0; i < ticketCount; i++)
    {
        cart.Add("movie2 - 400 рублей");
        total = total + 400;
    }
}

Console.WriteLine();
Console.WriteLine("=== ПОПКОРН ===");
Console.WriteLine("Введите вкус и размер двумя цифрами:");
Console.WriteLine("(Например: 11 - шоколадный, 400 грамм)");
Console.WriteLine("Вкусы:");
Console.WriteLine("1 - Шоколадный");
Console.WriteLine("2 - Карамельный");
Console.WriteLine("3 - Сырный");
Console.WriteLine();
Console.WriteLine("Размер:");
Console.WriteLine("1 - 400 грамм");
Console.WriteLine("2 - 600 грамм");
Console.WriteLine("3 - 800 грамм");

Console.Write("Ваш выбор: ");
int popcornChoice = int.Parse(Console.ReadLine());

string popcorn = "";
int popcornPrice = 0;

switch (popcornChoice)
{
    case 11:
        popcorn = "Шоколадный, 400 г";
        popcornPrice = 200;
        break;

    case 12:
        popcorn = "Шоколадный, 600 г";
        popcornPrice = 300;
        break;

    case 13:
        popcorn = "Шоколадный, 800 г";
        popcornPrice = 400;
        break;

    case 21:
        popcorn = "Карамельный, 400 г";
        popcornPrice = 200;
        break;

    case 22:
        popcorn = "Карамельный, 600 г";
        popcornPrice = 300;
        break;

    case 23:
        popcorn = "Карамельный, 800 г";
        popcornPrice = 400;
        break;

    case 31:
        popcorn = "Сырный, 400 г";
        popcornPrice = 200;
        break;

    case 32:
        popcorn = "Сырный, 600 г";
        popcornPrice = 300;
        break;

    case 33:
        popcorn = "Сырный, 800 г";
        popcornPrice = 400;
        break;

    default:
        popcorn = "Неверный выбор";
        popcornPrice = 0;
        break;
}

total = total + popcornPrice;

if (popcornPrice > 0)
{
    cart.Add("Попкорн: " + popcorn);
}

Console.WriteLine();
Console.WriteLine("Корзина:");

for (int i = 0; i < cart.Count; i++)
{
    Console.WriteLine(cart[i]);
}

Console.WriteLine("--------------------");
Console.WriteLine("Сумма без скидки: " + total + " рублей");

if (total > 1000)
{
    total = total - total * 10 / 100;
    Console.WriteLine("Скидка 10% применена!");
}
else
{
    Console.WriteLine("Скидки нет");
}

Console.WriteLine("ИТОГО: " + total + " рублей");
Console.WriteLine("Спасибо за покупку!");
