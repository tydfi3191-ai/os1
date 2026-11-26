using System;
using System.Collections.Generic;

// Token: 0x0200049C RID: 1180
public sealed class GClass676 : GClass675
{
	// Token: 0x060023E9 RID: 9193 RVA: 0x000C0AE4 File Offset: 0x000BECE4
	public GClass676(string string_2) : base(null, null, null)
	{
		this.string_0 = string_2;
		this.string_1 = string_2;
		this.list_2 = new List<GClass675>();
		base.method_25((GEnum124)1);
		base.method_5(GClass675.gstruct88_1);
		this.gstruct88_13 = GClass675.gstruct88_1;
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x0001C5BC File Offset: 0x0001A7BC
	internal override string GetDisplayTitle()
	{
		return this.string_0;
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x0001C5C4 File Offset: 0x0001A7C4
	internal bool method_32()
	{
		return this.list_2.Exists(new Predicate<GClass675>(GClass676.GClass680.Instance.method_0));
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x000C0B44 File Offset: 0x000BED44
	internal int method_33()
	{
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			int num = 0;
			for (int i = 0; i < this.list_2.Count; i++)
			{
				if (GClass676.GClass680.Instance.method_1(this.list_2[i]))
				{
					num++;
				}
			}
			this.string_1 = string.Concat(new string[]
			{
				this.string_0,
				" (",
				num.ToString(),
				" map",
				(num != 1) ? "s" : string.Empty,
				")"
			});
			if (this.bool_0)
			{
				this.gclass1367_0.SetText(this.string_1);
			}
			return num;
		}
		return 0;
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x000C0C0C File Offset: 0x000BEE0C
	internal void method_34(bool bool_7)
	{
		if (!this.bool_0)
		{
			return;
		}
		if (this.genum124_0 >= (GEnum124)3)
		{
			this.gclass1367_0.gstruct88_0 = GClass675.gstruct88_9;
			base.method_5(GClass675.gstruct88_0);
		}
		else
		{
			this.gclass1367_0.gstruct88_0 = GClass675.gstruct88_10;
			if (this.method_32())
			{
				base.method_5(GClass675.gstruct88_2);
			}
			else
			{
				base.method_5(GClass675.gstruct88_1);
			}
		}
		base.method_28(base.method_4(), (!bool_7) ? 300 : 0);
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x000C0C90 File Offset: 0x000BEE90
	internal override void ApplyStateChange(GEnum124 genum124_1, bool bool_7)
	{
		GClass676.GClass681 gclass = new GClass676.GClass681();
		gclass.bool_0 = bool_7;
		if (this.genum124_0 <= (GEnum124)0)
		{
			if (this.gclass1360_0.float_3 != 0f)
			{
				this.list_0.ForEach(new Action<GClass1357>(gclass.method_0));
			}
			return;
		}
		if (genum124_1 <= (GEnum124)0)
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				this.list_0[i].FadeIn((!gclass.bool_0) ? 200 : 0, (GEnum264)0, 0);
			}
		}
		this.method_34(gclass.bool_0);
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x000C0D28 File Offset: 0x000BEF28
	protected override void CreateSprites()
	{
		if (this.list_0 == null)
		{
			this.list_0 = new List<GClass1357>();
		}
		this.gclass1360_0 = new GClass1360(GClass675.gclass1380_0, (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, new GStruct84((float)this.vector2d_0.X, (float)this.vector2d_0.Y), this.float_1, true, this.gstruct88_13, this);
		this.gclass1360_0.bool_1 = true;
		this.list_0.Add(this.gclass1360_0);
		this.gclass1367_0 = new GClass1367(this.string_1, 24f, GStruct84.Zero, GStruct84.Zero, this.float_1 + 1E-06f, true, GClass675.gstruct88_10, false);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_0.object_0 = new GStruct84(15f, 0f);
		this.list_1.Add(this.gclass1367_0);
		this.list_0.Add(this.gclass1367_0);
		this.method_33();
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void OnStateChanged(GEnum124 genum124_1)
	{
	}

	// Token: 0x04001904 RID: 6404
	internal List<GClass675> list_2 = new List<GClass675>();

	// Token: 0x04001905 RID: 6405
	private string string_0;

	// Token: 0x04001906 RID: 6406
	private string string_1;

	// Token: 0x0200049D RID: 1181
	[Serializable]
	public sealed class GClass680
	{
		// Token: 0x060023F1 RID: 9201 RVA: 0x0001C5E1 File Offset: 0x0001A7E1
		internal bool method_0(GClass675 gclass675_0)
		{
			return !gclass675_0.bool_4 && gclass675_0.gclass1051_0 == GClass1507.smethod_4();
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x0001C5FA File Offset: 0x0001A7FA
		internal bool method_1(GClass675 gclass675_0)
		{
			return !gclass675_0.bool_4;
		}

		// Token: 0x04001907 RID: 6407
		public static readonly GClass676.GClass680 Instance = new GClass676.GClass680();

		// Token: 0x04001908 RID: 6408
		public static Predicate<GClass675> predicate;

		// Token: 0x04001909 RID: 6409
		public static Predicate<GClass675> predicate2;
	}

	// Token: 0x0200049E RID: 1182
	public sealed class GClass681
	{
		// Token: 0x060023F5 RID: 9205 RVA: 0x0001C611 File Offset: 0x0001A811
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15((!this.bool_0) ? 200 : 0, (GEnum264)0, 0);
		}

		// Token: 0x0400190A RID: 6410
		public bool bool_0;
	}
}
