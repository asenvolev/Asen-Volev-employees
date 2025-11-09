using Domain;

namespace Services
{
    public interface IParserService
    {
        public Task<List<EmployeeProject>> ParseEmployeesFromCSV(Stream csv);
    }
}
