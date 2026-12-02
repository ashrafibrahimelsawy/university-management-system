using UNIVIRSTY_SYSTEM.models;

namespace UNIVIRSTY_SYSTEM.Services
{
    class ManageSutdent
    {
        private static List<student> students = new List<student>();
        public static void removeStudent(student student)
        {
            students.Remove(student);
        }
        public static void AddNewStudent(int StudentID, string Name, int age)
        {
            students.Add(new student(StudentID, Name, age));
        }
        public static student FindStudent(int id)
        {
            foreach (student s in students)
            {
                if (s.StudentID == id)
                {
                    return s;
                }
            }
            return null;
        }
        public static void updateStudentName(student s, string newname)
        {
            s.Name = newname;
        }
        public static void updateStudentAge(student s, int newage)
        {
            s.age = newage;
        }
        public static void updateStudentID(student s, int id)
        {
            s.StudentID = id;
        }


    }
        
    
        
        
        
}
