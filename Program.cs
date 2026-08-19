using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

        string? region = null;

        string? upperRegion = region?.ToUpper();

        Console.WriteLine(
            $"Region (conditional): {upperRegion}");

        string displayRegion = region ?? "Unassigned";

        Console.WriteLine(
            $"Region (coalesced): {displayRegion}");

        region ??= "Addis Ababa";

        Console.WriteLine(
            $"Region (assigned): {region}");

        Console.WriteLine();

        // ===================================================
        // BASIC VARIABLES
        // ===================================================

        string studentName = "Abeba";
        string studentId = "STU-001";
        int enrollmentCount = 3;

        decimal grantAmount = 1999.99m;

        DateTime enrolledAt = DateTime.UtcNow;

        string? campusRegion = null;

        Console.WriteLine(
            $"Student: {studentName} ({studentId})");

        Console.WriteLine(
            $"Courses: {enrollmentCount}");

        Console.WriteLine(
            $"Grant: {grantAmount:F2}");

        Console.WriteLine(
            $"Enrolled: {enrolledAt:yyyy-MM-dd}");

        Console.WriteLine(
            $"Campus: {campusRegion ?? "Not assigned"}");

        Console.WriteLine();

        // ===================================================
        // DECIMAL EXAMPLE
        // ===================================================

        decimal grantPerStudent = 1999.99m;

        decimal totalAllocation =
            grantPerStudent * 100_000;

        Console.WriteLine(
            $"Total allocated: {totalAllocation}");

        Console.WriteLine();
        var fetched = await FetchStudentAsync("s1");

        Console.WriteLine(
            $"Fetched: {fetched.Name} ({fetched.GPA})");

        Console.WriteLine();

        // ===================================================
        // ENROLLMENT SERVICE TESTS
        // ===================================================

        var service = new EnrollmentService();

        // Test 1: Valid registration
        var validStudent = new Student
        {
            Id = "S1",
            Name = "Abeba",
            Age = 20,
            GPA = 3.8m
        };

        var validCourse = new Course
        {
            Code = "CS-401",
            Title = "Advanced C#",
            Capacity = 30
        };

        var result =
            service.ProcessRegistration(
                validStudent,
                validCourse);

        Console.WriteLine(
            $"Enrolled: {result.StudentId} in {result.CourseCode}");

        Console.WriteLine();

        // Test 2: Null student
        try
        {
            service.ProcessRegistration(
                null,
                validCourse);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine(
                $"Guard caught: {ex.ParamName}");
        }

        Console.WriteLine();

        // Test 3: Full course
        var fullCourse = new Course
        {
            Code = "CS-402",
            Title = "Full Course",
            Capacity = 1,
            EnrolledCount = 1
        };

        try
        {
            service.ProcessRegistration(
                validStudent,
                fullCourse);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(
                $"Business rule: {ex.Message}");
        }
    

        // ===================================================
        // RECORDS
        // ===================================================

        var enrollment = new EnrollmentRecord(
            "STU-001",
            "CS-401",
            DateTime.UtcNow
        );

        Console.WriteLine(enrollment);

        var corrected =
            enrollment with { CourseCode = "CS-402" };

        Console.WriteLine(corrected);

        var duplicate = new EnrollmentRecord(
            "STU-001",
            "CS-401",
            enrollment.EnrolledAt
        );

        Console.WriteLine(
            $"Same data? {enrollment == duplicate}");

        Console.WriteLine();

        List<Student> students =
        [
            new Student
            {
                Id = "S1",
                Name = "Abeba",
                Age = 22,
                GPA = 3.8m
            },

            new Student
            {
                Id = "S2",
                Name = "Kidane",
                Age = 21,
                GPA = 2.4m
            },

            new Student
            {
                Id = "S3",
                Name = "Dawit",
                Age = 20,
                GPA = 3.1m
            },

            new Student
            {
                Id = "S4",
                Name = "Sara",
                Age = 23,
                GPA = 3.9m
            },

            new Student
            {
                Id = "S5",
                Name = "Frehiwot",
                Age = 19,
                GPA = 2.0m
            },

            new Student
            {
                Id = "S6",
                Name = "Yonas",
                Age = 24,
                GPA = 3.5m
            },

            new Student
            {
                Id = "S7",
                Name = "Meron",
                Age = 22,
                GPA = 1.8m
            },

            new Student
            {
                Id = "S8",
                Name = "Tesfaye",
                Age = 21,
                GPA = 2.9m
            }
        ];

        // LINQ Query
        var leaderboard = students
            .Where(s => s.GPA >= 3.5m)
            .OrderByDescending(s => s.GPA)
            .Select(s => s.Name)
            .ToList();

        Console.WriteLine(
            $"Found {leaderboard.Count} Honors Students:");

        foreach (var name in leaderboard)
        {
            Console.WriteLine($"- {name}");
        }

        Console.WriteLine();

        
        var sw = Stopwatch.StartNew();

        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(300);
        }

        Console.WriteLine(
            $"Blocking sequential: {sw.ElapsedMilliseconds}ms");

        sw.Restart();

        for (int i = 0; i < 5; i++)
        {
            await Task.Delay(300);
        }

        Console.WriteLine(
            $"Async sequential: {sw.ElapsedMilliseconds}ms");

        sw.Restart();

        var tasks = Enumerable
            .Range(0, 5)
            .Select(_ => Task.Delay(300));

        await Task.WhenAll(tasks);

        Console.WriteLine(
            $"Async parallel: {sw.ElapsedMilliseconds}ms");

        Console.WriteLine();

        // ===================================================
        // ASYNC FETCH METHOD
        // ===================================================

        async Task<Student> FetchStudentAsync(string id)
        {
            Console.WriteLine($"Fetching {id}...");

            await Task.Delay(300);

            return new Student
            {
                Id = id,
                Name = $"Student-{id}",
                Age = 20,

                GPA = id switch
                {
                    "s1" => 3.8m,
                    "s2" => 2.4m,
                    "s3" => 3.5m,
                    "s4" => 1.9m,
                    "s5" => 3.2m,
                    _ => 2.5m
                }
            };
        }

        
public record EnrollmentRecord(
    string StudentId,
    string CourseCode,
    DateTime EnrolledAt
);