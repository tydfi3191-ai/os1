using System;
using System.Runtime.InteropServices;

// Token: 0x02000014 RID: 20
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass9 : IDisposable
{
	// Token: 0x06000050 RID: 80 RVA: 0x0003B690 File Offset: 0x00039890
	public GClass9(int int_0)
	{
		this.intPtr = IntPtr.Zero;
		this._recoveredType0341Array5575 = new GEnum0[int_0];
		for (int i = 0; i < int_0; i++)
		{
			this._recoveredType0341Array5575[i] = (GEnum0)(1 << i);
		}
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0003B6D4 File Offset: 0x000398D4
	public GClass9(params GEnum0[] genum0_0)
	{
		this.intPtr = IntPtr.Zero;
		this._recoveredType0341Array5575 = new GEnum0[genum0_0.Length];
		for (int i = 0; i < genum0_0.Length; i++)
		{
			this._recoveredType0341Array5575[i] = genum0_0[i];
		}
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0003B71C File Offset: 0x0003991C
	internal void Method7035()
	{
		if (this.gCHandle.IsAllocated)
		{
			this.gCHandle.Free();
			this.intPtr = IntPtr.Zero;
		}
		int[] array = new int[this._recoveredType0341Array5575.Length];
		for (int i = 0; i < this._recoveredType0341Array5575.Length; i++)
		{
			array[i] = (int)this._recoveredType0341Array5575[i];
		}
		this.gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		this.intPtr = this.gCHandle.AddrOfPinnedObject();
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0003B798 File Offset: 0x00039998
	internal void Method7036()
	{
		if (this.intPtr != IntPtr.Zero)
		{
			int[] array = new int[this._recoveredType0341Array5575.Length];
			Marshal.Copy(this.intPtr, array, 0, array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				this._recoveredType0341Array5575[i] = (GEnum0)array[i];
			}
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00006B39 File Offset: 0x00004D39
	public void Dispose()
	{
		if (this.gCHandle.IsAllocated)
		{
			this.gCHandle.Free();
			this.intPtr = IntPtr.Zero;
		}
	}

	// Token: 0x04000037 RID: 55
	private IntPtr intPtr;

	// Token: 0x04000038 RID: 56
	private GCHandle gCHandle;

	// Token: 0x04000039 RID: 57
	public GEnum0[] _recoveredType0341Array5575;
}
