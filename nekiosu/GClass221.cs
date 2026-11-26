using System;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

// Token: 0x020001AF RID: 431
[GAttribute17(0)]
[GAttribute18(1)]
public static class GClass221
{
	// Token: 0x06000DD8 RID: 3544 RVA: 0x00006E54 File Offset: 0x00005054
	[GAttribute18(2)]
	[Conditional("DEBUG")]
	public static void Method11627([GAttribute10(false)] bool bool_0, string string_0)
	{
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0005F890 File Offset: 0x0005DA90
	[GAttribute18(2)]
	public static bool Method11628(object object_0, object object_1)
	{
		if (object_0 == object_1)
		{
			return true;
		}
		if (object_0 == null || object_1 == null)
		{
			return false;
		}
		if (!(object_0.GetType() != object_1.GetType()))
		{
			return object_0.Equals(object_1);
		}
		if (GClass111.Method1504(object_0) && GClass111.Method1504(object_1))
		{
			return Convert.ToDecimal(object_0, CultureInfo.CurrentCulture).Equals(Convert.ToDecimal(object_1, CultureInfo.CurrentCulture));
		}
		return (object_0 is double || object_0 is float || object_0 is decimal) && (object_1 is double || object_1 is float || object_1 is decimal) && GClass134.Method3216(Convert.ToDouble(object_0, CultureInfo.CurrentCulture), Convert.ToDouble(object_1, CultureInfo.CurrentCulture));
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0005F948 File Offset: 0x0005DB48
	public static ArgumentOutOfRangeException Method11629(string string_0, object object_0, string string_1)
	{
		string message = string_1 + Environment.NewLine + "Actual value was {0}.".Method6825(CultureInfo.InvariantCulture, object_0);
		return new ArgumentOutOfRangeException(string_0, message);
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x0005F978 File Offset: 0x0005DB78
	public static string Method11630([GAttribute17(2)] object object_0)
	{
		if (object_0 == null)
		{
			return "{null}";
		}
		string text = object_0 as string;
		if (text == null)
		{
			return object_0.ToString();
		}
		return "\"" + text + "\"";
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x0005F9B0 File Offset: 0x0005DBB0
	public static int Method11631(byte[] byte_0, byte[] byte_1)
	{
		int num = byte_0.Length.CompareTo(byte_1.Length);
		if (num != 0)
		{
			return num;
		}
		for (int i = 0; i < byte_0.Length; i++)
		{
			int num2 = byte_0[i].CompareTo(byte_1[i]);
			if (num2 != 0)
			{
				return num2;
			}
		}
		return 0;
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x0005F9F8 File Offset: 0x0005DBF8
	[return: GAttribute17(2)]
	public static string Method11632(string string_0)
	{
		string result;
		string text;
		GClass221.Method11634(string_0, out result, out text);
		return result;
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x0005FA10 File Offset: 0x0005DC10
	public static string Method11633(string string_0)
	{
		string text;
		string result;
		GClass221.Method11634(string_0, out text, out result);
		return result;
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x0005FA28 File Offset: 0x0005DC28
	public static void Method11634(string string_0, [GAttribute17(2)] out string string_1, out string string_2)
	{
		int num = GClass164.Method6841(string_0, ':');
		if (num != -1 && num != 0)
		{
			if (string_0.Length - 1 != num)
			{
				string_1 = string_0.Substring(0, num);
				string_2 = string_0.Substring(num + 1);
				return;
			}
		}
		string_1 = null;
		string_2 = string_0;
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x0005FA70 File Offset: 0x0005DC70
	internal static RegexOptions Method11635(string string_0)
	{
		RegexOptions regexOptions = RegexOptions.None;
		foreach (char c in string_0)
		{
			if (c <= 'm')
			{
				if (c != 'i')
				{
					if (c == 'm')
					{
						regexOptions |= RegexOptions.Multiline;
					}
				}
				else
				{
					regexOptions |= RegexOptions.IgnoreCase;
				}
			}
			else if (c != 's')
			{
				if (c == 'x')
				{
					regexOptions |= RegexOptions.ExplicitCapture;
				}
			}
			else
			{
				regexOptions |= RegexOptions.Singleline;
			}
		}
		return regexOptions;
	}
}
