using Assignment_EFCore01.Context;

namespace Assignment_EFCore01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ItiDbContext MyItiDb = new ItiDbContext();
        }
    }
}
