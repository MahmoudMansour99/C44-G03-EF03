using Demo.Contexts;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyG03DbContext dbContext = new CompanyG03DbContext();
        }
    }
}
