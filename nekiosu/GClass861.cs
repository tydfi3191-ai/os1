using System;
using System.Collections.Generic;

// Token: 0x0200061D RID: 1565
public abstract class GClass861 : GClass833
{
	// Token: 0x06002F93 RID: 12179 RVA: 0x00023F8F File Offset: 0x0002218F
	internal GClass861(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		this.list_6 = new List<GClass1413>();
		this.list_7 = new List<GClass898.GClass832>();
		this.list_8 = new List<GClass898.GClass832>();
	}

	// Token: 0x06002F94 RID: 12180 RVA: 0x00023FBA File Offset: 0x000221BA
	internal override void RecordObjects(object object_0, GEnum140 genum140_1)
	{
		if (object_0 is GClass1413)
		{
			this.method_14((GClass1413)object_0);
			return;
		}
		if (object_0 is GClass898.GClass832)
		{
			this.method_15((GClass898.GClass832)object_0);
			return;
		}
		base.RecordObjects(object_0, genum140_1);
	}

	// Token: 0x06002F95 RID: 12181 RVA: 0x00023FEE File Offset: 0x000221EE
	private void method_14(GClass1413 gclass1413_0)
	{
		if (!this.list_6.Contains(gclass1413_0))
		{
			base.method_5(true);
			this.list_6.Add(gclass1413_0);
			this.CaptureBackup();
			this.int_0 = 0;
		}
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x00127CD4 File Offset: 0x00125ED4
	private void method_15(GClass898.GClass832 gclass832_0)
	{
		if (gclass832_0 == null)
		{
			return;
		}
		GEnum141 genum = base.method_0();
		if (genum != (GEnum141)30)
		{
			if (genum != (GEnum141)31)
			{
				throw new NotImplementedException();
			}
			if (!this.list_8.Contains(gclass832_0))
			{
				base.method_5(true);
				this.list_8.Add(gclass832_0);
				this.CaptureBackup();
				this.int_0 = 0;
				return;
			}
		}
		else if (!this.list_7.Contains(gclass832_0))
		{
			base.method_5(true);
			this.list_7.Add(gclass832_0);
			this.CaptureBackup();
			this.int_0 = 0;
			return;
		}
	}

	// Token: 0x06002F97 RID: 12183 RVA: 0x0002401F File Offset: 0x0002221F
	protected void method_16()
	{
		this.list_9 = new List<int>();
		this.list_10 = new List<int>();
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x00024037 File Offset: 0x00022237
	internal void method_17(GClass629 gclass629_0)
	{
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			this.gclass902_0.gclass572_0.gclass812_0.gclass629_1 = gclass629_0;
			this.gclass902_0.gclass572_0.gclass812_0.method_26(gclass629_0, false);
		}
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x00127D5C File Offset: 0x00125F5C
	protected void method_18()
	{
		GClass572 gclass572_ = this.gclass902_0.gclass572_0;
		if (base.method_12((GEnum140)131072) && gclass572_.genum134_0 == GEnum134.Design)
		{
			GClass629 gclass629_ = gclass572_.gclass812_0.gclass629_1;
			if (gclass629_ != null && this.list_1.Contains(gclass629_))
			{
				gclass572_.method_29();
			}
			gclass572_.gclass812_0.gclass561_0.bool_11 = true;
		}
	}

	// Token: 0x04002253 RID: 8787
	internal List<GClass1413> list_6;

	// Token: 0x04002254 RID: 8788
	internal List<GClass898.GClass832> list_7;

	// Token: 0x04002255 RID: 8789
	internal List<GClass898.GClass832> list_8;

	// Token: 0x04002256 RID: 8790
	protected List<int> list_9;

	// Token: 0x04002257 RID: 8791
	protected List<int> list_10;
}
