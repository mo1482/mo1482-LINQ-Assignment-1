using System.Globalization;
using LmsLinq.Data;
using LmsLinq.Models;

// LINQ Assignment — Simulation Academy .NET Diploma / Cycle 1
// All queries use the original LMS model and deterministic seed supplied by the class repo.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var db = LmsDb.CreateSeeded(seed: 42);
var today = new DateTime(2026, 3, 15);

// Q01 — Students admitted in 2025 who have not logged in for 30 days, or never logged in.
PrintHeader("Q01 — Inactive students admitted in 2025 (method syntax)");
var inactiveStudentsMethod = db.StudentList
    .Where(studentProfile => studentProfile.AdmissionDate.Year == 2025)
    .Where(studentProfile => studentProfile.User.LastLoginAtUtc == null
        || studentProfile.User.LastLoginAtUtc.Value <= today.AddDays(-30))
    .OrderBy(studentProfile => studentProfile.User.LastLoginAtUtc ?? DateTime.MinValue);

foreach (var studentProfile in inactiveStudentsMethod)
{
    var lastLogin = studentProfile.User.LastLoginAtUtc?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "never";
    Console.WriteLine($"{studentProfile.StudentNumber}  {studentProfile.User.FirstName} {studentProfile.User.LastName}  last login: {lastLogin}");
}

PrintHeader("Q01 — Inactive students admitted in 2025 (query syntax)");
var inactiveStudentsQuery =
    from studentProfile in db.StudentList
    where studentProfile.AdmissionDate.Year == 2025
       && (studentProfile.User.LastLoginAtUtc == null
           || studentProfile.User.LastLoginAtUtc.Value <= today.AddDays(-30))
    orderby studentProfile.User.LastLoginAtUtc ?? DateTime.MinValue
    select studentProfile;

foreach (var studentProfile in inactiveStudentsQuery)
{
    var lastLogin = studentProfile.User.LastLoginAtUtc?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "never";
    Console.WriteLine($"{studentProfile.StudentNumber}  {studentProfile.User.FirstName} {studentProfile.User.LastName}  last login: {lastLogin}");
}

// Q02 — Lesson plan for the first module of CS101, shown in both syntaxes.
var cs101FirstModule = db.CourseModuleList
    .Where(courseModule => courseModule.Course.Code == "CS101" && courseModule.SortOrder == 1)
    .FirstOrDefault();

PrintHeader("Q02 — CS101 first module lesson plan (method syntax)");
if (cs101FirstModule is null)
{
    Console.WriteLine("CS101 first module was not found.");
}
else
{
    var cs101LessonsMethod = db.LessonList
        .Where(lesson => lesson.ModuleId == cs101FirstModule.Id)
        .OrderBy(lesson => lesson.SortOrder)
        .Select(lesson => new
        {
            lesson.SortOrder,
            lesson.Title,
            Minutes = lesson.EstimatedMinutes ?? 0
        });

    foreach (var lesson in cs101LessonsMethod)
        Console.WriteLine($"{lesson.SortOrder}. {lesson.Title} ({lesson.Minutes} min)");

    var moduleMinutesMethod = db.LessonList
        .Where(lesson => lesson.ModuleId == cs101FirstModule.Id)
        .Sum(lesson => (int)(lesson.EstimatedMinutes ?? 0));
    Console.WriteLine($"Total module time: {moduleMinutesMethod} min");
}

PrintHeader("Q02 — CS101 first module lesson plan (query syntax)");
if (cs101FirstModule is null)
{
    Console.WriteLine("CS101 first module was not found.");
}
else
{
    var cs101LessonsQuery =
        from lesson in db.LessonList
        where lesson.ModuleId == cs101FirstModule.Id
        orderby lesson.SortOrder
        select new
        {
            lesson.SortOrder,
            lesson.Title,
            Minutes = lesson.EstimatedMinutes ?? 0
        };

    foreach (var lesson in cs101LessonsQuery)
        Console.WriteLine($"{lesson.SortOrder}. {lesson.Title} ({lesson.Minutes} min)");

    var moduleMinutesQuery =
        (from lesson in db.LessonList
         where lesson.ModuleId == cs101FirstModule.Id
         select (int)(lesson.EstimatedMinutes ?? 0)).Sum();
    Console.WriteLine($"Total module time: {moduleMinutesQuery} min");
}

// Q03 — Sections in 2026-SPRING with no students.
PrintHeader("Q03 — Empty sections in 2026-SPRING");
var emptySpringSections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING" && !section.Enrollments.Any());

foreach (var section in emptySpringSections)
    Console.WriteLine($"{section.SectionCode}  {section.Course.Title}  (capacity {section.Capacity})");

// Q04 — Five most senior instructors in the Software Engineering department.
PrintHeader("Q04 — Five most senior SE instructors");
var seniorSeInstructors = db.InstructorList
    .Where(instructorProfile => instructorProfile.Department.Code == "SE")
    .OrderBy(instructorProfile => instructorProfile.HireDate)
    .Take(5);

foreach (var instructorProfile in seniorSeInstructors)
    Console.WriteLine($"{instructorProfile.HireDate:yyyy-MM-dd}  {instructorProfile.User.FirstName} {instructorProfile.User.LastName}, {instructorProfile.AcademicTitle}");

// Q05 — Enrolled-only timetable for student S202500108, Sunday through Friday, then start time.
PrintHeader("Q05 — Student S202500108 weekly timetable");
var timetableStudent = db.StudentList.FirstOrDefault(studentProfile => studentProfile.StudentNumber == "S202500108");
if (timetableStudent is null)
{
    Console.WriteLine("Student S202500108 was not found.");
}
else
{
    var studentTimetable = timetableStudent.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatusId == 1 && enrollment.Section.Term.TermCode == "2026-SPRING")
        .SelectMany(enrollment => enrollment.Section.MeetingSlots.Select(meetingSlot => new
        {
            meetingSlot.DayCode,
            meetingSlot.StartTime,
            meetingSlot.EndTime,
            CourseCode = enrollment.Section.Course.Code,
            CourseTitle = enrollment.Section.Course.Title,
            Room = enrollment.Section.Location ?? "TBD"
        }))
        .OrderBy(classItem => GetDayOrder(classItem.DayCode))
        .ThenBy(classItem => classItem.StartTime);

    foreach (var classItem in studentTimetable)
        Console.WriteLine($"{classItem.DayCode} {classItem.StartTime:HH:mm}-{classItem.EndTime:HH:mm}  {classItem.CourseCode} {classItem.CourseTitle}  @ {classItem.Room}");
}

// Q06 — Instructor dashboard: current sections, enrolled/capacity, fill percentage and waitlist.
PrintHeader("Q06 — Instructor EMP-2015-1000 section dashboard");
var todayDate = DateOnly.FromDateTime(today);
var dashboardInstructor = db.InstructorList.FirstOrDefault(instructorProfile => instructorProfile.EmployeeNumber == "EMP-2015-1000");
if (dashboardInstructor is null)
{
    Console.WriteLine("Instructor EMP-2015-1000 was not found.");
}
else
{
    var instructorSections = dashboardInstructor.SectionAssignments
        .Where(assignment => assignment.Section.Term.TermCode == "2026-SPRING"
            && assignment.Section.Term.StartDate <= todayDate
            && assignment.Section.Term.EndDate >= todayDate)
        .Select(assignment => assignment.Section)
        .Select(section => new
        {
            Section = section,
            EnrolledCount = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1),
            WaitlistCount = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 4),
            FillPercent = section.Capacity == 0
                ? 0m
                : section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) * 100m / section.Capacity
        })
        .OrderByDescending(sectionSummary => sectionSummary.FillPercent);

    foreach (var sectionSummary in instructorSections)
    {
        var roundedFillPercent = Math.Round(sectionSummary.FillPercent, MidpointRounding.AwayFromZero);
        Console.WriteLine($"{sectionSummary.Section.SectionCode}  {sectionSummary.EnrolledCount}/{sectionSummary.Section.Capacity} ({roundedFillPercent:0}%)  waitlist {sectionSummary.WaitlistCount}");
    }
}

// Q07 — Total collected and largest successful payment per method; empty methods return zero.
PrintHeader("Q07 — Collections by payment method");
var paymentMethodSummaries = db.PaymentMethodList
    .Select(paymentMethod => new
    {
        PaymentMethod = paymentMethod,
        TotalCollected = paymentMethod.Payments
            .Where(payment => payment.Status == 2)
            .Sum(payment => payment.Amount),
        LargestPayment = paymentMethod.Payments.Any(payment => payment.Status == 2)
            ? paymentMethod.Payments.Where(payment => payment.Status == 2).Max(payment => payment.Amount)
            : 0m
    })
    .OrderByDescending(methodSummary => methodSummary.TotalCollected);

foreach (var methodSummary in paymentMethodSummaries)
    Console.WriteLine($"{methodSummary.PaymentMethod.Name,-42} {methodSummary.TotalCollected,12:N0} EGP  largest {methodSummary.LargestPayment:N0}");

// Q08 — Instructors who have no section assignment in the current term.
PrintHeader("Q08 — Instructors with no section in 2026-SPRING");
var instructorsWithoutSpringSection = db.InstructorList
    .Where(instructorProfile => !instructorProfile.SectionAssignments
        .Any(assignment => assignment.Section.Term.TermCode == "2026-SPRING"));

foreach (var instructorProfile in instructorsWithoutSpringSection)
    Console.WriteLine($"{instructorProfile.Department.Code}  {instructorProfile.User.FirstName} {instructorProfile.User.LastName} ({instructorProfile.AcademicTitle})");

// Q09 — Simulate the global search results, then display only the Courses tab.
PrintHeader("Q09 — Global search for 'data' (Courses tab)");
const string searchTerm = "data";
var mixedSearchResults = db.CourseList
    .Where(course => course.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
        || course.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
    .Select(course => new
    {
        Category = "Course",
        Code = course.Code,
        Name = course.Title
    })
    .Concat(db.ProgramList
        .Where(program => program.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            || program.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
        .Select(program => new
        {
            Category = "Program",
            Code = program.Code,
            Name = program.Name
        }))
    .Concat(db.DepartmentList
        .Where(department => department.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            || department.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
        .Select(department => new
        {
            Category = "Department",
            Code = department.Code,
            Name = department.Name
        }))
    .ToList();

var courseSearchResults = mixedSearchResults.Where(searchResult => searchResult.Category == "Course");
Console.WriteLine($"{mixedSearchResults.Count} results; Courses tab:");
foreach (var searchResult in courseSearchResults)
    Console.WriteLine($"{searchResult.Code} {searchResult.Name}");

// Q10 — For each 2026-SPRING section with free seats, find the first waitlisted student.
PrintHeader("Q10 — Next student to promote from each waitlist");
var sectionsWithPromotionCandidate = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .Where(section => section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) < section.Capacity)
    .Where(section => section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4))
    .Select(section => new
    {
        Section = section,
        NextStudent = section.Enrollments
            .Where(enrollment => enrollment.EnrollmentStatusId == 4)
            .OrderBy(enrollment => enrollment.WaitlistPosition ?? int.MaxValue)
            .FirstOrDefault()
    })
    .Where(sectionSummary => sectionSummary.NextStudent != null);

foreach (var sectionSummary in sectionsWithPromotionCandidate)
{
    var nextStudent = sectionSummary.NextStudent!;
    Console.WriteLine($"{sectionSummary.Section.SectionCode}: promote {nextStudent.Student.StudentNumber} (waitlist #{nextStudent.WaitlistPosition})");
}

// Q11 — Page 2 of the enrolled roster for CS101-T6-S1, ten students per page.
PrintHeader("Q11 — CS101-T6-S1 roster, page 2");
var rosterPageTwo = db.SectionList
    .Where(section => section.SectionCode == "CS101-T6-S1")
    .SelectMany(section => section.Enrollments)
    .Where(enrollment => enrollment.EnrollmentStatusId == 1)
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip(10)
    .Take(10);

foreach (var enrollment in rosterPageTwo)
    Console.WriteLine($"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}");

// Q12 — Invoice lines, paid amount and remaining balance.
PrintHeader("Q12 — Invoice INV-2026-SPRING-S202100014");
var requestedInvoice = db.InvoiceList
    .FirstOrDefault(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

if (requestedInvoice is null)
{
    Console.WriteLine("Invoice INV-2026-SPRING-S202100014 was not found.");
}
else
{
    foreach (var invoiceItem in requestedInvoice.Items.OrderBy(invoiceItem => invoiceItem.Id))
        Console.WriteLine($"{invoiceItem.Description,-42} {invoiceItem.LineAmount ?? invoiceItem.UnitPrice * invoiceItem.Quantity,8:N0}");

    var invoiceTotal = requestedInvoice.Items.Sum(invoiceItem => invoiceItem.LineAmount ?? invoiceItem.UnitPrice * invoiceItem.Quantity);
    var paidAmount = requestedInvoice.Payments
        .Where(payment => payment.Status == 2)
        .Sum(payment => payment.Amount);
    var remainingAmount = invoiceTotal - paidAmount;
    Console.WriteLine($"Total {invoiceTotal:N0}  Paid {paidAmount:N1}  Remaining {remainingAmount:N1}");
}

// Q13 — Distinct students with at least one unpaid invoice, sent in batches of 100.
PrintHeader("Q13 — Students with unpaid invoices (batches of 100)");
var unpaidStudentEmails = db.InvoiceList
    .Where(invoice => invoice.TotalAmount > invoice.PaidAmount)
    .Select(invoice => invoice.Student.User.Email)
    .Distinct()
    .OrderBy(email => email)
    .ToList();

for (var startIndex = 0; startIndex < unpaidStudentEmails.Count; startIndex += 100)
{
    var currentBatch = unpaidStudentEmails.Skip(startIndex).Take(100).ToList();
    Console.WriteLine($"batch of {currentBatch.Count}: {currentBatch.First()} .. {currentBatch.Last()}");
}

// Q14 — Program courses not yet passed whose prerequisites have all been passed at the required score.
PrintHeader("Q14 — Courses available for registration for S202400059");
var advisorStudent = db.StudentList.FirstOrDefault(studentProfile => studentProfile.StudentNumber == "S202400059");
if (advisorStudent is null)
{
    Console.WriteLine("Student S202400059 was not found.");
}
else
{
    var advisorMembership = advisorStudent.Memberships.FirstOrDefault(membership => membership.IsActive)
        ?? advisorStudent.Memberships.FirstOrDefault();

    if (advisorMembership is null)
    {
        Console.WriteLine("The student has no program membership.");
    }
    else
    {
        var passedCourseIds = advisorStudent.Enrollments
            .Where(enrollment => enrollment.FinalScore.HasValue
                && enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)
            .Select(enrollment => enrollment.Section.CourseId)
            .Distinct()
            .ToList();

        var availableCourses = advisorMembership.Program.ProgramCourses
            .Select(programCourse => programCourse.Course)
            .Where(course => !passedCourseIds.Contains(course.Id))
            .Where(course => course.Prerequisites.All(prerequisite => advisorStudent.Enrollments.Any(enrollment =>
                enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId
                && enrollment.FinalScore.HasValue
                && enrollment.FinalScore.Value >= prerequisite.MinimumGradePercent)))
            .OrderBy(course => course.Code);

        Console.WriteLine($"{advisorMembership.Program.Code}, passed {passedCourseIds.Count} courses");
        foreach (var course in availableCourses)
            Console.WriteLine(course.Code);
    }
}

// Q15 — Probation students enrolled this term who already have an absence in that course.
PrintHeader("Q15 — Probation students with an absence in 2026-SPRING");
var probationAbsences = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
        && enrollment.EnrollmentStatusId == 1
        && enrollment.Student.CurrentGpa.HasValue
        && enrollment.Student.CurrentGpa.Value < 2.0m)
    .Where(enrollment => enrollment.AttendanceRecords.Any(attendanceRecord => attendanceRecord.AttendanceStatusId == 2))
    .Select(enrollment => new
    {
        StudentNumber = enrollment.Student.StudentNumber,
        Gpa = enrollment.Student.CurrentGpa!.Value,
        CourseCode = enrollment.Section.Course.Code
    })
    .OrderBy(studentCourse => studentCourse.Gpa)
    .ThenBy(studentCourse => studentCourse.StudentNumber)
    .ThenBy(studentCourse => studentCourse.CourseCode);

foreach (var studentCourse in probationAbsences)
    Console.WriteLine($"{studentCourse.StudentNumber}  {studentCourse.Gpa:F2}  {studentCourse.CourseCode}");

// Q16 — Perfect attendance in 2025-SPRING: every session attended, and no late records.
PrintHeader("Q16 — Perfect attendance award for 2025-SPRING");
var perfectAttendance = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
        && enrollment.EnrollmentStatusId == 1)
    .Where(enrollment => enrollment.Section.AttendanceSessions.Count > 0
        && enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count
        && enrollment.AttendanceRecords.All(attendanceRecord =>
            attendanceRecord.AttendanceStatus.CountsAsPresent && attendanceRecord.AttendanceStatusId != 3));

foreach (var enrollment in perfectAttendance)
    Console.WriteLine($"{enrollment.Student.StudentNumber}  {enrollment.Section.Course.Code}  ({enrollment.AttendanceRecords.Count} sessions)");

// Q17 — Students at risk: GPA below 2, currently enrolled, and outstanding debt across their invoices.
PrintHeader("Q17 — Students at risk this term");
var studentsAtRisk = db.StudentList
    .Where(studentProfile => studentProfile.CurrentGpa.HasValue && studentProfile.CurrentGpa.Value < 2.0m)
    .Where(studentProfile => studentProfile.Enrollments.Any(enrollment =>
        enrollment.Section.Term.TermCode == "2026-SPRING" && enrollment.EnrollmentStatusId == 1))
    .Select(studentProfile => new
    {
        Student = studentProfile,
        OutstandingDebt = studentProfile.Invoices.Sum(invoice => Math.Max(0m, invoice.TotalAmount - invoice.PaidAmount))
    })
    .Where(studentSummary => studentSummary.OutstandingDebt > 0m)
    .OrderBy(studentSummary => studentSummary.Student.CurrentGpa)
    .ThenByDescending(studentSummary => studentSummary.OutstandingDebt);

foreach (var studentSummary in studentsAtRisk)
    Console.WriteLine($"{studentSummary.Student.StudentNumber}  GPA {studentSummary.Student.CurrentGpa:F2}  owes {studentSummary.OutstandingDebt:N1}");

// Q18 — Five hardest 2025-SPRING courses by average final score, with min and max.
PrintHeader("Q18 — Five hardest courses in 2025-SPRING");
var hardestCourses = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING" && enrollment.FinalScore.HasValue)
    .GroupBy(enrollment => enrollment.Section.Course.Code)
    .Select(courseGroup => new
    {
        CourseCode = courseGroup.Key,
        AverageScore = courseGroup.Average(enrollment => enrollment.FinalScore!.Value),
        MinimumScore = courseGroup.Min(enrollment => enrollment.FinalScore!.Value),
        MaximumScore = courseGroup.Max(enrollment => enrollment.FinalScore!.Value)
    })
    .OrderBy(courseSummary => courseSummary.AverageScore)
    .Take(5);

foreach (var courseSummary in hardestCourses)
    Console.WriteLine($"{courseSummary.CourseCode}  avg {courseSummary.AverageScore:F2}  min {courseSummary.MinimumScore:F2}  max {courseSummary.MaximumScore:F2}");

// Q19 — Student transcript, credits earned for passed courses only, and last studied term.
PrintHeader("Q19 — Transcript for S202300178");
var transcriptEnrollments = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202300178" && enrollment.FinalGrade != null)
    .OrderBy(enrollment => enrollment.Section.Term.StartDate)
    .ThenBy(enrollment => enrollment.Section.Course.Code);

foreach (var enrollment in transcriptEnrollments)
{
    var passed = enrollment.FinalScore.HasValue
        && enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore;
    var earnedCredits = passed ? enrollment.Section.Course.CreditHours : 0m;
    Console.WriteLine($"{enrollment.Section.Term.TermCode,-14} {enrollment.Section.Course.Code,-8} {enrollment.FinalGrade,-3} {earnedCredits:0}h");
}

var transcriptCreditsEarned = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202300178"
        && enrollment.FinalGrade != null
        && enrollment.FinalScore.HasValue
        && enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)
    .Sum(enrollment => enrollment.Section.Course.CreditHours);
var lastTermStudied = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202300178" && enrollment.FinalGrade != null)
    .OrderByDescending(enrollment => enrollment.Section.Term.StartDate)
    .Select(enrollment => enrollment.Section.Term.TermCode)
    .FirstOrDefault() ?? "none";
Console.WriteLine($"Credits earned: {transcriptCreditsEarned:0}h  Last term studied: {lastTermStudied}");

// Q20 — Courses where every 2026-SPRING section is at least 80% full and a student is waiting.
PrintHeader("Q20 — Courses that need an extra section next term");
var coursesNeedingExtraSections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .GroupBy(section => section.Course)
    .Where(courseSections => courseSections.All(section =>
        section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) * 100m >= section.Capacity * 80m))
    .Where(courseSections => courseSections.Any(section =>
        section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4)))
    .Select(courseSections => new
    {
        CourseCode = courseSections.Key.Code,
        SectionCount = courseSections.Count()
    });

foreach (var courseSummary in coursesNeedingExtraSections)
    Console.WriteLine($"{courseSummary.CourseCode}: {courseSummary.SectionCount} sections");

static void PrintHeader(string title)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 78));
    Console.WriteLine(title);
    Console.WriteLine(new string('=', 78));
}

static int GetDayOrder(char dayCode) => dayCode switch
{
    'S' => 0, // Sunday
    'M' => 1, // Monday
    'T' => 2, // Tuesday
    'W' => 3, // Wednesday
    'R' => 4, // Thursday
    'F' => 5, // Friday
    _ => 6
};
