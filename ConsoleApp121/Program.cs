using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp121
{
    class employee
    {
        int eid;
        string ename;
        int sal;
        static string companyname = "infosys";
        public employee(int Eid, string Ename, int Sal)
        {
            eid = Eid;
            ename = Ename;
            sal = Sal;
        }
        public void displayemployee()
        {
            Console.WriteLine("employee id id" + eid);
            Console.WriteLine("employee name is" + ename);
            Console.WriteLine("employee sal is" + sal);
            Console.WriteLine("employee company is" + companyname);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            employee obj = new employee(101, "abc", 30000);
            obj.displayemployee();
            employee emp = new employee(102, "xyz", 35000);
            emp.displayemployee();
            employee empobj = new employee(103, "abcd", 40000);
            empobj.displayemployee();
        }
    }
}
