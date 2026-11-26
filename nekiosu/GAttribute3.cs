using System;
using System.Runtime.InteropServices;

// Token: 0x020000F9 RID: 249
[ComVisible(false)]
[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
public sealed class GAttribute3 : GAttribute0
{
	// Token: 0x1700007B RID: 123
	// (get) Token: 0x06000882 RID: 2178 RVA: 0x0000B5D6 File Offset: 0x000097D6
	// (set) Token: 0x06000883 RID: 2179 RVA: 0x0000B5DE File Offset: 0x000097DE
	public bool Flag8459
	{
		get
		{
			return this.flag2;
		}
		set
		{
			this.flag2 = value;
		}
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0000B598 File Offset: 0x00009798
	public GAttribute3()
	{
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x0000B5E7 File Offset: 0x000097E7
	public GAttribute3(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0000B5AF File Offset: 0x000097AF
	[GAttribute18(1)]
	public GAttribute3(string string_0) : base(string_0)
	{
	}

	// Token: 0x040004BF RID: 1215
	private bool flag2;
}
