using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000BFF RID: 3071
public static class GClass1571
{
	// Token: 0x060053B9 RID: 21433 RVA: 0x0020F9F0 File Offset: 0x0020DBF0
	public static void smethod_0(uint uint_0)
	{
		if (uint_0 != 0U)
		{
			uint num = uint_0;
			throw new InvalidOperationException(num.ToString());
		}
	}

	// Token: 0x060053BA RID: 21434
	[DllImport("ncrypt.dll")]
	public static extern uint NCryptFreeObject(IntPtr intptr_0);

	// Token: 0x060053BB RID: 21435
	[DllImport("ncrypt.dll")]
	public static extern uint NCryptEncrypt(GClass1571.GClass1572 gclass1572_0, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_0, int int_0, IntPtr intptr_0, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_1, int int_1, out int int_2, int int_3);

	// Token: 0x060053BC RID: 21436
	[DllImport("ncrypt.dll", CharSet = CharSet.Unicode)]
	public static extern uint NCryptImportKey(GClass1571.GClass1573 gclass1573_0, IntPtr intptr_0, string string_0, IntPtr intptr_1, out GClass1571.GClass1572 gclass1572_0, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_0, int int_0, uint uint_0);

	// Token: 0x060053BD RID: 21437
	[DllImport("ncrypt.dll", CharSet = CharSet.Unicode)]
	public static extern uint NCryptOpenStorageProvider(out GClass1571.GClass1573 gclass1573_0, string string_0, uint uint_0);

	// Token: 0x02000C00 RID: 3072
	[SecurityCritical]
	public sealed class GClass1572 : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060053BE RID: 21438 RVA: 0x00039DBF File Offset: 0x00037FBF
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x060053BF RID: 21439 RVA: 0x00039DD1 File Offset: 0x00037FD1
		public GClass1572() : base(true)
		{
		}

		// Token: 0x060053C0 RID: 21440 RVA: 0x00039DDA File Offset: 0x00037FDA
		protected override bool ReleaseHandle()
		{
			return GClass1571.NCryptFreeObject(this.handle) == 0U;
		}
	}

	// Token: 0x02000C01 RID: 3073
	public struct GStruct157
	{
		// Token: 0x04003F80 RID: 16256
		public uint uint_0;

		// Token: 0x04003F81 RID: 16257
		public int int_0;

		// Token: 0x04003F82 RID: 16258
		public int int_1;

		// Token: 0x04003F83 RID: 16259
		public int int_2;

		// Token: 0x04003F84 RID: 16260
		public int int_3;

		// Token: 0x04003F85 RID: 16261
		public int int_4;
	}

	// Token: 0x02000C02 RID: 3074
	[SecurityCritical]
	public sealed class GClass1573 : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060053C1 RID: 21441 RVA: 0x00039DBF File Offset: 0x00037FBF
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x00039DD1 File Offset: 0x00037FD1
		public GClass1573() : base(true)
		{
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x00039DDA File Offset: 0x00037FDA
		protected override bool ReleaseHandle()
		{
			return GClass1571.NCryptFreeObject(this.handle) == 0U;
		}
	}
}
