using System;
using System.Runtime.InteropServices;

// Token: 0x0200008D RID: 141
public sealed class GClass41 : IDisposable
{
	// Token: 0x060002EB RID: 747 RVA: 0x0000753C File Offset: 0x0000573C
	internal GClass41(IntPtr intptr_0, GEnum95 genum95_0)
	{
		this._recoveredType08491322 = genum95_0;
		this.intPtr2 = intptr_0;
	}

	// Token: 0x060002EC RID: 748 RVA: 0x00041170 File Offset: 0x0003F370
	~GClass41()
	{
		this.Method1930(false);
	}

	// Token: 0x060002ED RID: 749 RVA: 0x000411A0 File Offset: 0x0003F3A0
	private void Method1930(bool bool_0)
	{
		if (this.intPtr2 != IntPtr.Zero)
		{
			if (this._recoveredType08491322 == (GEnum95)0)
			{
				Marshal.FreeHGlobal(this.intPtr2);
			}
			else if (this._recoveredType08491322 == (GEnum95)1)
			{
				Marshal.FreeCoTaskMem(this.intPtr2);
			}
			this.intPtr2 = IntPtr.Zero;
		}
		if (bool_0)
		{
			GC.SuppressFinalize(this);
		}
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00007552 File Offset: 0x00005752
	public void Dispose()
	{
		this.Method1930(true);
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0000755B File Offset: 0x0000575B
	public static implicit operator IntPtr(GClass41 gclass41_0)
	{
		return gclass41_0.intPtr2;
	}

	// Token: 0x04000345 RID: 837
	private IntPtr intPtr2;

	// Token: 0x04000346 RID: 838
	private GEnum95 _recoveredType08491322;
}
