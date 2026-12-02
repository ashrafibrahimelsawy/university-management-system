using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UNIVIRSTY_SYSTEM.models;
using UNIVIRSTY_SYSTEM.Services;

namespace UNIVIRSTY_SYSTEM.screens
{
    internal class screens
    {
        public static void StartScreen()
        {



            int choice = 0;

            Console.WriteLine("=================================");
            Console.WriteLine("       UNIVERSITY MANAGEMENT");
            Console.WriteLine("=================================");
            Console.WriteLine();
            Console.WriteLine("          Welcome!");
            Console.WriteLine();

            do
            {
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Exit");
                Console.WriteLine();
                Console.Write("Choose an option: ");

                int.TryParse(Console.ReadLine(), out choice);

            } while (choice != 1 && choice != 2);

            switch (choice)
            {
                case 1:
                    LoginScreen();
                    break;

                case 2:
                    Environment.Exit(0);
                    break;

                default:
                    break;
            }
        }
        public static void MainMenu()
        {
            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("       UNIVERSITY MANAGEMENT");
                Console.WriteLine("=================================");
                Console.WriteLine();

                Console.WriteLine("1. Student Management");
                Console.WriteLine("2. Course Management");
                Console.WriteLine("3. Logout");
                Console.WriteLine();

                Console.Write("Choose an option: ");

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                }

                switch (choice)
                {
                    case 1:
                        DisplayStudentManageMenu();
                        break;

                    case 2:
                        DisplayCourseMenu();
                        break;

                    case 3:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }

            } while (true);
        }
        public static void LoginScreen()
        {


            while (true)
            {

                Console.Clear();
                string username;
                string password;
                Console.WriteLine("=================================");
                Console.WriteLine("             LOGIN");
                Console.WriteLine("=================================");
                Console.WriteLine();


                Console.Write("Username: ");
                username = Console.ReadLine();

                Console.Write("Password: ");
                password = Console.ReadLine();

                if (!CheckCreds(username, password))
                {
                    Console.WriteLine("Wrong username or paasword please try again");
                    continue;
                }
                else
                {
                    MainMenu();

                }


            }



        }
        public static void DisplayCourseMenu()
        {
            int choice;
            bool logout = false;

            do
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("        COURSE MANAGEMENT");
                Console.WriteLine("=================================");
                Console.WriteLine();

                Console.WriteLine("1. Add Course");
                Console.WriteLine("2. Update Course");
                Console.WriteLine("3. Delete Course");
                Console.WriteLine("4. View Course Details");
                Console.WriteLine("5. Back");
                Console.WriteLine();

                Console.Write("Choose an option: ");

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                }

                switch (choice)
                {
                    case 1:
                        AddCourseScreen();
                        break;

                    case 2:
                        UpdateCourseScreen();
                        break;

                    case 3:
                        RemoveCourseScreen();
                        break;

                    case 4:
                        ViewCourseDetailsScreen();
                        break;

                    case 5:
                        logout = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }

            } while (!logout);
        }
        public static bool CheckCreds(string username, string password)
        {
            user user = ManageUsers.FindUser(username);

            if (user == null)
                return false;

            return user.password == password;
        }
        public static void DisplayStudentManageMenu()
        {

            bool logout = false;
            do
            {
                int choice;
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("       STUDENT MANAGEMENT");
                Console.WriteLine("=================================");
                Console.WriteLine();

                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Delete Student");
                Console.WriteLine("4. View Student Details");
                Console.WriteLine("5. Logout");
                Console.WriteLine();

                Console.Write("Choose an option: ");

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                }

                switch (choice)
                {
                    case 1:
                        AddStudentScreen();
                        break;
                    case 2:
                        UpdateStudentScreen();
                        break;
                    case 3:
                        RemoveStudentScreen();
                        break;
                    case 4:
                        ViewStudentDetailsScreen();
                        break;
                    case 5:
                        logout = logoutScreen();
                        break;
                }

            } while (!logout);




        }
        public static void AddStudentScreen()
        {

            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("          ADD STUDENT");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Student ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Student Age: ");
            int age = int.Parse(Console.ReadLine());

            ManageSutdent.AddNewStudent(id, name, age);
            Console.WriteLine($"Student {name} Added \n Click any button to go back");
            Console.ReadKey();
        }
        public static void ViewStudentDetailsScreen()
        {

            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("          View Student Details");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Student ID: ");
            int id = int.Parse(Console.ReadLine());

            student Student = ManageSutdent.FindStudent(id);
            if (!(Student == null))
            {
                Console.WriteLine(Student.ToString());
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Student not found");
                Console.ReadLine();
            }
        }
        public static bool logoutScreen()
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("            LOGOUT");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Are you sure you want to logout? (Y/N): ");

            string choice = Console.ReadLine().ToUpper();

            return choice == "Y";
        }
        public static void UpdateStudentScreen()
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("         UPDATE STUDENT");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine());
            student student = ManageSutdent.FindStudent(id);

            if (student != null)
            {
                Console.WriteLine(student.ToString());

                Console.WriteLine();
                Console.WriteLine("What do you want to update?");
                Console.WriteLine("1. Name");
                Console.WriteLine("2. Age");
                Console.WriteLine("3. Student ID");
                Console.WriteLine("4. Cancel");
                Console.WriteLine();
                Console.Write("Choose an option: ");
                int choice;
                int.TryParse(Console.ReadLine(), out choice);

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        string name = Console.ReadLine();
                        ManageSutdent.updateStudentName(student, name);
                        Console.WriteLine("student name updated");
                        Console.WriteLine(student.ToString());
                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey();

                        break;

                    case 2:
                        Console.Write("Enter new age: ");
                        int age = int.Parse(Console.ReadLine());
                        ManageSutdent.updateStudentAge(student, age);
                        Console.WriteLine("student Age updated");
                        Console.WriteLine(student.ToString());
                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("Enter new Student ID: ");
                        int newId = int.Parse(Console.ReadLine());
                        ManageSutdent.updateStudentID(student, newId);
                        Console.WriteLine("student ID updated");
                        Console.WriteLine(student.ToString());
                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey();
                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            }
            else
            {
                Console.WriteLine($"Student with the id {id} was NOT found");
            }

        }
        public static void RemoveStudentScreen()
        {
            string delete;
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("         DELETE STUDENT");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Wrong input please try again");
            }
;

            student student = ManageSutdent.FindStudent(id);
            Console.WriteLine(student.ToString());

            Console.WriteLine("Are you sure you wanna delete this student?(Y/N)");
            delete = Console.ReadLine();
            if (delete.ToUpper() == "Y")
            {
                ManageSutdent.removeStudent(student);
            }
            else
            {
                Console.WriteLine("Student was NOT removed please press ny button to go back");
                Console.ReadLine();
            }


        }
        public static void AddCourseScreen()
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("           ADD COURSE");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Course ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Course Name: ");
            string name = Console.ReadLine();

            Console.Write("Credit Hours: ");
            int creditHours = int.Parse(Console.ReadLine());

            ManageCourse.AddNewCourse(id, name, creditHours);

            Console.WriteLine($"Course {name} Added");
            Console.WriteLine("Click any button to go back");
            Console.ReadKey();
        }
        public static void ViewCourseDetailsScreen()
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("          VIEW COURSE");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Course ID: ");
            int id = int.Parse(Console.ReadLine());

            course Course = ManageCourse.FindCourse(id);

            if (!(Course == null))
            {
                Console.WriteLine(Course.ToString());
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Course not found");
                Console.ReadLine();
            }
        }
        public static void UpdateCourseScreen()
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("         UPDATE COURSE");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Enter Course ID: ");
            int id = int.Parse(Console.ReadLine());

            course course = ManageCourse.FindCourse(id);

            if (course != null)
            {
                Console.WriteLine(course.ToString());

                Console.WriteLine();
                Console.WriteLine("What do you want to update?");
                Console.WriteLine("1. Name");
                Console.WriteLine("2. Credit Hours");
                Console.WriteLine("3. Course ID");
                Console.WriteLine("4. Cancel");
                Console.WriteLine();

                Console.Write("Choose an option: ");
                int choice;
                int.TryParse(Console.ReadLine(), out choice);

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        string name = Console.ReadLine();

                        ManageCourse.UpdateCourseName(course, name);

                        Console.WriteLine("Course name updated");
                        Console.WriteLine(course.ToString());
                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey();

                        break;

                    case 2:
                        Console.Write("Enter new credit hours: ");
                        int creditHours = int.Parse(Console.ReadLine());

                        ManageCourse.UpdateCourseCreditHours(course, creditHours);

                        Console.WriteLine("Course credit hours updated");
                        Console.WriteLine(course.ToString());
                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey();

                        break;

                    case 3:
                        Console.Write("Enter new Course ID: ");
                        int newId = int.Parse(Console.ReadLine());

                        ManageCourse.UpdateCourseID(course, newId);

                        Console.WriteLine("Course ID updated");
                        Console.WriteLine(course.ToString());
                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey();

                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            else
            {
                Console.WriteLine($"Course with the id {id} was NOT found");
            }
        }
        public static void RemoveCourseScreen()
        {
            string delete;

            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("          DELETE COURSE");
            Console.WriteLine("=================================");
            Console.WriteLine();

            Console.Write("Enter Course ID: ");
            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Wrong input please try again");
            }

            course course = ManageCourse.FindCourse(id);

            if (course == null)
            {
                Console.WriteLine($"Course with the id {id} was NOT found");
                Console.ReadLine();
                return;
            }

            Console.WriteLine(course.ToString());

            Console.WriteLine();
            Console.WriteLine("Are you sure you wanna delete this course?(Y/N)");

            delete = Console.ReadLine();

            if (delete.ToUpper() == "Y")
            {
                ManageCourse.RemoveCourse(course);

                Console.WriteLine("Course was removed successfully");
            }
            else
            {
                Console.WriteLine("Course was NOT removed");
            }

            Console.WriteLine("Click any button to go back");
            Console.ReadKey();
        }
    }
}
