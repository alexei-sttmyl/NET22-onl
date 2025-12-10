namespace lesson6Lib_HW
{
    public class Phone      //TODO переделать всё по принципам ООП, т.к. делалось на скорую руку
    {
        public long number;
        public string? model;
        public double weight;

        public string name = "default";

        public void printInfo ()
        {
            Console.WriteLine($"Номер: {number}\nМодель: {model}\nВес: {weight}\n");
        }

        public void receiveCall()
        {
            Console.WriteLine($"\nЗвонит: {this.name}");
        }

        public long getNumber()
        {
            return number;
        }

        public Phone(long number, string model, double weight)
            :this (number, model)
        {            
            this.weight = weight;
        }
        public Phone(long number, string model)
        {
            this.number = number;
            this.model = model;
        }

        public Phone()
        {

        }

        public void receiveCall(string name, long number)
        {
            Console.WriteLine($"\nЗвонит: {name}\tНомер: {number}");
        }
        
        public void sendMessage(params long[] numbers)
        {
            Console.WriteLine("\nНомера:\n");
            foreach (long number in numbers)
            {
                Console.WriteLine(number);
            }
        }

    }
}
