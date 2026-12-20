using LmsLinq;
using LmsLinq.Data;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);
var today = new DateTime(2026, 3, 15);
var cutoffDate = today.AddDays(-30);
//db.PrintCounts();
//Console.WriteLine();

//// Verify the seed supports the common LINQ operators used in quizzes.
//LinqOperatorSmoke.Run(db);
//Console.WriteLine();

//// ---------------------------------------------------------------------------
//// Sample LINQ queries — edit / add your own using db.StudentList, db.AssessmentsList, ...
//// ---------------------------------------------------------------------------

//// 1) Students with GPA >= 3.5 — via navigation (no join)
//var topStudents =
//    from s in db.StudentList
//    where s.CurrentGpa >= 3.5m
//    orderby s.CurrentGpa descending
//    select new { s.StudentNumber, s.User.FirstName, s.User.LastName, s.CurrentGpa };

//Console.WriteLine("Top students (GPA >= 3.5): " + topStudents.Count());
//foreach (var row in topStudents.Take(5))
//    Console.WriteLine($"  {row.StudentNumber} {row.FirstName} {row.LastName} GPA={row.CurrentGpa}");

//// 2) Sections with zero enrollments — collection navigation
//var emptySections =
//    db.SectionList.Where(s => s.Enrollments.Count == 0).Select(s => s.SectionCode);

//Console.WriteLine("\nEmpty sections: " + emptySections.Count());

//// 3) SelectMany via navigation: student -> enrollments
//var multiEnrolled =
//    db.StudentList
//        .Select(s => new { s.StudentNumber, Enrollments = s.Enrollments.Count })
//        .Where(x => x.Enrollments >= 5)
//        .OrderByDescending(x => x.Enrollments);

//Console.WriteLine("Students with 5+ enrollments: " + multiEnrolled.Count());

//// 3b) Deep navigation: enrollment -> section -> course -> department
//var deep =
//    db.EnrollmentList
//        .Where(e => e.FinalScore >= 90)
//        .Select(e => new
//        {
//            e.Student.StudentNumber,
//            Course = e.Section.Course.Code,
//            Dept = e.Section.Course.Department.Name,
//            e.FinalScore
//        })
//        .Take(5);
//Console.WriteLine("High scores via navigations: " + deep.Count());

//// 4) Set ops on last names
//var lastNames = db.UserList.Select(u => u.LastName);
//Console.WriteLine($"Distinct last names: {lastNames.Distinct().Count()} / {lastNames.Count()}");

//// 5) Aggregates on finance
//Console.WriteLine(
//    $"Invoices sum={db.InvoiceList.Sum(i => i.TotalAmount):0} avg={db.InvoiceList.Average(i => i.TotalAmount):0.00}");

//Console.WriteLine("\nDone. All *List surfaces are ready for LINQ operator quizzes.");


// Q01 — Method Syntax
var q01Method = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025)
    .Where(student => student.User != null && !student.User.IsDeleted)
    .Where(student => student.User!.LastLoginAtUtc == null || student.User.LastLoginAtUtc <= cutoffDate)
    .OrderBy(student => student.User!.LastLoginAtUtc ?? DateTime.MinValue)
    .Select(student => new
    {
        student.StudentNumber,
        FullName = $"{student.User!.FirstName} {student.User.LastName}",
        LastLoginText = student.User.LastLoginAtUtc == null
            ? "never"
            : student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd")
    })
    .ToList();

foreach (var row in q01Method)
    Console.WriteLine($"{row.StudentNumber} {row.FullName} last login: {row.LastLoginText}");

// Q01 — Query Syntax
var q01Query = (
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025
    where student.User != null && !student.User.IsDeleted
    where student.User!.LastLoginAtUtc == null || student.User.LastLoginAtUtc <= cutoffDate
    orderby student.User!.LastLoginAtUtc ?? DateTime.MinValue ascending
    select new
    {
        student.StudentNumber,
        FullName = $"{student.User!.FirstName} {student.User.LastName}",
        LastLoginText = student.User.LastLoginAtUtc == null
            ? "never"
            : student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd")
    }
).ToList();

Console.WriteLine("--- Q01 (Query Syntax) ---");
foreach (var row in q01Query)
    Console.WriteLine($"{row.StudentNumber} {row.FullName} last login: {row.LastLoginText}");
Console.WriteLine($"Q01 match: {q01Method.SequenceEqual(q01Query)}");

