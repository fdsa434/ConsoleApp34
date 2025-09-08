using ConsoleApp34.Context;
using ConsoleApp34.models;

namespace ConsoleApp34
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using quizcontext q = new quizcontext();
            member m = new member()
            {
                name = "mohamed",
                address = "fssfsf"
            };

            q.Add(m);
            movie mo = new movie()
            {
                title="kjkj",
                rating=0
            };
            q.Add(mo);
            supplier s = new supplier()
            {
                name = "sdsds",
                adress = "fddfsdf"
            };
            q.Add(s);
            tapedvd t = new tapedvd()
            {
                price = 545,
                date = "4/21/2002",
            


            };
            q.Add(t);
            rent r = new rent()
            {
                rentdate = "6565",
                returndate="54545",
                charge = 15,

            };
            q.Add(r);
            q.SaveChanges();

            m.name = "sdsd";
            q.Update(m);
            q.SaveChanges();
            q.Remove(m);
            q.SaveChanges();
            Console.WriteLine(mo.title);
        }
    }
}
