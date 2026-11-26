using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x020003AE RID: 942
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public class GClass489
{
	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06001CDA RID: 7386 RVA: 0x00018625 File Offset: 0x00016825
	public Exception Error
	{
		[CompilerGenerated]
		get
		{
			return this.exception2;
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06001CDB RID: 7387 RVA: 0x0001862D File Offset: 0x0001682D
	[GAttribute17(2)]
	public object OriginalObject
	{
		[GAttribute18(2)]
		[CompilerGenerated]
		get
		{
			return this.value3;
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06001CDC RID: 7388 RVA: 0x00018635 File Offset: 0x00016835
	[GAttribute17(2)]
	public object Member
	{
		[GAttribute18(2)]
		[CompilerGenerated]
		get
		{
			return this.value4;
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06001CDD RID: 7389 RVA: 0x0001863D File Offset: 0x0001683D
	public string Path
	{
		[CompilerGenerated]
		get
		{
			return this.text2;
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06001CDE RID: 7390 RVA: 0x00018645 File Offset: 0x00016845
	// (set) Token: 0x06001CDF RID: 7391 RVA: 0x0001864D File Offset: 0x0001684D
	public bool Handled
	{
		[CompilerGenerated]
		get
		{
			return this.flag3;
		}
		[CompilerGenerated]
		set
		{
			this.flag3 = value;
		}
	}

	// Token: 0x06001CE0 RID: 7392 RVA: 0x00018656 File Offset: 0x00016856
	internal GClass489([GAttribute17(2)] object object_0, [GAttribute17(2)] object object_1, string string_0, Exception exception_0)
	{
		this.value3 = object_0;
		this.value4 = object_1;
		this.exception2 = exception_0;
		this.text2 = string_0;
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x0001867B File Offset: 0x0001687B
	internal bool GetFlag10909_14383()
	{
		return this.flag2;
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x00018683 File Offset: 0x00016883
	internal void SetFlag10909_14384(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x04000E88 RID: 3720
	private bool flag2;

	// Token: 0x04000E89 RID: 3721
	private readonly Exception exception2;

	// Token: 0x04000E8A RID: 3722
	[GAttribute17(2)]
	private readonly object value3;

	// Token: 0x04000E8B RID: 3723
	[GAttribute17(2)]
	private readonly object value4;

	// Token: 0x04000E8C RID: 3724
	private readonly string text2;

	// Token: 0x04000E8D RID: 3725
	private bool flag3;
}
