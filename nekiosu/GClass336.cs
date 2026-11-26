using System;

// Token: 0x02000253 RID: 595
public sealed class GClass336
{
	// Token: 0x06001213 RID: 4627 RVA: 0x00011EFE File Offset: 0x000100FE
	public GClass336()
	{
		this.SetIsCanceled(false);
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x00011F0D File Offset: 0x0001010D
	public bool GetIsCanceled()
	{
		return this.isCanceled;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00011F15 File Offset: 0x00010115
	public void SetIsCanceled(bool bool_0)
	{
		this.isCanceled = bool_0;
	}

	// Token: 0x040008DE RID: 2270
	public static readonly GClass336 canceledSmartThreadPool = new GClass336();

	// Token: 0x040008DF RID: 2271
	private bool isCanceled;
}
