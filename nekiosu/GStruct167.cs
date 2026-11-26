using System;
using System.Runtime.InteropServices;

// Token: 0x02000C28 RID: 3112
public struct GStruct167 : IDisposable
{
	// Token: 0x06005441 RID: 21569 RVA: 0x0020FDE4 File Offset: 0x0020DFE4
	public GStruct167(string string_1, Guid guid_0)
	{
		this.uint_0 = (uint)Marshal.SizeOf(typeof(GStruct167));
		this.string_0 = string_1;
		if (guid_0 != Guid.Empty)
		{
			this.intptr_1 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Guid)));
			Marshal.StructureToPtr(guid_0, this.intptr_1, true);
		}
		else
		{
			this.intptr_1 = IntPtr.Zero;
		}
		this.intptr_0 = IntPtr.Zero;
	}

	// Token: 0x06005442 RID: 21570 RVA: 0x00039FD6 File Offset: 0x000381D6
	public void Dispose()
	{
		this.method_0(true);
	}

	// Token: 0x06005443 RID: 21571 RVA: 0x00039FDF File Offset: 0x000381DF
	private void method_0(bool bool_0)
	{
		if (this.intptr_1 != IntPtr.Zero)
		{
			Marshal.DestroyStructure(this.intptr_1, typeof(Guid));
			Marshal.FreeHGlobal(this.intptr_1);
		}
	}

	// Token: 0x04004055 RID: 16469
	public uint uint_0;

	// Token: 0x04004056 RID: 16470
	[MarshalAs(UnmanagedType.LPTStr)]
	public string string_0;

	// Token: 0x04004057 RID: 16471
	public IntPtr intptr_0;

	// Token: 0x04004058 RID: 16472
	public IntPtr intptr_1;
}
