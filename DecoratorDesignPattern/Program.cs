// See https://aka.ms/new-console-template for more information
using DecoratorDesignPattern;


IPerson person = new Person();

// Person puts on a sweater
IPerson sweaterPerson = new Sweater(person);

// Person puts on a raincoat over the sweater
IPerson fullyDressed = new Raincoat(sweaterPerson);

fullyDressed.DressUp();


Console.WriteLine("Hello, World!");