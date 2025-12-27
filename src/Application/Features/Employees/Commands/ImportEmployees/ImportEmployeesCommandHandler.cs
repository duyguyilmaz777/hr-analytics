using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using HRAnalytics.Application.Abstractions.Data;
using HRAnalytics.Domain.Entities;
using MediatR;

namespace HRAnalytics.Application.Features.Employees.Commands.ImportEmployees;

public sealed class ImportEmployeesCommandHandler(IAppDbContext dbContext) : IRequestHandler<ImportEmployeesCommand, int>
{
    private const string CsvPath = @"D:\llm\datasets\HRDataset_v14.csv";

    public async Task<int> Handle(ImportEmployeesCommand request, CancellationToken cancellationToken)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            IgnoreBlankLines = true,
            TrimOptions = TrimOptions.Trim,
            PrepareHeaderForMatch = args => args.Header.Replace(" ", ""), // Boşlukları temizle
            MissingFieldFound = null, // Eksik alan varsa hata verme
            HeaderValidated = null,   // Başlık tam uymuyorsa hata verme
        };

        using var reader = new StreamReader(CsvPath);
        using var csv = new CsvReader(reader, config);

        var rows = csv.GetRecords<EmployeeCsvRow>().ToList();
        var employees = rows.Select(MapToEntity).ToList();

        await dbContext.Employees.AddRangeAsync(employees, cancellationToken);
        return await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Employee MapToEntity(EmployeeCsvRow row)
    {
        return new Employee(
            row.EmpID,
            row.Employee_Name?.Trim(),
            row.MarriedID,
            row.MaritalStatusID,
            row.GenderID,
            row.EmpStatusID,
            row.DeptID,
            row.PerfScoreID,
            row.FromDiversityJobFairID == 1,
            row.Salary,
            row.Termd == 1,
            row.PositionID,
            row.Position?.Trim(),
            row.State?.Trim(),
            row.Zip?.Trim(),
            ParseDate(row.DOB),
            row.Sex?.Trim(),
            row.MaritalDesc?.Trim(),
            row.CitizenDesc?.Trim(),
            row.HispanicLatino?.Trim(),
            row.RaceDesc?.Trim(),
            ParseRequiredDate(row.DateofHire),
            ParseDate(row.DateofTermination),
            row.TermReason?.Trim(),
            row.EmploymentStatus?.Trim(),
            row.Department?.Trim(),
            row.ManagerName?.Trim(),
            row.ManagerID == 0 ? null : row.ManagerID,
            row.RecruitmentSource?.Trim(),
            row.PerformanceScore?.Trim(),
            row.EngagementSurvey,
            row.EmpSatisfaction,
            row.SpecialProjectsCount,
            ParseDate(row.LastPerformanceReview_Date),
            row.DaysLateLast30,
            row.Absences);
    }

    private static DateOnly ParseRequiredDate(string? value)
    {
        return ParseDate(value) ?? throw new FormatException($"Tarih parse edilemedi: {value}");
    }

    private static DateOnly? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var formats = new[] { "M/d/yyyy", "M/d/yy", "MM/dd/yy", "MM/dd/yyyy" };
        if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
        {
            return DateOnly.FromDateTime(dt);
        }

        return null;
    }

    private sealed record EmployeeCsvRow
    {
        public required string Employee_Name { get; init; }
        public int EmpID { get; init; }
        public int? MarriedID { get; init; }
        public int? MaritalStatusID { get; init; }
        public int? GenderID { get; init; }
        public int? EmpStatusID { get; init; }
        public int? DeptID { get; init; }
        public int PerfScoreID { get; init; }
        public int? FromDiversityJobFairID { get; init; }
        public decimal? Salary { get; init; }
        public int? Termd { get; init; }
        public int? PositionID { get; init; }
        public required string? Position { get; init; }
        public required string? State { get; init; }
        public required string? Zip { get; init; }
        public string? DOB { get; init; }
        public required string? Sex { get; init; }
        public required string? MaritalDesc { get; init; }
        public required string? CitizenDesc { get; init; }
        public required string? HispanicLatino { get; init; }
        public required string? RaceDesc { get; init; }
        public required string? DateofHire { get; init; }
        public string? DateofTermination { get; init; }
        public required string? TermReason { get; init; }
        public required string? EmploymentStatus { get; init; }
        public required string? Department { get; init; }
        public required string? ManagerName { get; init; }
        public int? ManagerID { get; init; }
        public required string? RecruitmentSource { get; init; }
        public required string? PerformanceScore { get; init; }
        public double EngagementSurvey { get; init; }
        public int? EmpSatisfaction { get; init; }
        public int? SpecialProjectsCount { get; init; }
        public string? LastPerformanceReview_Date { get; init; }
        public int? DaysLateLast30 { get; init; }
        public int? Absences { get; init; }
    }
}

