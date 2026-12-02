namespace UNIVIRSTY_SYSTEM.models
{
    class course
    {
        public int CourseID { get; set; }
        public string Name { get; set; }
        public int CreditHours { get; set; }

        public course(int CourseID, string Name, int CreditHours)
        {
            this.CourseID = CourseID;
            this.Name = Name;
            this.CreditHours = CreditHours;
        }

        public override string ToString()
        {
            string coursestring =
                $"Course ID: {CourseID}\n" +
                $"Course Name: {Name}\n" +
                $"Credit Hours: {CreditHours}";

            return coursestring;
        }
    }
        
    
        
        
        
}
