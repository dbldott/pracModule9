using System;
using System.Collections.Generic;
using System.Linq;

namespace AppProduct.Module_9.Prak9.Composite
{
    public class Department : OrganizationComponent
    {
        private readonly List<OrganizationComponent> _children = new();

        public Department(string name) : base(name)
        {
        }

        public override void Add(OrganizationComponent component)
        {
            if (!_children.Contains(component))
                _children.Add(component);
        }

        public override void Remove(OrganizationComponent component)
        {
            _children.Remove(component);
        }

        public override decimal GetBudget()
        {
            return _children.Sum(c => c.GetBudget());
        }

        public override int GetHeadCount()
        {
            return _children.Sum(c => c.GetHeadCount());
        }

        public override void Print(int indent)
        {
            Console.WriteLine(new string(' ', indent) + $"Отдел: {Name}, бюджет {GetBudget()}, людей {GetHeadCount()}");
            foreach (var c in _children)
                c.Print(indent + 2);
        }

        public override OrganizationComponent FindByName(string name)
        {
            if (string.Equals(Name, name, StringComparison.OrdinalIgnoreCase))
                return this;
            foreach (var c in _children)
            {
                var found = c.FindByName(name);
                if (found != null) return found;
            }
            return null;
        }

        public System.Collections.Generic.IEnumerable<Employee> GetAllEmployees()
        {
            foreach (var c in _children)
            {
                if (c is Employee e)
                    yield return e;
                else if (c is Department d)
                {
                    foreach (var e2 in d.GetAllEmployees())
                        yield return e2;
                }
            }
        }
    }
}
