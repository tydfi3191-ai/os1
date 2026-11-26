using System;

// Token: 0x0200051B RID: 1307
[Attribute2]
public class GClass536 : GClass533
{
	// Token: 0x06002827 RID: 10279 RVA: 0x0001E076 File Offset: 0x0001C276
	internal GClass536(GClass1186 gclass1186_1, GClass1095 gclass1095_1) : base(gclass1186_1, gclass1095_1)
	{
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x0001F0AC File Offset: 0x0001D2AC
	protected float method_6()
	{
		return 3f * this.GetMeterScale();
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x0001F0BA File Offset: 0x0001D2BA
	internal virtual GStruct84 GetBarCenter()
	{
		return new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), (float)GClass1187.gclass1433_0.method_1() - this.method_6() * 2f);
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x0001F0E6 File Offset: 0x0001D2E6
	internal virtual float GetScaledHitWindow()
	{
		return (float)this.gclass1095_0.int_1 * this.GetMeterScale();
	}

	// Token: 0x0600282B RID: 10283 RVA: 0x0001F0FB File Offset: 0x0001D2FB
	internal float method_7()
	{
		return (float)this.gclass1095_0.int_1;
	}

	// Token: 0x0600282C RID: 10284 RVA: 0x000EB200 File Offset: 0x000E9400
	internal override void BuildLayout()
	{
		float num = this.GetScaledHitWindow();
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.79f, true, GStruct88.Black, null);
		gclass.float_3 = 0.6f;
		gclass.gstruct84_2 = new GStruct84(num, this.method_6() * 4f) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		if (base.method_2("colour_bars", "1") == "1")
		{
			num = (float)this.gclass1095_0.int_3 / this.method_7() * this.GetScaledHitWindow();
			GClass1360 gclass2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.82f, true, this.gstruct88_0, null);
			gclass2.gstruct84_2 = new GStruct84(num, this.method_6()) * 1.6f;
			this.gclass1405_0.method_11(gclass2);
			num = (float)this.gclass1095_0.int_2 / this.method_7() * this.GetScaledHitWindow();
			gclass2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.81f, true, this.gstruct88_1, null);
			gclass2.gstruct84_2 = new GStruct84(num, this.method_6()) * 1.6f;
			this.gclass1405_0.method_11(gclass2);
			num = (float)this.gclass1095_0.int_1 / this.method_7() * this.GetScaledHitWindow();
			gclass2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.8f, true, this.gstruct88_2, null);
			gclass2.gstruct84_2 = new GStruct84(num, this.method_6()) * 1.6f;
			this.gclass1405_0.method_11(gclass2);
		}
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.83f, true, GStruct88.White, null);
		this.gclass1360_1.gstruct84_2 = new GStruct84(1.5f, this.method_6() * 4f) * 1.6f;
		this.gclass1405_0.method_11(this.gclass1360_1);
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("editor-rate-arrow", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomCentre, (GEnum263)1, this.GetBarCenter() + new GStruct84(0f, -3f), 0.84f, true, GStruct88.White, null);
		this.gclass1360_0.float_2 = 0.6f * this.GetMeterScale();
		this.gclass1360_0.float_3 = ((base.method_2("average_arrow", "1") == "1") ? 1f : 0f);
		this.gclass1405_0.method_11(this.gclass1360_0);
		this.method_8();
		this.method_9();
	}

	// Token: 0x0600282D RID: 10285 RVA: 0x000EB4C0 File Offset: 0x000E96C0
	private void method_8()
	{
		string a = base.method_2("centre_marker", "none");
		float num = this.method_6() * 4f;
		if (a == "circle")
		{
			float num2 = Math.Min(num, 5f * this.GetMeterScale());
			GClass1360 gclass = new GClass1360(Class51.Circle(64), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.835f, true, this.gstruct88_0, null);
			gclass.float_2 = 1.6f * num2 / 64f;
			this.gclass1405_0.method_11(gclass);
			GClass1360 gclass2 = new GClass1360(Class51.Circle(64), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.836f, true, new GStruct88(35, 132, 162), null);
			gclass2.float_2 = 1.6f * num2 / 2f / 64f;
			this.gclass1405_0.method_11(gclass2);
			return;
		}
		if (a == "line")
		{
			GClass1360 gclass3 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.835f, true, this.gstruct88_0, null);
			gclass3.gstruct84_2 = new GStruct84(1.5f, num) * 1.6f;
			this.gclass1405_0.method_11(gclass3);
		}
	}

	// Token: 0x0600282E RID: 10286 RVA: 0x000EB600 File Offset: 0x000E9800
	private void method_9()
	{
		if (base.method_2("labels", "none") != "text")
		{
			return;
		}
		float num = this.GetScaledHitWindow() / 2f;
		GClass1367 gclass1357_ = new GClass1367("Early", 8f, this.GetBarCenter() - new GStruct84(num + 4f, 0f), 0.85f, true, GStruct88.White)
		{
			genum275_0 = GEnum275.CentreRight,
			genum263_0 = (GEnum263)1
		};
		GClass1367 gclass1357_2 = new GClass1367("Late", 8f, this.GetBarCenter() + new GStruct84(num + 4f, 0f), 0.85f, true, GStruct88.White)
		{
			genum275_0 = GEnum275.CentreLeft,
			genum263_0 = (GEnum263)1
		};
		this.gclass1405_0.method_11(gclass1357_);
		this.gclass1405_0.method_11(gclass1357_2);
	}

	// Token: 0x0600282F RID: 10287 RVA: 0x000EB6DC File Offset: 0x000E98DC
	internal override void OnHitOffset(GClass1056 gclass1056_0, int? nullable_0)
	{
		float num = (float)(nullable_0 ?? (GClass1519.int_4 - gclass1056_0.int_0));
		this.int_0 = GClass1519.int_4 + 4000;
		base.method_5();
		num = ((num >= 0f) ? Math.Min(num, this.method_7()) : Math.Max(num, 0f - this.method_7()));
		float num2 = num / this.method_7() * (this.GetScaledHitWindow() / 2f);
		this.float_0 = this.float_0 * 0.8f + num2 * 0.2f;
		this.gclass1360_0.method_18(new GStruct84(this.GetBarCenter().X + this.float_0, this.gclass1360_0.gstruct84_0.Y), 800, (GEnum264)1);
		num = Math.Abs(num);
		GClass1360 gclass = this.gclass1360_1.Clone();
		gclass.genum263_0 = (GEnum263)2;
		gclass.bool_0 = false;
		gclass.float_0 = 0.85f;
		gclass.gstruct88_0 = ((num < (float)this.gclass1095_0.int_3) ? this.gstruct88_0 : ((num < (float)this.gclass1095_0.int_2) ? this.gstruct88_1 : this.gstruct88_2));
		gclass.gstruct84_1.X = this.GetBarCenter().X + num2;
		gclass.gstruct84_2.X = base.method_3("line_thickness", 3f);
		gclass.float_3 = 0.4f;
		gclass.bool_7 = true;
		gclass.method_15(10000, (GEnum264)0, 0);
		this.gclass1405_0.method_11(gclass);
	}

	// Token: 0x04001CE8 RID: 7400
	protected GClass1360 gclass1360_0;

	// Token: 0x04001CE9 RID: 7401
	private float float_0;

	// Token: 0x04001CEA RID: 7402
	private GClass1360 gclass1360_1;
}
