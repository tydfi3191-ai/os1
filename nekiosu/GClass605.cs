using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;

// Token: 0x02000433 RID: 1075
[ComVisible(false)]
public static class GClass605
{
	// Token: 0x06002172 RID: 8562 RVA: 0x0001AE76 File Offset: 0x00019076
	public static string smethod_0(Enum enum_0)
	{
		return enum_0.smethod_0();
	}

	// Token: 0x06002173 RID: 8563 RVA: 0x000B40CC File Offset: 0x000B22CC
	public static string smethod_1(string string_0)
	{
		foreach (char c in Path.GetInvalidFileNameChars())
		{
			string_0 = string_0.Replace(c.ToString(), string.Empty);
		}
		return string_0;
	}

	// Token: 0x06002174 RID: 8564 RVA: 0x000B4108 File Offset: 0x000B2308
	public static string smethod_2(string string_0)
	{
		foreach (char c in Path.GetInvalidFileNameChars())
		{
			string_0 = string_0.Replace(c.ToString(), string.Empty);
		}
		string_0 = string_0.Replace(".", string.Empty);
		return string_0;
	}

	// Token: 0x06002175 RID: 8565 RVA: 0x000B4154 File Offset: 0x000B2354
	public static bool smethod_3(string string_0, string string_1)
	{
		try
		{
			using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(string_0))
			{
				if (string_1 == null)
				{
					bool result;
					if (registryKey != null)
					{
						RegistryKey registryKey2 = registryKey.OpenSubKey("shell\\open\\command");
						result = !string.IsNullOrEmpty(((registryKey2 != null) ? registryKey2.GetValue(string.Empty) : null) as string);
					}
					else
					{
						result = false;
					}
					return result;
				}
				if (registryKey != null && !(registryKey.OpenSubKey("shell\\open\\command").GetValue(string.Empty).ToString() != string.Format("\"{0}\" \"%1\"", string_1)))
				{
					return true;
				}
				return false;
			}
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x00009E06 File Offset: 0x00008006
	public static bool smethod_4(string string_0, string string_1)
	{
		return true;
	}

	// Token: 0x06002177 RID: 8567 RVA: 0x00009E06 File Offset: 0x00008006
	public static bool smethod_5(string string_0)
	{
		return true;
	}

	// Token: 0x06002178 RID: 8568 RVA: 0x00009E06 File Offset: 0x00008006
	public static bool smethod_6(string string_0)
	{
		return true;
	}

	// Token: 0x06002179 RID: 8569 RVA: 0x000B4208 File Offset: 0x000B2408
	public static void smethod_7(string string_0, string string_1, FileSystemRights fileSystemRights_0, InheritanceFlags inheritanceFlags_0, PropagationFlags propagationFlags_0, AccessControlType accessControlType_0)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(string_0);
		DirectorySecurity accessControl = directoryInfo.GetAccessControl();
		accessControl.AddAccessRule(new FileSystemAccessRule(string_1, fileSystemRights_0, inheritanceFlags_0, propagationFlags_0, accessControlType_0));
		directoryInfo.SetAccessControl(accessControl);
	}

	// Token: 0x0600217A RID: 8570 RVA: 0x0001AE7E File Offset: 0x0001907E
	public static string smethod_8(string string_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		return GClass605.smethod_9(string_0, Encoding.UTF8, true);
	}

	// Token: 0x0600217B RID: 8571 RVA: 0x0001AE91 File Offset: 0x00019091
	public static string smethod_9(string string_0, Encoding encoding_0, bool bool_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		return Encoding.ASCII.GetString(GClass605.smethod_10(string_0, encoding_0, bool_0));
	}

	// Token: 0x0600217C RID: 8572 RVA: 0x000B423C File Offset: 0x000B243C
	public static byte[] smethod_10(string string_0, Encoding encoding_0, bool bool_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		byte[] bytes = encoding_0.GetBytes(string_0);
		return GClass605.smethod_11(bytes, 0, bytes.Length, false, bool_0);
	}

	// Token: 0x0600217D RID: 8573 RVA: 0x000B4264 File Offset: 0x000B2464
	private static byte[] smethod_11(byte[] byte_0, int int_0, int int_1, bool bool_0, bool bool_1)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < int_1; i++)
		{
			char c = (char)byte_0[int_0 + i];
			if (bool_1 && c == ' ')
			{
				num++;
			}
			else if (!GClass605.smethod_12(c))
			{
				num2++;
			}
		}
		if (!bool_0 && num == 0 && num2 == 0)
		{
			return byte_0;
		}
		byte[] array = new byte[int_1 + num2 * 2];
		int num3 = 0;
		for (int j = 0; j < int_1; j++)
		{
			byte b = byte_0[int_0 + j];
			char c2 = (char)b;
			if (GClass605.smethod_12(c2))
			{
				array[num3++] = b;
			}
			else if (bool_1 && c2 == ' ')
			{
				array[num3++] = 43;
			}
			else
			{
				array[num3++] = 37;
				array[num3++] = (byte)GClass605.smethod_13(b >> 4 & 15);
				array[num3++] = (byte)GClass605.smethod_13((int)(b & 15));
			}
		}
		return array;
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x000B4338 File Offset: 0x000B2538
	public static bool smethod_12(char char_0)
	{
		if ((char_0 >= 'a' && char_0 <= 'z') || (char_0 >= 'A' && char_0 <= 'Z') || (char_0 >= '0' && char_0 <= '9'))
		{
			return true;
		}
		if (char_0 != '!')
		{
			switch (char_0)
			{
			case '\'':
			case '(':
			case ')':
			case '*':
			case '-':
			case '.':
				return true;
			case '+':
			case ',':
				break;
			default:
				if (char_0 == '_')
				{
					return true;
				}
				break;
			}
			return false;
		}
		return true;
	}

	// Token: 0x0600217F RID: 8575 RVA: 0x0000CEAE File Offset: 0x0000B0AE
	public static char smethod_13(int int_0)
	{
		if (int_0 <= 9)
		{
			return (char)(int_0 + 48);
		}
		return (char)(int_0 - 10 + 97);
	}

	// Token: 0x06002180 RID: 8576 RVA: 0x000B43A0 File Offset: 0x000B25A0
	public static void smethod_14(string string_0)
	{
		string[] array = Directory.GetFiles(string_0);
		for (int i = 0; i < array.Length; i++)
		{
			FileInfo fileInfo = new FileInfo(array[i]);
			if ((fileInfo.Attributes & FileAttributes.ReadOnly) > (FileAttributes)0)
			{
				fileInfo.Attributes &= ~FileAttributes.ReadOnly;
			}
		}
		array = Directory.GetDirectories(string_0);
		for (int j = 0; j < array.Length; j++)
		{
			GClass605.smethod_14(array[j]);
		}
	}

	// Token: 0x06002181 RID: 8577 RVA: 0x000B4404 File Offset: 0x000B2604
	public static bool smethod_15(string string_0, string string_1, bool bool_0)
	{
		string_0 = GClass605.smethod_16(string_0);
		string_1 = GClass605.smethod_16(string_1);
		if (string_0 == string_1)
		{
			return true;
		}
		bool result;
		try
		{
			if (bool_0)
			{
				GClass605.smethod_19(string_1);
			}
			File.Move(string_0, string_1);
			return true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06002182 RID: 8578 RVA: 0x0001AEAA File Offset: 0x000190AA
	public static string smethod_16(string string_0)
	{
		return string_0.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar).TrimEnd(new char[]
		{
			Path.DirectorySeparatorChar
		});
	}

	// Token: 0x06002183 RID: 8579 RVA: 0x0001AED8 File Offset: 0x000190D8
	public static string smethod_17(string string_0)
	{
		return string_0.Replace(Path.DirectorySeparatorChar, '/');
	}

	// Token: 0x06002184 RID: 8580 RVA: 0x000B4458 File Offset: 0x000B2658
	public static bool smethod_18(string string_0)
	{
		string_0 = GClass605.smethod_16(string_0);
		try
		{
			File.Delete(string_0);
			return true;
		}
		catch
		{
		}
		string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
		try
		{
			File.Move(string_0, text);
		}
		catch
		{
			text = string_0;
		}
		return GClass605.GClass606.MoveFileEx(text, null, (GClass605.GEnum115)4);
	}

	// Token: 0x06002185 RID: 8581 RVA: 0x000B44CC File Offset: 0x000B26CC
	public static bool smethod_19(string string_0)
	{
		string_0 = GClass605.smethod_16(string_0);
		if (!File.Exists(string_0))
		{
			return true;
		}
		try
		{
			File.Delete(string_0);
			return true;
		}
		catch
		{
		}
		try
		{
			if (!Directory.Exists("_cleanup"))
			{
				Directory.CreateDirectory("_cleanup").Attributes |= FileAttributes.Hidden;
			}
			File.Move(string_0, "_cleanup/" + Guid.NewGuid().ToString());
			return true;
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x06002186 RID: 8582 RVA: 0x000B4568 File Offset: 0x000B2768
	public static string smethod_20(string string_0, bool bool_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(string_0.Length);
		foreach (char c in string_0)
		{
			if (c <= '~')
			{
				stringBuilder.Append(c);
			}
		}
		if (bool_0)
		{
			return stringBuilder.ToString().Trim();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06002187 RID: 8583 RVA: 0x000B45C4 File Offset: 0x000B27C4
	public static void smethod_21(string string_0, string string_1)
	{
		string_0 = GClass605.smethod_16(string_0);
		string_1 = GClass605.smethod_16(string_1);
		if (string_0 == string_1)
		{
			return;
		}
		foreach (string text in Directory.GetDirectories(string_0))
		{
			string text2 = text;
			text2 = Path.Combine(string_1, text2.Remove(0, 1 + text2.LastIndexOf(Path.DirectorySeparatorChar)));
			try
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text2);
				if ((new DirectoryInfo(text).Attributes & FileAttributes.Hidden) > (FileAttributes)0)
				{
					directoryInfo.Attributes |= FileAttributes.Hidden;
				}
			}
			catch
			{
			}
			GClass605.smethod_21(text, text2);
		}
		bool bool_;
		if (!(bool_ = Directory.Exists(string_1)))
		{
			DirectoryInfo directoryInfo2 = Directory.CreateDirectory(string_1);
			try
			{
				if ((new DirectoryInfo(string_0).Attributes & FileAttributes.Hidden) > (FileAttributes)0)
				{
					directoryInfo2.Attributes |= FileAttributes.Hidden;
				}
			}
			catch
			{
			}
		}
		foreach (string text3 in Directory.GetFiles(string_0))
		{
			string text4 = Path.Combine(string_1, Path.GetFileName(text3));
			if (!GClass605.smethod_15(text3, text4, bool_))
			{
				try
				{
					File.Copy(text3, text4);
					goto IL_102;
				}
				catch
				{
					goto IL_102;
				}
				goto IL_FC;
				IL_102:
				File.Delete(text3);
			}
			IL_FC:;
		}
		Directory.Delete(string_0, true);
	}

	// Token: 0x06002188 RID: 8584 RVA: 0x0001AEE7 File Offset: 0x000190E7
	public static string smethod_22(string string_0)
	{
		return Path.GetExtension(string_0).Trim(new char[]
		{
			'.'
		}).ToLower();
	}

	// Token: 0x06002189 RID: 8585 RVA: 0x000B470C File Offset: 0x000B290C
	public static GEnum114 smethod_23(string string_0)
	{
		GEnum114 result;
		try
		{
			string text = GClass605.smethod_22(string_0);
			uint num = GClass467.Method0301(text);
			if (num <= 2877453236U)
			{
				if (num <= 1191122858U)
				{
					if (num <= 333626681U)
					{
						if (num != 317839295U)
						{
							if (num != 333626681U)
							{
								goto IL_2FE;
							}
							if (text == "wav")
							{
								return (GEnum114)8;
							}
							goto IL_2FE;
						}
						else
						{
							if (text == "osz2")
							{
								return (GEnum114)2;
							}
							goto IL_2FE;
						}
					}
					else if (num != 334318229U)
					{
						if (num != 476447045U)
						{
							if (num == 1191122858U && text == "rar")
							{
								return (GEnum114)3;
							}
							goto IL_2FE;
						}
						else
						{
							if (text == "avi")
							{
								goto IL_303;
							}
							goto IL_2FE;
						}
					}
					else
					{
						if (text == "wmv")
						{
							goto IL_303;
						}
						goto IL_2FE;
					}
				}
				else if (num <= 1748353692U)
				{
					if (num != 1461503683U)
					{
						if (num != 1738962391U)
						{
							if (num == 1748353692U && text == "png")
							{
								goto IL_2EC;
							}
							goto IL_2FE;
						}
						else
						{
							if (text == "exe")
							{
								return (GEnum114)15;
							}
							goto IL_2FE;
						}
					}
					else
					{
						if (text == "db")
						{
							return (GEnum114)14;
						}
						goto IL_2FE;
					}
				}
				else if (num != 2625189937U)
				{
					if (num != 2641967556U)
					{
						if (num == 2877453236U && text == "zip")
						{
							return (GEnum114)4;
						}
						goto IL_2FE;
					}
					else
					{
						if (text == "mp4")
						{
							goto IL_303;
						}
						goto IL_2FE;
					}
				}
				else if (!(text == "mp3"))
				{
					goto IL_2FE;
				}
			}
			else if (num <= 3240126767U)
			{
				if (num <= 3105905815U)
				{
					if (num != 2921352006U)
					{
						if (num != 2971684863U)
						{
							if (num != 3105905815U)
							{
								goto IL_2FE;
							}
							if (text == "osz")
							{
								return (GEnum114)1;
							}
							goto IL_2FE;
						}
						else
						{
							if (text == "osr")
							{
								return (GEnum114)11;
							}
							goto IL_2FE;
						}
					}
					else
					{
						if (text == "osu")
						{
							return (GEnum114)0;
						}
						goto IL_2FE;
					}
				}
				else if (num != 3202323235U)
				{
					if (num != 3223349148U)
					{
						if (num != 3240126767U)
						{
							goto IL_2FE;
						}
						if (text == "osb")
						{
							return (GEnum114)9;
						}
						goto IL_2FE;
					}
					else
					{
						if (text == "osc")
						{
							return (GEnum114)6;
						}
						goto IL_2FE;
					}
				}
				else
				{
					if (text == "jpeg")
					{
						goto IL_2EC;
					}
					goto IL_2FE;
				}
			}
			else if (num <= 3426548884U)
			{
				if (num != 3270600603U)
				{
					if (num != 3357570100U)
					{
						if (num != 3426548884U || !(text == "ogg"))
						{
							goto IL_2FE;
						}
					}
					else
					{
						if (text == "osk")
						{
							return (GEnum114)10;
						}
						goto IL_2FE;
					}
				}
				else
				{
					if (text == "flv")
					{
						goto IL_303;
					}
					goto IL_2FE;
				}
			}
			else if (num != 3491882646U)
			{
				if (num != 3670499120U)
				{
					if (num == 4034509933U && text == "mpg")
					{
						goto IL_303;
					}
					goto IL_2FE;
				}
				else
				{
					if (text == "jpg")
					{
						goto IL_2EC;
					}
					goto IL_2FE;
				}
			}
			else
			{
				if (!(text == "m4v"))
				{
					goto IL_2FE;
				}
				goto IL_303;
			}
			return (GEnum114)7;
			IL_2EC:
			return (GEnum114)12;
			IL_2FE:
			return (GEnum114)16;
			IL_303:
			result = (GEnum114)13;
		}
		catch
		{
			result = (GEnum114)16;
		}
		return result;
	}

	// Token: 0x0600218A RID: 8586 RVA: 0x000B4A44 File Offset: 0x000B2C44
	public static int smethod_24(string string_0)
	{
		int num = string_0.Length;
		string[] array = Directory.GetFiles(string_0);
		foreach (string text in array)
		{
			if (text.Length > num)
			{
				num = text.Length;
			}
		}
		array = Directory.GetDirectories(string_0);
		for (int j = 0; j < array.Length; j++)
		{
			int num2 = GClass605.smethod_24(array[j]);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	// Token: 0x0600218B RID: 8587 RVA: 0x0001AF04 File Offset: 0x00019104
	public static string smethod_25(string string_0)
	{
		return GClass605.smethod_17(string_0.Trim(new char[]
		{
			'"'
		}));
	}

	// Token: 0x0600218C RID: 8588 RVA: 0x000B4AB4 File Offset: 0x000B2CB4
	public static byte[] smethod_26(string string_0)
	{
		int length = string_0.Length;
		byte[] array = new byte[length / 2];
		for (int i = 0; i < length; i += 2)
		{
			array[i / 2] = Convert.ToByte(string_0.Substring(i, 2), 16);
		}
		return array;
	}

	// Token: 0x0600218D RID: 8589 RVA: 0x000B4AF4 File Offset: 0x000B2CF4
	public unsafe static bool smethod_27(byte[] byte_0, byte[] byte_1)
	{
		if (byte_0 != null && byte_1 != null)
		{
			if (byte_0.Length == byte_1.Length)
			{
				byte* ptr;
				if (byte_0 != null && byte_0.Length != 0)
				{
					ptr = &byte_0[0];
				}
				else
				{
					ptr = null;
				}
				byte* ptr2;
				if (byte_1 != null && byte_1.Length != 0)
				{
					ptr2 = &byte_1[0];
				}
				else
				{
					ptr2 = null;
				}
				byte* ptr3 = ptr;
				byte* ptr4 = ptr2;
				int num = byte_0.Length;
				int i = 0;
				while (i < num / 8)
				{
					if (*(long*)ptr3 != *(long*)ptr4)
					{
						return false;
					}
					i++;
					ptr3 += 8;
					ptr4 += 8;
				}
				if ((num & 4) != 0)
				{
					if (*(int*)ptr3 != *(int*)ptr4)
					{
						return false;
					}
					ptr3 += 4;
					ptr4 += 4;
				}
				if ((num & 2) != 0)
				{
					if (*(short*)ptr3 != *(short*)ptr4)
					{
						return false;
					}
					ptr3 += 2;
					ptr4 += 2;
				}
				return (num & 1) == 0 || *ptr3 == *ptr4;
			}
		}
		return false;
	}

	// Token: 0x0600218E RID: 8590 RVA: 0x000B4BCC File Offset: 0x000B2DCC
	public static bool smethod_28(string string_0)
	{
		string string_ = (new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null).Translate(typeof(NTAccount)) as NTAccount).ToString();
		bool result;
		try
		{
			GClass605.smethod_7(string_0, string_, FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.NoPropagateInherit, AccessControlType.Allow);
			GClass605.smethod_7(string_0, string_, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.InheritOnly, AccessControlType.Allow);
			GClass605.smethod_14(string_0);
			return true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x0600218F RID: 8591 RVA: 0x000B4C3C File Offset: 0x000B2E3C
	private static string smethod_29(string string_0)
	{
		string text = GClass515.HasOwnDataDirectory ? (Path.GetFullPath(GClass515.DataDirectory).TrimEnd(new char[]
		{
			'\\'
		}) + "\\") : null;
		if (text != null && string_0.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			return GClass515.BackupDirectory;
		}
		return Path.Combine(Path.GetDirectoryName(string_0), "backups");
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x000B4C9C File Offset: 0x000B2E9C
	internal static string smethod_30(string string_0)
	{
		string fullPath = Path.GetFullPath(string_0);
		string text = GClass605.smethod_29(fullPath);
		string text2 = Path.Combine(text, Path.GetFileName(fullPath) + ".backup");
		string text3 = fullPath + ".backup";
		try
		{
			if (File.Exists(text3))
			{
				Directory.CreateDirectory(text);
				if (File.Exists(text2))
				{
					File.Delete(text3);
				}
				else
				{
					File.Move(text3, text2);
				}
			}
		}
		catch
		{
		}
		return text2;
	}

	// Token: 0x06002191 RID: 8593 RVA: 0x000B4D18 File Offset: 0x000B2F18
	public static void smethod_31(string string_0)
	{
		string fullPath = Path.GetFullPath(string_0);
		string text = GClass605.smethod_29(fullPath);
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, Path.GetFileName(fullPath) + "." + DateTime.Now.Ticks.ToString() + ".bak");
		if (File.Exists(string_0) && !File.Exists(text2))
		{
			File.Move(string_0, text2);
		}
	}

	// Token: 0x06002192 RID: 8594 RVA: 0x000B4D80 File Offset: 0x000B2F80
	public static string smethod_32(string string_0, string string_1)
	{
		string_0 = GClass605.smethod_17(string_0).TrimEnd(new char[]
		{
			'/'
		});
		string_1 = GClass605.smethod_17(string_1).TrimEnd(new char[]
		{
			'/'
		});
		if (string_0.Length < string_1.Length + 1 || string_0[string_1.Length] != '/' || !string_0.StartsWith(string_1))
		{
			throw new ArgumentException(string_0 + " isn't contained in " + string_1);
		}
		return string_0.Substring(string_1.Length + 1);
	}

	// Token: 0x06002193 RID: 8595 RVA: 0x0001AF1C File Offset: 0x0001911C
	public static string smethod_33(string string_0)
	{
		string text = Path.Combine(Path.GetTempPath(), "osu!");
		Directory.CreateDirectory(text);
		return Path.Combine(text, string_0);
	}

	// Token: 0x06002194 RID: 8596 RVA: 0x000B4E08 File Offset: 0x000B3008
	public static string smethod_34(string string_0)
	{
		int num = string_0.LastIndexOf('.');
		if (num != -1)
		{
			return string_0.Substring(0, num);
		}
		return string_0;
	}

	// Token: 0x02000434 RID: 1076
	public enum GEnum115
	{

	}

	// Token: 0x02000435 RID: 1077
	public static class GClass606
	{
		// Token: 0x06002195 RID: 8597
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool MoveFileEx(string string_0, string string_1, GClass605.GEnum115 genum115_0);
	}
}
