
{
    int number, order;
    number = 123456789;
    order = 0;
    Console.WriteLine("Число: " + number);
    while (number > 0)
    {
        order++;
        number /= 10;
    }
    Console.WriteLine("Порядок величины: " + order);
    Console.WriteLine("Нажмите любую кнопку!");
    Console.ReadKey();
}
