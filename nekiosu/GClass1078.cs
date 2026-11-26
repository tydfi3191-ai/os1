using System;

// Token: 0x0200071E RID: 1822
[Attribute2]
public sealed class GClass1078 : GClass1076
{
	// Token: 0x060035EA RID: 13802 RVA: 0x00027C6A File Offset: 0x00025E6A
	internal GClass1078(GClass1095 gclass1095_1, GStruct84 gstruct84_3, int int_16, bool bool_9, GEnum223 genum223_1, int int_17) : base(gclass1095_1, gstruct84_3, int_16, bool_9, genum223_1, int_17)
	{
		this.gclass1360_2.method_8(true);
	}

	// Token: 0x060035EB RID: 13803 RVA: 0x00027C87 File Offset: 0x00025E87
	internal override string GetCircleTextureName()
	{
		return "target";
	}

	// Token: 0x060035EC RID: 13804 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool ShouldShowApproachCircle()
	{
		return false;
	}

	// Token: 0x060035ED RID: 13805 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Shake()
	{
	}

	// Token: 0x060035EE RID: 13806 RVA: 0x001679F0 File Offset: 0x00165BF0
	internal override GEnum162 GetOrCalculateJudgement()
	{
		GStruct84 gstruct84_ = GClass1328.smethod_0() ? GClass1328.gstruct84_1 : GClass1187.gclass1387_0.method_13(GClass1328.gstruct84_0);
		this.gstruct84_2 = gstruct84_ - this.gstruct84_0;
		this.float_0 = 1f - GStruct84.Distance(gstruct84_, this.gstruct84_0) / this.gclass1095_0.float_0;
		return base.GetOrCalculateJudgement();
	}

	// Token: 0x060035EF RID: 13807 RVA: 0x00027C8E File Offset: 0x00025E8E
	internal override void ApplyJudgementAnimation(bool bool_9)
	{
		if (!bool_9)
		{
			base.ApplyJudgementAnimation(bool_9);
			return;
		}
		this.list_1.ForEach(new Action<GClass1360>(GClass1078.GClass978.instance.method_0));
	}

	// Token: 0x060035F0 RID: 13808 RVA: 0x00167A58 File Offset: 0x00165C58
	internal override void ApplyComboColourFade()
	{
		GStruct88 gstruct = new GStruct88((byte)Math.Max(0f, (float)this.gstruct88_0.R * 0.45f), (byte)Math.Max(0f, (float)this.gstruct88_0.G * 0.45f), (byte)Math.Max(0f, (float)this.gstruct88_0.B * 0.45f), byte.MaxValue);
		GStruct88 gstruct2 = new GStruct88(195, 195, 195, byte.MaxValue);
		GStruct88 white = GStruct88.White;
		foreach (GClass1360 gclass in this.list_0)
		{
			int num = (int)this.gclass1095_0.gclass1051_0.method_87((double)this.int_0, false);
			gclass.list_0.RemoveAll(new Predicate<GClass1413>(GClass1078.GClass978.instance.method_2));
			GClass1413 gclass2 = new GClass1413((gclass.int_0 == 0) ? gstruct2 : gstruct, (gclass.int_0 == 0) ? white : this.gstruct88_0, this.int_0 - num - 96, this.int_0 - num);
			if (gclass2 != null)
			{
				gclass2.byte_0 = 147;
			}
			gclass.list_0.Add(gclass2);
		}
	}

	// Token: 0x04002806 RID: 10246
	internal GStruct84 gstruct84_2;

	// Token: 0x04002807 RID: 10247
	internal float float_0;

	// Token: 0x0200071F RID: 1823
	[Attribute2]
	[Serializable]
	public sealed class GClass978
	{
		// Token: 0x060035F1 RID: 13809 RVA: 0x00027CB6 File Offset: 0x00025EB6
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1078.GClass978.instance.method_1));
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x00019E8A File Offset: 0x0001808A
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 148;
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x00027CD4 File Offset: 0x00025ED4
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Colour && gclass1413_0.byte_0 == 147;
		}

		// Token: 0x04002808 RID: 10248
		public static readonly GClass1078.GClass978 instance = new GClass1078.GClass978();

		// Token: 0x04002809 RID: 10249
		public static Predicate<GClass1413> predicate;

		// Token: 0x0400280A RID: 10250
		public static Action<GClass1360> action;

		// Token: 0x0400280B RID: 10251
		public static Predicate<GClass1413> predicate2;
	}
}
