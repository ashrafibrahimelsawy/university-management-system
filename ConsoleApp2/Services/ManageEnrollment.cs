using UNIVIRSTY_SYSTEM.models;

namespace UNIVIRSTY_SYSTEM.Services
{
    class ManageEnrollment
    {
        private static List<Enrollment> enrollments = new List<Enrollment>();
        public static Enrollment FindEnrollment(student Student, course Course)
        {
            foreach (Enrollment e in enrollments)
            {
                if (e.Student.StudentID == Student.StudentID &&
                    e.Course.CourseID == Course.CourseID)
                {
                    return e;
                }
            }

            return null;
        }
        public static void AddEnrollment(Enrollment enrollment)
        {
            enrollments.Add(enrollment);
        }
        public static void RemoveEnrollment(Enrollment enrollment)
        {
            enrollments.Remove(enrollment);
        }
        public static void UpdateGrade(Enrollment enrollment, double newGrade)
        {
            enrollment.Grade = newGrade;
        }
        public static List<Enrollment> GetStudentEnrollments(student Student)
        {
            List<Enrollment> studentEnrollments = new List<Enrollment>();

            foreach (Enrollment e in enrollments)
            {
                if (e.Student.StudentID == Student.StudentID)
                {
                    studentEnrollments.Add(e);
                }
            }

            return studentEnrollments;
        }
        public static List<Enrollment> GetCourseEnrollments(course Course)
        {
            List<Enrollment> courseEnrollments = new List<Enrollment>();

            foreach (Enrollment e in enrollments)
            {
                if (e.Course.CourseID == Course.CourseID)
                {
                    courseEnrollments.Add(e);
                }
            }

            return courseEnrollments;
        }
        public static List<Enrollment> GetEnrollments()
        {
            return enrollments;
        }

    }
        
    
        
        
        
}
