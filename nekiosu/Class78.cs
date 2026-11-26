using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

// Token: 0x0200069A RID: 1690
[Attribute2]
internal static class Class78
{
	// Token: 0x060032AE RID: 12974 RVA: 0x0014CC9C File Offset: 0x0014AE9C
	internal static string smethod_0(string string_0)
	{
		byte[] array;
		using (MD5 md = MD5.Create())
		{
			array = md.ComputeHash(Encoding.UTF8.GetBytes((string_0 ?? string.Empty).Trim().ToLowerInvariant()));
		}
		StringBuilder stringBuilder = new StringBuilder("profile_");
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		string picturesDirectory = GClass515.PicturesDirectory;
		StringBuilder stringBuilder2 = stringBuilder;
		string text = Path.Combine(picturesDirectory, ((stringBuilder2 != null) ? stringBuilder2.ToString() : null) + ".jpg");
		string path = GClass1279.smethod_0();
		StringBuilder stringBuilder3 = stringBuilder;
		string text2 = Path.Combine(path, ((stringBuilder3 != null) ? stringBuilder3.ToString() : null) + ".jpg");
		try
		{
			if (!File.Exists(text) && File.Exists(text2))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(text));
				File.Move(text2, text);
			}
		}
		catch (Exception)
		{
		}
		return text;
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x00026011 File Offset: 0x00024211
	internal static bool smethod_1(string string_0)
	{
		return !string.IsNullOrWhiteSpace(string_0) && File.Exists(Class78.smethod_0(string_0));
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x0014CDA8 File Offset: 0x0014AFA8
	internal static void smethod_2(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			GClass1233.smethod_4("Set a profile name first.", GStruct88.Orange, 4000, null);
			return;
		}
		string fileName;
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.Title = "Choose a picture for the profile " + string_0;
			openFileDialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*";
			openFileDialog.RestoreDirectory = true;
			if (GClass1187.smethod_35(openFileDialog) != DialogResult.OK)
			{
				return;
			}
			fileName = openFileDialog.FileName;
		}
		string text = Class78.smethod_0(string_0);
		string text2 = text + ".tmp";
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			File.Copy(fileName, text2, true);
			GClass1294.smethod_1(text2, 256, 256);
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Move(text2, text);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "setting a profile picture from " + fileName, GEnum206.Runtime);
			GClass1233.smethod_4("This image could not be used as a profile picture.", GStruct88.OrangeRed, 5000, null);
			Class78.smethod_5(text2);
			return;
		}
		Class78.smethod_4();
		GClass1233.smethod_4("Profile picture set for " + string_0 + ".", GStruct88.YellowGreen, 3000, null);
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x0014CEDC File Offset: 0x0014B0DC
	internal static void smethod_3(string string_0, byte[] byte_0)
	{
		string text = Class78.smethod_0(string_0);
		string text2 = text + ".tmp";
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			File.WriteAllBytes(text2, byte_0);
			GClass1294.smethod_1(text2, 256, 256);
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Move(text2, text);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "setting a profile picture", GEnum206.Runtime);
			Class78.smethod_5(text2);
			return;
		}
		Class78.smethod_4();
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x00026028 File Offset: 0x00024228
	internal static void Remove(string string_0)
	{
		Class78.smethod_5(Class78.smethod_0(string_0));
		Class78.smethod_4();
	}

	// Token: 0x060032B3 RID: 12979 RVA: 0x0014CF60 File Offset: 0x0014B160
	internal static void Move(string string_0, string string_1)
	{
		string text = Class78.smethod_0(string_0);
		string text2 = Class78.smethod_0(string_1);
		if (!(text == text2) && File.Exists(text))
		{
			try
			{
				Class78.smethod_5(text2);
				File.Move(text, text2);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "moving a profile picture", GEnum206.Runtime);
			}
			Class78.smethod_4();
			return;
		}
	}

	// Token: 0x060032B4 RID: 12980 RVA: 0x0014CFC0 File Offset: 0x0014B1C0
	internal static void Copy(string string_0, string string_1)
	{
		string text = Class78.smethod_0(string_0);
		if (!File.Exists(text))
		{
			return;
		}
		try
		{
			File.Copy(text, Class78.smethod_0(string_1), true);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "copying a profile picture", GEnum206.Runtime);
		}
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x0002603A File Offset: 0x0002423A
	internal static void smethod_4()
	{
		GClass1279 gclass1279_ = GClass1187.gclass1279_0;
		if (gclass1279_ == null)
		{
			return;
		}
		gclass1279_.method_7();
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x0014D00C File Offset: 0x0014B20C
	private static void smethod_5(string string_0)
	{
		try
		{
			if (File.Exists(string_0))
			{
				File.Delete(string_0);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0400257B RID: 9595
	private const int int_0 = 256;
}
