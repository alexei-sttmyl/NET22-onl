using lesson6Lib_HW;

namespace lesson6_HW
{
    internal class Program          //TODO переделать всё по принципам ООП, т.к. делалось на скорую руку
    {
        static void Main(string[] args)
        {
            Phone phone1 = new Phone();
            Phone phone2 = new Phone(2465791, "Xiaomi");
            Phone phone3 = new Phone(4586238, "iPhone", 327.1);

            phone1.printInfo();
            phone2.printInfo();
            phone3.printInfo();

            Phone[] phones = new Phone[] { phone1, phone2, phone3 };

            foreach (Phone phone in phones)
            {
                phone.receiveCall();
                Console.WriteLine($"Номер: {phone.getNumber()}");
            }

            Phone phone4 = new Phone(1234567, "Poco", 100.15);
            phone4.receiveCall(phone4.name, phone4.number);

            phone4.sendMessage(1234567, 3214567, 9876542);

        }
    }
}
