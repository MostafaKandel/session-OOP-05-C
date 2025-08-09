namespace session_OOP_05_C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Circle circle = new Circle(6);
            //circle.DisplayShapeInfo();
            //Rectangle rectangle = new Rectangle(5, 6);
            //rectangle.DisplayShapeInfo();
            #endregion

            #region Question 2
            //IAuthenticationService authService = new BasicAuthenticationService();
            //string username = "admin";
            //string password = "12345678";
            //string role = "manager";
            //if (authService.AuthenticateUser(username, password))
            //{
            //    Console.WriteLine("User authenticated successfully.");
            //    if (authService.AuthorizeUser(username, role))
            //    {
            //        Console.WriteLine("User is authorized");
            //    }
            //    else
            //    {
            //        Console.WriteLine("User is not authorized");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Authentication failed.");
            //}


            #endregion

            #region Question 3
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("Hello via Email!", "user@gmail.com");
            smsService.SendNotification("Hello via SMS!", "123-456-7890");
            pushService.SendNotification("Hello via Push Notification!", "user_device_token");

            #endregion

        }
    }
}
