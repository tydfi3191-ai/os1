using System;

// Token: 0x02000618 RID: 1560
public sealed class GClass877 : GClass874
{
	// Token: 0x06002F80 RID: 12160 RVA: 0x00023F1B File Offset: 0x0002211B
	internal GClass877(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)28);
	}

	// Token: 0x06002F81 RID: 12161 RVA: 0x00127910 File Offset: 0x00125B10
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
		this.float_0 = gclass.gclass1360_0.float_2;
		this.list_6 = gclass.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass877.GClass911.instance.method_0));
		this.list_6.ForEach(new Action<GClass1413>(base.method_20));
		return true;
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x001279A0 File Offset: 0x00125BA0
	internal override void Apply(GEnum143 genum143_0)
	{
		base.Apply(genum143_0);
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.float_2 = this.float_0;
		base.method_17(gclass);
	}

	// Token: 0x0400224D RID: 8781
	private float float_0;

	// Token: 0x02000619 RID: 1561
	[Serializable]
	public sealed class GClass911
	{
		// Token: 0x06002F84 RID: 12164 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x0400224E RID: 8782
		public static readonly GClass877.GClass911 instance = new GClass877.GClass911();

		// Token: 0x0400224F RID: 8783
		public static Predicate<GClass1413> cachedMatchesKind;
	}
}
