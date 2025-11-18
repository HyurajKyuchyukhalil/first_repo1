using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace password
{
	internal class Program
	{
		static void Main(string[] args)
		{
			string password = Console.ReadLine();
			string safepassword = ("s3cr3t!P@ssword");
			if (password == safepassword) ;
			{ Console.WriteLine("Welcome");
			}
			else { Console.WriteLine("wrong password");
			}
		}
	}
}
