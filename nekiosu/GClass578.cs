using System;
using System.Collections.Generic;

// Token: 0x020005A6 RID: 1446
public sealed class GClass578 : GClass562
{
	// Token: 0x06002CF5 RID: 11509 RVA: 0x00022516 File Offset: 0x00020716
	internal GClass578(GClass1186 gclass1186_1, GClass572 gclass572_1, GStruct84 gstruct84_1) : base(gclass1186_1)
	{
		this.gclass572_0 = gclass572_1;
		this.gclass813_0 = gclass572_1.gclass813_0;
		this.gstruct84_0 = gstruct84_1;
		this.float_0 = 34f;
		this.Initialize();
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x001178D4 File Offset: 0x00115AD4
	public override void Initialize()
	{
		this.gclass1405_0 = new GClass1405(true);
		this.gclass1405_0.method_11(new GClass1360(GClass1422.smethod_1("editor-metronome-bg", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, this.gstruct84_0, 0f, true, GStruct88.White, null));
		float num = this.gstruct84_0.X - 179f;
		float float_ = this.gstruct84_0.Y + 18f;
		this.gclass1361_0 = new GClass578.GClass1361[]
		{
			new GClass578.GClass1361(new GStruct84(num + this.float_0 * 3f, float_)),
			new GClass578.GClass1361(new GStruct84(num + this.float_0 * 2f, float_)),
			new GClass578.GClass1361(new GStruct84(num + this.float_0, float_)),
			new GClass578.GClass1361(new GStruct84(num, float_))
		};
		this.gclass1405_0.method_13<GClass578.GClass1361>(this.gclass1361_0);
		num = this.gstruct84_0.X - 60f;
		float_ = this.gstruct84_0.Y + this.float_0;
		GClass1349 gclass = new GClass1349(GClass1311.smethod_0(GEnum116.EditorModeTiming_TapHere), new GStruct84(num, float_), new GStruct84(136f, 25f), 1f, GStruct88.SkyBlue, delegate(object sender, EventArgs e)
		{
			this.method_1();
		}, true, true, new float?(12f), true);
		gclass.bool_0 = false;
		gclass.method_5(GClass1311.smethod_0(GEnum116.EditorModeTiming_TapHereTooltip));
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		num = this.gstruct84_0.X - 3f;
		float_ = this.gstruct84_0.Y + 4f;
		GClass1349 gclass2 = new GClass1349(GClass1311.smethod_0(GEnum116.General_Reset), new GStruct84(num, float_), new GStruct84(58f, 58f), 1f, GStruct88.Orange, new EventHandler(this.method_0), true, true, new float?(12f), true);
		this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x00022555 File Offset: 0x00020755
	private void method_0(object sender, EventArgs e)
	{
		this.gclass813_0.method_19();
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x00117AD0 File Offset: 0x00115CD0
	internal void method_1()
	{
		if (GClass1519.genum277_0 != (GEnum277)1)
		{
			GClass1519.Pause();
		}
		this.gclass813_0.gclass579_0.int_6 = 3;
		if (this.list_0.Count > 0 && GClass1519.int_4 == this.list_0[this.list_0.Count - 1])
		{
			return;
		}
		if (this.list_0.Count > 0 && this.list_0[this.list_0.Count - 1] > GClass1519.int_4)
		{
			this.list_0.Clear();
		}
		if (this.list_0.Count == 1 && GClass1519.int_4 - this.list_0[0] > 1000)
		{
			this.list_0.Clear();
		}
		if (this.list_0.Count == 0)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_TapInTimeToTheBeat), 5000, (GEnum197)0);
		}
		else if (this.list_0.Count == 2)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_KeepGoing), 5000, (GEnum197)0);
		}
		else if (this.list_0.Count >= 4)
		{
			if (this.list_0.Count < 8)
			{
				GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_TapMoreTimes), 7 - this.list_0.Count), 5000, (GEnum197)0);
			}
			else if (this.list_0.Count == 8)
			{
				GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_TapToIncreaseAccuracy), 5000, (GEnum197)0);
			}
			else if (this.list_0.Count == 16)
			{
				GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_BPMSensitivity), 0), 5000, (GEnum197)0);
			}
			else if (this.list_0.Count == 32)
			{
				GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_BPMSensitivity), 1), 5000, (GEnum197)0);
			}
			else if (this.list_0.Count == 64)
			{
				GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.EditorModeTiming_Tap_BPMSensitivity), 2), 5000, (GEnum197)0);
			}
		}
		this.list_0.Add(GClass1519.int_4);
		int num = 0;
		if (this.list_0.Count >= 8)
		{
			IL_740:
			while (this.list_0.Count >= 2)
			{
				double num2 = (double)((float)(this.list_0[this.list_0.Count - 1] - this.list_0[1]) / ((float)this.list_0.Count - 2f));
				for (int i = 0; i < this.list_0.Count - 1; i++)
				{
					int num3 = this.list_0[i + 1] - this.list_0[i];
					if ((double)Math.Abs(num3) > num2 * 1.4)
					{
						this.list_0.RemoveAt(i + 1);
						if (i < this.list_0.Count - 1)
						{
							num3 = this.list_0[i + 1] - this.list_0[i];
							this.list_0.RemoveAt(i + 1);
						}
						for (int j = i + 1; j < this.list_0.Count; j++)
						{
							List<int> list = this.list_0;
							int index = j;
							list[index] -= num3;
						}
						num++;
						goto IL_740;
					}
				}
				double num4 = 0.0;
				for (int k = 1; k < this.list_0.Count - 1; k++)
				{
					num4 += Math.Abs((double)this.list_0[k + 1] - ((double)this.list_0[k] + num2)) * (1.0 + (double)k / 64.0);
				}
				num4 /= (double)((float)this.list_0.Count - 1f);
				double num5 = ((double)(this.list_0[this.list_0.Count - 1] - this.list_0[1]) + num4) / (double)((float)this.list_0.Count - 2f);
				double num6 = ((double)(this.list_0[this.list_0.Count - 1] - this.list_0[1]) - num4) / (double)((float)this.list_0.Count - 2f);
				double num7 = 0.0;
				double num8 = 10000.0;
				while (num6 < num5)
				{
					double num9 = Math.Round(60000.0 / num6, (this.list_0.Count >= 64) ? 2 : ((this.list_0.Count >= 32) ? 1 : 0));
					if (Math.Abs(60000.0 / num9 - num2) < num8)
					{
						num8 = Math.Abs(60000.0 / num7 - num2);
						num7 = num9;
					}
					num6 += ((this.list_0.Count >= 64) ? 0.05 : ((this.list_0.Count < 32) ? 0.1 : 0.5));
				}
				double num10 = 60000.0 / num7;
				double double_ = -1.0;
				double num11 = 1000.0;
				int l = 0;
				while (l < this.list_0.Count - 1)
				{
					double num12 = (double)this.list_0[l] - num10 * (double)l;
					double num13 = 0.0;
					double num14 = 0.0;
					int num15 = 0;
					for (int m = 1; m < this.list_0.Count - 1; m++)
					{
						if (l != m)
						{
							num15++;
							num13 += num12 + num10 * (double)m - (double)this.list_0[m];
							num14 = Math.Max(num14, Math.Abs(num12 + num10 * (double)m - (double)this.list_0[m]));
						}
					}
					if (Math.Abs(num13) / (double)num15 <= 200.0)
					{
						if (num14 < num11)
						{
							num11 = num14;
							double_ = num12;
						}
						l++;
					}
					else
					{
						if (l == 0)
						{
							this.list_0.RemoveAt(l);
							for (int n = 0; n < this.list_0.Count; n++)
							{
								List<int> list = this.list_0;
								int index = n;
								list[index] -= (int)Math.Round(num2);
							}
							num++;
							goto IL_740;
						}
						l--;
						int num16 = this.list_0[l + 1] - this.list_0[l];
						this.list_0.RemoveAt(l + 1);
						if (l < this.list_0.Count - 1)
						{
							num16 = this.list_0[l + 1] - this.list_0[l];
							this.list_0.RemoveAt(l + 1);
						}
						for (int num17 = l + 1; num17 < this.list_0.Count; num17++)
						{
							List<int> list = this.list_0;
							int index = num17;
							list[index] -= num16;
						}
						num++;
						goto IL_740;
					}
				}
				double num18 = (double)this.list_0[this.list_0.Count - 1] - (double)(this.list_0.Count - 1) * num10;
				GClass1519.smethod_76(60000.0 / num7);
				if (GClass1519.smethod_78() == 0.0)
				{
					GClass1519.smethod_79(double_);
				}
				else
				{
					GClass1519.smethod_79(GClass1519.smethod_78() - (GClass1519.smethod_78() - num18) / 2.0);
				}
				this.gclass572_0.gclass902_0.bool_3 = true;
				if (GClass1519.int_4 != this.list_0[this.list_0.Count - 1])
				{
					GClass1519.smethod_3(this.list_0[this.list_0.Count - 1], false, false);
				}
				num2 -= num4;
				goto IL_819;
			}
			return;
		}
		IL_819:
		if (double.IsInfinity(GClass1519.smethod_75()))
		{
			this.gclass813_0.method_19();
		}
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x00022562 File Offset: 0x00020762
	internal void method_2()
	{
		this.list_0.Clear();
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x00118310 File Offset: 0x00116510
	public override void Draw()
	{
		byte byte_ = 0;
		byte byte_2 = 0;
		byte byte_3 = 0;
		byte b = 0;
		byte b2 = 0;
		byte b3 = 0;
		if (GClass1519.smethod_74() && (double)GClass1519.int_4 >= GClass1519.smethod_78())
		{
			double num = GClass1519.smethod_63() % (GClass1519.smethod_75() * (double)GClass1519.smethod_83()) / GClass1519.smethod_75();
			if (num < 1.0)
			{
				byte_ = (byte)(187.0 * (1.0 - num));
				byte_2 = (byte)(255.0 * (1.0 - num));
				byte_3 = (byte)(51.0 * (1.0 - num));
			}
			else
			{
				num %= 3.0;
				if (num < 1.0)
				{
					b3 = (byte)(255.0 * (1.0 - num));
				}
				else if (num < 2.0)
				{
					b = (byte)(255.0 * (2.0 - num));
				}
				else if (num < 3.0)
				{
					b2 = (byte)(255.0 * (3.0 - num));
				}
			}
		}
		this.gclass1361_0[0].gstruct88_0 = new GStruct88(byte_, byte_2, byte_3, 0);
		this.gclass1361_0[1].gstruct88_0 = new GStruct88(b, b, b, 0);
		this.gclass1361_0[2].gstruct88_0 = new GStruct88(b2, b2, b2, 0);
		this.gclass1361_0[3].gstruct88_0 = new GStruct88(b3, b3, b3, 0);
		this.gclass1405_0.method_21();
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x0002256F File Offset: 0x0002076F
	internal void method_3()
	{
		this.gclass1405_0.Dispose();
	}

	// Token: 0x04002115 RID: 8469
	private GClass572 gclass572_0;

	// Token: 0x04002116 RID: 8470
	private GClass813 gclass813_0;

	// Token: 0x04002117 RID: 8471
	internal GClass1405 gclass1405_0;

	// Token: 0x04002118 RID: 8472
	private GClass578.GClass1361[] gclass1361_0;

	// Token: 0x04002119 RID: 8473
	internal GStruct84 gstruct84_0;

	// Token: 0x0400211A RID: 8474
	internal float float_0;

	// Token: 0x0400211B RID: 8475
	private List<int> list_0 = new List<int>();

	// Token: 0x020005A7 RID: 1447
	public sealed class GClass1361 : GClass1360
	{
		// Token: 0x06002CFD RID: 11517 RVA: 0x001184A8 File Offset: 0x001166A8
		internal GClass1361(GStruct84 gstruct84_9) : base(GClass1422.smethod_1("editor-metronome-beat-lighting", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, gstruct84_9, 0.9f, true, GStruct88.White, null)
		{
		}
	}
}
