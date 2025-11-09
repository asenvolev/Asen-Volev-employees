using Domain;

namespace Services
{
    public interface IAggregatorService
    {
        public EmployeesPairSummary AggregateEmployeesTimeTogether(IEnumerable<EmployeeProject> employeeProjects);

    }
}
