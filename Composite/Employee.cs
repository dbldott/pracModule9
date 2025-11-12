using System;

namespace AppProduct.Module_9.Prak9.Composite
{
    public class Employee : OrganizationComponent
    {
        public string Position { get; }
        public decimal Salary { get; private set; }
        public bool IsContractor { get; }

        public Employee(string name, string position, decimal salary, bool isContractor = false)
            : base(name)
        {
            Position = position;
            Salary = salary;
            IsContractor = isContractor;
        }

        public void ChangeSalary(decimal newSalary)
        {
            Salary = newSalary;
        }

        public override decimal GetBudget()
        {
            return IsContractor ? 0 : Salary;
        }

        public override int GetHeadCount()
        {
            return 1;
        }

        public override void Print(int indent)
        {
            Console.WriteLine(new string(' ', indent) + $"{Name} ({Position}), оклад {Salary}, контрактор: {(IsContractor ? "да" : "нет")}");
        }
    }
}
