using System;

// Token: 0x0200060B RID: 1547
public sealed class GClass864 : GClass861
{
	// Token: 0x06002F4E RID: 12110 RVA: 0x00023DD5 File Offset: 0x00021FD5
	internal GClass864(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)34);
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x00023DE7 File Offset: 0x00021FE7
	internal override bool CaptureBackup()
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		this.list_6.ForEach(new Action<GClass1413>(this.method_19));
		return true;
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x00023E13 File Offset: 0x00022013
	internal override bool HasChanged()
	{
		return this.list_6.Count > 0;
	}

	// Token: 0x06002F51 RID: 12113 RVA: 0x0012693C File Offset: 0x00124B3C
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass629 gclass629_ = (GClass629)this.list_2[0];
		GClass1413 gclass = this.list_6[0];
		GEnum264 genum = gclass.genum264_0;
		gclass.genum264_0 = this.genum264_0;
		this.genum264_0 = genum;
		base.method_17(gclass629_);
	}

	// Token: 0x06002F52 RID: 12114 RVA: 0x00023E23 File Offset: 0x00022023
	private void method_19(GClass1413 gclass1413_0)
	{
		this.genum264_0 = gclass1413_0.genum264_0;
	}

	// Token: 0x0400223C RID: 8764
	private GEnum264 genum264_0;
}
