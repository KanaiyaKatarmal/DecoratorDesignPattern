namespace DecoratorDesignPattern
{
    public class Sweater : ClothingDecorator
    {
        public Sweater(IPerson person) : base(person) { }

        public override void DressUp()
        {
            base.DressUp();
            Console.WriteLine("Wearing a cozy sweater.");
        }
    }
}
