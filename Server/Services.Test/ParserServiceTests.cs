using FluentAssertions;
using System.Text;

namespace Services.Test
{
    public class ParserServiceTests
    {
        [Fact]
        public async Task ShouldIgnoreHeaderAndParseNullToToday()
        {
            var parser = new ParserService();
            var csv = @"
                EmployeeId,ProjectId,DateFrom,DateTo
                1,100,2024-03-01,2024-03-10
                2,100,2024-03-05,NULL
            ";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var result = await parser.ParseEmployeesFromCSV(stream);

            result.Should().HaveCount(2);

            var first = result[0];
            first.EmployeeId.Should().Be(1);
            first.ProjectId.Should().Be(100);
            first.DateFrom.Should().Be(new DateOnly(2024,3,1));
            first.DateTo.Should().Be(new DateOnly(2024,3,10));

            var second = result[1];
            second.EmployeeId.Should().Be(2);
            second.ProjectId.Should().Be(100);
            second.DateFrom.Should().Be(new DateOnly(2024, 3, 5));
            second.DateTo.Should().Be(DateOnly.FromDateTime(DateTime.Now));

        }

        [Fact]
        public async Task ShouldThrowIfFileIsEmpty()
        {
            var parser = new ParserService();
            var csv = "";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var act = async () => await parser.ParseEmployeesFromCSV(stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("No records in the file");

        }

        [Fact]
        public async Task ShouldThrowIfColumnIsMissing()
        {
            var parser = new ParserService();
            var csv = "100,2024-03-01";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var act = async () => await parser.ParseEmployeesFromCSV(stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("There are missing columns on line:1");

        }

        [Fact]
        public async Task ShouldIgnoreHeaderButThrowForInvalidEmployee()
        {
            var parser = new ParserService();
            var csv = @"
                EmployeeId,ProjectId,DateFrom,DateTo
                notInt,100,2024-03-01,2024-03-10
                2,100,2024-03-05,NULL
            ";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var act = async () => await parser.ParseEmployeesFromCSV(stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("EmployeeId is not an integer on line:3");

        }

        [Fact]
        public async Task ShouldIgnoreHeaderButThrowForInvalidProject()
        {
            var parser = new ParserService();
            var csv = @"
                EmployeeId,ProjectId,DateFrom,DateTo
                1,notInt,2024-03-01,2024-03-10
                2,100,2024-03-05,NULL
            ";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var act = async () => await parser.ParseEmployeesFromCSV(stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("ProjectId is not an integer on line:3");

        }

        [Fact]
        public async Task ShouldIgnoreHeaderButThrowForInvalidDateFrom()
        {
            var parser = new ParserService();
            var csv = @"
                EmployeeId,ProjectId,DateFrom,DateTo
                1,100,notADate,2024-03-10
                2,100,2024-03-05,NULL
            ";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var act = async () => await parser.ParseEmployeesFromCSV(stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("DateFrom is not a valid date on line:3");

        }


        [Fact]
        public async Task ShouldIgnoreHeaderButThrowForInvalidDateTo()
        {
            var parser = new ParserService();
            var csv = @"
                EmployeeId,ProjectId,DateFrom,DateTo
                1,100,2024-03-10,notADate
                2,100,2024-03-05,NULL
            ";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var act = async () => await parser.ParseEmployeesFromCSV(stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("DateTo is not a valid date on line:3");

        }


        [Fact]
        public async Task ShouldIgnoreEmptyLines()
        {
            var parser = new ParserService();
            var csv = @"
                EmployeeId,ProjectId,DateFrom,DateTo

                1,100,2024-03-01,2024-03-10

                2,100,2024-03-05,NULL
            ";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var result = await parser.ParseEmployeesFromCSV(stream);

            result.Should().HaveCount(2);
            result[0].EmployeeId.Should().Be(1);
            result[1].EmployeeId.Should().Be(2);

        }
    }
}
