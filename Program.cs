using System;
using System.IO;
namespace Encryption
{

    class Program
    {
	public static void Main()
	{
	    bool running = true;
	    Cypher cypher = new Cypher();

	    while (running)
	    {
		Console.WriteLine("Welcome to filestorage, we encrypt your files.");
		Console.WriteLine("What would you like to do:");
		Console.WriteLine("1: Read from the file (possibly encrypted)");
		Console.WriteLine("2: Decrypt and read from file");
		Console.WriteLine("3: Encrypt a message and store it in the file");
		Console.WriteLine("4: Exit\n\n");
		string userChoice = Console.ReadLine()?.Trim() ?? "";

		switch(userChoice)
		{
		    case "1":
			Console.WriteLine("Reading File...\n");
			var content = ReadFile();
			Console.WriteLine(content);
			break;

		    case "2":
			Console.WriteLine("Decrypting and Reading File...\n");
			    var textFile = ReadFile();
			    var decrypted = cypher.DecryptText(textFile);
			    Console.WriteLine(decrypted);
			break;

		    case "3":
			Console.WriteLine("Write your message to encrypt");
			string userText = Console.ReadLine()?.Trim() ?? "";
			var encrypted = cypher.EncryptText(userText);
			WriteFile(encrypted);
			break;

		    case "4":
			running = false;
			break;

		    default:
			 Console.WriteLine("Invalid Selection");
			break;
		}
	    }
	}
	
	   public static string ReadFile() 
	   {
		try
		{
		    string content = File.ReadAllText("file.txt");
		    return content;
		}
		catch (Exception ex)
		{
		    Console.WriteLine($"Error reading file: {ex.Message}");
		    return "";
		}
	   }

	   public static void WriteFile(string text)
	   {
	       try 
	       {
		    File.WriteAllText("file.txt", text);
	       }
	       catch (Exception ex)
	       {
		   Console.WriteLine($"Error writing file: {ex.Message}");
	       }
	   }

	}
    }	

