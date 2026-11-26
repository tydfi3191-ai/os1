using System;

// Token: 0x0200060D RID: 1549
public sealed class GClass866 : GClass861
{
	// Token: 0x06002F57 RID: 12119 RVA: 0x00023E42 File Offset: 0x00022042
	internal GClass866(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)7);
	}

	// Token: 0x06002F58 RID: 12120 RVA: 0x00126A50 File Offset: 0x00124C50
	internal override bool CaptureBackup()
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		this.int_1 = gclass.int_0;
		return true;
	}

	// Token: 0x06002F59 RID: 12121 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F5A RID: 12122 RVA: 0x00126A7C File Offset: 0x00124C7C
	internal override void Apply(GEnum143 genum143_0)
	{
		int int_ = ((GClass629)this.list_2[0]).int_0;
		int num = int_ - this.int_1;
		this.int_1 = int_;
		foreach (object obj in this.list_2)
		{
			GClass629 gclass = (GClass629)obj;
			gclass.SetEndTime(gclass.int_0 - num);
		}
	}

	// Token: 0x0400223D RID: 8765
	private int int_1;
}
