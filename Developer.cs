public class Developer : Employee
{
    private int projects;

    public Developer(string name, double baseSalary, int projects) : base(name, baseSalary)
    {
        this.projects = projects;
    }

    public int GetProjects() { return projects; }
    public void SetProjects(int projects) { this.projects = projects; }

    public override double GetSalary()
    {
        return GetBaseSalary() + projects * 100;
    }

    public override string ToString()
    {
        return $"Developer[{base.ToString()},projects={projects}]";
    }
}