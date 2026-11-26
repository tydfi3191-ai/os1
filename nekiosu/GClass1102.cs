using System;

// Token: 0x020007F7 RID: 2039
[Attribute2]
public sealed class GClass1102 : GClass1095
{
	// Token: 0x06003B01 RID: 15105 RVA: 0x0002AA84 File Offset: 0x00028C84
	internal GClass1102(bool bool_5, bool bool_6 = true) : base(bool_6)
	{
		this.bool_3 = bool_5;
	}

	// Token: 0x06003B02 RID: 15106 RVA: 0x0002AA94 File Offset: 0x00028C94
	protected override void ClearBeatmapResources()
	{
		if (!this.bool_3)
		{
			base.ClearBeatmapResources();
		}
	}

	// Token: 0x06003B03 RID: 15107 RVA: 0x000277C4 File Offset: 0x000259C4
	internal override GClass1083 CreateHitObjectFactory()
	{
		return new GClass1085(this);
	}

	// Token: 0x06003B04 RID: 15108 RVA: 0x00187E24 File Offset: 0x00186024
	protected internal override void AddSlider(GClass1057 gclass1057_0)
	{
		if (this.gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			GClass1079 gclass1056_ = new GClass1079(this, gclass1057_0.gstruct84_0, gclass1057_0.int_0, false, gclass1057_0.genum223_0, 0)
			{
				int_1 = ((GClass1058)gclass1057_0).method_24(),
				int_11 = gclass1057_0.int_11,
				string_1 = gclass1057_0.string_1,
				genum225_0 = gclass1057_0.genum225_0,
				genum225_1 = gclass1057_0.genum225_1,
				int_12 = gclass1057_0.int_12,
				genum224_0 = gclass1057_0.genum224_0
			};
			this.AddHitObject(gclass1056_, false, true);
			gclass1057_0.Dispose();
			return;
		}
		this.AddHitObject(gclass1057_0, false, true);
	}

	// Token: 0x06003B05 RID: 15109 RVA: 0x0002AAA4 File Offset: 0x00028CA4
	internal override void UpdateTimeWindowObjects()
	{
		this.bool_4 = false;
		base.UpdateTimeWindowObjects();
		this.list_5.Clear();
		if (!this.bool_4 && GClass1519.smethod_18())
		{
			GClass1519.smethod_33();
		}
	}

	// Token: 0x06003B06 RID: 15110 RVA: 0x00187ED0 File Offset: 0x001860D0
	protected override void ProcessOverdueJudgement(GClass1056 gclass1056_2)
	{
		GClass1058 gclass = gclass1056_2 as GClass1058;
		if (gclass != null && GClass1519.int_4 >= gclass.int_0 && GClass1519.int_4 <= gclass.int_1)
		{
			gclass.method_43();
			this.bool_4 = true;
		}
		if (GClass1519.genum277_0 == (GEnum277)1 && GClass1519.float_2 < 300f)
		{
			if ((gclass1056_2.int_0 <= GClass1519.int_4 && gclass1056_2.int_0 >= GClass1519.int_6 && !gclass1056_2.HasObjectType(GEnum165.Spinner)) || (gclass1056_2.int_1 <= GClass1519.int_4 && gclass1056_2.int_1 >= GClass1519.int_6))
			{
				if (!gclass1056_2.bool_5)
				{
					gclass1056_2.PlayHitSound();
					gclass1056_2.bool_5 = true;
				}
			}
			else if (gclass1056_2.bool_5 && (float)Math.Abs(gclass1056_2.int_0 - GClass1519.int_4) > GClass1519.float_2 * 4f)
			{
				gclass1056_2.bool_5 = false;
			}
		}
		base.ProcessOverdueJudgement(gclass1056_2);
	}

	// Token: 0x06003B07 RID: 15111 RVA: 0x00187FB4 File Offset: 0x001861B4
	internal override void AddCircleReplacingContainingObject(GClass1056 gclass1056_2)
	{
		GClass1102.GClass1052 gclass = new GClass1102.GClass1052();
		gclass.gclass1056_0 = gclass1056_2;
		GClass1056 gclass2 = this.list_3.Find(new Predicate<GClass1056>(gclass.method_0));
		if (gclass2 != null)
		{
			base.method_19(gclass2, false);
		}
		this.AddHitObject(gclass.gclass1056_0, false, true);
	}

	// Token: 0x06003B08 RID: 15112 RVA: 0x00188000 File Offset: 0x00186200
	internal override void RemoveContainingObject(GClass1056 gclass1056_2)
	{
		GClass1102.GClass1053 gclass = new GClass1102.GClass1053();
		gclass.gclass1056_0 = gclass1056_2;
		GClass1056 gclass2 = this.list_3.Find(new Predicate<GClass1056>(gclass.method_0));
		if (gclass2 != null)
		{
			base.method_19(gclass2, false);
		}
	}

	// Token: 0x04002BB7 RID: 11191
	private readonly bool bool_3;

	// Token: 0x04002BB8 RID: 11192
	private bool bool_4;

	// Token: 0x020007F8 RID: 2040
	[Attribute2]
	public sealed class GClass1052
	{
		// Token: 0x06003B09 RID: 15113 RVA: 0x00188040 File Offset: 0x00186240
		internal bool method_0(GClass1056 gclass1056_1)
		{
			return gclass1056_1.int_0 <= this.gclass1056_0.int_0 && gclass1056_1.int_1 >= this.gclass1056_0.int_1 && gclass1056_1.gstruct84_0.X == this.gclass1056_0.gstruct84_0.X;
		}

		// Token: 0x04002BB9 RID: 11193
		public GClass1056 gclass1056_0;
	}

	// Token: 0x020007F9 RID: 2041
	[Attribute2]
	public sealed class GClass1053
	{
		// Token: 0x06003B0B RID: 15115 RVA: 0x00188094 File Offset: 0x00186294
		internal bool method_0(GClass1056 gclass1056_1)
		{
			return gclass1056_1 != this.gclass1056_0 && gclass1056_1.int_0 <= this.gclass1056_0.int_0 && gclass1056_1.int_1 >= this.gclass1056_0.int_1 && gclass1056_1.gstruct84_0.X == this.gclass1056_0.gstruct84_0.X;
		}

		// Token: 0x04002BBA RID: 11194
		public GClass1056 gclass1056_0;
	}
}
