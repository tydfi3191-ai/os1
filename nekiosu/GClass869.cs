using System;

// Token: 0x02000612 RID: 1554
public sealed class GClass869 : GClass861
{
	// Token: 0x06002F6A RID: 12138 RVA: 0x00023E94 File Offset: 0x00022094
	internal GClass869(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)24);
	}

	// Token: 0x06002F6B RID: 12139 RVA: 0x0012762C File Offset: 0x0012582C
	internal override bool CaptureBackup()
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		if (base.method_12((GEnum140)1))
		{
			this.bool_1 = gclass.gclass1360_0.method_43();
		}
		else
		{
			if (!base.method_12((GEnum140)2))
			{
				throw new NotImplementedException();
			}
			this.bool_2 = gclass.gclass1360_0.method_41();
		}
		return true;
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x00127688 File Offset: 0x00125888
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		if (base.method_12((GEnum140)1))
		{
			gclass.gclass1360_0.method_44(this.bool_1);
		}
		else if (base.method_12((GEnum140)2))
		{
			gclass.gclass1360_0.method_42(this.bool_2);
		}
		base.method_17(gclass);
	}

	// Token: 0x04002245 RID: 8773
	private bool bool_1;

	// Token: 0x04002246 RID: 8774
	private bool bool_2;
}
