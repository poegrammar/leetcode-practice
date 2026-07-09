using System;
using System.Collections.Generic;

public static class Program
{
	public static void Main()
	{
		// Call only the problem methods you want to test right now.
		TestSolution();
	}

	private static void TestSolution()
	{
        int arg1 = 2, arg2 = 7;
		int[] answer = Solution(arg1, arg2);
		Console.WriteLine($"Solution => []");
	}

	// Example NeetCode-style problem method.
	public static int[] Solution(int arg1, int arg2)
	{
		return new[] { arg1, arg2 };
	}
}
