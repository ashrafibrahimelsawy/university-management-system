using System;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
using UNIVIRSTY_SYSTEM.Services;
namespace UNIVIRSTY_SYSTEM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // create a user manually cause there is no database yet
            ManageUsers.AddUser("a", "a");
            screens.screens.StartScreen();
        }
    }

}
