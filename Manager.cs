public class Manager : Employee
{
    private double bonus;

    public Manager(string name, double baseSalary, double bonus) : base(name, baseSalary)
    {
        this.bonus = bonus;
    }

    public double GetBonus() { return bonus; }
    public void SetBonus(double bonus) { this.bonus = bonus; }

    public override double GetSalary()
    {
        return GetBaseSalary() + bonus;
    }

    public override string ToString()
    {
        return $"Manager[{base.ToString()},bonus={bonus}]";
    }
}