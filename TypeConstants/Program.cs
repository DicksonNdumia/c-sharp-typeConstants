using System;

namespace  TypeConstants
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Hello World!");
			// This converting a value to a different data type
			double a = 3.142;
			Console.WriteLine(a.GetType());
			//Converting a double++ to an integer
			int b = Convert.ToInt32(a);
			Console.WriteLine(b);

			int c = 123;
			Console.WriteLine(c.GetType());
			
			//Converting an int to double
			double d = Convert.ToDouble(c);
			Console.WriteLine(d);

			//Converting a number to a String;
			int e = 324;
			Console.WriteLine(e.GetType());
			String f = Convert.ToString(e);
			Console.WriteLine(f);
			
			//Converting a string to a character
			String g = "J";
			Console.WriteLine(g.GetType());
			char h = Convert.ToChar(g);
			Console.WriteLine(h);
			
			//Converting a boolean
			String i = "true";
			bool j = Convert.ToBoolean(i);
			Console.WriteLine(j);
			Console.WriteLine(j.GetType());
			
			

			
			Console.ReadKey();
		}
	}
};

