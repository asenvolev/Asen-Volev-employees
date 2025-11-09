using Domain;
using System.Globalization;

namespace Services
{
    public class ParserService : IParserService
    {
        private static readonly string[] dateFormats = {
        "dd.MM.yyyy", "dd.yyyy.MM", "MM.dd.yyyy", "MM.yyyy.dd", "yyyy.MM.dd", "yyyy.dd.MM",
        "dd/MM/yyyy", "dd/yyyy/MM", "MM/dd/yyyy", "MM/yyyy/dd", "yyyy/MM/dd", "yyyy/dd/MM",
        "dd-MM-yyyy", "dd-yyyy-MM", "MM-dd-yyyy", "MM-yyyy-dd", "yyyy-MM-dd", "yyyy-dd-MM",
        "dd MM yyyy", "dd yyyy MM", "MM dd yyyy", "MM yyyy dd", "yyyy MM dd", "yyyy dd MM",
        "ddMMyyyy","ddyyyyMM","MMddyyyy","MMyyyydd","yyyyMMdd","yyyyddMM",
        "d.M.yyyy", "d.yyyy.M","M.d.yyyy","M.yyyy.d","yyyy.d.M","yyyy.M.d",
        "d/M/yyyy", "d/yyyy/M","M/d/yyyy","M/yyyy/d","yyyy/d/M","yyyy/M/d",
        "d-M-yyyy", "d-yyyy-M","M-d-yyyy","M-yyyy-d","yyyy-d-M","yyyy-M-d",
        "d M yyyy", "d yyyy M","M d yyyy","M yyyy d","yyyy d M","yyyy M d",
        "dMyyyy","dyyyyM","Mdyyyy","Myyyyd","yyyydM","yyyyMd",
        "dd MMMM yyyy", "MMMM dd yyyy", "ddd, dd MMM yyyy", "dddd, dd MMMM yyyy" };
        // it is impossible to get all date formats but these are the base ones.

        public async Task<List<EmployeeProject>> ParseEmployeesFromCSV(Stream csvStream)
        {
            var employees = new List<EmployeeProject>();
            using var csvReader = new StreamReader(csvStream);
            var lineNumber = 0;
            var skippedHeader = false;
            

            while(!csvReader.EndOfStream)
            {
                lineNumber++;
                var line = await csvReader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(line)) continue;

                EmployeeProject? employee = ParseRecordToEmployeeProject(line,lineNumber, !skippedHeader && employees.Count==0);

                if (employee == null)
                {
                    skippedHeader = true;
                    continue;
                }

                employees.Add(employee);
            }

            if (employees.Count == 0)
            {
                throw new Exception("No records in the file");
            }

            return employees;
        }

        private EmployeeProject? ParseRecordToEmployeeProject(string record, int lineNumber, bool mayBeHeader)
        {
            var parts = record.Split(',');

            if (parts.Length != 4)
            {
                throw new Exception($"There are missing columns on line:{lineNumber}");
            }

            if (!int.TryParse(parts[0].Trim(), out int employeeId))
            {
                if (mayBeHeader) return null; // first record can be a header

                throw new Exception($"EmployeeId is not an integer on line:{lineNumber}");
            }

            if (!int.TryParse(parts[1].Trim(), out int projectId))
            {
                throw new Exception($"ProjectId is not an integer on line:{lineNumber}");
            }

            if (!DateOnly.TryParseExact(parts[2].Trim(), dateFormats, out DateOnly dateFrom))
            {
                throw new Exception($"DateFrom is not a valid date on line:{lineNumber}");
            }

            DateOnly dateTo;
            string dateString = parts[3].Trim();
            if (string.IsNullOrWhiteSpace(dateString) || dateString.Equals("NULL", StringComparison.OrdinalIgnoreCase))
            {
                dateTo = DateOnly.FromDateTime(DateTime.Now);
            }
            else if (!DateOnly.TryParseExact(dateString, dateFormats, out dateTo))
            {
                throw new Exception($"DateTo is not a valid date on line:{lineNumber}");
            }

            return new EmployeeProject
            {
                EmployeeId = employeeId,
                ProjectId = projectId,
                DateFrom = dateFrom,
                DateTo = dateTo
            };
        }
    }
}
