using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;

// Token: 0x02000BD5 RID: 3029
[ComVisible(false)]
public static class GClass1547
{
	// Token: 0x060052F9 RID: 21241 RVA: 0x0020E27C File Offset: 0x0020C47C
	public static string smethod_0(string string_0)
	{
		MD5 obj = GClass1547.md5_0;
		string empty;
		lock (obj)
		{
			if (File.Exists(string_0))
			{
				try
				{
					using (Stream stream = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						byte[] array = GClass1547.md5_0.ComputeHash(stream);
						StringBuilder stringBuilder = new StringBuilder();
						for (int i = 0; i < array.Length; i++)
						{
							stringBuilder.Append(array[i].ToString("x2"));
						}
						return stringBuilder.ToString();
					}
				}
				catch (Exception)
				{
					return string.Empty;
				}
			}
			empty = string.Empty;
		}
		return empty;
	}

	// Token: 0x060052FA RID: 21242 RVA: 0x0020E348 File Offset: 0x0020C548
	public static string smethod_1(SecureString secureString_0)
	{
		string s = secureString_0.ToUnsecureString();
		byte[] array = GClass1547.utf8Encoding_0.GetBytes(s);
		MD5 obj = GClass1547.md5_0;
		string result;
		lock (obj)
		{
			try
			{
				array = GClass1547.md5_0.ComputeHash(array);
				goto IL_4E;
			}
			catch (Exception)
			{
				result = "fail";
			}
		}
		return result;
		IL_4E:
		char[] array2 = new char[array.Length * 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
		}
		return new string(array2);
	}

	// Token: 0x04003F22 RID: 16162
	internal static MD5 md5_0 = MD5.Create();

	// Token: 0x04003F23 RID: 16163
	internal static UTF8Encoding utf8Encoding_0 = new UTF8Encoding();

	// Token: 0x04003F24 RID: 16164
	internal static NumberFormatInfo numberFormatInfo_0 = new CultureInfo("en-US", false).NumberFormat;
}
