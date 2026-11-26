using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x0200030D RID: 781
[ComVisible(false)]
public sealed class GClass430 : GInterface40
{
	// Token: 0x06001766 RID: 5990 RVA: 0x00006D4B File Offset: 0x00004F4B
	public GClass430()
	{
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x00014D0A File Offset: 0x00012F0A
	public GClass430(string string_0)
	{
		this.Method10311(string_0);
	}

	// Token: 0x06001768 RID: 5992 RVA: 0x0007B2F8 File Offset: 0x000794F8
	static GClass430()
	{
		char[] invalidPathChars = Path.GetInvalidPathChars();
		int num = invalidPathChars.Length + 2;
		GClass430.charArray2 = new char[num];
		Array.Copy(invalidPathChars, 0, GClass430.charArray2, 0, invalidPathChars.Length);
		GClass430.charArray2[num - 1] = '*';
		GClass430.charArray2[num - 2] = '?';
		num = invalidPathChars.Length + 4;
		GClass430.charArray = new char[num];
		Array.Copy(invalidPathChars, 0, GClass430.charArray, 0, invalidPathChars.Length);
		GClass430.charArray[num - 1] = ':';
		GClass430.charArray[num - 2] = '\\';
		GClass430.charArray[num - 3] = '*';
		GClass430.charArray[num - 4] = '?';
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x00014D19 File Offset: 0x00012F19
	public string Method10308(string string_0)
	{
		string_0 = this.Method10309(string_0);
		if (string_0.Length > 0)
		{
			if (!string_0.EndsWith("/"))
			{
				string_0 += "/";
			}
			return string_0;
		}
		throw new GException13("Cannot have an empty directory name");
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x0007B390 File Offset: 0x00079590
	public string Method10309(string string_0)
	{
		if (string_0 != null)
		{
			string text = string_0.ToLower();
			if (this.text3 != null && text.IndexOf(this.text3) == 0)
			{
				string_0 = string_0.Substring(this.text3.Length);
			}
			string_0 = string_0.Replace('\\', '/');
			string_0 = GClass435.Method11154(string_0);
			while (string_0.Length > 0)
			{
				if (string_0[0] != '/')
				{
					break;
				}
				string_0 = string_0.Remove(0, 1);
			}
			while (string_0.Length > 0)
			{
				if (string_0[string_0.Length - 1] != '/')
				{
					break;
				}
				string_0 = string_0.Remove(string_0.Length - 1, 1);
			}
			for (int i = string_0.IndexOf("//"); i >= 0; i = string_0.IndexOf("//"))
			{
				string_0 = string_0.Remove(i, 1);
			}
			string_0 = GClass430.Method10312(string_0, '_');
		}
		else
		{
			string_0 = string.Empty;
		}
		return string_0;
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x00014D55 File Offset: 0x00012F55
	public string GetText8064_10310()
	{
		return this.text3;
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x00014D5D File Offset: 0x00012F5D
	public void Method10311(string string_0)
	{
		this.text3 = string_0;
		if (this.text3 != null)
		{
			this.text3 = this.text3.ToLower();
		}
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x0007B478 File Offset: 0x00079678
	private static string Method10312(string string_0, char char_0)
	{
		int i = string_0.IndexOfAny(GClass430.charArray);
		if (i >= 0)
		{
			StringBuilder stringBuilder = new StringBuilder(string_0);
			while (i >= 0)
			{
				stringBuilder[i] = char_0;
				i = ((i < string_0.Length) ? string_0.IndexOfAny(GClass430.charArray, i + 1) : -1);
			}
			string_0 = stringBuilder.ToString();
		}
		if (string_0.Length > 65535)
		{
			throw new PathTooLongException();
		}
		return string_0;
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x0007B4E4 File Offset: 0x000796E4
	public static bool Method10313(string string_0, bool bool_0)
	{
		bool result;
		if (result = (string_0 != null))
		{
			result = ((!bool_0) ? (string_0.IndexOfAny(GClass430.charArray) < 0 && string_0.IndexOf('/') != 0) : (string_0.IndexOfAny(GClass430.charArray2) < 0));
		}
		return result;
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x00014D7F File Offset: 0x00012F7F
	public static bool Method10313(string string_0)
	{
		return string_0 != null && string_0.IndexOfAny(GClass430.charArray) < 0 && string_0.IndexOf('/') != 0;
	}

	// Token: 0x04000AEC RID: 2796
	private string text3;

	// Token: 0x04000AED RID: 2797
	private static readonly char[] charArray;

	// Token: 0x04000AEE RID: 2798
	private static readonly char[] charArray2;
}
