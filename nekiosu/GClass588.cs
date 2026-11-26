using System;
using System.Collections.Generic;

// Token: 0x02000B05 RID: 2821
public sealed class GClass588 : GClass585
{
	// Token: 0x06004E72 RID: 20082 RVA: 0x001F7D94 File Offset: 0x001F5F94
	public GClass588()
	{
		this.bool_0 = true;
		this.method_1(new List<GStruct88>());
		GClass1486.gclass1491_128.SubscribeChanged(delegate(object sender, EventArgs e)
		{
			foreach (GClass1357 gclass in this.gclass1405_0.list_2)
			{
				GClass1360 gclass2 = (GClass1360)gclass;
				gclass2.bool_0 = false;
				gclass2.method_15(GClass1545.smethod_1(0, 500), (GEnum264)0, 0);
			}
		});
	}

	// Token: 0x06004E73 RID: 20083 RVA: 0x00036A60 File Offset: 0x00034C60
	internal List<GStruct88> method_0()
	{
		return this.list_0;
	}

	// Token: 0x06004E74 RID: 20084 RVA: 0x00036A68 File Offset: 0x00034C68
	private void method_1(List<GStruct88> list_1)
	{
		this.list_0 = list_1;
	}

	// Token: 0x06004E75 RID: 20085 RVA: 0x00036A71 File Offset: 0x00034C71
	protected override void Dispose(bool bool_7)
	{
		this.gclass1405_0.Dispose();
		base.Dispose(bool_7);
	}

	// Token: 0x06004E76 RID: 20086 RVA: 0x00036A85 File Offset: 0x00034C85
	public override void Draw()
	{
		this.gclass1405_0.method_21();
		base.Draw();
	}

	// Token: 0x06004E77 RID: 20087 RVA: 0x001F7E28 File Offset: 0x001F6028
	public override void Update()
	{
		if (GClass1187.double_8 > 20.0)
		{
			return;
		}
		base.Update();
		if (this.bool_4)
		{
			if (GClass570.bool_2)
			{
				this.gclass1405_0.float_1 = Math.Max(0f, this.gclass1405_0.float_1 - 0.01f * (float)GClass1187.double_0);
			}
			else
			{
				this.gclass1405_0.float_1 = Math.Min(0.6f, this.gclass1405_0.float_1 + 0.01f * (float)GClass1187.double_0);
			}
		}
		if (GClass1486.gclass1491_128)
		{
			bool flag = this.bool_5 && GClass1187.double_8 > 16.666666666666668;
			if (GClass1187.bool_4)
			{
				long num = this.long_0;
				this.long_0 = num + 1L;
				if (num % (flag ? 10L : 6L) == 0L)
				{
					int num2 = 0;
					while ((float)num2 < this.float_2)
					{
						this.method_2(false);
						num2++;
					}
				}
			}
		}
		if (this.bool_2)
		{
			float num3 = 0f;
			int num4 = 40;
			for (int i = 0; i < num4; i++)
			{
				num3 += 2f * this.float_1[i] * (float)(num4 - i) / (float)num4;
			}
			this.float_2 = Math.Max(this.float_2, (float)Math.Min((double)num3 * 1.5, 6.0));
		}
		if (this.bool_6)
		{
			this.float_2 *= 1f - 0.05f * (float)GClass1187.double_0;
		}
		float num5 = (this.float_3 + this.float_2) * (float)GClass1187.double_0 * 0.5f;
		foreach (GClass1357 gclass in this.gclass1405_0.list_2)
		{
			GClass1360 gclass2 = (GClass1360)gclass;
			GClass1360 gclass3 = gclass2;
			gclass3.gstruct84_1.Y = gclass3.gstruct84_1.Y - num5 * (0.2f + this.float_4 * (1f - gclass2.float_2));
			if (!GClass1187.bool_6)
			{
				GClass1360 gclass4 = gclass2;
				gclass4.gstruct84_1.Y = gclass4.gstruct84_1.Y + GClass1328.gstruct84_3.Y / GClass1187.gclass1433_0.method_2() * (0.2f + (1f - gclass2.float_2) / 1f) * 0.02f;
				GClass1360 gclass5 = gclass2;
				gclass5.gstruct84_1.X = gclass5.gstruct84_1.X + GClass1328.gstruct84_3.X / GClass1187.gclass1433_0.method_2() * (0.2f + (1f - gclass2.float_2) / 1f) * 0.02f;
			}
			if (gclass2.gstruct84_1.Y < -50f)
			{
				gclass2.bool_0 = false;
			}
		}
		if (this.bool_3)
		{
			this.gclass1405_0.float_0 = (float)Math.Pow((double)Math.Max(this.bool_2 > false, Math.Min(1f, num5 / 10f)), 3.0);
		}
	}

	// Token: 0x06004E78 RID: 20088 RVA: 0x001F8148 File Offset: 0x001F6348
	private void method_2(bool bool_7)
	{
		if (this.bool_1 && this.method_0().Count != 0)
		{
			GStruct88 gstruct88_ = this.method_0()[GClass1545.smethod_1(0, this.method_0().Count)];
			float num = GClass1545.smethod_6(0.2f, 1f);
			GClass1360 gclass1357_ = new GClass1360(GClass1422.smethod_1("triangle", (!Class156.bool_0) ? ((GEnum199)1) : ((GEnum199)7), null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(GClass1545.smethod_5((float)GClass1187.gclass1433_0.method_0()), bool_7 ? GClass1545.smethod_5((float)GClass1187.gclass1433_0.method_1()) : ((float)GClass1187.gclass1433_0.method_1() + 50f)), 0.8f - num * 0.01f, true, GStruct88.White, null)
			{
				gstruct88_0 = gstruct88_,
				float_2 = num
			};
			this.gclass1405_0.method_11(gclass1357_);
		}
	}

	// Token: 0x04003A7C RID: 14972
	internal float float_2 = 100f;

	// Token: 0x04003A7D RID: 14973
	internal float float_3 = 1f;

	// Token: 0x04003A7E RID: 14974
	internal bool bool_1 = true;

	// Token: 0x04003A7F RID: 14975
	internal bool bool_2 = true;

	// Token: 0x04003A80 RID: 14976
	internal bool bool_3 = true;

	// Token: 0x04003A81 RID: 14977
	internal bool bool_4 = true;

	// Token: 0x04003A82 RID: 14978
	internal bool bool_5 = true;

	// Token: 0x04003A83 RID: 14979
	internal float float_4 = 1.4f;

	// Token: 0x04003A84 RID: 14980
	private bool bool_6 = true;

	// Token: 0x04003A85 RID: 14981
	private GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04003A86 RID: 14982
	private long long_0;

	// Token: 0x04003A87 RID: 14983
	private GStruct84? nullable_0;

	// Token: 0x04003A88 RID: 14984
	private List<GStruct88> list_0;
}
