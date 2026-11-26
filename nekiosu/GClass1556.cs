using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

// Token: 0x02000BE9 RID: 3049
public sealed class GClass1556 : IDisposable, GInterface3
{
	// Token: 0x0600534C RID: 21324 RVA: 0x0020EDCC File Offset: 0x0020CFCC
	protected GClass1556(bool bool_2, GClass25 gclass25_0)
	{
		if (gclass25_0 == null)
		{
			throw new ArgumentNullException("parameters");
		}
		int int_ = gclass25_0.GetRecoveredType01460030_115().Method0812();
		this.int_0 = GClass1556.smethod_3(int_);
		this.method_0(GClass1556.smethod_1(int_, bool_2));
		this.method_1(GClass1556.smethod_2(int_, bool_2));
		GClass1571.smethod_0(GClass1571.NCryptOpenStorageProvider(out this.gclass1573_0, "Microsoft Software Key Storage Provider", 0U));
		string string_;
		byte[] array = this.method_3(gclass25_0, out string_);
		GClass1571.smethod_0(GClass1571.NCryptImportKey(this.gclass1573_0, IntPtr.Zero, string_, IntPtr.Zero, out this.gclass1572_0, array, array.Length, 64U));
	}

	// Token: 0x0600534D RID: 21325 RVA: 0x0020EE68 File Offset: 0x0020D068
	public static GClass1556 smethod_0(bool bool_2, GClass25 gclass25_0)
	{
		if (!GClass1556.bool_0)
		{
			return null;
		}
		if (!GClass1590.smethod_1())
		{
			GClass1556.bool_0 = false;
			return null;
		}
		GClass1556 gclass = null;
		GClass1556 result;
		try
		{
			gclass = new GClass1556(bool_2, gclass25_0);
			result = gclass;
		}
		catch
		{
			if (gclass != null)
			{
				gclass.Dispose();
			}
			GClass1556.bool_0 = false;
			result = null;
		}
		return result;
	}

	// Token: 0x0600534E RID: 21326 RVA: 0x00039AFE File Offset: 0x00037CFE
	private void method_0(int int_3)
	{
		this.int_1 = int_3;
	}

	// Token: 0x0600534F RID: 21327 RVA: 0x00039B07 File Offset: 0x00037D07
	[CompilerGenerated]
	public int GetOutputBlockSize()
	{
		return this.int_2;
	}

	// Token: 0x06005350 RID: 21328 RVA: 0x00039B0F File Offset: 0x00037D0F
	private void method_1(int int_3)
	{
		this.int_2 = int_3;
	}

	// Token: 0x06005351 RID: 21329 RVA: 0x00007057 File Offset: 0x00005257
	private static int smethod_1(int int_3, bool bool_2)
	{
		if (!bool_2)
		{
			return (int_3 + 7) / 8;
		}
		return (int_3 - 1) / 8;
	}

	// Token: 0x06005352 RID: 21330 RVA: 0x00007067 File Offset: 0x00005267
	private static int smethod_2(int int_3, bool bool_2)
	{
		if (!bool_2)
		{
			return (int_3 - 1) / 8;
		}
		return (int_3 + 7) / 8;
	}

	// Token: 0x06005353 RID: 21331 RVA: 0x00039B18 File Offset: 0x00037D18
	private static int smethod_3(int int_3)
	{
		return (int_3 + 7) / 8;
	}

	// Token: 0x06005354 RID: 21332 RVA: 0x00039B1F File Offset: 0x00037D1F
	private void method_2()
	{
		if (!this.bool_1)
		{
			this.byte_0 = new byte[this.int_0];
			this.byte_1 = new byte[this.int_0];
			this.bool_1 = true;
		}
	}

	// Token: 0x06005355 RID: 21333 RVA: 0x0020EEC0 File Offset: 0x0020D0C0
	public int TransformBlock(byte[] byte_2, int int_3, int int_4, byte[] byte_3, int int_5, RandomNumberGenerator randomNumberGenerator_0)
	{
		this.method_2();
		byte[] array = this.byte_0;
		int num = array.Length - int_4;
		if (num > 0)
		{
			Array.Clear(array, 0, num);
		}
		Buffer.BlockCopy(byte_2, int_3, array, num, int_4);
		int num2;
		GClass1571.smethod_0(GClass1571.NCryptEncrypt(this.gclass1572_0, array, array.Length, IntPtr.Zero, this.byte_1, this.int_0, out num2, 1));
		int outputBlockSize = this.GetOutputBlockSize();
		int srcOffset = num2 - outputBlockSize;
		Buffer.BlockCopy(this.byte_1, srcOffset, byte_3, int_5, outputBlockSize);
		return outputBlockSize;
	}

	// Token: 0x06005356 RID: 21334 RVA: 0x00039B52 File Offset: 0x00037D52
	protected byte[] method_3(GClass25 gclass25_0, out string string_0)
	{
		string_0 = "RSAPUBLICBLOB";
		return GClass1556.smethod_4(gclass25_0);
	}

	// Token: 0x06005357 RID: 21335 RVA: 0x0020EF40 File Offset: 0x0020D140
	protected static byte[] smethod_4(GClass25 gclass25_0)
	{
		int num = Marshal.SizeOf(typeof(GClass1571.GStruct157));
		byte[] array = new byte[num + gclass25_0.GetRecoveredType01460031_116().Method0835() + gclass25_0.GetRecoveredType01460030_115().Method0835()];
		GClass1556.smethod_5(new GClass1571.GStruct157
		{
			uint_0 = 826364754U,
			int_0 = gclass25_0.GetRecoveredType01460030_115().Method0812(),
			int_1 = gclass25_0.GetRecoveredType01460031_116().Method0835(),
			int_2 = gclass25_0.GetRecoveredType01460030_115().Method0835()
		}, array, 0);
		int num2 = num;
		num2 += gclass25_0.GetRecoveredType01460031_116().Method0836(array, num2);
		num2 += gclass25_0.GetRecoveredType01460030_115().Method0836(array, num2);
		return array;
	}

	// Token: 0x06005358 RID: 21336 RVA: 0x0020EFF0 File Offset: 0x0020D1F0
	protected static void smethod_5(GClass1571.GStruct157 gstruct157_0, byte[] byte_2, int int_3)
	{
		int num = Marshal.SizeOf(gstruct157_0);
		if (int_3 + num > byte_2.Length)
		{
			throw new ArgumentException("blob");
		}
		try
		{
		}
		finally
		{
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			Marshal.StructureToPtr(gstruct157_0, intPtr, false);
			Marshal.Copy(intPtr, byte_2, int_3, num);
			Marshal.DestroyStructure(intPtr, typeof(GClass1571.GStruct157));
			Marshal.FreeHGlobal(intPtr);
		}
	}

	// Token: 0x06005359 RID: 21337 RVA: 0x00039B61 File Offset: 0x00037D61
	public void Dispose()
	{
		if (this.gclass1573_0 != null)
		{
			this.gclass1573_0.Dispose();
			this.gclass1573_0 = null;
		}
		if (this.gclass1572_0 != null)
		{
			this.gclass1572_0.Dispose();
			this.gclass1572_0 = null;
		}
	}

	// Token: 0x0600535A RID: 21338 RVA: 0x00039B97 File Offset: 0x00037D97
	[CompilerGenerated]
	public int GetInputBlockSize()
	{
		return this.int_1;
	}

	// Token: 0x04003F4D RID: 16205
	private static bool bool_0 = true;

	// Token: 0x04003F4E RID: 16206
	protected GClass1571.GClass1573 gclass1573_0;

	// Token: 0x04003F4F RID: 16207
	protected GClass1571.GClass1572 gclass1572_0;

	// Token: 0x04003F50 RID: 16208
	protected int int_0;

	// Token: 0x04003F51 RID: 16209
	private int int_1;

	// Token: 0x04003F52 RID: 16210
	private int int_2;

	// Token: 0x04003F53 RID: 16211
	private byte[] byte_0;

	// Token: 0x04003F54 RID: 16212
	private byte[] byte_1;

	// Token: 0x04003F55 RID: 16213
	private bool bool_1;
}
