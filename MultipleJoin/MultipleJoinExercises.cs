namespace MultipleJoin;

public class MultipleJoinExercises
{
    public void Ex_1()
    {
        var students = new List<(int Id, string Name)>
        {
            (1, "Ali"), (2, "Bekzod"), (3, "Malika")
        };

        var courses = new List<(int Id, string Title, int TeacherId)>
        {
            (1, "C#", 101), (2, "Java", 102), (3, "Python", 103)
        };

        var enrollments = new List<(int StudentId, int CourseId)>
        {
            (1, 1), (2, 2), (3, 3), (1, 2)
        };

        var teachers = new List<(int Id, string Name)>
        {
            (101, "Mr. Smith"), (102, "Ms. Adams"), (103, "Dr. Brown")
        };


        var result = courses.Join(
            teachers,
            course => course.TeacherId,
            teacher => teacher.Id,
            (course, teacher) => new
            {
                Id = course.Id,
                CourseTitle = course.Title,
                TeacherName = teacher.Name
            }).Join(
            enrollments,
            courseAndCondunctor => courseAndCondunctor.Id,
            enrollment => enrollment.CourseId,
            (courseAndCond, enrollments) => new
            {
                enrollments.StudentId,
                courseAndCond.CourseTitle,
                courseAndCond.TeacherName
            }).Join(
            students,
            enrollmentInfo => enrollmentInfo.StudentId,
            student => student.Id,
            (enrollmentInfos, studentInfos) => new
            {
                studentInfos.Name,
                enrollmentInfos.CourseTitle,
                enrollmentInfos.TeacherName
            }).ToList();

        result.ForEach(Console.WriteLine);
    }

    public void Ex_2()
    {

        var customers = new List<(int Id, string Name)>
        {
            (1, "Jamshid"), (2, "Sardor")
        };

        var orders = new List<(int Id, int CustomerId)>
        {
            (1, 1), (2, 2), (3, 1),(4, 2)
        };

        var orderDetails = new List<(int OrderId, int ProductId)>
        {
            (1, 101), (2, 102), (3, 102), (4, 103)
        };

        var products = new List<(int Id, string ProductName)>
        {
            (101, "Laptop"), (102, "Phone"), (103, "Headphones")
        };

        var result = customers.Join(
            orders,
            customer => customer.Id,
            order => order.CustomerId,
            (customer, order) => new
            {
                order.Id,
                customer.Name
            }).Join(
            orderDetails,
            orderAndCurstomer => orderAndCurstomer.Id,
            orderDetail => orderDetail.OrderId,
            (orderAndCust, orderDetail) => new
            {
                orderDetail.ProductId,
                orderAndCust.Name
            }).Join(
            products,
            detail => detail.ProductId,
            product => product.Id,
            (detail, product) => new
            {
                detail.Name,
                product.ProductName
            }).ToList();

        result.ForEach(Console.WriteLine);
    }

    public void Ex_3()
    {
        var employees = new List<(int Id, string Name, int DepartmentId)>
        {
            (1, "Ali", 10), (2, "Malika", 20), (3, "Bekzod", 10)
        };

        var departments = new List<(int Id, string DeptName, int OfficeId)>
        {
            (10, "IT", 1001), (20, "HR", 1002)
        };

        var offices = new List<(int Id, string OfficeName)>
        {
            (1001, "Head Office"), (1002, "Branch Office")
        };

        var result = employees.Join(
            departments,
            employee => employee.DepartmentId,
            department => department.Id,
            (employee, department) => new
            {
                employee.Name,
                department.DeptName,
                department.OfficeId
            }).Join(
            offices,
            empDepart => empDepart.OfficeId,
            office => office.Id,
            (empDepart, office) => new
            {
                EmployeeName = empDepart.Name,
                DepartmentName = empDepart.DeptName,
                office.OfficeName
            }).ToList();

        result.ForEach(Console.WriteLine);
    }

    public void Ex_4()
    {
        var students = new List<(int Id, string Name)>
        {
            (1, "Ali"), (2, "Bekzod")
        };

        var grades = new List<(int StudentId, int SubjectId, int Score)>
        {
            (1, 201, 85), (1, 202, 90), (2, 201, 78)
        };

        var subjects = new List<(int Id, string Title)>
        {
            (201, "Math"), (202, "Physics")
        };

        var teachers = new List<(int Id, string Name, int SubjectId)>
        {
            (301, "Mr. Khan", 201), (302, "Ms. Lee", 202)
        };

        var result = students.Join(
            grades,
            student => student.Id,
            grade => grade.StudentId,
            (student, grade) => new
            {
                studentName = student.Name,
                grade.SubjectId,
                grade.Score
            }).Join(
            subjects,
            studentInfo => studentInfo.SubjectId,
            subject => subject.Id,
            (studentInfo, subject) => new
            {
                studentInfo.studentName,
                studentInfo.SubjectId,
                studentInfo.Score,
                subject.Title
            }).Join(
            teachers,
            studentInfo => studentInfo.SubjectId,
            teacher => teacher.SubjectId,
            (studentInfo, teacher) => new
            {
                studentInfo.studentName,
                studentInfo.Score,
                SubjectTitle = studentInfo.Title,
                TeacherName = teacher.Name
            }).ToList();


        result.ForEach(Console.WriteLine);

    }

    public void Ex_5()
    {
        var books = new List<(int Id, string Title, int AuthorId)>
        {
            (1, "C# in Depth", 11), (2, "Java Basics", 12), (3, "Python Advanced", 13)
        };

        var authors = new List<(int Id, string Name)>
        {
            (11, "Jon Skeet"), (12, "James Gosling"), (13, "Guido van Rossum")
        };

        var publishers = new List<(int Id, string Name)>
        {
            (21, "O'Reilly"), (22, "Apress")
        };

        var bookPublishers = new List<(int BookId, int PublisherId)>
        {
            (1, 21), (2, 22), (3, 21)
        };

        var result = books.Join(
            authors,
            book => book.AuthorId,
            author => author.Id,
            (book, author) => new
            {
                BookId = book.Id,
                book.Title,
                Author = author.Name
            }).Join(
            bookPublishers,
            bookInfo => bookInfo.BookId,
            bookPublisher => bookPublisher.BookId,
            (bookInfo, bookPublisher) => new
            {
                bookInfo.Title,
                bookInfo.Author,
                bookPublisher.PublisherId
            }).Join(
            publishers,
            bookInfo => bookInfo.PublisherId,
            publisher => publisher.Id,
            (bookInfo, publisher) => new 
            {
                bookInfo.Title,
                bookInfo.Author,
                PublisherName = publisher.Name
            }).ToList();

        result.ForEach(Console.WriteLine);
    }
}
