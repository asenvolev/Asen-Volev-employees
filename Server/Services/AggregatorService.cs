using Domain;

namespace Services
{
    public class AggregatorService : IAggregatorService
    {
        public EmployeesPairSummary AggregateEmployeesTimeTogether(IEnumerable<EmployeeProject> employeeProjects)
        {
            var merged = MergeEmployeeIdProjectIdOverlapingTimeIntervals(employeeProjects);

            var employeesByProject = new Dictionary<int, List<EmployeeProject>>();


            //group by projectId
            foreach (var empProj in merged)
            {
                var projectId = empProj.ProjectId;

                if (!employeesByProject.ContainsKey(projectId))
                {
                    employeesByProject[projectId] = new List<EmployeeProject>();
                }

                employeesByProject[projectId].Add(empProj);
            }


            var employeeToEmployeeWorkTimes = new Dictionary<(int emp1, int emp2), List<EmployeesPair>>();

            // for each project calculate how much time each employee worked together with every collegue
            foreach (var currProject in employeesByProject)
            {
                var employeesInCurrProject = currProject.Value;

                for(int e = 0; e < employeesInCurrProject.Count; e++)
                {
                    var employee = employeesInCurrProject[e];

                    for (int c = e+1; c < employeesInCurrProject.Count; c++)
                    {
                        var collegue = employeesInCurrProject[c];

                        // get overlaping time together
                        var maxStartDate = employee.DateFrom > collegue.DateFrom ? employee.DateFrom : collegue.DateFrom;
                        var minEndDate = employee.DateTo < collegue.DateTo ? employee.DateTo : collegue.DateTo;

                        if(maxStartDate <= minEndDate)
                        {
                            var daysTogether = minEndDate.DayNumber - maxStartDate.DayNumber + 1; // inclusive dates like from 10.03 to 15.03 are 6 days not 5

                            // order ascending the ids to prevent creating another group with the same ids
                            var key = (Math.Min(employee.EmployeeId, collegue.EmployeeId), Math.Max(employee.EmployeeId, collegue.EmployeeId));

                            if (!employeeToEmployeeWorkTimes.ContainsKey(key))
                            {
                                employeeToEmployeeWorkTimes.Add(key, new List<EmployeesPair>());
                            }

                            employeeToEmployeeWorkTimes[key].Add(
                                new EmployeesPair { 
                                    EmployeeId1 = employee.EmployeeId, 
                                    EmployeeId2 = collegue.EmployeeId,
                                    DaysWorked = daysTogether,
                                    ProjectId = currProject.Key,
                                }
                            );
                        }
                    }
                }
            }

            // now aggregate the daysWorked for each pair and project them to EmployeePairSummary

            var bestPair = employeeToEmployeeWorkTimes.Select((pair) =>
            {
                var (emp1, emp2) = pair.Key;
                return new EmployeesPairSummary()
                {
                    EmployeeId1 = emp1,
                    EmployeeId2 = emp2,
                    TotalDays = pair.Value.Sum(d => d.DaysWorked),
                    Details = pair.Value
                };
            }).OrderByDescending(ps =>  ps.TotalDays).FirstOrDefault();


            return bestPair ?? new EmployeesPairSummary();
        }

        public IEnumerable<EmployeeProject> MergeEmployeeIdProjectIdOverlapingTimeIntervals(IEnumerable<EmployeeProject> employeeProjects)
        {
            var recordsByEmpIdProjId = new Dictionary<(int empId, int projId), List<EmployeeProject>>();
            foreach (var empProj in employeeProjects)
            {
                var key = (empProj.EmployeeId, empProj.ProjectId);

                if (!recordsByEmpIdProjId.ContainsKey(key))
                {
                    recordsByEmpIdProjId[key] = new List<EmployeeProject>();
                }
                recordsByEmpIdProjId[key].Add(empProj);
            }

            var merged = new List<EmployeeProject>();

            foreach(var group in recordsByEmpIdProjId)
            {
                var sortedByStart = group.Value;
                sortedByStart.Sort((a, b) => a.DateFrom.CompareTo(b.DateFrom));
                // merge intervals if overlap
                merged.Add(sortedByStart[0]);

                for(int i = 1; i < sortedByStart.Count; i++)
                {
                    

                    var lastIndex = merged.Count - 1;

                    if (merged[lastIndex].DateTo.AddDays(1) >= sortedByStart[i].DateFrom)
                    {
                        if(merged[lastIndex].DateTo < sortedByStart[i].DateTo)
                        {
                            merged[lastIndex].DateTo = sortedByStart[i].DateTo;
                        }
                    }
                    else
                    {
                        merged.Add(sortedByStart[i]);
                    }
                }

            }
            
            return merged;

        }
    }
}
