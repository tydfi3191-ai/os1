using System;

// Token: 0x02000616 RID: 1558
public sealed class GClass876 : GClass874
{
	// Token: 0x06002F79 RID: 12153 RVA: 0x00023EFD File Offset: 0x000220FD
	internal GClass876(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)25);
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x00127840 File Offset: 0x00125A40
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			base.method_19();
		}
		GClass629 gclass = (GClass629)this.list_2[0];
		this.float_0 = gclass.gclass1360_0.float_1;
		this.list_6 = gclass.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass876.GClass910.instance.method_0));
		this.list_6.ForEach(new Action<GClass1413>(base.method_20));
		return true;
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F7C RID: 12156 RVA: 0x001278D0 File Offset: 0x00125AD0
	internal override void Apply(GEnum143 genum143_0)
	{
		base.Apply(genum143_0);
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.float_1 = this.float_0;
		base.method_17(gclass);
	}

	// Token: 0x0400224A RID: 8778
	private float float_0;

	// Token: 0x02000617 RID: 1559
	[Serializable]
	public sealed class GClass910
	{
		// Token: 0x06002F7D RID: 12157 RVA: 0x00020535 File Offset: 0x0001E735
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Rotation;
		}

		// Token: 0x0400224B RID: 8779
		public static readonly GClass876.GClass910 instance = new GClass876.GClass910();

		// Token: 0x0400224C RID: 8780
		public static Predicate<GClass1413> cachedMatchesKind;
	}
}
