using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x02000301 RID: 769
[ComVisible(false)]
public sealed class GClass426 : GInterface40
{
	// Token: 0x060016FD RID: 5885 RVA: 0x000148AD File Offset: 0x00012AAD
	public GClass426(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=z0LIiYuMM1PrE", "Directory name is invalid");
		}
		this.Method9053(string_0);
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x000148D7 File Offset: 0x00012AD7
	public GClass426()
	{
	}

	// Token: 0x060016FF RID: 5887 RVA: 0x0007A654 File Offset: 0x00078854
	static GClass426()
	{
		char[] invalidPathChars = Path.GetInvalidPathChars();
		int num = invalidPathChars.Length + 3;
		GClass426.charArray = new char[num];
		Array.Copy(invalidPathChars, 0, GClass426.charArray, 0, invalidPathChars.Length);
		GClass426.charArray[num - 1] = '*';
		GClass426.charArray[num - 2] = '?';
		GClass426.charArray[num - 3] = ':';
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x000148E7 File Offset: 0x00012AE7
	public string GetText7003_9052()
	{
		return this.text2;
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x000148EF File Offset: 0x00012AEF
	public void Method9053(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zUkSU2UA=");
		}
		this.text2 = Path.GetFullPath(string_0);
	}

	// Token: 0x06001702 RID: 5890 RVA: 0x0001490B File Offset: 0x00012B0B
	public bool GetFlag7004_9054()
	{
		return this.flag2;
	}

	// Token: 0x06001703 RID: 5891 RVA: 0x00014913 File Offset: 0x00012B13
	public void SetFlag7004_9055(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06001704 RID: 5892 RVA: 0x0007A6AC File Offset: 0x000788AC
	public string Method10308(string string_0)
	{
		string_0 = this.Method10309(string_0);
		if (string_0.Length > 0)
		{
			while (string_0.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				string_0 = string_0.Remove(string_0.Length - 1, 1);
			}
			return string_0;
		}
		throw new GException13("Cannot have an empty directory name");
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x0007A704 File Offset: 0x00078904
	public string Method10309(string string_0)
	{
		if (string_0 != null)
		{
			string_0 = GClass426.Method9059(string_0, this.charValue2);
			if (this.flag2)
			{
				string_0 = Path.GetFileName(string_0);
			}
			if (this.text2 != null)
			{
				string_0 = Path.Combine(this.text2, string_0);
			}
		}
		else
		{
			string_0 = string.Empty;
		}
		return string_0;
	}

	// Token: 0x06001706 RID: 5894 RVA: 0x0001491C File Offset: 0x00012B1C
	public static bool Method9058(string string_0)
	{
		return string_0 != null && string_0.Length <= 260 && string.Compare(string_0, GClass426.Method9059(string_0, '_')) == 0;
	}

	// Token: 0x06001707 RID: 5895 RVA: 0x0007A754 File Offset: 0x00078954
	public static string Method9059(string string_0, char char_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zcC_miSk=");
		}
		string_0 = GClass435.Method11154(string_0.Replace("/", Path.DirectorySeparatorChar.ToString()));
		while (string_0.Length > 0)
		{
			if (string_0[0] != Path.DirectorySeparatorChar)
			{
				break;
			}
			string_0 = string_0.Remove(0, 1);
		}
		while (string_0.Length > 0)
		{
			if (string_0[string_0.Length - 1] != Path.DirectorySeparatorChar)
			{
				break;
			}
			string_0 = string_0.Remove(string_0.Length - 1, 1);
		}
		int i;
		for (i = string_0.IndexOf(string.Format("{0}{0}", Path.DirectorySeparatorChar)); i >= 0; i = string_0.IndexOf(Path.DirectorySeparatorChar))
		{
			string_0 = string_0.Remove(i, 1);
		}
		i = string_0.IndexOfAny(GClass426.charArray);
		if (i >= 0)
		{
			StringBuilder stringBuilder = new StringBuilder(string_0);
			while (i >= 0)
			{
				stringBuilder[i] = char_0;
				i = ((i < string_0.Length) ? string_0.IndexOfAny(GClass426.charArray, i + 1) : -1);
			}
			string_0 = stringBuilder.ToString();
		}
		if (string_0.Length > 260)
		{
			throw new PathTooLongException();
		}
		return string_0;
	}

	// Token: 0x06001708 RID: 5896 RVA: 0x00014941 File Offset: 0x00012B41
	public char GetChar7005_9060()
	{
		return this.charValue2;
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x0007A87C File Offset: 0x00078A7C
	public void Method9061(char char_0)
	{
		for (int i = 0; i < GClass426.charArray.Length; i++)
		{
			if (GClass426.charArray[i] == char_0)
			{
				throw new ArgumentException("invalid path character");
			}
		}
		if (char_0 == Path.DirectorySeparatorChar || char_0 == Path.AltDirectorySeparatorChar)
		{
			throw new ArgumentException("invalid replacement character");
		}
		this.charValue2 = char_0;
	}

	// Token: 0x04000AD5 RID: 2773
	private string text2;

	// Token: 0x04000AD6 RID: 2774
	private bool flag2;

	// Token: 0x04000AD7 RID: 2775
	private char charValue2 = '_';

	// Token: 0x04000AD8 RID: 2776
	private static readonly char[] charArray;
}
