public abstract class Employee
{
    private string name;
    private double baseSalary;

    public Employee(string name, double baseSalary)
    {
        this.name = name;
        this.baseSalary = baseSalary;
    }

    public string GetName() { return name; }
    public double GetBaseSalary() { return baseSalary; }

    public abstract double GetSalary();

    public override string ToString()
    {
        return $"Employee[name={name},baseSalary={baseSalary}]";
    }
}