namespace DecoratorDesignPattern
{
    public abstract class ClothingDecorator : IPerson
    {
        protected IPerson _person;

        public ClothingDecorator(IPerson person)
        {
            _person = person;
        }

        public virtual void DressUp()
        {
            _person.DressUp();
        }
    }
}
