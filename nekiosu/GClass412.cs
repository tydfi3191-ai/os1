using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002D9 RID: 729
[ComVisible(false)]
public sealed class GClass412 : GClass411
{
	// Token: 0x060015E2 RID: 5602 RVA: 0x00013D87 File Offset: 0x00011F87
	public GClass412(string string_0, long long_0, long long_1) : base(string_0)
	{
		this.SetMinSize(long_0);
		this.SetMaxSize(long_1);
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x00077228 File Offset: 0x00075428
	public override bool Method11363(string string_0)
	{
		bool result;
		if (result = base.Method11363(string_0))
		{
			long length = new FileInfo(string_0).Length;
			result = (this.GetMinSize() <= length && this.GetMaxSize() >= length);
		}
		return result;
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x00013DAD File Offset: 0x00011FAD
	public long GetMinSize()
	{
		return this.minSize;
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x00013DB5 File Offset: 0x00011FB5
	public void SetMinSize(long long_0)
	{
		if (long_0 < 0L || this.maxSize < long_0)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.minSize = long_0;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x00013DDE File Offset: 0x00011FDE
	public long GetMaxSize()
	{
		return this.maxSize;
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x00013DE6 File Offset: 0x00011FE6
	public void SetMaxSize(long long_0)
	{
		if (long_0 < 0L || this.minSize > long_0)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.maxSize = long_0;
	}

	// Token: 0x04000A5D RID: 2653
	private long minSize;

	// Token: 0x04000A5E RID: 2654
	private long maxSize = long.MaxValue;
}
