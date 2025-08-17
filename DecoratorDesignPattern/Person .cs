namespace DecoratorDesignPattern
{
    public class Person : IPerson
    {
        public void DressUp()
        {
            Console.WriteLine("Person is ready.");
        }
    }
}
