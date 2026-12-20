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

// Q02 — Method Syntax
var cs101FirstModule = db.CourseModuleList
    .Where(module => module.Course != null && module.Course.Code == "CS101")
    .OrderBy(module => module.SortOrder)
    .FirstOrDefault();

var q02Method = db.LessonList
    .Where(lesson => cs101FirstModule != null && lesson.ModuleId == cs101FirstModule.Id)
    .OrderBy(lesson => lesson.SortOrder)
    .Select(lesson => new
    {
        lesson.SortOrder,
        CourseCode = lesson.Module.Course.Code,
        ModuleOrder = lesson.Module.SortOrder,
        ModuleTitle = lesson.Module.Title,
        LessonTitle = lesson.Title,
        Minutes = (int)(lesson.EstimatedMinutes ?? 0)
    })
    .ToList();

var q02TotalMethod = q02Method.Sum(lesson => lesson.Minutes);

Console.WriteLine("--- Q02 (Method Syntax) ---");
foreach (var lesson in q02Method)
    Console.WriteLine($"{lesson.SortOrder}. {lesson.CourseCode} M{lesson.ModuleOrder}L{lesson.SortOrder}: {lesson.ModuleTitle} ({lesson.Minutes} min)");
Console.WriteLine($"Total: {q02TotalMethod} min");

// Q02 — Query Syntax
var q02Query = (
    from lesson in db.LessonList
    where cs101FirstModule != null && lesson.ModuleId == cs101FirstModule.Id
    orderby lesson.SortOrder ascending
    select new
    {
        lesson.SortOrder,
        CourseCode = lesson.Module.Course.Code,
        ModuleOrder = lesson.Module.SortOrder,
        ModuleTitle = lesson.Module.Title,
        LessonTitle = lesson.Title,
        Minutes = (int)(lesson.EstimatedMinutes ?? 0)
    }
).ToList();

var q02TotalQuery = q02Query.Sum(lesson => lesson.Minutes);

Console.WriteLine("--- Q02 (Query Syntax) ---");
foreach (var lesson in q02Query)
    Console.WriteLine($"{lesson.SortOrder}. {lesson.CourseCode} M{lesson.ModuleOrder}L{lesson.SortOrder}: {lesson.ModuleTitle} ({lesson.Minutes} min)");
Console.WriteLine($"Total: {q02TotalQuery} min");

// Q03 — Method Syntax
var q03 = db.SectionList
    .Where(section => section.Term != null && section.Term.TermCode == "2026-SPRING")
    .Where(section => section.Enrollments.Count(enrollment => enrollment.WaitlistPosition == null) == 0)
    .OrderBy(section => section.SectionCode)
    .Select(section => new
    {
        section.SectionCode,
        CourseTitle = section.Course.Title,
        section.Capacity
    })
    .ToList();
Console.WriteLine("--- Q03 (Method Syntax) ---");

foreach (var row in q03)
    Console.WriteLine($"{row.SectionCode} {row.CourseTitle} (capacity {row.Capacity})");

// Q04 — Method Syntax
var q04 = db.InstructorList
    .Where(instructor => instructor.Department != null && instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5)
    .Select(instructor => new
    {
        HireDateText = instructor.HireDate.ToString("yyyy-MM-dd"),
        FullName = $"{instructor.User.FirstName} {instructor.User.LastName}",
        Title = instructor.AcademicTitle ?? ""
    })
    .ToList();
Console.WriteLine("--- Q04 (Method Syntax) ---");

foreach (var row in q04)
    Console.WriteLine($"{row.HireDateText} {row.FullName}, {row.Title}");


// Q05 — Method Syntax
var dayOrder = new Dictionary<char, int>
{
    ['S'] = 1, // Sunday
    ['M'] = 2, // Monday
    ['T'] = 3, // Tuesday
    ['W'] = 4, // Wednesday
    ['R'] = 5, // Thursday
    ['F'] = 6  // Friday
};

var q05 = db.EnrollmentList
    .Where(enrollment => enrollment.Student != null && enrollment.Student.StudentNumber == "S202500108")
    .Where(enrollment => enrollment.Section != null && enrollment.Section.Term.TermCode == "2026-SPRING")
    .Where(enrollment => enrollment.WaitlistPosition == null)
    .SelectMany(enrollment => enrollment.Section.MeetingSlots
        .Select(slot => new
        {
            slot.DayCode,
            slot.StartTime,
            slot.EndTime,
            CourseCode = enrollment.Section.Course.Code,
            CourseTitle = enrollment.Section.Course.Title,
            Room = enrollment.Section.Location ?? ""
        }))
    .OrderBy(item => dayOrder.TryGetValue(item.DayCode, out var order) ? order : 99)
    .ThenBy(item => item.StartTime)
    .ToList();
Console.WriteLine("--- Q05 (Method Syntax) ---");

foreach (var row in q05)
    Console.WriteLine($"{row.DayCode} {row.StartTime:HH:mm}-{row.EndTime:HH:mm} {row.CourseCode} {row.CourseTitle} @ {row.Room}");

// Q06 — Method Syntax
var q06 = db.SectionList
    .Where(section => section.Term != null && section.Term.TermCode == "2026-SPRING")
    .Where(section => section.Instructors.Any(assignment =>
        assignment.Instructor != null && assignment.Instructor.EmployeeNumber == "EMP-2015-1000"))
    .Select(section => new
    {
        section.SectionCode,
        EnrolledCount = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.CountsTowardCapacity),
        section.Capacity,
        WaitlistCount = section.Enrollments.Count(enrollment => enrollment.WaitlistPosition != null)
    })
    .Select(item => new
    {
        item.SectionCode,
        item.EnrolledCount,
        item.Capacity,
        FillPercent = item.Capacity == 0 ? 0 : (int)Math.Round(item.EnrolledCount * 100.0 / item.Capacity),
        item.WaitlistCount
    })
    .OrderByDescending(item => item.FillPercent)
    .ThenByDescending(item => item.EnrolledCount)
    .ToList();
  Console.WriteLine("--- Q06 (Method Syntax) ---");
foreach (var row in q06)
    Console.WriteLine($"{row.SectionCode} {row.EnrolledCount}/{row.Capacity} ({row.FillPercent}%) waitlist {row.WaitlistCount}");
// Q07 — Method Syntax
var q07 = db.PaymentMethodList
    .Where(method => method.IsActive)
    .Select(method => new
    {
        MethodName = method.Name,
        Payments = db.PaymentList.Where(payment =>
            payment != null && payment.PaymentMethodId == method.Id)
    })
    .Select(group => new
    {
        group.MethodName,
        TotalCollected = group.Payments.Sum(payment => payment.Amount),
        LargestPayment = group.Payments.Any() ? group.Payments.Max(payment => payment.Amount) : 0m
    })
    .OrderByDescending(item => item.TotalCollected)
    .ToList();
Console.WriteLine("--- Q07 (Method Syntax) ---");
foreach (var row in q07)
    Console.WriteLine($"{row.MethodName} {row.TotalCollected:N0} EGP largest {row.LargestPayment:N0}");
// Q08 — Method Syntax
var busyInstructorIds = db.SectionInstructorList
    .Where(assignment => assignment.Section != null && assignment.Section.Term.TermCode == "2026-SPRING")
    .Select(assignment => assignment.InstructorId)
    .Distinct()
    .ToHashSet();

var q08 = db.InstructorList
    .Where(instructor => instructor.Department != null && instructor.User != null && !instructor.User.IsDeleted)
    .Where(instructor => !busyInstructorIds.Contains(instructor.Id))
    .OrderBy(instructor => instructor.Department.Code)
    .ThenBy(instructor => instructor.User.FirstName)
    .ThenBy(instructor => instructor.User.LastName)
    .Select(instructor => new
    {
        DeptCode = instructor.Department.Code,
        FullName = $"{instructor.User.FirstName} {instructor.User.LastName}",
        Title = instructor.AcademicTitle ?? ""
    })
    .ToList();
Console.WriteLine("--- Q08 (Method Syntax) ---");
foreach (var row in q08)
    Console.WriteLine($"{row.DeptCode} {row.FullName} ({row.Title})");

// Q09 — Method Syntax
var searchTerm = "data";

var mixedResults = db.CourseList
    .Where(course => 
        (course.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
         || course.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
    .Select(course => new { Kind = "Course", Label = $"{course.Code} {course.Title}" })
    .Concat(db.ProgramList
        .Where(program => 
            (program.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
             || program.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
        .Select(program => new { Kind = "Program", Label = $"{program.Code} {program.Name}" }))
    .Concat(db.DepartmentList
        .Where(dept => 
            (dept.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
             || dept.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
        .Select(dept => new { Kind = "Department", Label = $"{dept.Code} {dept.Name}" }))
    .ToList();

var q09Courses = mixedResults
    .Where(item => item.Kind == "Course")
    .Select(item => item.Label)
    .ToList();
Console.WriteLine("--- Q09 (Method Syntax) ---");
Console.WriteLine($"{mixedResults.Count} results; Courses tab:");
foreach (var label in q09Courses)
    Console.WriteLine(label);

// Q10 — Method Syntax
var q10 = db.SectionList
    .Where(section => section.Term != null && section.Term.TermCode == "2026-SPRING")
    .Select(section => new
    {
        section.SectionCode,
        section.Capacity,
        EnrolledCount = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.CountsTowardCapacity),
        NextWaitlisted = section.Enrollments
            .Where(enrollment => enrollment.WaitlistPosition != null && enrollment.Student != null)
            .OrderBy(enrollment => enrollment.WaitlistPosition)
            .FirstOrDefault()
    })
    .Where(item => item.EnrolledCount < item.Capacity && item.NextWaitlisted != null)
    .OrderBy(item => item.SectionCode)
    .ToList();
Console.WriteLine("--- Q10 (Method Syntax) ---");
foreach (var row in q10)
    Console.WriteLine($"{row.SectionCode}: promote {row.NextWaitlisted!.Student.StudentNumber} (waitlist #{row.NextWaitlisted.WaitlistPosition})");

// Q11 — Method Syntax
var q11 = db.EnrollmentList
    .Where(enrollment => enrollment.Section != null && enrollment.Section.SectionCode == "CS101-T6-S1")
    .Where(enrollment => enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.CountsTowardCapacity)
    .Where(enrollment => enrollment.Student != null && enrollment.Student.User != null)
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip(10)
    .Take(10)
    .Select(enrollment => $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}")
    .ToList();

Console.WriteLine("--- Q11 (Method Syntax) ---");
Console.WriteLine(string.Join(" | ", q11));

// Q12 — Method Syntax
var q12Invoice = db.InvoiceList
    .FirstOrDefault(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

if (q12Invoice != null)
{
    var q12Lines = q12Invoice.Items
        .Select(item => new
        {
            item.Description,
            Amount = item.LineAmount ?? (item.Quantity * item.UnitPrice)
        })
        .ToList();

    var q12Paid = q12Invoice.Payments.Count > 0
        ? q12Invoice.Payments.Sum(payment => payment.Amount)
        : q12Invoice.PaidAmount;

    var q12Remaining = q12Invoice.TotalAmount - q12Paid;

    Console.WriteLine("--- Q12 (Method Syntax) ---");
    foreach (var item in q12Lines)
        Console.WriteLine($"{item.Description} ({item.Amount:0.##})");
    Console.WriteLine($"Total {q12Invoice.TotalAmount:0.##} Paid {q12Paid:0.0} Remaining {q12Remaining:0.0}");
}
// Q13 — Method Syntax
var q13Batches = db.InvoiceList
    .Where(invoice => invoice.Student != null && invoice.Student.User != null)
    .Where(invoice => !string.IsNullOrWhiteSpace(invoice.Student.User.Email))
    .Where(invoice =>
    {
        var paid = invoice.Payments.Count > 0
            ? invoice.Payments.Sum(payment => payment.Amount)
            : invoice.PaidAmount;
        return invoice.TotalAmount > paid;
    })
    .Select(invoice => invoice.Student.User.Email!)
    .Distinct()
    .OrderBy(email => email)
    .Chunk(100)
    .ToList();

Console.WriteLine("--- Q13 (Method Syntax) ---");
for (var index = 0; index < q13Batches.Count; index++)
{
    var batch = q13Batches[index];
    Console.WriteLine($"Batch of ({batch.Length}): {string.Join(", ", batch.Take(3))}");
}

// Q14 — Method Syntax
var targetStudent = db.StudentList
    .FirstOrDefault(student => student.StudentNumber == "S202400059");

var activeMembership = targetStudent == null
    ? null
    : db.ProgramMembershipList
        .Where(membership => membership.StudentId == targetStudent.Id && !membership.IsDeleted)
        .OrderByDescending(membership => membership.IsActive)
        .ThenByDescending(membership => membership.JoinedAtUtc)
        .FirstOrDefault();


var passedGrades = targetStudent?.Enrollments
    .Where(enrollment => enrollment.Section != null && enrollment.FinalScore >= 60m)
    .GroupBy(enrollment => enrollment.Section.CourseId)
    .ToDictionary(group => group.Key, group => group.Max(enrollment => enrollment.FinalScore!.Value))
    ?? [];

var eligibleCourses = (activeMembership?.Program?.ProgramCourses ?? [])
    .Where(programCourse => programCourse.Course != null && !passedGrades.ContainsKey(programCourse.CourseId))
    .Where(programCourse => db.CoursePrerequisiteList
        .Where(prereq => prereq.CourseId == programCourse.CourseId)
        .All(prereq => passedGrades.GetValueOrDefault(prereq.PrerequisiteCourseId) >= prereq.MinimumGradePercent))
    .Select(programCourse => programCourse.Course.Code)
    .Distinct()
    .OrderBy(code => code)
    .ToList();

Console.WriteLine("--- Q14 (Method Syntax) ---");
Console.WriteLine($"{activeMembership?.Program?.Code ?? "UNKNOWN"}, passed {passedGrades.Count} courses -> {string.Join(", ", eligibleCourses)}");
// Q15 — Method Syntax
var q15 = db.EnrollmentList
    .Where(enrollment => enrollment.Student != null && enrollment.Student.CurrentGpa < 2.0m)
    .Where(enrollment => enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .Where(enrollment => enrollment.Section != null
        && enrollment.Section.Term != null
        && enrollment.Section.Term.TermCode == "2026-SPRING"
        && enrollment.Section.Course != null)
    .Where(enrollment => enrollment.AttendanceRecords.Any(record =>
        record.AttendanceStatus != null && record.AttendanceStatus.Code == "ABSENT"))
    .Select(enrollment => new
    {
        enrollment.Student.StudentNumber,
        Gpa = enrollment.Student.CurrentGpa,
        CourseCode = enrollment.Section.Course.Code
    })
    .Distinct()
    .OrderBy(item => item.Gpa)
    .ThenBy(item => item.StudentNumber)
    .ThenBy(item => item.CourseCode)
    .ToList();

Console.WriteLine("--- Q15 (Method Syntax) ---");
foreach (var row in q15)
    Console.WriteLine($"{row.StudentNumber} {row.Gpa:0.00} {row.CourseCode}");

// Q16 — Method Syntax 
var q16 = db.EnrollmentList
    .Where(enrollment => enrollment.Section != null
        && enrollment.Section.Term != null
        && enrollment.Section.Term.TermCode == "2025-SPRING"
        && enrollment.Section.Course != null
        && enrollment.Student != null)
    .Where(enrollment => enrollment.AttendanceRecords.Count > 0
        && enrollment.AttendanceRecords.All(record =>
            record.MinutesLate == 0
            && record.AttendanceStatus != null
            && record.AttendanceStatus.CountsAsPresent
            && record.AttendanceStatus.Code != "LATE"))
    .Select(enrollment => new
    {
        enrollment.Student.StudentNumber,
        CourseCode = enrollment.Section.Course.Code,
        Sessions = enrollment.AttendanceRecords.Count
    })
    .OrderBy(item => item.StudentNumber)
    .ThenBy(item => item.CourseCode)
    .ToList();

Console.WriteLine("--- Q16 (Method Syntax) ---");
foreach (var row in q16)
    Console.WriteLine($"{row.StudentNumber} {row.CourseCode} ({row.Sessions} sessions)");
// Q17 — Method Syntax 
var enrolledStudentIds = db.EnrollmentList
    .Where(enrollment => enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .Select(enrollment => enrollment.StudentId)
    .ToHashSet();

var q17 = db.StudentList
    .Where(student => student.CurrentGpa.HasValue && student.CurrentGpa.Value < 2.0m)
    .Where(student => enrolledStudentIds.Contains(student.Id))
    .Select(student => new
    {
        student.StudentNumber,
        Gpa = student.CurrentGpa!.Value,
        Owes = db.InvoiceList
            .Where(invoice => invoice.StudentId == student.Id)
            .Sum(invoice => Math.Max(0m, invoice.TotalAmount - (invoice.Payments.Count > 0
                ? invoice.Payments.Sum(payment => payment.Amount)
                : invoice.PaidAmount)))
    })
    .Where(item => item.Owes > 0m)
    .OrderBy(item => item.Gpa)
    .ThenByDescending(item => item.Owes)
    .ThenBy(item => item.StudentNumber)
    .ToList();

Console.WriteLine("--- Q17 (Method Syntax) ---");
foreach (var row in q17)
    Console.WriteLine($"{row.StudentNumber} GPA {row.Gpa:0.00} owes {row.Owes:0.0}");

// Q18 — Method Syntax 
var q18 = db.EnrollmentList
    .Where(enrollment => enrollment.Section != null
        && enrollment.Section.Term != null
        && enrollment.Section.Term.TermCode == "2025-SPRING"
        && enrollment.Section.Course != null
        && enrollment.FinalScore.HasValue)
    .GroupBy(enrollment => enrollment.Section.Course.Code)
    .Select(group => new
    {
        CourseCode = group.Key,
        Avg = group.Average(enrollment => enrollment.FinalScore!.Value),
        Min = group.Min(enrollment => enrollment.FinalScore!.Value),
        Max = group.Max(enrollment => enrollment.FinalScore!.Value)
    })
    .OrderBy(item => item.Avg)
    .Take(5)
    .ToList();

Console.WriteLine("--- Q18 (Method Syntax) ---");
foreach (var row in q18)
    Console.WriteLine($"{row.CourseCode} avg {row.Avg:0.00} min {row.Min:0.00} max {row.Max:0.00}");

// Q19 — Method Syntax 
var transcriptRows = db.EnrollmentList
    .Where(enrollment => enrollment.Student != null
        && enrollment.Student.StudentNumber == "S202300178"
        && enrollment.Section != null
        && enrollment.Section.Term != null
        && enrollment.Section.Course != null
        && (enrollment.FinalScore.HasValue || !string.IsNullOrWhiteSpace(enrollment.FinalGrade)))
    .OrderBy(enrollment => enrollment.Section.Term.TermCode)
    .ThenBy(enrollment => enrollment.Section.Course.Code)
    .Select(enrollment => new
    {
        TermCode = enrollment.Section.Term.TermCode,
        CourseCode = enrollment.Section.Course.Code,
        Grade = enrollment.FinalGrade ?? "",
        Credits = enrollment.Section.Course.CreditHours,
        Passed = (enrollment.FinalScore.HasValue && enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)
            || (enrollment.FinalGrade != null && enrollment.FinalGrade != "F")
    })
    .ToList();

var earnedCredits = transcriptRows
    .Where(row => row.Passed)
    .Sum(row => row.Credits);

var lastTerm = transcriptRows
    .Select(row => row.TermCode)
    .LastOrDefault() ?? "NONE";

Console.WriteLine("--- Q19 (Method Syntax) ---");
foreach (var row in transcriptRows)
    Console.WriteLine($"{row.TermCode} {row.CourseCode} {row.Grade} {row.Credits:0.#}h");
Console.WriteLine($"Earned: {earnedCredits:0.#}h | Last term: {lastTerm}");

// Q20 — Method Syntax 
var q20 = db.SectionList
    .Where(section => section.Term != null
        && section.Term.TermCode == "2026-SPRING"
        && section.Course != null
        && section.Capacity > 0)
    .GroupBy(section => section.Course.Code)
    .Where(group => group.All(section =>
        section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.CountsTowardCapacity)
        >= section.Capacity * 0.8m)
        && group.Any(section =>
            section.Enrollments.Any(enrollment =>
                enrollment.EnrollmentStatus != null && enrollment.EnrollmentStatus.Code == "WAITLIST")))
    .Select(group => new
    {
        CourseCode = group.Key,
        SectionCount = group.Count()
    })
    .OrderBy(item => item.CourseCode)
    .ToList();

Console.WriteLine("--- Q20 (Method Syntax) ---");
foreach (var row in q20)
    Console.WriteLine($"{row.CourseCode}: {row.SectionCount} sections");
