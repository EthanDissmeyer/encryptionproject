using System;
using System.Text;

namespace Encryption
{
    public class Cypher 
    {
	public string EncryptText(string text)
	{
	    StringBuilder sb = new StringBuilder();
	    const int min = 32; // space
	    const int max = 126; // `~` tilde
	    const int range = 95; //Documents and Settings

	    foreach (char c in text) {
		// only shift characters within our range 
		if (c >= min && c <= max)
		{
		    int shifted = c + 3;
		    if (shifted > max) shifted -= range;

		    sb.Append((char)shifted);
		}
		else 
		{
		    sb.Append(c); // keep other characters as they are
		}
	    }
	    return sb.ToString();
	}

	public string DecryptText(string text)
	{
	   StringBuilder sb1 = new StringBuilder();
	    const int min = 32;
	    const int max = 126;
	    const int range = 95;

	    foreach (char c in text)
	    {
	    
		if (c >= min && c <= max)
		{
		    int shifted = c - 3;
		    if (shifted < min) shifted += range;

		    sb1.Append((char)shifted);
		}
		else
		{
		    sb1.Append(c);
		}
	    }
	    return sb1.ToString();

	}
    }
}
 
