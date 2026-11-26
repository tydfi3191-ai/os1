using System;
using System.Runtime.InteropServices;

// Token: 0x02000BD9 RID: 3033
public struct GStruct156 : IDisposable
{
	// Token: 0x06005304 RID: 21252 RVA: 0x0020E770 File Offset: 0x0020C970
	public GStruct156(GStruct167 gstruct167_0)
	{
		this.uint_0 = (uint)Marshal.SizeOf(typeof(GStruct156));
		this.intptr_2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GStruct167)));
		Marshal.StructureToPtr(gstruct167_0, this.intptr_2, false);
		this.genum233_0 = (GEnum233)1;
		this.intptr_0 = IntPtr.Zero;
		this.intptr_1 = IntPtr.Zero;
		this.genum231_0 = (GEnum231)2;
		this.genum11_0 = (GEnum11)0;
		this.genum12_0 = (GEnum12)0;
		this.intptr_3 = IntPtr.Zero;
		this.intptr_4 = IntPtr.Zero;
		this.genum230_0 = (GEnum230)256;
		this.genum232_0 = (GEnum232)0;
	}

	// Token: 0x06005305 RID: 21253 RVA: 0x00039911 File Offset: 0x00037B11
	public void Dispose()
	{
		this.method_0(true);
	}

	// Token: 0x06005306 RID: 21254 RVA: 0x0020E818 File Offset: 0x0020CA18
	private void method_0(bool bool_0)
	{
		if (this.genum233_0 == (GEnum233)1)
		{
			GStruct167 gstruct = default(GStruct167);
			Marshal.PtrToStructure(this.intptr_2, gstruct);
			gstruct.Dispose();
			Marshal.DestroyStructure(this.intptr_2, typeof(GStruct167));
		}
		Marshal.FreeHGlobal(this.intptr_2);
	}

	// Token: 0x04003F26 RID: 16166
	public uint uint_0;

	// Token: 0x04003F27 RID: 16167
	public IntPtr intptr_0;

	// Token: 0x04003F28 RID: 16168
	public IntPtr intptr_1;

	// Token: 0x04003F29 RID: 16169
	public GEnum231 genum231_0;

	// Token: 0x04003F2A RID: 16170
	public GEnum11 genum11_0;

	// Token: 0x04003F2B RID: 16171
	public GEnum233 genum233_0;

	// Token: 0x04003F2C RID: 16172
	public IntPtr intptr_2;

	// Token: 0x04003F2D RID: 16173
	public GEnum12 genum12_0;

	// Token: 0x04003F2E RID: 16174
	public IntPtr intptr_3;

	// Token: 0x04003F2F RID: 16175
	private IntPtr intptr_4;

	// Token: 0x04003F30 RID: 16176
	public GEnum230 genum230_0;

	// Token: 0x04003F31 RID: 16177
	public GEnum232 genum232_0;
}
