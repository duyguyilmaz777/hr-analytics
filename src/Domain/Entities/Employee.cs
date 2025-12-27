namespace HRAnalytics.Domain.Entities;

public sealed class Employee(
    int empId, 
    string? employeeName,
    int? marriedId,
    int? maritalStatusId,
    int? genderId,
    int? empStatusId,
    int? deptId,
    int? perfScoreId,
    bool? fromDiversityJobFair, // ? eklendi
    decimal? salary, // ? eklendi
    bool? terminated,
    int? positionId,
    string? position,
    string? state,
    string? zip,
    DateOnly? dateOfBirth,
    string? sex,
    string? maritalDescription,
    string? citizenDescription,
    string? hispanicLatino,
    string? raceDescription,
    DateOnly? dateOfHire, // ? eklendi
    DateOnly? dateOfTermination,
    string? terminationReason,
    string? employmentStatus,
    string? department,
    string? managerName,
    int? managerId,
    string? recruitmentSource,
    string? performanceScore,
    double? engagementSurvey, // ? eklendi
    int? empSatisfaction, // ? eklendi
    int? specialProjectsCount,
    DateOnly? lastPerformanceReviewDate,
    int? daysLateLast30,
    int? absences)
{
    public int EmpId { get; init; } = empId;
    public string? EmployeeName { get; init; } = employeeName;
    public int? MarriedId { get; init; } = marriedId;
    public int? MaritalStatusId { get; init; } = maritalStatusId;
    public int? GenderId { get; init; } = genderId;
    public int? EmpStatusId { get; init; } = empStatusId;
    public int? DeptId { get; init; } = deptId;
    public int? PerfScoreId { get; init; } = perfScoreId;
    public bool? FromDiversityJobFair { get; init; } = fromDiversityJobFair;
    public decimal? Salary { get; init; } = salary;
    public bool? Terminated { get; init; } = terminated;
    public int? PositionId { get; init; } = positionId;
    public string? Position { get; init; } = position;
    public string? State { get; init; } = state;
    public string? Zip { get; init; } = zip;
    public DateOnly? DateOfBirth { get; init; } = dateOfBirth;
    public string? Sex { get; init; } = sex;
    public string? MaritalDescription { get; init; } = maritalDescription;
    public string? CitizenDescription { get; init; } = citizenDescription;
    public string? HispanicLatino { get; init; } = hispanicLatino;
    public string? RaceDescription { get; init; } = raceDescription;
    public DateOnly? DateOfHire { get; init; } = dateOfHire;
    public DateOnly? DateOfTermination { get; init; } = dateOfTermination;
    public string? TerminationReason { get; init; } = terminationReason;
    public string? EmploymentStatus { get; init; } = employmentStatus;
    public string? Department { get; init; } = department;
    public string? ManagerName { get; init; } = managerName;
    public int? ManagerId { get; init; } = managerId;
    public string? RecruitmentSource { get; init; } = recruitmentSource;
    public string? PerformanceScore { get; init; } = performanceScore;
    public double? EngagementSurvey { get; init; } = engagementSurvey;
    public int? EmpSatisfaction { get; init; } = empSatisfaction;
    public int? SpecialProjectsCount { get; init; } = specialProjectsCount;
    public DateOnly? LastPerformanceReviewDate { get; init; } = lastPerformanceReviewDate;
    public int? DaysLateLast30 { get; init; } = daysLateLast30;
    public int? Absences { get; init; } = absences;
}