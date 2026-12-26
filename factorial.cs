using System;
class Factorial
{
	public static void Main()
	{
		int n,fact=1;
		Console.WriteLine("Enter A Number : ");
		n=Convert.ToInt32(Console.ReadLine());
		for(int i=n;i>=1;i--)
		{
			fact=fact*i;
		}
		Console.WriteLine("factorial = "+fact);
	}
}