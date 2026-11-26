using System;

// Token: 0x02000610 RID: 1552
public sealed class GClass875 : GClass874
{
	// Token: 0x06002F63 RID: 12131 RVA: 0x00023E76 File Offset: 0x00022076
	internal GClass875(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)27);
	}

	// Token: 0x06002F64 RID: 12132 RVA: 0x0012755C File Offset: 0x0012575C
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
		this.float_0 = gclass.gclass1360_0.float_3;
		this.list_6 = gclass.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass875.GClass908.instance.method_0));
		this.list_6.ForEach(new Action<GClass1413>(base.method_20));
		return true;
	}

	// Token: 0x06002F65 RID: 12133 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F66 RID: 12134 RVA: 0x001275EC File Offset: 0x001257EC
	internal override void Apply(GEnum143 genum143_0)
	{
		base.Apply(genum143_0);
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.float_3 = this.float_0;
		base.method_17(gclass);
	}

	// Token: 0x04002242 RID: 8770
	private float float_0;

	// Token: 0x02000611 RID: 1553
	[Serializable]
	public sealed class GClass908
	{
		// Token: 0x06002F67 RID: 12135 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x04002243 RID: 8771
		public static readonly GClass875.GClass908 instance = new GClass875.GClass908();

		// Token: 0x04002244 RID: 8772
		public static Predicate<GClass1413> cachedMatchesKind;
	}
}
