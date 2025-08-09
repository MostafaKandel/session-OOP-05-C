using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_OOP_05_C
{
    internal class EmailNotificationService: INotificationService
    {
        public void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"Email sent to {recipient}: {message}");
        }
    }
    
}
