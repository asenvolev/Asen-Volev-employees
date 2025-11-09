using Domain;
using FluentAssertions;

namespace Services.Test
{
    public class AggregatorServiceTests
    {
        [Fact]
        public void ShouldMergeOverlapingIntervals()
        {
            var aggr = new AggregatorService();

            var input = new List<EmployeeProject> { 
                new EmployeeProject { EmployeeId = 1, ProjectId = 10, DateFrom = new DateOnly(2024,3,1), DateTo = new DateOnly(2024,3,5) }, 
                new EmployeeProject { EmployeeId = 1, ProjectId = 10, DateFrom = new DateOnly(2024,3,6), DateTo = new DateOnly(2024,3,10) },
                new EmployeeProject { EmployeeId = 1, ProjectId = 20, DateFrom = new DateOnly(2024,3,1), DateTo = new DateOnly(2024,3,2) },
                new EmployeeProject { EmployeeId = 2, ProjectId = 10, DateFrom = new DateOnly(2024,3,4), DateTo = new DateOnly(2024,3,7) },
            };

            var merged = aggr.MergeEmployeeIdProjectIdOverlapingTimeIntervals(input);

            merged.Should().
                ContainSingle(x=> x.EmployeeId == 1 && x.ProjectId == 10 && x.DateFrom == new DateOnly(2024,3,1) && x.DateTo == new DateOnly(2024,3,10));

            merged.Should().ContainSingle(x => x.EmployeeId == 1 && x.ProjectId == 20);
            merged.Should().ContainSingle(x => x.EmployeeId == 2 && x.ProjectId == 10);
            merged.Should().HaveCount(3);

        }


        [Fact]
        public void ShouldReturnTheRightPair()
        {
            var aggr = new AggregatorService();

            var input = new List<EmployeeProject> {
                new EmployeeProject { EmployeeId = 1, ProjectId = 100, DateFrom = new DateOnly(2024,3,1), DateTo = new DateOnly(2024,3,10) },
                new EmployeeProject { EmployeeId = 2, ProjectId = 100, DateFrom = new DateOnly(2024,3,5), DateTo = new DateOnly(2024,3,12) },
                new EmployeeProject { EmployeeId = 2, ProjectId = 200, DateFrom = new DateOnly(2024,4,1), DateTo = new DateOnly(2024,4,5) },
                new EmployeeProject { EmployeeId = 3, ProjectId = 200, DateFrom = new DateOnly(2024,4,2), DateTo = new DateOnly(2024,4,10) },
                new EmployeeProject { EmployeeId = 2, ProjectId = 100, DateFrom = new DateOnly(2024,3,11), DateTo = new DateOnly(2024,3,15) },
            };

            var result = aggr.AggregateEmployeesTimeTogether(input);

            result.EmployeeId1.Should().Be(1);
            result.EmployeeId2.Should().Be(2);
            result.TotalDays.Should().Be(6);
            result.Details.Should().ContainSingle(d=>d.ProjectId == 100 && d.DaysWorked == 6);
        }
    }
}
