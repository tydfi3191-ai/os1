using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x020003AC RID: 940
[ComVisible(false)]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class GAttribute20 : Attribute
{
	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000185ED File Offset: 0x000167ED
	// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x000185F5 File Offset: 0x000167F5
	public bool WriteData
	{
		[CompilerGenerated]
		get
		{
			return this.flag;
		}
		[CompilerGenerated]
		set
		{
			this.flag = value;
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000185FE File Offset: 0x000167FE
	// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x00018606 File Offset: 0x00016806
	public bool ReadData
	{
		[CompilerGenerated]
		get
		{
			return this.flag2;
		}
		[CompilerGenerated]
		set
		{
			this.flag2 = value;
		}
	}

	// Token: 0x06001CD9 RID: 7385 RVA: 0x0001860F File Offset: 0x0001680F
	public GAttribute20()
	{
		this.WriteData = true;
		this.ReadData = true;
	}

	// Token: 0x04000E73 RID: 3699
	private bool flag;

	// Token: 0x04000E74 RID: 3700
	private bool flag2;
}
