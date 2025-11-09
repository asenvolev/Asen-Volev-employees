namespace Domain
{
    public class EmployeesPairSummary
    {
        public int EmployeeId1 { get; set; }
        public int EmployeeId2 { get; set; }
        public int TotalDays { get; set; }
        public IEnumerable<EmployeesPair> Details { get; set; } = new List<EmployeesPair>();
    }
}
