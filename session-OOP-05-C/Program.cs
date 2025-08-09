namespace session_OOP_05_C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            Circle circle = new Circle(6);
            circle.DisplayShapeInfo();
            Rectangle rectangle = new Rectangle(5, 6);
            rectangle.DisplayShapeInfo();
            #endregion
        }
    }
}
