using System;

// Token: 0x02000608 RID: 1544
public sealed class GClass863 : GClass862
{
	// Token: 0x06002F43 RID: 12099 RVA: 0x00023D8F File Offset: 0x00021F8F
	internal GClass863(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)29);
	}

	// Token: 0x06002F44 RID: 12100 RVA: 0x0012677C File Offset: 0x0012497C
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
		this.gstruct88_0 = gclass.gclass1360_0.gstruct88_0;
		this.list_6 = gclass.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass863.GClass907.instance.method_0));
		this.list_6.ForEach(delegate(GClass1413 gclass1413_0)
		{
			this.list_9.Add(gclass1413_0.int_0);
			this.list_10.Add(gclass1413_0.int_1);
			this.list_11.Add(gclass1413_0.gstruct88_0);
			this.list_12.Add(gclass1413_0.gstruct88_1);
		});
		return true;
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x0012680C File Offset: 0x00124A0C
	internal override void Apply(GEnum143 genum143_0)
	{
		base.Apply(genum143_0);
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.gstruct88_0 = this.gstruct88_0;
		base.method_17(gclass);
	}

	// Token: 0x04002237 RID: 8759
	private GStruct88 gstruct88_0;

	// Token: 0x02000609 RID: 1545
	[Serializable]
	public sealed class GClass907
	{
		// Token: 0x06002F48 RID: 12104 RVA: 0x0001F088 File Offset: 0x0001D288
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Colour;
		}

		// Token: 0x04002238 RID: 8760
		public static readonly GClass863.GClass907 instance = new GClass863.GClass907();

		// Token: 0x04002239 RID: 8761
		public static Predicate<GClass1413> cachedMatchesKind;
	}
}
