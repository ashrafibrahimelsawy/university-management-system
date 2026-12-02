namespace UNIVIRSTY_SYSTEM.models
{
    class Enrollment
    {
        public Enrollment()
        {
            
        }
        public Enrollment(student s , course c, double g)
        {
            Student = s;
            Course = c;
            Grade = g;
        }
        public student Student { get; set; }
        public course Course { get; set; }
        public double Grade { get; set; }
    }
        
    
        
        
        
}
