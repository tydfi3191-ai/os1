using System;

// Token: 0x02000286 RID: 646
public sealed class GClass361
{
	// Token: 0x060013E5 RID: 5093 RVA: 0x00012C02 File Offset: 0x00010E02
	public GClass361()
	{
		this.SetFlag7369_9482(false);
		this.SetFlag7370_9484(false);
		this.SetFlag7371_9486(false);
		this.SetCallToPostExecute((GEnum58)3);
		this.SetPostExecuteWorkItemCallback(GClass364._recoveredType18073841);
		this.SetWorkItemPriority((GEnum59)2);
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x00072340 File Offset: 0x00070540
	public GClass361(GClass361 gclass361_0)
	{
		this.SetFlag7369_9482(gclass361_0.GetFlag7369_9481());
		this.SetFlag7370_9484(gclass361_0.GetFlag7370_9483());
		this.SetFlag7371_9486(gclass361_0.GetFlag7371_9485());
		this.SetCallToPostExecute(gclass361_0.GetCallToPostExecute());
		this.SetPostExecuteWorkItemCallback(gclass361_0.GetPostExecuteWorkItemCallback());
		this.SetWorkItemPriority(gclass361_0.GetWorkItemPriority());
		this.SetNumber7375_9494(gclass361_0.GetNumber7375_9493());
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x00012C38 File Offset: 0x00010E38
	public bool GetFlag7369_9481()
	{
		return this.flag2;
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x00012C40 File Offset: 0x00010E40
	public void SetFlag7369_9482(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x00012C49 File Offset: 0x00010E49
	public bool GetFlag7370_9483()
	{
		return this.flag3;
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x00012C51 File Offset: 0x00010E51
	public void SetFlag7370_9484(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x00012C5A File Offset: 0x00010E5A
	public bool GetFlag7371_9485()
	{
		return this.flag4;
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00012C62 File Offset: 0x00010E62
	public void SetFlag7371_9486(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x00012C6B File Offset: 0x00010E6B
	public GEnum58 GetCallToPostExecute()
	{
		return this.callToPostExecute;
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x00012C73 File Offset: 0x00010E73
	public void SetCallToPostExecute(GEnum58 genum58_0)
	{
		this.callToPostExecute = genum58_0;
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x00012C7C File Offset: 0x00010E7C
	public GDelegate53 GetPostExecuteWorkItemCallback()
	{
		return this.postExecuteWorkItemCallback;
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x00012C84 File Offset: 0x00010E84
	public void SetPostExecuteWorkItemCallback(GDelegate53 gdelegate53_0)
	{
		this.postExecuteWorkItemCallback = gdelegate53_0;
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x00012C8D File Offset: 0x00010E8D
	public GEnum59 GetWorkItemPriority()
	{
		return this.workItemPriority;
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x00012C95 File Offset: 0x00010E95
	public void SetWorkItemPriority(GEnum59 genum59_0)
	{
		this.workItemPriority = genum59_0;
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x00012C9E File Offset: 0x00010E9E
	public long GetNumber7375_9493()
	{
		return this.number2;
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00012CA6 File Offset: 0x00010EA6
	public void SetNumber7375_9494(long long_0)
	{
		this.number2 = long_0;
	}

	// Token: 0x04000957 RID: 2391
	private bool flag2;

	// Token: 0x04000958 RID: 2392
	private bool flag3;

	// Token: 0x04000959 RID: 2393
	private bool flag4;

	// Token: 0x0400095A RID: 2394
	private GEnum58 callToPostExecute;

	// Token: 0x0400095B RID: 2395
	private GDelegate53 postExecuteWorkItemCallback;

	// Token: 0x0400095C RID: 2396
	private GEnum59 workItemPriority;

	// Token: 0x0400095D RID: 2397
	private long number2;
}
