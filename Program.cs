namespace AnimalInheritance
{
    // base Class 
    class Animal
    {
        private string name; // only accessible within this class
        protected string type; //accessible from derived classes
        public string color;  // accessible from any class

        public void SetName(string name)
        {
            this.name = name;
        }
        public virtual string GetName()
        {
            return this.name;
        }
        public void SetType(string type)
        {
            this.type = type;
        }
        public virtual string GetType()
        {
            return this.type;
        }
    }
    //child class
    class Human : Animal
    {
        protected bool alive;
        private int age;
        public string? lastName;

        public void SetAge(int age)
        {
            this.age = age;
        }
        public virtual int GetAge()
        {
            return age;
        }
        public void SetAlive(bool alive)
        {
            this.alive = alive;
        }
        public virtual bool GetAlive()
        {
            return alive;
        }
        public override string GetName()
        {
            return base.GetName();
        }
        public override string GetType()
        {
            return type;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Animal panther = new Animal();
            panther.SetName("Panth");
            panther.SetType("average");
            panther.color = "black";

            Console.WriteLine($"Name: {panther.GetName()}\n" +
                $"Type: {panther.GetType()}\n" +
                $"Color: {panther.color}\n\n");

            Human george = new Human();
            george.SetName("george");
            george.SetType("friendly");
            george.color = "red";
            george.SetAlive(true);
            george.SetAge(20);
            george.lastName = "FooBar";

            Console.WriteLine($"Name: {george.GetName()}\n" +
                $"Last Name: {george.lastName}\n" +
                $"Type: {george.GetType()}\n" +
                $"Favorite color: {george.color}\n" +
                $"Living: {george.GetAlive()}\n" +
                $"Age: {george.GetAge()}\n");
        }
    }
}
