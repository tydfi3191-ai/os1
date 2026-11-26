using System;

// Token: 0x02000825 RID: 2085
[Attribute2]
public sealed class GClass1081 : GClass1076
{
	// Token: 0x06003C96 RID: 15510 RVA: 0x001936EC File Offset: 0x001918EC
	internal GClass1081(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16, int int_17, bool bool_10, bool bool_11, float float_0, GClass1058 gclass1058_0) : base(gclass1095_1, gstruct84_2, int_16, false, false, false, false, 0)
	{
		this.list_1.Remove(this.gclass1360_0);
		this.list_1.Remove(this.gclass1360_2);
		this.bool_9 = bool_10;
		if (bool_11)
		{
			int num = bool_10 ? (gclass1058_0.int_0 - 1) : (int_16 - (int)(1000.0 * gclass1058_0.double_0 / gclass1058_0.double_4) - 1);
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("reversearrow", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)num), false, GStruct88.White, null);
			this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, int_17, int_17 + 150, (GEnum264)0));
			this.list_1.Add(this.gclass1360_2);
			this.list_0.Add(this.gclass1360_2);
		}
		GEnum148 genum = this.gclass1095_0.gclass615_0;
		bool flag = (genum & GEnum148.Hidden) > GEnum148.None;
		int num2 = gclass1058_0.int_0 - (int)((double)this.gclass1095_0.HiddenPreemptTime * 0.6);
		int int_18 = gclass1058_0.int_0 - (int)((double)this.gclass1095_0.HiddenPreemptTime * 0.3);
		bool flag2 = flag && !this.gclass1095_0.IsInfiniteApproach;
		GClass1413 gclass = this.gclass1360_1.list_0.Find(new Predicate<GClass1413>(GClass1081.GClass1114.Instance.method_0));
		if (gclass != null)
		{
			gclass.int_0 = int_17;
			gclass.int_1 = (flag2 ? num2 : Math.Min(int_16, int_17 + GClass1095.int_6));
		}
		gclass = this.gclass1362_0.list_0.Find(new Predicate<GClass1413>(GClass1081.GClass1114.Instance.method_1));
		if (gclass != null)
		{
			gclass.int_0 = int_17;
			gclass.int_1 = (flag2 ? num2 : Math.Min(int_16, int_17 + GClass1095.int_6));
		}
		if (GClass1119.smethod_2(genum))
		{
			if (bool_10)
			{
				this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num2, int_18, (GEnum264)0));
				this.gclass1362_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num2, int_18, (GEnum264)0));
			}
			else
			{
				this.list_1.Remove(this.gclass1360_1);
				this.list_1.Remove(this.gclass1362_0);
			}
		}
		this.ResetJudgementState();
		if (!bool_11)
		{
			return;
		}
		int num3 = int_17;
		if (gclass1095_1.int_0 >= 86400000 && int_16 - int_17 > 10000)
		{
			num3 = int_17 + (int_16 - 10000 - int_17) / 300 * 300;
		}
		if (GClass651.smethod_20())
		{
			this.gclass1360_2.float_1 = float_0;
			for (int i = num3; i < int_16; i += 300)
			{
				int num4 = Math.Min(300, int_16 - i);
				this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Scale, 1.3f, 1f, i, i + num4, (GEnum264)1));
			}
			return;
		}
		for (int j = num3; j < int_16; j += 300)
		{
			int num5 = Math.Min(300, int_16 - j);
			this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Scale, 1.3f, 1f, j, j + num5, (GEnum264)0));
			this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Rotation, float_0 + 0.09817477f, float_0 - 0.09817477f, j, j + num5, (GEnum264)0));
		}
	}

	// Token: 0x06003C97 RID: 15511 RVA: 0x0002B706 File Offset: 0x00029906
	internal override string GetCircleTextureName()
	{
		return "sliderendcircle";
	}

	// Token: 0x06003C98 RID: 15512 RVA: 0x0002B70D File Offset: 0x0002990D
	internal override void ApplyComboColourFade()
	{
		if (this.bool_9)
		{
			base.ApplyComboColourFade();
		}
	}

	// Token: 0x06003C99 RID: 15513 RVA: 0x00193A74 File Offset: 0x00191C74
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		if (this.gclass1360_2.GetTexture() != null && this.gclass1360_2.GetTexture().genum199_0 == (GEnum199)1 && (int)(gstruct88_1.R + gstruct88_1.G + gstruct88_1.B) > 600)
		{
			this.gclass1360_2.gstruct88_0 = GStruct88.Black;
			this.list_0.Remove(this.gclass1360_2);
		}
		base.SetComboColour(gstruct88_1);
	}

	// Token: 0x06003C9A RID: 15514 RVA: 0x00193AE8 File Offset: 0x00191CE8
	internal override void ResetJudgementState()
	{
		if (GClass1119.smethod_2(this.gclass1095_0.gclass615_0))
		{
			return;
		}
		base.ResetJudgementState();
		for (int i = 0; i < this.list_1.Count; i++)
		{
			GClass1360 gclass = this.list_1[i];
			if (gclass.genum263_0 != (GEnum263)0)
			{
				gclass.list_0.RemoveAll(new Predicate<GClass1413>(GClass1081.GClass1114.Instance.method_2));
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_0, this.int_0, (GEnum264)0)
				{
					byte_0 = 148
				});
			}
		}
	}

	// Token: 0x06003C9B RID: 15515 RVA: 0x00193B90 File Offset: 0x00191D90
	internal override void ApplyJudgementAnimation(bool bool_10)
	{
		bool flag = GClass1119.smethod_2(this.gclass1095_0.gclass615_0);
		if (bool_10 && !flag && (GClass1187.genum113_1 != GEnum113.Edit || GClass1486.gclass1491_67))
		{
			foreach (GClass1360 gclass in this.list_1)
			{
				if (gclass != this.gclass1360_3)
				{
					gclass.list_0.RemoveAll(new Predicate<GClass1413>(GClass1081.GClass1114.Instance.method_3));
					gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_0, this.int_0 + GClass1095.int_7, (GEnum264)0)
					{
						byte_0 = 148
					});
					gclass.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 1.4f, this.int_0, this.int_0 + GClass1095.int_7, (GEnum264)1)
					{
						byte_0 = 148
					});
				}
			}
			return;
		}
	}

	// Token: 0x04002CC5 RID: 11461
	private bool bool_9;

	// Token: 0x02000826 RID: 2086
	[Attribute2]
	[Serializable]
	public sealed class GClass1114
	{
		// Token: 0x06003C9C RID: 15516 RVA: 0x0002B71D File Offset: 0x0002991D
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade && gclass1413_0.float_0 == 0f;
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x0002B71D File Offset: 0x0002991D
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade && gclass1413_0.float_0 == 0f;
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x00019E8A File Offset: 0x0001808A
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 148;
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x00019E8A File Offset: 0x0001808A
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 148;
		}

		// Token: 0x04002CC6 RID: 11462
		public static readonly GClass1081.GClass1114 Instance = new GClass1081.GClass1114();

		// Token: 0x04002CC7 RID: 11463
		public static Predicate<GClass1413> predicate;

		// Token: 0x04002CC8 RID: 11464
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04002CC9 RID: 11465
		public static Predicate<GClass1413> predicate3;

		// Token: 0x04002CCA RID: 11466
		public static Predicate<GClass1413> predicate4;
	}
}
