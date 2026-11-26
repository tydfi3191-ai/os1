using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x0200096F RID: 2415
public sealed class GClass1273
{
	// Token: 0x0600440F RID: 17423
	[DllImport("crypt32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptProtectData(ref GClass1273.GStruct134 gstruct134_0, string string_0, ref GClass1273.GStruct134 gstruct134_1, IntPtr intptr_1, ref GClass1273.GStruct135 gstruct135_0, int int_0, ref GClass1273.GStruct134 gstruct134_2);

	// Token: 0x06004410 RID: 17424
	[DllImport("crypt32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptUnprotectData(ref GClass1273.GStruct134 gstruct134_0, ref string string_0, ref GClass1273.GStruct134 gstruct134_1, IntPtr intptr_1, ref GClass1273.GStruct135 gstruct135_0, int int_0, ref GClass1273.GStruct134 gstruct134_2);

	// Token: 0x06004411 RID: 17425 RVA: 0x00030B3E File Offset: 0x0002ED3E
	private static void smethod_0(ref GClass1273.GStruct135 gstruct135_0)
	{
		gstruct135_0.int_0 = Marshal.SizeOf(typeof(GClass1273.GStruct135));
		gstruct135_0.int_1 = 0;
		gstruct135_0.intptr_0 = GClass1273.intptr_0;
		gstruct135_0.string_0 = null;
	}

	// Token: 0x06004412 RID: 17426 RVA: 0x001BABB8 File Offset: 0x001B8DB8
	private static void smethod_1(byte[] byte_0, ref GClass1273.GStruct134 gstruct134_0)
	{
		if (byte_0 == null)
		{
			byte_0 = new byte[0];
		}
		gstruct134_0.intptr_0 = Marshal.AllocHGlobal(byte_0.Length);
		if (gstruct134_0.intptr_0 == IntPtr.Zero)
		{
			throw new Exception("Unable to allocate data buffer for BLOB structure.");
		}
		gstruct134_0.int_0 = byte_0.Length;
		Marshal.Copy(byte_0, 0, gstruct134_0.intptr_0, byte_0.Length);
	}

	// Token: 0x06004413 RID: 17427 RVA: 0x00030B6E File Offset: 0x0002ED6E
	public static string smethod_2(GClass1273.GEnum178 genum178_1, string string_0, string string_1, string string_2)
	{
		if (string_0 == null)
		{
			string_0 = string.Empty;
		}
		if (string_1 == null)
		{
			string_1 = string.Empty;
		}
		return Convert.ToBase64String(GClass1273.smethod_3(genum178_1, Encoding.UTF8.GetBytes(string_0), Encoding.UTF8.GetBytes(string_1), string_2));
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x001BAC14 File Offset: 0x001B8E14
	public static byte[] smethod_3(GClass1273.GEnum178 genum178_1, byte[] byte_0, byte[] byte_1, string string_0)
	{
		if (byte_0 == null)
		{
			byte_0 = new byte[0];
		}
		if (byte_1 == null)
		{
			byte_1 = new byte[0];
		}
		if (string_0 == null)
		{
			string_0 = string.Empty;
		}
		GClass1273.GStruct134 gstruct = default(GClass1273.GStruct134);
		GClass1273.GStruct134 gstruct2 = default(GClass1273.GStruct134);
		GClass1273.GStruct134 gstruct3 = default(GClass1273.GStruct134);
		GClass1273.GStruct135 gstruct4 = default(GClass1273.GStruct135);
		GClass1273.smethod_0(ref gstruct4);
		byte[] result;
		try
		{
			try
			{
				GClass1273.smethod_1(byte_0, ref gstruct);
			}
			catch (Exception innerException)
			{
				throw new Exception("Cannot initialize plaintext BLOB.", innerException);
			}
			try
			{
				GClass1273.smethod_1(byte_1, ref gstruct3);
			}
			catch (Exception innerException2)
			{
				throw new Exception("Cannot initialize entropy BLOB.", innerException2);
			}
			int num = 1;
			if (genum178_1 == (GClass1273.GEnum178)2)
			{
				num |= 4;
			}
			if (!GClass1273.CryptProtectData(ref gstruct, string_0, ref gstruct3, IntPtr.Zero, ref gstruct4, num, ref gstruct2))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				throw new Exception("CryptProtectData failed.", new Win32Exception(lastWin32Error));
			}
			byte[] array = new byte[gstruct2.int_0];
			Marshal.Copy(gstruct2.intptr_0, array, 0, gstruct2.int_0);
			result = array;
		}
		catch (Exception innerException3)
		{
			throw new Exception("DPAPI was unable to encrypt data.", innerException3);
		}
		finally
		{
			if (gstruct.intptr_0 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(gstruct.intptr_0);
			}
			if (gstruct2.intptr_0 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(gstruct2.intptr_0);
			}
			if (gstruct3.intptr_0 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(gstruct3.intptr_0);
			}
		}
		return result;
	}

	// Token: 0x06004415 RID: 17429 RVA: 0x00030BA6 File Offset: 0x0002EDA6
	public static string smethod_4(string string_0, string string_1, out string string_2)
	{
		if (string_1 == null)
		{
			string_1 = string.Empty;
		}
		return Encoding.UTF8.GetString(GClass1273.smethod_5(Convert.FromBase64String(string_0), Encoding.UTF8.GetBytes(string_1), out string_2));
	}

	// Token: 0x06004416 RID: 17430 RVA: 0x001BAD9C File Offset: 0x001B8F9C
	public static byte[] smethod_5(byte[] byte_0, byte[] byte_1, out string string_0)
	{
		GClass1273.GStruct134 gstruct = default(GClass1273.GStruct134);
		GClass1273.GStruct134 gstruct2 = default(GClass1273.GStruct134);
		GClass1273.GStruct134 gstruct3 = default(GClass1273.GStruct134);
		GClass1273.GStruct135 gstruct4 = default(GClass1273.GStruct135);
		GClass1273.smethod_0(ref gstruct4);
		string_0 = string.Empty;
		byte[] result;
		try
		{
			try
			{
				GClass1273.smethod_1(byte_0, ref gstruct2);
			}
			catch (Exception innerException)
			{
				throw new Exception("Cannot initialize ciphertext BLOB.", innerException);
			}
			try
			{
				GClass1273.smethod_1(byte_1, ref gstruct3);
			}
			catch (Exception innerException2)
			{
				throw new Exception("Cannot initialize entropy BLOB.", innerException2);
			}
			if (!GClass1273.CryptUnprotectData(ref gstruct2, ref string_0, ref gstruct3, IntPtr.Zero, ref gstruct4, 1, ref gstruct))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				throw new Exception("CryptUnprotectData failed.", new Win32Exception(lastWin32Error));
			}
			byte[] array = new byte[gstruct.int_0];
			Marshal.Copy(gstruct.intptr_0, array, 0, gstruct.int_0);
			result = array;
		}
		catch (Exception innerException3)
		{
			throw new Exception("DPAPI was unable to decrypt data.", innerException3);
		}
		finally
		{
			if (gstruct.intptr_0 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(gstruct.intptr_0);
			}
			if (gstruct2.intptr_0 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(gstruct2.intptr_0);
			}
			if (gstruct3.intptr_0 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(gstruct3.intptr_0);
			}
		}
		return result;
	}

	// Token: 0x040031E3 RID: 12771
	private static IntPtr intptr_0 = (IntPtr)0;

	// Token: 0x040031E4 RID: 12772
	private static GClass1273.GEnum178 genum178_0 = (GClass1273.GEnum178)1;

	// Token: 0x02000970 RID: 2416
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct GStruct134
	{
		// Token: 0x040031E5 RID: 12773
		public int int_0;

		// Token: 0x040031E6 RID: 12774
		public IntPtr intptr_0;
	}

	// Token: 0x02000971 RID: 2417
	public enum GEnum178
	{

	}

	// Token: 0x02000972 RID: 2418
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct GStruct135
	{
		// Token: 0x040031E8 RID: 12776
		public int int_0;

		// Token: 0x040031E9 RID: 12777
		public int int_1;

		// Token: 0x040031EA RID: 12778
		public IntPtr intptr_0;

		// Token: 0x040031EB RID: 12779
		public string string_0;
	}
}
