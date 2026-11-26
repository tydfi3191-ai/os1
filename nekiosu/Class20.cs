using System;
using System.Collections.Generic;
using System.Drawing;

// Token: 0x020004E9 RID: 1257
[Attribute2]
internal sealed class Class20 : IDisposable
{
	// Token: 0x0600266B RID: 9835 RVA: 0x0001E13D File Offset: 0x0001C33D
	internal void method_0()
	{
		this.bool_3 = (GClass1340.smethod_1() == GEnum103.Pressed);
		this.bool_0 = (GClass1340.smethod_3() == GEnum103.Pressed);
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x0600266C RID: 9836 RVA: 0x0001E15B File Offset: 0x0001C35B
	// (set) Token: 0x0600266D RID: 9837 RVA: 0x0001E163 File Offset: 0x0001C363
	internal int? HoveredTime { get; private set; }

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x0600266E RID: 9838 RVA: 0x0001E16C File Offset: 0x0001C36C
	// (set) Token: 0x0600266F RID: 9839 RVA: 0x0001E174 File Offset: 0x0001C374
	internal Struct14? HoveredSegment { get; private set; }

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06002670 RID: 9840 RVA: 0x0001E17D File Offset: 0x0001C37D
	// (set) Token: 0x06002671 RID: 9841 RVA: 0x0001E185 File Offset: 0x0001C385
	internal int? HoveredCheckpoint { get; private set; }

	// Token: 0x06002672 RID: 9842 RVA: 0x000DC748 File Offset: 0x000DA948
	internal Class20(GClass567 gclass567_1)
	{
		this.gclass567_0 = gclass567_1;
		this.gclass1405_0 = new GClass1405(true);
		this.gclass1405_0.bool_1 = false;
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.9f, true, GStruct88.Black, null);
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_1 = Class20.smethod_0(0.91f);
		this.gclass1360_2 = Class20.smethod_0(0.911f);
		this.gclass1360_3 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopCentre, (GEnum263)0, GStruct84.Zero, 0.92f, true, GStruct88.White, null);
		this.gclass1360_3.float_2 = 1.6f;
		this.gclass1360_4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopCentre, (GEnum263)0, GStruct84.Zero, 0.913f, true, GStruct88.White, null);
		this.gclass1360_4.float_2 = 1.6f;
		this.gclass1360_5 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.912f, true, new GStruct88(100, 200, byte.MaxValue), null);
		this.gclass1360_5.float_2 = 1.6f;
		this.gclass1367_0 = new GClass1367("Practice", 11f, GStruct84.Zero, 0.93f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_1 = new GClass1367(string.Empty, 11f, GStruct84.Zero, 0.93f, true, GStruct88.White);
		this.gclass1367_1.genum275_0 = GEnum275.CentreRight;
		this.gclass1367_2 = new GClass1367(string.Empty, 11f, GStruct84.Zero, 0.94f, true, GStruct88.White);
		this.gclass1367_2.genum275_0 = GEnum275.BottomCentre;
		this.gclass1367_2.method_57(new GStruct88(0, 0, 0, 200));
		this.gclass1405_0.method_13<GClass1360>(new GClass1360[]
		{
			this.gclass1360_0,
			this.gclass1360_1,
			this.gclass1360_2,
			this.gclass1360_5,
			this.gclass1360_4,
			this.gclass1360_3,
			this.gclass1367_0,
			this.gclass1367_1,
			this.gclass1367_2
		});
		GClass1360[] array = new GClass1360[]
		{
			this.gclass1360_0,
			this.gclass1360_1,
			this.gclass1360_2,
			this.gclass1360_5,
			this.gclass1360_4,
			this.gclass1360_3,
			this.gclass1367_0,
			this.gclass1367_1,
			this.gclass1367_2
		};
		for (int i = 0; i < array.Length; i++)
		{
			array[i].float_3 = 0f;
		}
		this.method_4();
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_1), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.method_2), GEnum192.Default, (GEnum193)0);
	}

	// Token: 0x06002673 RID: 9843 RVA: 0x0001E18E File Offset: 0x0001C38E
	private bool method_1(object object_0, EventArgs eventArgs_0)
	{
		return this.method_3(-1);
	}

	// Token: 0x06002674 RID: 9844 RVA: 0x0001E197 File Offset: 0x0001C397
	private bool method_2(object object_0, EventArgs eventArgs_0)
	{
		return this.method_3(1);
	}

	// Token: 0x06002675 RID: 9845 RVA: 0x0001E1A0 File Offset: 0x0001C3A0
	private bool method_3(int int_7)
	{
		if (this.gclass567_0.IsPracticeHeld && this.gclass567_0.CanPracticeSeek)
		{
			this.gclass567_0.method_96(int_7 * 1000);
			return true;
		}
		return false;
	}

	// Token: 0x06002676 RID: 9846 RVA: 0x000DCA80 File Offset: 0x000DAC80
	private static GClass1360 smethod_0(float float_12)
	{
		return new GClass1360(null, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, float_12, true, GStruct88.White, null)
		{
			bool_15 = false
		};
	}

	// Token: 0x06002677 RID: 9847 RVA: 0x000DCAAC File Offset: 0x000DACAC
	private void method_4()
	{
		this.float_9 = (float)GClass1187.gclass1433_0.method_0();
		float num = 424f;
		float num2 = 408f;
		this.gclass1360_0.gstruct84_1 = new GStruct84(0f, num2);
		this.gclass1360_0.gstruct84_2 = new GStruct84(this.float_9, 72f);
		this.gclass1360_1.gstruct84_1 = (this.gclass1360_2.gstruct84_1 = new GStruct84(this.float_8, num));
		this.gclass1367_0.gstruct84_1 = new GStruct84(4f, 416f);
		this.gclass1367_1.gstruct84_1 = new GStruct84(this.float_9 - 4f, 416f);
	}

	// Token: 0x06002678 RID: 9848 RVA: 0x000DCB68 File Offset: 0x000DAD68
	private void method_5()
	{
		Class118 strainGraph = Class58.StrainGraph;
		float num = GClass1187.gclass1433_0.method_2();
		double num2;
		double num3;
		double num4;
		this.method_6(strainGraph, out num2, out num3, out num4);
		float num5 = (float)((num3 - num2) / (num4 - num2)) * this.float_9;
		float num6 = Math.Max(1f, this.float_9 - num5);
		int pixelsWide = Math.Min(2048, Math.Max(1, (int)Math.Round((double)(num6 * num))));
		int pixelsHigh = Math.Min(2048, Math.Max(1, (int)Math.Round((double)(56f * num))));
		string a = string.Concat(new string[]
		{
			pixelsWide.ToString(),
			"x",
			pixelsHigh.ToString(),
			"@",
			num5.ToString("0.0", GClass1187.numberFormatInfo_0)
		});
		if (a == this.string_0 && strainGraph == this.class118_0)
		{
			return;
		}
		this.string_0 = a;
		this.class118_0 = strainGraph;
		GClass1380 gclass = this.gclass1380_0;
		if (strainGraph != null)
		{
			this.gclass1380_0 = Class29.smethod_2(strainGraph, pixelsWide, pixelsHigh, 300f, 2f * num * 0.625f, 0f);
		}
		else
		{
			float barHeight = Math.Max(2f, 4f * num);
			this.gclass1380_0 = Class51.smethod_4(pixelsWide, pixelsHigh, delegate(Graphics graphics_0)
			{
				graphics_0.FillRectangle(Brushes.White, 0f, (float)pixelsHigh - barHeight, (float)pixelsWide, barHeight);
			});
		}
		this.int_5 = pixelsWide;
		this.float_8 = num5;
		this.gclass1360_1.gstruct84_1.X = (this.gclass1360_2.gstruct84_1.X = this.float_8);
		GStruct84 gstruct84_ = new GStruct84(num6 * num / (float)pixelsWide, 56f * num / (float)pixelsHigh);
		foreach (GClass1360 gclass2 in new GClass1360[]
		{
			this.gclass1360_2,
			this.gclass1360_1
		})
		{
			gclass2.SetTexture(this.gclass1380_0);
			gclass2.float_2 = 1f;
			gclass2.gstruct84_2 = gstruct84_;
		}
		if (gclass != null)
		{
			gclass.Dispose();
		}
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x000DCDB0 File Offset: 0x000DAFB0
	private void method_6(Class118 class118_1, out double double_0, out double double_1, out double double_2)
	{
		if (class118_1 != null)
		{
			double_1 = class118_1.double_3;
			double_2 = class118_1.double_4;
		}
		else
		{
			double_1 = (double)this.gclass567_0.PracticeFirstObjectTime;
			double_2 = (double)this.gclass567_0.ReplayEndTime;
		}
		double_0 = double_1;
		double_2 = Math.Max(double_1 + 1.0, double_2);
	}

	// Token: 0x0600267A RID: 9850 RVA: 0x000DCE0C File Offset: 0x000DB00C
	internal void method_7()
	{
		if (Math.Abs((float)GClass1187.gclass1433_0.method_0() - this.float_9) > 0.01f)
		{
			this.method_4();
		}
		this.method_5();
		bool canPracticeSeek = this.gclass567_0.CanPracticeSeek;
		bool flag = this.gclass567_0.IsPracticeHeld && !this.gclass567_0.IsPracticeRenaming;
		GStruct84 gstruct = GClass1340.smethod_20();
		bool flag2 = GClass1340.smethod_1() == GEnum103.Pressed;
		bool flag3 = GClass1340.smethod_3() == GEnum103.Pressed;
		float num = Math.Max(0f, Math.Min(1f, gstruct.X / Math.Max(1f, this.float_9 * GClass1187.gclass1433_0.method_2())));
		double num2;
		double num3;
		double num4;
		this.method_6(this.class118_0, out num2, out num3, out num4);
		if (flag || this.float_10 > 0f)
		{
			this.method_8();
		}
		int num5 = flag ? this.method_12(gstruct, num2, num4) : -1;
		this.list_4 = ((flag || this.float_10 > 0f) ? this.gclass567_0.PracticeCheckpointTimes : new List<int>());
		int num6 = (!flag || num5 >= 0) ? -1 : this.method_11(gstruct, num2, num4);
		if (flag2 && !this.bool_3)
		{
			this.bool_2 = (canPracticeSeek && flag && GClass1595.bool_0);
			this.int_3 = (this.bool_2 ? ((num5 >= 0 || num6 >= 0) ? num5 : this.method_10(gstruct, num2, num4)) : -1);
			if (this.bool_2 && num5 < 0 && num6 < 0)
			{
				num5 = this.int_3;
			}
			this.int_4 = (this.bool_2 ? num6 : -1);
			this.bool_4 = (canPracticeSeek && flag && !this.bool_2);
			this.int_1 = (this.bool_4 ? num5 : -1);
			this.int_6 = ((!this.bool_4 || this.int_1 >= 0) ? -1 : num6);
			this.float_11 = num * this.float_9;
			this.bool_5 = false;
		}
		if (flag2 && this.bool_4 && flag && this.int_1 < 0 && this.int_6 < 0)
		{
			if (!this.bool_5 && Math.Abs(num * this.float_9 - this.float_11) >= 4f)
			{
				this.bool_5 = true;
			}
			if (this.bool_5)
			{
				this.gclass567_0.method_97((int)Math.Round(num2 + (double)num * (num4 - num2)), true);
			}
		}
		if (!flag2 && this.bool_2)
		{
			this.bool_2 = false;
			if (this.int_3 >= 0 && num5 < 0 && num6 < 0 && this.method_10(gstruct, num2, num4) == this.int_3)
			{
				num5 = this.int_3;
			}
			if (flag && this.int_3 >= 0 && this.int_3 == num5)
			{
				this.gclass567_0.method_84(new Struct15(this.list_2[this.int_3]));
			}
			else if (flag && this.int_4 >= 0 && this.int_4 == num6)
			{
				this.gclass567_0.method_84(new Struct15(this.list_4[this.int_4]));
			}
		}
		if (!flag2 && this.bool_4)
		{
			this.bool_4 = false;
			if (flag && this.int_1 >= 0 && this.int_1 == num5)
			{
				this.gclass567_0.method_86(this.list_2[this.int_1]);
			}
			else if (flag && this.int_6 >= 0 && this.int_6 == num6)
			{
				this.gclass567_0.method_85(this.list_4[this.int_6]);
			}
			else if (flag && this.int_1 < 0 && this.int_6 < 0)
			{
				this.gclass567_0.method_97((int)Math.Round(num2 + (double)num * (num4 - num2)), false);
			}
			this.int_1 = -1;
			this.int_6 = -1;
			this.bool_5 = false;
		}
		float num7 = num * this.float_9;
		if (flag3 && !this.bool_0 && canPracticeSeek && flag)
		{
			this.bool_1 = true;
			this.float_7 = num7;
			this.int_1 = num5;
			this.int_2 = num6;
		}
		if (!flag3 && this.bool_1)
		{
			this.bool_1 = false;
			if (flag && Math.Abs(num7 - this.float_7) >= 4f)
			{
				int num8 = (int)Math.Round(num2 + (double)(this.float_7 / this.float_9) * (num4 - num2));
				int num9 = (int)Math.Round(num2 + (double)num * (num4 - num2));
				this.gclass567_0.method_87(new Struct14(num8, num9));
			}
			else if (flag && this.int_1 >= 0 && this.int_1 == num5)
			{
				this.gclass567_0.method_95(this.list_2[this.int_1]);
			}
			else if (flag && this.int_2 >= 0 && this.int_2 == num6)
			{
				this.gclass567_0.method_90(this.list_4[this.int_2]);
			}
			else if (flag && this.int_1 < 0 && this.int_2 < 0)
			{
				this.gclass567_0.method_89((int)Math.Round(num2 + (double)num * (num4 - num2)));
			}
			this.int_1 = -1;
			this.int_2 = -1;
		}
		if (!canPracticeSeek)
		{
			this.bool_4 = false;
			this.bool_1 = false;
			this.bool_2 = false;
		}
		this.bool_3 = flag2;
		this.bool_0 = flag3;
		bool flag4 = canPracticeSeek && (this.gclass567_0.IsPracticeHeld || this.bool_4);
		this.float_10 = Math.Max(0f, Math.Min(1f, this.float_10 + (flag4 ? 0.2f : -0.2f) * (float)GClass1187.double_0));
		double num10 = Math.Max(0.0, Math.Min(1.0, ((double)GClass1519.int_4 - num3) / (num4 - num3)));
		this.gclass1360_2.ResetSourceRectangle();
		this.gclass1360_2.int_3 = (int)Math.Round(num10 * (double)this.int_5);
		this.gclass1360_2.gstruct88_0 = new GStruct88(230, 141, 235);
		this.gclass1360_1.gstruct88_0 = new GStruct88(150, 140, 170);
		this.gclass1360_0.float_3 = this.float_10 * 0.45f;
		this.gclass1360_1.float_3 = this.float_10 * 0.6f;
		this.gclass1360_2.float_3 = this.float_10 * 0.95f;
		this.gclass1367_0.float_3 = (this.gclass1367_1.float_3 = this.float_10);
		this.gclass1360_3.float_3 = (this.gclass1367_2.float_3 = this.float_10);
		int? practiceJumpTime = this.gclass567_0.PracticeJumpTime;
		this.gclass1360_4.float_3 = ((practiceJumpTime != null) ? (this.float_10 * 0.5f) : 0f);
		if (practiceJumpTime != null)
		{
			this.gclass1360_4.gstruct84_1 = new GStruct84((float)Math.Max(0.0, Math.Min(1.0, ((double)practiceJumpTime.Value - num2) / (num4 - num2))) * this.float_9, 424f);
			this.gclass1360_4.gstruct84_2 = new GStruct84(1.5f, 56f);
		}
		List<int> list = (this.float_10 > 0f) ? this.list_4 : new List<int>();
		Struct15? @struct = (this.float_10 > 0f) ? this.gclass567_0.PracticeAutoStartPoint : null;
		while (this.list_0.Count < list.Count)
		{
			GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopCentre, (GEnum263)0, GStruct84.Zero, 0.915f, true, new GStruct88(byte.MaxValue, 204, 34), null);
			gclass.float_2 = 1.6f;
			gclass.float_3 = 0f;
			this.list_0.Add(gclass);
			this.gclass1405_0.method_11(gclass);
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass1360 gclass2 = this.list_0[i];
			gclass2.float_3 = ((i < list.Count) ? this.float_10 : 0f);
			if (i < list.Count)
			{
				gclass2.gstruct84_1 = new GStruct84((float)Math.Max(0.0, Math.Min(1.0, ((double)list[i] - num2) / (num4 - num2))) * this.float_9, 424f);
				gclass2.gstruct84_2 = new GStruct84((i == num6) ? 2.5f : 1.5f, 56f);
				GClass1357 gclass3 = gclass2;
				if (@struct == null)
				{
					goto IL_916;
				}
				Struct15 value = @struct.Value;
				if (!value.method_0(list[i]))
				{
					goto IL_916;
				}
				GStruct88 gstruct2 = Class20.gstruct88_0;
				IL_927:
				gclass3.gstruct88_0 = gstruct2;
				goto IL_92C;
				IL_916:
				gstruct2 = new GStruct88(byte.MaxValue, 204, 34);
				goto IL_927;
			}
			IL_92C:;
		}
		Struct14? activePracticeSegment = this.gclass567_0.ActivePracticeSegment;
		while (this.list_1.Count < this.list_2.Count)
		{
			GClass1360 gclass4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.917f, true, GStruct88.White, null);
			gclass4.float_2 = 1.6f;
			gclass4.float_3 = 0f;
			this.list_1.Add(gclass4);
			this.gclass1405_0.method_11(gclass4);
		}
		for (int j = 0; j < this.list_1.Count; j++)
		{
			GClass1360 gclass5 = this.list_1[j];
			if (j >= this.list_2.Count)
			{
				gclass5.float_3 = 0f;
			}
			else
			{
				float num11 = this.method_9(this.list_2[j].int_0, num2, num4);
				float num12 = this.method_9(this.list_2[j].int_1, num2, num4);
				bool flag5 = activePracticeSegment != null && activePracticeSegment.Value.Equals(this.list_2[j]);
				bool flag6;
				if (@struct != null)
				{
					Struct15 value = @struct.Value;
					flag6 = value.method_1(this.list_2[j]);
				}
				else
				{
					flag6 = false;
				}
				bool flag7 = flag6;
				float num13 = flag5 ? 5.5f : 4f;
				gclass5.gstruct84_1 = new GStruct84(num11, Class20.smethod_2(this.list_3[j]) - (num13 - 4f) / 2f);
				gclass5.gstruct84_2 = new GStruct84(Math.Max(1.5f, num12 - num11), num13);
				GStruct88 gstruct3 = (!this.gclass567_0.method_88(this.list_2[j])) ? new GStruct88(130, 130, 140) : (flag7 ? Class20.gstruct88_0 : new GStruct88(100, 200, byte.MaxValue));
				gclass5.gstruct88_0 = ((flag5 || j == num5) ? Class20.smethod_1(gstruct3) : gstruct3);
				gclass5.float_3 = this.float_10 * ((flag5 || j == num5) ? 1f : 0.8f);
			}
		}
		this.gclass1360_5.float_3 = ((!this.bool_1 || Math.Abs(num7 - this.float_7) < 4f) ? 0f : (this.float_10 * 0.3f));
		this.gclass1360_5.gstruct84_1 = new GStruct84(Math.Min(this.float_7, num7), 424f);
		this.gclass1360_5.gstruct84_2 = new GStruct84(Math.Abs(num7 - this.float_7), 56f);
		string text = "Practice";
		if (@struct != null)
		{
			string str = text;
			Struct15 value = @struct.Value;
			string str2;
			if (value.nullable_0 == null)
			{
				str2 = ": plays start at " + Class20.smethod_3(@struct.Value.int_0);
			}
			else
			{
				string str3 = ": plays start at ";
				value = @struct.Value;
				string str4 = Class20.smethod_3(value.nullable_0.Value.int_0);
				string str5 = " - ";
				value = @struct.Value;
				str2 = str3 + str4 + str5 + Class20.smethod_3(value.nullable_0.Value.int_1);
			}
			text = str + str2;
		}
		if (text != this.string_3)
		{
			this.string_3 = text;
			this.gclass1367_0.SetText(text);
		}
		this.gclass1360_3.gstruct84_1 = new GStruct84(num * this.float_9, 424f);
		this.gclass1360_3.gstruct84_2 = new GStruct84(1.5f, 56f);
		float num14 = Math.Max(14f, this.gclass1367_2.GetTextSize().X / 2f + 2f);
		this.gclass1367_2.gstruct84_1 = new GStruct84(Math.Max(num14, Math.Min(this.float_9 - num14, num * this.float_9)), 423f);
		string text2 = Class20.smethod_3(GClass1519.int_4) + " / " + Class20.smethod_3((int)num4);
		if (text2 != this.string_1)
		{
			this.string_1 = text2;
			this.gclass1367_1.SetText(text2);
		}
		this.HoveredTime = (flag ? new int?((int)Math.Round(num2 + (double)num * (num4 - num2))) : null);
		this.HoveredSegment = ((num5 < 0 || num5 >= this.list_2.Count) ? null : new Struct14?(this.list_2[num5]));
		this.HoveredCheckpoint = ((num6 < 0 || num6 >= this.list_4.Count) ? null : new int?(this.list_4[num6]));
		string text3 = Class20.smethod_3((int)Math.Round(num2 + (double)num * (num4 - num2)));
		if (this.bool_1 && Math.Abs(num7 - this.float_7) >= 4f)
		{
			text3 = Class20.smethod_3((int)Math.Round(num2 + (double)(Math.Min(this.float_7, num7) / this.float_9) * (num4 - num2))) + " - " + Class20.smethod_3((int)Math.Round(num2 + (double)(Math.Max(this.float_7, num7) / this.float_9) * (num4 - num2)));
		}
		else if (this.HoveredSegment != null)
		{
			text3 = this.gclass567_0.method_91(this.HoveredSegment.Value.int_0, new Struct14?(this.HoveredSegment.Value));
		}
		else if (this.HoveredCheckpoint != null)
		{
			text3 = this.gclass567_0.method_91(this.HoveredCheckpoint.Value, null);
		}
		if (text3 != this.string_2)
		{
			this.string_2 = text3;
			this.gclass1367_2.SetText(text3);
		}
	}

	// Token: 0x0600267B RID: 9851 RVA: 0x000DDD90 File Offset: 0x000DBF90
	private void method_8()
	{
		this.list_2 = this.gclass567_0.PracticeSegmentList;
		this.list_3.Clear();
		int[] array = new int[6];
		for (int i = 0; i < 6; i++)
		{
			array[i] = int.MinValue;
		}
		foreach (Struct14 @struct in this.list_2)
		{
			int num = 0;
			while (num < 5 && array[num] > @struct.int_0)
			{
				num++;
			}
			array[num] = Math.Max(array[num], @struct.int_1);
			this.list_3.Add(num);
		}
	}

	// Token: 0x0600267C RID: 9852 RVA: 0x000DDE50 File Offset: 0x000DC050
	private static GStruct88 smethod_1(GStruct88 gstruct88_1)
	{
		return new GStruct88((byte)((float)gstruct88_1.R + (float)(byte.MaxValue - gstruct88_1.R) * 0.35f), (byte)((float)gstruct88_1.G + (float)(byte.MaxValue - gstruct88_1.G) * 0.35f), (byte)((float)gstruct88_1.B + (float)(byte.MaxValue - gstruct88_1.B) * 0.35f));
	}

	// Token: 0x0600267D RID: 9853 RVA: 0x0001E1D1 File Offset: 0x0001C3D1
	private float method_9(int int_7, double double_0, double double_1)
	{
		return (float)Math.Max(0.0, Math.Min(1.0, ((double)int_7 - double_0) / (double_1 - double_0))) * this.float_9;
	}

	// Token: 0x0600267E RID: 9854 RVA: 0x0001E1FF File Offset: 0x0001C3FF
	private static float smethod_2(int int_7)
	{
		return 427f + (float)int_7 * 6f;
	}

	// Token: 0x0600267F RID: 9855 RVA: 0x000DDEB8 File Offset: 0x000DC0B8
	private int method_10(GStruct84 gstruct84_0, double double_0, double double_1)
	{
		float num = GClass1187.gclass1433_0.method_2();
		float num2 = gstruct84_0.X / num;
		if (gstruct84_0.Y / num < 424f)
		{
			return -1;
		}
		Struct15? practiceAutoStartPoint = this.gclass567_0.PracticeAutoStartPoint;
		Struct14? activePracticeSegment = this.gclass567_0.ActivePracticeSegment;
		int num3 = -1;
		for (int i = 0; i < this.list_2.Count; i++)
		{
			if (num2 >= this.method_9(this.list_2[i].int_0, double_0, double_1) && num2 <= this.method_9(this.list_2[i].int_1, double_0, double_1))
			{
				if (practiceAutoStartPoint != null && practiceAutoStartPoint.Value.method_1(this.list_2[i]))
				{
					return i;
				}
				if (num3 < 0 || (activePracticeSegment != null && activePracticeSegment.Value.Equals(this.list_2[i])))
				{
					num3 = i;
				}
			}
		}
		return num3;
	}

	// Token: 0x06002680 RID: 9856 RVA: 0x000DDFC0 File Offset: 0x000DC1C0
	private int method_11(GStruct84 gstruct84_0, double double_0, double double_1)
	{
		float num = GClass1187.gclass1433_0.method_2();
		float num2 = gstruct84_0.X / num;
		if (gstruct84_0.Y / num < 424f)
		{
			return -1;
		}
		int result = -1;
		float num3 = 3f;
		for (int i = 0; i < this.list_4.Count; i++)
		{
			float num4 = Math.Abs(this.method_9(this.list_4[i], double_0, double_1) - num2);
			if (num4 <= num3)
			{
				result = i;
				num3 = num4;
			}
		}
		return result;
	}

	// Token: 0x06002681 RID: 9857 RVA: 0x000DE040 File Offset: 0x000DC240
	private int method_12(GStruct84 gstruct84_0, double double_0, double double_1)
	{
		float num = GClass1187.gclass1433_0.method_2();
		float num2 = gstruct84_0.X / num;
		float num3 = gstruct84_0.Y / num;
		for (int i = this.list_2.Count - 1; i >= 0; i--)
		{
			float num4 = Class20.smethod_2(this.list_3[i]) - 1f - 1f;
			float num5 = this.method_9(this.list_2[i].int_0, double_0, double_1);
			float num6 = Math.Max(num5 + 1.5f, this.method_9(this.list_2[i].int_1, double_0, double_1));
			if (num2 >= num5 - 1f && num2 <= num6 + 1f && num3 >= num4 && num3 <= num4 + 6f + 1f)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06002682 RID: 9858 RVA: 0x0001E20F File Offset: 0x0001C40F
	internal void method_13()
	{
		if (this.float_10 > 0f)
		{
			this.gclass1405_0.method_21();
		}
	}

	// Token: 0x06002683 RID: 9859 RVA: 0x000DE11C File Offset: 0x000DC31C
	internal static string smethod_3(int int_7)
	{
		int num = Math.Max(0, int_7) / 1000;
		return (num / 60).ToString() + ":" + (num % 60).ToString("00");
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x000DE160 File Offset: 0x000DC360
	public void Dispose()
	{
		GClass1328.smethod_40((GEnum249)1, new GDelegate134(this.method_1), GEnum192.Default);
		GClass1328.smethod_40((GEnum249)0, new GDelegate134(this.method_2), GEnum192.Default);
		this.gclass1405_0.Dispose();
		GClass1380 gclass = this.gclass1380_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass1380_0 = null;
	}

	// Token: 0x04001B56 RID: 6998
	private const float float_0 = 56f;

	// Token: 0x04001B57 RID: 6999
	private const float float_1 = 16f;

	// Token: 0x04001B58 RID: 7000
	private const float float_2 = 0.625f;

	// Token: 0x04001B59 RID: 7001
	private const float float_3 = 300f;

	// Token: 0x04001B5A RID: 7002
	private const float float_4 = 4f;

	// Token: 0x04001B5B RID: 7003
	private const float float_5 = 6f;

	// Token: 0x04001B5C RID: 7004
	private const int int_0 = 6;

	// Token: 0x04001B5D RID: 7005
	private const float float_6 = 4f;

	// Token: 0x04001B5E RID: 7006
	private readonly GClass567 gclass567_0;

	// Token: 0x04001B5F RID: 7007
	private readonly GClass1405 gclass1405_0;

	// Token: 0x04001B60 RID: 7008
	private readonly GClass1360 gclass1360_0;

	// Token: 0x04001B61 RID: 7009
	private readonly GClass1360 gclass1360_1;

	// Token: 0x04001B62 RID: 7010
	private readonly GClass1360 gclass1360_2;

	// Token: 0x04001B63 RID: 7011
	private readonly GClass1360 gclass1360_3;

	// Token: 0x04001B64 RID: 7012
	private readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001B65 RID: 7013
	private readonly GClass1360 gclass1360_4;

	// Token: 0x04001B66 RID: 7014
	private readonly List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04001B67 RID: 7015
	private readonly GClass1360 gclass1360_5;

	// Token: 0x04001B68 RID: 7016
	private List<Struct14> list_2 = new List<Struct14>();

	// Token: 0x04001B69 RID: 7017
	private readonly List<int> list_3 = new List<int>();

	// Token: 0x04001B6A RID: 7018
	private bool bool_0;

	// Token: 0x04001B6B RID: 7019
	private bool bool_1;

	// Token: 0x04001B6C RID: 7020
	private float float_7;

	// Token: 0x04001B6D RID: 7021
	private int int_1 = -1;

	// Token: 0x04001B6E RID: 7022
	private int int_2 = -1;

	// Token: 0x04001B6F RID: 7023
	private bool bool_2;

	// Token: 0x04001B70 RID: 7024
	private int int_3 = -1;

	// Token: 0x04001B71 RID: 7025
	private int int_4 = -1;

	// Token: 0x04001B72 RID: 7026
	private List<int> list_4 = new List<int>();

	// Token: 0x04001B73 RID: 7027
	private static readonly GStruct88 gstruct88_0 = new GStruct88(110, 230, 120);

	// Token: 0x04001B74 RID: 7028
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04001B75 RID: 7029
	private readonly GClass1367 gclass1367_1;

	// Token: 0x04001B76 RID: 7030
	private readonly GClass1367 gclass1367_2;

	// Token: 0x04001B77 RID: 7031
	private GClass1380 gclass1380_0;

	// Token: 0x04001B78 RID: 7032
	private string string_0;

	// Token: 0x04001B79 RID: 7033
	private Class118 class118_0;

	// Token: 0x04001B7A RID: 7034
	private int int_5;

	// Token: 0x04001B7B RID: 7035
	private float float_8;

	// Token: 0x04001B7C RID: 7036
	private float float_9;

	// Token: 0x04001B7D RID: 7037
	private float float_10;

	// Token: 0x04001B7E RID: 7038
	private bool bool_3;

	// Token: 0x04001B7F RID: 7039
	private bool bool_4;

	// Token: 0x04001B80 RID: 7040
	private int int_6 = -1;

	// Token: 0x04001B81 RID: 7041
	private float float_11;

	// Token: 0x04001B82 RID: 7042
	private bool bool_5;

	// Token: 0x04001B83 RID: 7043
	private string string_1;

	// Token: 0x04001B84 RID: 7044
	private string string_2;

	// Token: 0x04001B85 RID: 7045
	private string string_3;
}
