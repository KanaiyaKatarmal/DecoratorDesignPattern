namespace DecoratorDesignPattern
{
    public class Raincoat : ClothingDecorator
    {
        public Raincoat(IPerson person) : base(person) { }

        public override void DressUp()
        {
            base.DressUp();
            Console.WriteLine("Putting on a raincoat.");
        }
    }
}
