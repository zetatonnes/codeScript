using System;
using System.Collections.Generic;

class Program
{
	static void Main()
	{
        Console.WriteLine("welcome to CodeScript1.1, type your commands, type compile to run");

		var list = new List<string>();
		var ints = new Dictionary<string, int>();
		var strings = new Dictionary<string, string>();

		while(true)
		{
			string i = Console.ReadLine();
			
			if(i == "compile")
			{
				break;
			}
			list.Add(i);
		}
		foreach(string line in list)
		{
			if(line.Contains("code<int>"))
			{
				string left = line.Split('=')[0].Trim();
				string name = left.Split('>')[1].Trim();
				string part = line.Split('=')[1].Trim();
				ints[name] = int.Parse(part);
			}
			if(line.Contains("code<string>"))
			{
				string left = line.Split('=')[0].Trim();
				string name = line.Split('>')[1].Trim();
				string part = line.Split('=')[1].Trim();
				strings[name] = part;
			}
			if(line.Contains("code.Print"))
			{
				if(line.Contains('"'))
				{
					string[] part = line.Split('"');
					string text = part[1];
					Console.WriteLine(text);
				}
				else
				{
					string[] part = line.Split('(', ')');
					string name = part[1];

					if(ints.ContainsKey(name))
					{
						Console.WriteLine(ints[name]);
					}
					else if(strings.ContainsKey(name))
					{
						Console.WriteLine(strings[name]);
					}
				}
			}
		}
        Console.WriteLine("code script 1.1 finnished");
        Console.ReadLine();
	}
}