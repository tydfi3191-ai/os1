using System;

// Token: 0x02000613 RID: 1555
public sealed class GClass879 : GClass878
{
	// Token: 0x06002F6E RID: 12142 RVA: 0x00023EA6 File Offset: 0x000220A6
	internal GClass879(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)1);
	}

	// Token: 0x06002F6F RID: 12143 RVA: 0x001276E4 File Offset: 0x001258E4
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
		this.gstruct84_0 = gclass.gclass1360_0.gstruct84_1;
		this.list_6 = gclass.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass879.GClass909.instance.method_0));
		this.list_6.ForEach(new Action<GClass1413>(base.method_20));
		return true;
	}

	// Token: 0x06002F70 RID: 12144 RVA: 0x00023AD5 File Offset: 0x00021CD5
	internal override bool HasChanged()
	{
		return this.list_2.Count > 0;
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x00127774 File Offset: 0x00125974
	internal override void Apply(GEnum143 genum143_0)
	{
		base.Apply(genum143_0);
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.gstruct84_1 = this.gstruct84_0;
		base.method_17(gclass);
	}

	// Token: 0x02000614 RID: 1556
	[Serializable]
	public sealed class GClass909
	{
		// Token: 0x06002F72 RID: 12146 RVA: 0x0001DD50 File Offset: 0x0001BF50
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement;
		}

		// Token: 0x04002247 RID: 8775
		public static readonly GClass879.GClass909 instance = new GClass879.GClass909();

		// Token: 0x04002248 RID: 8776
		public static Predicate<GClass1413> cachedMatchesKind;
	}
}
