using UNIVIRSTY_SYSTEM.models;

namespace UNIVIRSTY_SYSTEM.Services
{
    class ManageCourse
    {
        private static List<course> courses = new List<course>();

        public static void AddNewCourse(int CourseID, string Name, int CreditHours)
        {
            courses.Add(new course(CourseID, Name, CreditHours));
        }

        public static void RemoveCourse(course course)
        {
            courses.Remove(course);
        }

        public static course FindCourse(int id)
        {
            foreach (course c in courses)
            {
                if (c.CourseID == id)
                {
                    return c;
                }
            }

            return null;
        }

        public static void UpdateCourse(int id)
        {
            course course = FindCourse(id);

            // update logic here
        }

        public static void UpdateCourseName(course c, string newname)
        {
            c.Name = newname;
        }

        public static void UpdateCourseCreditHours(course c, int newCreditHours)
        {
            c.CreditHours = newCreditHours;
        }

        public static void UpdateCourseID(course c, int id)
        {
            c.CourseID = id;
        }

        public static List<course> GetCourses()
        {
            return courses;
        }
    }
        
    
        
        
        
}
