decimal bal = 10000;
string pin = "1234";
bool t = true;
Console.Write("Введите ПИН-код:");
string? pin2 = Console.ReadLine();
if (pin2 != pin)
{
    Console.WriteLine("Неверный ПИН-код доступ запрещен");
    return;
}

Console.WriteLine("Добро пожаловать в банкомат");

while (t)
{
    Console.WriteLine("МЕНЮ");
    Console.WriteLine("1 Проверить баланс");
    Console.WriteLine("2 Пополнить счет");
    Console.WriteLine("3 Снять наличные");
    Console.WriteLine("4 Выход");
    Console.Write("Выберите действие:");

    string? com = Console.ReadLine();
    

    switch (com)
    {
        case "1":
            Console.WriteLine($"Ваш текущий баланс: {bal} руб");
            break;

        case "2":
            Console.Write("Введите сумму для пополнения:");
            if (decimal.TryParse(Console.ReadLine(), out decimal popl) && popl > 0)
            {
                bal += popl;
                Console.WriteLine($"Счет пополнен на {popl} руб новый баланс: {bal} руб");
            }
            else
            {
                Console.WriteLine("Ошибка:введите корректную положительную сумму");
            }
            break;

        case "3":
            Console.Write("Введите сумму для снятия:");
            if (decimal.TryParse(Console.ReadLine(), out decimal drop) && drop > 0)
            {
                if (drop <= bal)
                {
                    bal -= drop;
                    Console.WriteLine($"Вы сняли {drop} руб остаток на счете: {bal} руб");
                }
                else
                {
                    Console.WriteLine("Недостаточно средств на счете");
                }
            }
            else
            {
                Console.WriteLine("Ошибка:введите корректную положительную сумму");
            }
            break;

        case "4":
            Console.WriteLine("Спасибо за использование банкомата");
            t = false;
            break;

        default:
            Console.WriteLine("Неверный пункт меню попробуйте снова");
            break;
    }
}
