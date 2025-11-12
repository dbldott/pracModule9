using System;

namespace AppProduct.Module_9.Prak9.Composite
{
    public abstract class OrganizationComponent
    {
        public string Name { get; }

        protected OrganizationComponent(string name)
        {
            Name = name;
        }

        public abstract decimal GetBudget();
        public abstract int GetHeadCount();
        public abstract void Print(int indent);

        public virtual void Add(OrganizationComponent component)
        {
            throw new NotSupportedException();
        }

        public virtual void Remove(OrganizationComponent component)
        {
            throw new NotSupportedException();
        }

        public virtual OrganizationComponent FindByName(string name)
        {
            return string.Equals(Name, name, StringComparison.OrdinalIgnoreCase) ? this : null;
        }
    }
}
