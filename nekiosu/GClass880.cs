using System;

// Token: 0x0200061F RID: 1567
public sealed class GClass880 : GClass878
{
	// Token: 0x06002F9E RID: 12190 RVA: 0x0002408C File Offset: 0x0002228C
	internal GClass880(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)32);
	}

	// Token: 0x06002F9F RID: 12191 RVA: 0x00127EC4 File Offset: 0x001260C4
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
		this.gstruct84_1 = gclass.gclass1360_0.gstruct84_2;
		this.list_6 = gclass.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass880.GClass912.instance.method_0));
		this.list_6.ForEach(new Action<GClass1413>(base.method_20));
		return true;
	}

	// Token: 0x06002FA0 RID: 12192 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002FA1 RID: 12193 RVA: 0x00127F64 File Offset: 0x00126164
	internal override void Apply(GEnum143 genum143_0)
	{
		base.Apply(genum143_0);
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.gstruct84_1 = this.gstruct84_0;
		gclass.gclass1360_0.gstruct84_2 = this.gstruct84_1;
		base.method_17(gclass);
	}

	// Token: 0x0400225A RID: 8794
	private GStruct84 gstruct84_1;

	// Token: 0x02000620 RID: 1568
	[Serializable]
	public sealed class GClass912
	{
		// Token: 0x06002FA2 RID: 12194 RVA: 0x0002409E File Offset: 0x0002229E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.VectorScale;
		}

		// Token: 0x0400225B RID: 8795
		public static readonly GClass880.GClass912 instance = new GClass880.GClass912();

		// Token: 0x0400225C RID: 8796
		public static Predicate<GClass1413> cachedMatchesKind;
	}
}
