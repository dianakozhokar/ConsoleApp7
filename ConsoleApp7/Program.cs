using System;

namespace PeopleApp
{
    class Person
    {
        
        private string name;
        private DateTime birthYear;

        
        public string Name { get { return name; } }
        public DateTime BirthYear { get { return birthYear; } }

        
        public Person()
        {
            name = "Невідомо";
            birthYear = DateTime.Now;
        }

        
        public Person(string name, DateTime birthYear)
        {
            this.name = name;
            this.birthYear = birthYear;
        }

        
        public int Age()
        {
            int age = DateTime.Now.Year - birthYear.Year;
            if (DateTime.Now.DayOfYear < birthYear.DayOfYear)
                age--;
            return age;
        }

        
        public void Input()
        {
            Console.Write("Введіть ім'я: ");
            name = Console.ReadLine();

            Console.Write("Введіть рік народження (рррр): ");
            int year = int.Parse(Console.ReadLine());
            birthYear = new DateTime(year, 1, 1);
        }

        
        public void ChangeName(string newName)
        {
            name = newName;
        }

        
        public override string ToString()
        {
            return $"Ім'я: {name}, Рік народження: {birthYear.Year}, Вік: {Age()}";
        }

        
        public void Output()
        {
            Console.WriteLine(ToString());
        }

        
        public static bool operator ==(Person p1, Person p2)
        {
            return p1.name == p2.name;
        }

        public static bool operator !=(Person p1, Person p2)
        {
            return !(p1 == p2);
        }

        
        public override bool Equals(object obj)
        {
            if (obj is Person)
            {
                Person other = (Person)obj;
                return name == other.name;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return name.GetHashCode();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Person[] people = new Person[6];

            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"\nВведення даних про особу №{i + 1}:");
                people[i] = new Person();
                people[i].Input();
            }

            Console.WriteLine("\n--- Вік кожної особи ---");
            foreach (Person p in people)
            {
                Console.WriteLine($"{p.Name} — {p.Age()} років");
            }

            
            foreach (Person p in people)
            {
                if (p.Age() < 16)
                    p.ChangeName("Very Young");
            }

            Console.WriteLine("\n--- Інформація після перевірки віку ---");
            foreach (Person p in people)
            {
                p.Output();
            }

            
            Console.WriteLine("\n--- Особи з однаковими іменами ---");
            bool found = false;
            for (int i = 0; i < people.Length; i++)
            {
                for (int j = i + 1; j < people.Length; j++)
                {
                    if (people[i] == people[j])
                    {
                        Console.WriteLine($"{people[i].Name} співпадає у {i + 1}-й та {j + 1}-й особах");
                        found = true;
                    }
                }
            }

            if (!found)
                Console.WriteLine("Однакових імен не знайдено.");
        }
    }
}
