using System;
class demo
{
	static void Main()
	{
		Console.WriteLine("enter your name");
		string name=Console.ReadLine();
		Console.WriteLine("enter your age");
		int age=Convert.ToInt32 (Console.ReadLine());
		
		Console.WriteLine("your name : "+name);
		Console.WriteLine("your age  : "+age);
	}
	
}