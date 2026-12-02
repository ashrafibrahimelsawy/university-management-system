using UNIVIRSTY_SYSTEM.models;

namespace UNIVIRSTY_SYSTEM.Services
{
    class ManageUsers
    {
        static List<user> users = new List<user>();
        public static user FindUser(string username)
    {
        foreach (user u in users)
        {
            if (u.username == username)
            {
                return u;
            }

        }
        return null;
    }
        public static void AddUser(string uname, string pass)
    {
        users.Add(new user(uname, pass));
    }
    }
        
    
        
        
        
}
