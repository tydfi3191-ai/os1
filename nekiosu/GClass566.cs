using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Token: 0x020004BF RID: 1215
public class GClass566 : GClass563
{
	// Token: 0x060024CF RID: 9423 RVA: 0x0001D1E7 File Offset: 0x0001B3E7
	internal GClass566(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
	}

	// Token: 0x060024D0 RID: 9424 RVA: 0x000C9634 File Offset: 0x000C7834
	protected bool method_0(object object_0, GEnum104 genum104_0)
	{
		if (genum104_0 != GEnum104.Escape)
		{
			if (genum104_0 == GEnum104.F2)
			{
				if (this.gclass934_0.bool_0)
				{
					this.method_8(new GDelegate85(this.method_1));
					return true;
				}
				if (this.gclass934_0 != null)
				{
					GClass928.smethod_19((this.gclass934_0.list_1 != null || GClass567.gclass934_0 == null) ? this.gclass934_0 : GClass567.gclass934_0, true);
					return true;
				}
			}
			if (genum104_0 != GEnum104.Space)
			{
				if (genum104_0 != GEnum104.Enter)
				{
					return false;
				}
			}
			this.method_10(false);
			return true;
		}
		this.GoBack();
		return true;
	}

	// Token: 0x060024D1 RID: 9425 RVA: 0x000C96C0 File Offset: 0x000C78C0
	private void method_1(object object_0)
	{
		this.gclass934_0.method_33(new GDelegate85(this.method_1));
		GClass928.smethod_19(this.gclass934_0, true);
		this.bool_1 = false;
		this.gclass1405_2.float_5 = 0f;
		GClass1233.smethod_2();
	}

	// Token: 0x060024D2 RID: 9426 RVA: 0x000C9710 File Offset: 0x000C7910
	protected override void Dispose(bool bool_3)
	{
		if (this.gclass1538_0 != null)
		{
			GClass1519.smethod_24(this.gclass1538_0);
		}
		GClass1519.smethod_109();
		if (this.gclass560_0 != null)
		{
			this.gclass560_0.Dispose();
		}
		GClass1595.smethod_1(new GClass1595.GDelegate113(this.method_0));
		if (GClass1507.smethod_4() != null)
		{
			GClass1507.smethod_4().list_1.Clear();
		}
		if (this.gclass557_0 != null)
		{
			this.gclass557_0.Close(false);
			this.gclass557_0.method_8();
		}
		if (this.gclass934_0 != null)
		{
			if (this.gclass934_0.list_0 != null)
			{
				this.gclass934_0.method_24();
			}
			if (this.bool_1)
			{
				this.gclass934_0.method_33(new GDelegate85(this.method_9));
			}
			if (!GClass1328.smethod_0())
			{
				this.gclass934_0.method_25();
			}
		}
		GEnum113 genum113_ = GClass1187.genum113_0;
		if (genum113_ != GEnum113.Rank && genum113_ != GEnum113.RankingVs && genum113_ - GEnum113.RankingTagCoop > 1)
		{
			GClass567.gclass934_0 = null;
		}
		GClass1187.gclass1405_0.Remove(this.gclass1360_2);
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.Dispose();
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.Dispose();
		}
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		base.Dispose(bool_3);
	}

	// Token: 0x060024D3 RID: 9427 RVA: 0x000C984C File Offset: 0x000C7A4C
	public override void Update()
	{
		if (this.gclass560_0 == null)
		{
			return;
		}
		this.gclass560_0.Update();
		if (this.gclass1349_0 != null)
		{
			if (this.gclass560_0.gstruct84_3.Y > 20f)
			{
				this.gclass1349_0.Hide();
			}
			else
			{
				this.gclass1349_0.Show();
			}
		}
		int num = GClass1187.int_2 - this.int_0;
		int num2 = num / 500;
		if (this.gclass1368_0 != null)
		{
			string text = string.Empty;
			for (int i = 0; i < this.string_0.Length; i++)
			{
				text = ((i < num2) ? (text + this.string_0[i].ToString()) : (text + GClass1545.smethod_1(0, 9).ToString()[0].ToString()));
			}
			this.gclass1368_0.SetText(text);
		}
		if (num > 4400 && !this.bool_2)
		{
			this.ShowRankingDialog();
		}
		base.Update();
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x0001D213 File Offset: 0x0001B413
	public override void Draw()
	{
		if (this.gclass560_0 != null)
		{
			base.Draw();
			this.gclass1405_1.method_21();
			this.gclass560_0.method_20();
			this.gclass1405_3.method_21();
		}
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x000C9950 File Offset: 0x000C7B50
	protected virtual int ScheduleStatEntries()
	{
		int num = 300 - (this.bool_0 ? 7000 : 0);
		foreach (GClass700 gclass in this.list_1)
		{
			if (gclass.gclass1360_0 != null)
			{
				foreach (GClass1413 gclass2 in gclass.gclass1360_0.list_0)
				{
					gclass2.int_0 += num;
					gclass2.int_1 += num;
				}
				this.gclass1405_2.method_11(gclass.gclass1360_0);
				this.list_0.Add(gclass.gclass1360_0);
			}
			if (gclass.gclass1360_1 != null)
			{
				foreach (GClass1413 gclass3 in gclass.gclass1360_1.list_0)
				{
					gclass3.int_0 += num;
					gclass3.int_1 += num;
				}
				this.gclass1405_2.method_11(gclass.gclass1360_1);
				this.list_0.Add(gclass.gclass1360_1);
			}
			if (!gclass.bool_0)
			{
				num += 300;
			}
		}
		return num;
	}

	// Token: 0x060024D6 RID: 9430 RVA: 0x000C9AFC File Offset: 0x000C7CFC
	protected virtual void ShowScore(GClass934 gclass934_1, int? nullable_0)
	{
		if (gclass934_1 == null)
		{
			return;
		}
		nullable_0 = new int?(nullable_0 ?? gclass934_1.GetScore());
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.method_15(100, (GEnum264)0, 0);
			gclass.bool_0 = false;
		}
		this.list_0.Clear();
		this.list_1.Clear();
		this.gclass934_0 = gclass934_1;
		if (gclass934_1.gclass1040_0 == null)
		{
			if (gclass934_1.genum149_0 != GEnum149.OsuMania)
			{
				this.string_0 = string.Format("{0:00000000}", nullable_0);
				goto IL_C4;
			}
		}
		this.string_0 = string.Format("{0:0000000}", nullable_0);
		IL_C4:
		this.gclass1368_0 = new GClass1368(string.Empty, GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(220f, 94f), 0.8f, true, GStruct88.White, true, (GEnum199)7);
		this.gclass1368_0.float_2 = (GClass651.smethod_20() ? 1.3f : 1.05f);
		if (GClass651.smethod_20())
		{
			this.gclass1368_0.float_10 = -2f;
		}
		this.gclass1368_0.bool_24 = true;
		this.gclass1405_2.method_11(this.gclass1368_0);
		this.list_0.Add(this.gclass1368_0);
		GClass700 gclass2;
		switch (gclass934_1.genum149_0)
		{
		case GEnum149.Osu:
			this.list_1.Add(new GClass700("hit300", new GStruct84(40f, 160f), string.Format("{0}x", gclass934_1.ushort_1), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("hit100", new GStruct84(40f, 220f), string.Format("{0}x", gclass934_1.ushort_0), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("hit50", new GStruct84(40f, 280f), string.Format("{0}x", gclass934_1.ushort_2), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("hit300g", new GStruct84(240f, 160f), string.Format("{0}x", gclass934_1.ushort_3), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("hit100k", new GStruct84(240f, 220f), string.Format("{0}x", gclass934_1.ushort_4), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("hit0", new GStruct84(240f, 280f), string.Format("{0}x", gclass934_1.ushort_5), false, 0, GEnum275.Centre));
			break;
		case GEnum149.Taiko:
			this.list_1.Add(new GClass700("taiko-hit300", new GStruct84(40f, 160f), string.Format("{0}x", (int)(gclass934_1.ushort_1 - gclass934_1.ushort_3)), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("taiko-hit100", new GStruct84(40f, 220f), string.Format("{0}x", (int)(gclass934_1.ushort_0 - gclass934_1.ushort_4)), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("taiko-hit0", new GStruct84(40f, 280f), string.Format("{0}x", gclass934_1.ushort_5), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("taiko-hit300g", new GStruct84(240f, 160f), string.Format("{0}x", gclass934_1.ushort_3), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("taiko-hit100k", new GStruct84(240f, 220f), string.Format("{0}x", gclass934_1.ushort_4), false, 0, GEnum275.Centre));
			break;
		case GEnum149.CatchTheBeat:
			this.list_1.Add(new GClass700("fruit-orange-overlay", new GStruct84(40f, 160f), null, true, 0, GEnum275.Centre));
			gclass2 = new GClass700("fruit-orange", new GStruct84(40f, 160f), string.Format("{0}x", gclass934_1.ushort_1), false, 0, GEnum275.Centre);
			gclass2.gclass1360_0.gstruct88_0 = GStruct88.Orange;
			this.list_1.Add(gclass2);
			gclass2 = new GClass700("fruit-drop", new GStruct84(40f, 220f), string.Format("{0}x", gclass934_1.ushort_0), false, 0, GEnum275.Centre);
			gclass2.method_2(1f, 0.6f);
			gclass2.gclass1360_0.gstruct88_0 = GStruct88.YellowGreen;
			this.list_1.Add(gclass2);
			gclass2 = new GClass700("fruit-drop", new GStruct84(40f, 280f), string.Format("{0}x", gclass934_1.ushort_2), false, 0, GEnum275.Centre);
			gclass2.method_2(1f, 0.4f);
			gclass2.method_1(4f);
			gclass2.gclass1360_0.gstruct88_0 = GStruct88.LightBlue;
			this.list_1.Add(gclass2);
			gclass2 = new GClass700("fruit-orange-overlay", new GStruct84(240f, 160f), null, true, 0, GEnum275.Centre);
			gclass2.method_2(1f, 0.4f);
			gclass2.method_1(0.8f);
			this.list_1.Add(gclass2);
			gclass2 = new GClass700("hit0", new GStruct84(240f, 160f) - new GStruct84(20f, 20f), null, true, 0, GEnum275.Centre);
			gclass2.method_2(0.7f, 0.2f);
			this.list_1.Add(gclass2);
			gclass2 = new GClass700("fruit-orange", new GStruct84(240f, 160f), string.Format("{0}x", gclass934_1.ushort_5), false, 0, GEnum275.Centre);
			gclass2.method_2(1f, 0.4f);
			gclass2.method_1(0.8f);
			gclass2.gclass1360_0.gstruct88_0 = GStruct88.LightGray;
			this.list_1.Add(gclass2);
			break;
		case GEnum149.OsuMania:
			this.list_1.Add(new GClass700("mania-hit300", new GStruct84(40f, 160f), string.Format("{0}x", gclass934_1.ushort_1), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("mania-hit200", new GStruct84(40f, 220f), string.Format("{0}x", gclass934_1.ushort_4), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("mania-hit50", new GStruct84(40f, 280f), string.Format("{0}x", gclass934_1.ushort_2), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("mania-hit300g", new GStruct84(240f, 160f), string.Format("{0}x", gclass934_1.ushort_3), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("mania-hit100", new GStruct84(240f, 220f), string.Format("{0}x", gclass934_1.ushort_0), false, 0, GEnum275.Centre));
			this.list_1.Add(new GClass700("mania-hit0", new GStruct84(240f, 280f), string.Format("{0}x", gclass934_1.ushort_5), false, 0, GEnum275.Centre));
			break;
		}
		int num = GClass651.smethod_20() ? 20 : 8;
		gclass2 = new GClass700("ranking-maxcombo", new GStruct84(5f, (float)(320 - num)), null, false, 0, GEnum275.TopLeft);
		gclass2.method_2(1f, 1f);
		gclass2.gclass1360_0.float_0 = 0.81f;
		gclass2.method_0(string.Format("{0}x", gclass934_1.int_0), new GStruct84(15f, 330f));
		gclass2.gclass1360_1.float_0 = 0.8f;
		this.list_1.Add(gclass2);
		gclass2 = new GClass700("ranking-accuracy", new GStruct84(182f, (float)(320 - num)), null, false, 0, GEnum275.TopLeft);
		gclass2.method_2(1f, 1f);
		gclass2.gclass1360_0.float_0 = 0.81f;
		gclass2.method_0(string.Format("{0:0.00}%", gclass934_1.CalculateAccuracy() * 100f), new GStruct84(194f, 330f));
		gclass2.gclass1360_1.float_0 = 0.8f;
		this.list_1.Add(gclass2);
		string text = string.Empty;
		if (gclass934_1.list_2 != null && gclass934_1.list_2.Count != 0)
		{
			List<double> list = this.method_2(gclass934_1.list_2);
			if (list != null)
			{
				text = string.Format("Accuracy:\nError: {0:0.00}ms - {1:0.00}ms avg\nUnstable Rate: {2:0.00}\n", new object[]
				{
					list[0],
					list[1],
					list[4] * 10.0,
					list[6],
					list[5]
				});
				double num2 = GClass1124.smethod_16(gclass934_1.gclass615_0, gclass934_1.gclass1123_0);
				if (Math.Abs(num2 - 1.0) > 0.0001)
				{
					text += string.Format(GClass1187.numberFormatInfo_0, "Converted Unstable Rate: {0:0.00} ({1:0.##}x)\n", list[4] * 10.0 / num2, num2);
				}
			}
		}
		if (gclass934_1.list_3 != null && gclass934_1.list_3.Count != 0)
		{
			List<double> list2 = this.method_2(gclass934_1.list_3);
			if (list2 != null)
			{
				text += string.Format("Spin:\nSpeed: {0:000}(Max:{1:000}rpm)\nUnstable Rate: {2:0.00}\n", list2[2], list2[5], list2[4] * 2.0);
			}
		}
		if (text != string.Empty)
		{
			this.gclass1360_6.bool_1 = true;
			this.gclass1360_6.string_0 = text;
		}
		if (gclass934_1.bool_3)
		{
			gclass2 = new GClass700("ranking-perfect", new GStruct84((float)(GClass651.smethod_20() ? 260 : 200), 430f), null, false, 300, GEnum275.Centre);
			gclass2.method_2(1.1f, 1f);
			gclass2.gclass1360_0.float_0 = 0.99f;
			this.list_1.Add(gclass2);
		}
		int num3 = this.ScheduleStatEntries();
		this.ShowGrade(num3);
		if (this.gclass1358_0 != null)
		{
			this.gclass1405_2.Remove(this.gclass1358_0);
			this.gclass1358_0.Dispose();
		}
		float num4 = this.gclass1360_6.gstruct84_0.X + (float)(GClass651.smethod_20() ? 5 : 10);
		float float_ = this.gclass1360_6.gstruct84_0.Y + (float)(GClass651.smethod_20() ? 5 : 10);
		this.gclass1358_0 = new GClass1358(this.int_0, 4000, gclass934_1, new GStruct182(num4, float_, 186f, 86f));
		this.gclass1405_2.method_11(this.gclass1358_0);
		this.ShowMods();
		this.gclass1360_2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 1f, false, GStruct88.TransparentWhite, null);
		this.gclass1360_2.bool_15 = false;
		this.gclass1360_2.bool_7 = true;
		this.gclass1360_2.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
		GClass1413 item = new GClass1413(GEnum201.Fade, 0.5f, 0f, this.int_0 + num3 + 1000, this.int_0 + num3 + 2400, (GEnum264)0);
		this.gclass1360_2.list_0.Add(item);
		this.gclass1405_3.method_11(this.gclass1360_2);
		this.list_0.Add(this.gclass1360_2);
	}

	// Token: 0x060024D7 RID: 9431 RVA: 0x000CA794 File Offset: 0x000C8994
	internal List<double> method_2(List<int> list_2)
	{
		if (list_2 != null && list_2.Count != 0)
		{
			List<double> list = new List<double>(4);
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = int.MaxValue;
			for (int i = 0; i < list_2.Count; i++)
			{
				if (list_2[i] > num6)
				{
					num6 = list_2[i];
				}
				if (list_2[i] < num7)
				{
					num7 = list_2[i];
				}
				num3 += (double)list_2[i];
				if (list_2[i] >= 0)
				{
					num += (double)list_2[i];
					num4++;
				}
				else
				{
					num2 += (double)list_2[i];
					num5++;
				}
			}
			double num8 = num3 / (double)list_2.Count;
			double num9 = 0.0;
			for (int j = 0; j < list_2.Count; j++)
			{
				num9 += Math.Pow((double)list_2[j] - num8, 2.0);
			}
			num9 /= (double)list_2.Count;
			list.Add((num5 == 0) ? 0.0 : (num2 / (double)num5));
			list.Add((num4 == 0) ? 0.0 : (num / (double)num4));
			list.Add(num8);
			list.Add(num9);
			list.Add(Math.Sqrt(num9));
			list.Add((double)num6);
			list.Add((double)num7);
			return list;
		}
		return null;
	}

	// Token: 0x060024D8 RID: 9432 RVA: 0x000CA924 File Offset: 0x000C8B24
	protected virtual void ShowMods()
	{
		int num = 0;
		float num2 = 0f;
		int num3 = 40;
		int num4 = -1;
		foreach (object obj in Enum.GetValues(typeof(GEnum148)))
		{
			GEnum148 genum = (GEnum148)obj;
			GEnum148 genum2 = this.gclass934_0.gclass615_0;
			GEnum148 genum3 = genum;
			if ((genum2 & genum3) > GEnum148.None && (genum != GEnum148.DoubleTime || (this.gclass934_0.gclass615_0 & GEnum148.Nightcore) <= GEnum148.None) && (genum != GEnum148.SuddenDeath || (this.gclass934_0.gclass615_0 & GEnum148.Perfect) <= GEnum148.None))
			{
				GClass1413 gclass = new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0);
				GClass1413 gclass2 = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0);
				gclass.genum264_0 = (GEnum264)1;
				gclass2.genum264_0 = (GEnum264)1;
				GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("selection-mod-" + genum.ToString().ToLower(), (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)num3, 260f), 0.92f + num2, true, GStruct88.TransparentWhite, null);
				gclass3.list_0.Add(gclass);
				gclass3.list_0.Add(gclass2);
				if (genum == GEnum148.DoubleTime || genum == GEnum148.Nightcore || genum == GEnum148.HalfTime)
				{
					num4 = num3;
					gclass3.bool_1 = true;
					gclass3.string_0 = GClass942.smethod_13(genum, false) + ": " + GClass1124.smethod_21(GClass1124.smethod_16(this.gclass934_0.gclass615_0, this.gclass934_0.gclass1123_0));
				}
				if (genum == GEnum148.Hidden && this.gclass934_0.bool_7)
				{
					gclass3.bool_1 = true;
					gclass3.string_0 = "Hidden: approach circles only";
				}
				this.gclass1405_2.method_11(gclass3);
				num += 500;
				num2 += 1E-05f;
				num3 += 20;
			}
		}
		if (this.gclass934_0.gclass1118_0 != null)
		{
			GClass1360 gclass4 = new GClass1360(GClass1422.smethod_1("selection-mod-difficultyadjust", (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)num3, 260f), 0.92f + num2, true, GStruct88.TransparentWhite, null);
			gclass4.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			gclass4.bool_1 = true;
			gclass4.string_0 = (this.gclass934_0.gclass1118_0.IsEmpty ? "Difficulty Adjust" : ("Difficulty Adjust: " + this.gclass934_0.gclass1118_0.method_0()));
			this.gclass1405_2.method_11(gclass4);
			num += 500;
			num2 += 1E-05f;
			num3 += 20;
		}
		if (this.gclass934_0.bool_6)
		{
			GClass1360 gclass5 = new GClass1360(GClass1422.smethod_1("selection-mod-nonotelock", (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)num3, 260f), 0.92f + num2, true, GStruct88.TransparentWhite, null);
			gclass5.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			gclass5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			gclass5.bool_1 = true;
			gclass5.string_0 = "No Notelock: played with osu!lazer's note lock";
			this.gclass1405_2.method_11(gclass5);
			num += 500;
			num2 += 1E-05f;
			num3 += 20;
		}
		if (this.gclass934_0.bool_8)
		{
			GClass1360 gclass6 = new GClass1360(GClass1422.smethod_1("selection-mod-practice", (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)num3, 260f), 0.92f + num2, true, GStruct88.TransparentWhite, null);
			gclass6.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			gclass6.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
			{
				genum264_0 = (GEnum264)1
			});
			gclass6.bool_1 = true;
			gclass6.string_0 = ((this.gclass934_0.nullable_1 == null || this.gclass934_0.nullable_0 == null) ? "Practice: scored from the last jump" : ("Practice: the segment " + Class20.smethod_3(this.gclass934_0.nullable_0.Value) + " - " + Class20.smethod_3(this.gclass934_0.nullable_1.Value)));
			this.gclass1405_2.method_11(gclass6);
			num += 500;
			num2 += 1E-05f;
			num3 += 20;
		}
		if (this.gclass934_0.gclass1116_0 != null)
		{
			List<string[]> list = new List<string[]>();
			if (this.gclass934_0.gclass1116_0.nullable_0 != null)
			{
				list.Add(new string[]
				{
					"selection-mod-mirror",
					"Mirror: objects flipped (" + GClass1116.smethod_0(this.gclass934_0.gclass1116_0.nullable_0.Value) + ")"
				});
			}
			if (this.gclass934_0.gclass1116_0.gclass1115_0 != null)
			{
				list.Add(new string[]
				{
					"selection-mod-random",
					"Random: seed " + this.gclass934_0.gclass1116_0.gclass1115_0.int_0.ToString() + ", angle sharpness " + this.gclass934_0.gclass1116_0.gclass1115_0.float_3.ToString("0.0", GClass1187.numberFormatInfo_0)
				});
			}
			if (this.gclass934_0.gclass1116_0.genum169_1 == GEnum169.Alternate)
			{
				list.Add(new string[]
				{
					"selection-mod-alternate",
					"Alternate: the same button cannot be used twice in a row"
				});
			}
			else if (this.gclass934_0.gclass1116_0.genum169_1 == GEnum169.SingleTap)
			{
				list.Add(new string[]
				{
					"selection-mod-singletap",
					"Single Tap: only one button can be used"
				});
			}
			foreach (string[] array in list)
			{
				GClass1360 gclass7 = new GClass1360(GClass1422.smethod_1(array[0], (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)num3, 260f), 0.92f + num2, true, GStruct88.TransparentWhite, null);
				gclass7.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass7.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
				{
					genum264_0 = (GEnum264)1
				});
				gclass7.bool_1 = true;
				gclass7.string_0 = array[1];
				this.gclass1405_2.method_11(gclass7);
				num += 500;
				num2 += 1E-05f;
				num3 += 20;
			}
		}
		float num5 = 281f;
		if (this.gclass934_0.gclass1123_0 != null && num4 >= 0)
		{
			this.method_3(GClass1124.smethod_21(GClass1124.smethod_16(this.gclass934_0.gclass615_0, this.gclass934_0.gclass1123_0)), (float)num4, num5, 60f, num);
			num5 += 14f;
		}
		if (this.gclass934_0.gclass1118_0 != null && !this.gclass934_0.gclass1118_0.IsEmpty)
		{
			this.method_3(this.gclass934_0.gclass1118_0.method_0(), (40f + (float)(num3 - 20)) / 2f, num5, 300f, num);
		}
	}

	// Token: 0x060024D9 RID: 9433 RVA: 0x000CB1D4 File Offset: 0x000C93D4
	private void method_3(string string_1, float float_1, float float_2, float float_3, int int_1)
	{
		GClass1367 gclass = new GClass1367(string_1, 14f, new GStruct84(float_1 + float_3 / 2f, float_2), new GStruct84(float_3, 0f), 0.93f, true, GStruct88.White, true);
		gclass.genum196_0 = (GEnum196)8;
		gclass.genum270_0 = (GEnum270)2;
		gclass.method_53(true);
		gclass.float_3 = 0f;
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + int_1, GClass1187.int_2 + int_1 + 400, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1
		});
		this.gclass1405_2.method_11(gclass);
	}

	// Token: 0x060024DA RID: 9434 RVA: 0x000CB27C File Offset: 0x000C947C
	protected virtual void ShowGrade(int int_1)
	{
		this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("ranking-" + this.gclass934_0.CalculateGrade().ToString(), (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(120f, (float)(GClass651.smethod_20() ? 200 : 170)), 0.9f, true, GStruct88.TransparentWhite, null);
		GClass1413 gclass = new GClass1413(GEnum201.Scale, 2f, 1f, this.int_0 + int_1, this.int_0 + int_1 + 1000, (GEnum264)0);
		gclass.genum264_0 = (GEnum264)2;
		this.gclass1360_5.list_0.Add(gclass);
		gclass = new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 + int_1, this.int_0 + int_1 + 1000, (GEnum264)0);
		gclass.genum264_0 = (GEnum264)2;
		this.gclass1360_5.list_0.Add(gclass);
		this.gclass1405_2.method_11(this.gclass1360_5);
		if (this.gclass934_0.CalculateGrade() < GEnum146.C)
		{
			GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("ranking-" + this.gclass934_0.CalculateGrade().ToString(), (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(120f, (float)(GClass651.smethod_20() ? 200 : 170)), 0.91f, true, GStruct88.TransparentWhite, null);
			gclass2.bool_7 = true;
			gclass = new GClass1413(GEnum201.Scale, 1f, 1.05f, this.int_0 + int_1 + 1000, this.int_0 + int_1 + 3400, (GEnum264)0);
			gclass.genum264_0 = (GEnum264)1;
			gclass2.list_0.Add(gclass);
			gclass = new GClass1413(GEnum201.Fade, 1f, 0f, this.int_0 + int_1 + 1000, this.int_0 + int_1 + 3400, (GEnum264)0);
			gclass.genum264_0 = (GEnum264)1;
			gclass2.list_0.Add(gclass);
			this.gclass1405_2.method_11(gclass2);
		}
	}

	// Token: 0x060024DB RID: 9435 RVA: 0x000CB480 File Offset: 0x000C9680
	public override void Initialize()
	{
		if (GClass567.gclass934_0 == null && GClass1328.gclass934_0 == null)
		{
			GClass1187.smethod_71(GEnum113.Menu, true, 0);
			return;
		}
		this.gclass1405_1 = new GClass1405(true);
		this.SelectScore();
		if (this.gclass934_0 == null)
		{
			GClass1187.smethod_71(GEnum113.Menu, true, 0);
			return;
		}
		if (GClass1507.smethod_4() == null || (!string.IsNullOrEmpty(this.gclass934_0.string_0) && GClass1507.smethod_4().string_8 != this.gclass934_0.string_0))
		{
			GClass1051 gclass = GClass1507.smethod_7(this.gclass934_0.string_0);
			if (gclass != null)
			{
				GClass1507.SetCurrentBeatmap(gclass);
			}
		}
		if (GClass1507.smethod_4() == null)
		{
			GClass1187.smethod_71(GEnum113.Menu, true, 0);
			return;
		}
		this.gclass560_0 = new GClass560(new GStruct83(0, 0, GClass1187.gclass1433_0.method_0(), GClass1187.gclass1433_0.method_1()), new GStruct84((float)GClass1187.gclass1433_0.method_0(), (float)GClass1187.gclass1433_0.method_1() * ((this.gclass557_0 != null) ? 1.875f : 1f) - 60f - ((this.gclass557_0 != null) ? 121.875f : 0f)), true, 60f, GEnum192.Default);
		this.gclass1405_2 = this.gclass560_0.gclass1405_0;
		this.gclass1405_3 = new GClass1405(true);
		GClass1345 gclass2 = new GClass1345(delegate(object sender, EventArgs e)
		{
			this.GoBack();
		}, true, false);
		this.gclass1405_3.method_13<GClass1360>(gclass2.list_0);
		bool bool_ = GClass1328.bool_16;
		object object_ = GClass1328.object_0;
		lock (object_)
		{
			GClass1328.smethod_1(false);
			GClass1328.bool_16 = false;
			GClass1328.int_2 = 0;
		}
		this.int_0 = GClass1187.int_2 + 300;
		GClass1595.smethod_0(new GClass1595.GDelegate113(this.method_0));
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.OnPointerPressed), GEnum192.Default, (GEnum193)0);
		this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("ranking-background-overlay", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(180f, (float)(GClass651.smethod_20() ? 200 : 170)), 0.05f, true, GStruct88.White, null);
		this.gclass1360_4.bool_7 = true;
		this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, 6.2831855f, GClass1187.int_2, GClass1187.int_2 + 20000, (GEnum264)0));
		this.gclass1360_4.list_0[0].bool_0 = true;
		this.gclass1405_1.method_11(this.gclass1360_4);
		GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("ranking-title", (GEnum199)7, null), (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(20f, 0f), 0.991f, true, GStruct88.White, null);
		gclass3.bool_13 = GClass651.smethod_20();
		this.gclass1405_2.method_11(gclass3);
		this.CreateGraphPanel();
		this.string_0 = string.Format("{0:00000000}", this.gclass934_0.GetScore());
		GClass1360 gclass4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f), 0.99f, true, GStruct88.Black, null);
		gclass4.float_3 = 0.8f;
		gclass4.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0() * 1.6f, 96f);
		gclass4.bool_13 = true;
		this.gclass1405_2.method_11(gclass4);
		this.CreateInfoAndButtons();
		this.ShowScore(this.gclass934_0, null);
		base.Initialize();
		if (!this.bool_2 || this.gclass557_0 != null)
		{
			this.ShowRankingDialog();
		}
		if (this.bool_2 && !bool_)
		{
			this.method_10(false);
			return;
		}
		if (this.gclass934_0.list_4.FindAll(new Predicate<bool>(GClass566.GClass699.instance.method_0)).Count > this.gclass934_0.list_4.FindAll(new Predicate<bool>(GClass566.GClass699.instance.method_1)).Count)
		{
			this.gclass1538_0 = GClass1519.smethod_23("applause", 100, (GEnum199)7, false);
		}
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x000CB890 File Offset: 0x000C9A90
	protected virtual void CreateGraphPanel()
	{
		this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("ranking-graph", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(160f, (float)(GClass651.smethod_20() ? 380 : 360)), 0.8f, true, GStruct88.White, null);
		this.gclass1405_2.method_11(this.gclass1360_6);
		GClass1360 gclass1357_ = new GClass1360(GClass1422.smethod_1("ranking-panel", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, (float)(GClass651.smethod_20() ? 64 : 46)), 0.2f, true, GStruct88.White, null);
		this.gclass1405_2.method_11(gclass1357_);
	}

	// Token: 0x060024DD RID: 9437 RVA: 0x000CB938 File Offset: 0x000C9B38
	protected virtual void SelectScore()
	{
		this.bool_2 = GClass1328.smethod_0();
		if (this.bool_2)
		{
			if (GClass1328.bool_16 && GClass567.gclass934_0 != null)
			{
				this.gclass934_0 = GClass567.gclass934_0;
				return;
			}
			this.gclass934_0 = GClass1328.gclass934_0;
			if (GClass567.gclass934_0 != null && GClass567.gclass934_0.list_2 != null)
			{
				this.gclass934_0.list_2 = new List<int>();
				this.gclass934_0.list_2.AddRange(GClass567.gclass934_0.list_2);
			}
			if (this.gclass934_0.bool_0)
			{
				List<GClass934> list = GClass928.smethod_2(this.gclass934_0.string_0, this.gclass934_0.genum149_0);
				if (list != null)
				{
					GClass934 gclass = list.Find(new Predicate<GClass934>(this.method_11));
					if (gclass != null && gclass.method_7())
					{
						this.gclass934_0 = gclass;
					}
				}
			}
			this.gclass934_0.method_26();
			if (this.gclass934_0.string_2 != null)
			{
				this.gclass934_0.method_23(this.gclass934_0.string_2);
			}
			if (this.gclass934_0.bool_1 && Class82.smethod_1(this.gclass934_0, GClass1507.smethod_4()))
			{
				this.gclass557_0 = new GClass557(this, true);
				return;
			}
		}
		else
		{
			this.method_4(true);
		}
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x000CBA70 File Offset: 0x000C9C70
	protected void method_4(bool bool_3)
	{
		this.gclass934_0 = GClass567.gclass934_0;
		if (!this.gclass934_0.bool_1 || this.bool_2)
		{
			return;
		}
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Relax) > GEnum148.None && !GClass1486.gclass1491_24.method_0())
		{
			return;
		}
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Relax2) > GEnum148.None)
		{
			return;
		}
		if (GClass1507.smethod_4().gclass934_0 != null)
		{
			if (this.gclass934_0.GetScore() > GClass1507.smethod_4().gclass934_0.GetScore())
			{
				GClass1507.smethod_4().method_71(this.gclass934_0.CalculateGrade());
			}
		}
		else if (GClass1507.smethod_4().method_70() == GEnum146.N)
		{
			GClass1507.smethod_4().method_71(this.gclass934_0.CalculateGrade());
		}
		else
		{
			List<GClass934> list = GClass928.smethod_2(GClass1507.smethod_4().string_8, this.gclass934_0.genum149_0);
			if (list != null && list.Count != 0)
			{
				if (list.FindAll((GClass934 gclass934_1) => gclass934_1.GetScore() >= this.gclass934_0.GetScore()).Count == 0)
				{
					GClass1507.smethod_4().method_71(this.gclass934_0.CalculateGrade());
				}
			}
			else if (this.gclass934_0.CalculateGrade() < GClass1507.smethod_4().method_70())
			{
				GClass1507.smethod_4().method_71(this.gclass934_0.CalculateGrade());
			}
		}
		if (bool_3)
		{
			this.gclass557_0 = new GClass557(this, false);
			return;
		}
		GClass928.smethod_4(this.gclass934_0, false, true);
	}

	// Token: 0x060024DF RID: 9439 RVA: 0x000CBBF0 File Offset: 0x000C9DF0
	protected virtual void CreateInfoAndButtons()
	{
		GClass1367 gclass = new GClass1367(GClass1507.smethod_4().string_13, 22f, new GStruct84(0f, 0f), GStruct84.Zero, 0.991f, true, GStruct88.White, false);
		gclass.bool_13 = true;
		this.gclass1405_2.method_11(gclass);
		gclass = new GClass1367("Beatmap by " + GClass1507.smethod_4().string_12, 16f, new GStruct84(1f, 20f), GStruct84.Zero, 0.991f, true, GStruct88.White, false);
		gclass.bool_13 = true;
		this.gclass1405_2.method_11(gclass);
		gclass = new GClass1367(string.Format("Played by {0} on {1}.", this.gclass934_0.string_1, this.gclass934_0.dateTime_0.ToLocalTime()), 16f, new GStruct84(1f, 34f), GStruct84.Zero, 0.991f, true, GStruct88.White, false);
		gclass.bool_13 = true;
		this.gclass1405_2.method_11(gclass);
		float num = 360f;
		if (!this.bool_2)
		{
			GClass1380 gclass2 = null;
			if (!GClass651.smethod_20())
			{
				gclass2 = GClass1422.smethod_1("ranking-retry", (GEnum199)7, null);
			}
			if (gclass2 == null)
			{
				gclass2 = (GClass1422.smethod_1("ranking-retry", (GEnum199)2, null) ?? GClass1422.smethod_1("pause-retry", (GEnum199)7, null));
			}
			this.gclass1360_1 = new GClass1360(gclass2, (GEnum196)8, GEnum275.CentreRight, (GEnum263)0, new GStruct84(0f, num), 0.94f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 178), null);
			this.gclass1360_1.bool_1 = true;
			this.gclass1360_1.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 200, (GEnum264)0);
			this.gclass1360_1.method_2(delegate(object sender, EventArgs e)
			{
				this.method_10(false);
				if (!this.bool_1)
				{
					GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
					GClass1187.SetMode(GEnum113.Play, false);
				}
			});
			this.gclass1405_2.method_11(this.gclass1360_1);
			num += 60f;
		}
		bool flag = !this.gclass934_0.bool_0 && this.gclass934_0.long_0 > 0L && !GClass516.FullyOffline;
		if (((this.gclass934_0.list_1 != null && this.gclass934_0.list_1.Count > 0) || this.gclass934_0.byte_0 != null || this.gclass934_0.method_7() || this.gclass934_0.method_10() || flag) && !GClass1187.bool_6)
		{
			GClass1380 gclass3 = null;
			if (!GClass651.smethod_20())
			{
				gclass3 = GClass1422.smethod_1("ranking-replay", (GEnum199)7, null);
			}
			if (gclass3 == null)
			{
				gclass3 = GClass1422.smethod_1("pause-replay", (GEnum199)7, null);
			}
			this.gclass1360_0 = new GClass1360(gclass3, (GEnum196)8, GEnum275.CentreRight, (GEnum263)0, new GStruct84(0f, num), 0.94f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 178), null);
			this.gclass1360_0.bool_1 = true;
			this.gclass1360_0.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 200, (GEnum264)0);
			this.gclass1360_0.method_2(new EventHandler(this.method_5));
			this.gclass1405_2.method_11(this.gclass1360_0);
			num += 60f;
		}
		if (this.gclass557_0 != null)
		{
			this.gclass1349_0 = new GClass1349("▼ Online Ranking ▼", new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2 - 100), (float)(GClass1187.gclass1433_0.method_1() - 26)), new GStruct84(200f, 30f), 0.95f, GStruct88.BlueViolet, new EventHandler(this.method_12), true, false, null, false);
			this.gclass1405_3.method_13<GClass1360>(this.gclass1349_0.list_0);
		}
	}

	// Token: 0x060024E0 RID: 9440 RVA: 0x0001D246 File Offset: 0x0001B446
	protected void method_5(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.method_10(false))
		{
			this.method_6();
		}
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x000CBFAC File Offset: 0x000CA1AC
	protected void method_6()
	{
		if (this.gclass934_0.bool_0)
		{
			this.method_8(new GDelegate85(this.method_9));
			return;
		}
		if (this.gclass934_0.list_1 == null || this.gclass934_0.list_1.Count == 0)
		{
			if (this.gclass934_0.byte_0 == null)
			{
				this.gclass934_0.method_26();
			}
			this.gclass934_0.method_21();
		}
		if (this.gclass934_0.list_1 != null && this.gclass934_0.list_1.Count > 0)
		{
			this.method_7(this.gclass934_0.method_7() ? ("replay file " + Path.GetFileName(this.gclass934_0.method_6())) : "kept in memory");
			GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
			GClass1328.smethod_1(true);
			GClass1328.gclass934_0 = this.gclass934_0;
			GClass567.int_4 = this.gclass934_0.int_8;
			GClass1187.SetMode(GEnum113.Play, false);
			return;
		}
		if (this.gclass934_0.long_0 > 0L && !GClass516.FullyOffline)
		{
			this.method_8(new GDelegate85(this.method_9));
			return;
		}
		GClass1233.smethod_4("This score has no replay data saved!", GStruct88.Red, 5000, null);
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x000CC0F4 File Offset: 0x000CA2F4
	private void method_7(string string_1)
	{
		GClass1051 gclass = GClass1507.smethod_4();
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		string format = "Replay: {0} on {1} (play's beatmap {2}, playing {3}), mods {4}, {5} frames, replay version {6}, set {7:u}, from {8}";
		object[] array = new object[9];
		array[0] = this.gclass934_0.string_1;
		int num = 1;
		string text;
		if (gclass != null)
		{
			if ((text = gclass.string_13) != null)
			{
				goto IL_3C;
			}
		}
		text = "?";
		IL_3C:
		array[num] = text;
		array[2] = this.gclass934_0.string_0;
		int num2 = 3;
		string text2;
		if (gclass != null)
		{
			if ((text2 = gclass.string_8) != null)
			{
				goto IL_62;
			}
		}
		text2 = "?";
		IL_62:
		array[num2] = text2;
		array[4] = this.gclass934_0.gclass615_0;
		int num3 = 5;
		List<GClass1183> list = this.gclass934_0.list_1;
		array[num3] = ((list != null) ? list.Count : 0);
		array[6] = this.gclass934_0.int_7;
		array[7] = this.gclass934_0.dateTime_0;
		array[8] = string_1;
		GClass1479.smethod_4(string.Format(invariantCulture, format, array), GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x0001D25F File Offset: 0x0001B45F
	private void method_8(GDelegate85 gdelegate85_0)
	{
		GClass1233.smethod_1("Downloading replay data...", 10000, (GEnum197)0);
		this.gclass1405_2.float_5 = 0.5f;
		this.bool_1 = true;
		this.gclass934_0.method_32(gdelegate85_0);
		this.gclass934_0.method_20();
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x000CC1C8 File Offset: 0x000CA3C8
	protected void method_9(object object_0)
	{
		this.gclass934_0.method_33(new GDelegate85(this.method_9));
		this.bool_1 = false;
		if (this.gclass934_0.list_1 != null && this.gclass934_0.list_1.Count > 0)
		{
			this.method_7("downloaded (online id " + this.gclass934_0.long_0.ToString() + ")");
			GClass1233.smethod_2();
			GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
			GClass1328.smethod_1(true);
			GClass1328.gclass934_0 = this.gclass934_0;
			GClass567.int_4 = this.gclass934_0.int_8;
			GClass1187.SetMode(GEnum113.Play, false);
			return;
		}
		GClass1233.smethod_1("Replay data is not available for this play!", 2000, (GEnum197)0);
		this.gclass1405_2.float_5 = 0f;
		this.gclass1360_0.method_15(100, (GEnum264)0, 0);
		this.gclass1360_0.bool_1 = false;
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x0001D29F File Offset: 0x0001B49F
	protected virtual bool OnPointerPressed(object object_0, EventArgs eventArgs_0)
	{
		this.method_10(false);
		return false;
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x000CC2B4 File Offset: 0x000CA4B4
	protected bool method_10(bool bool_3)
	{
		if (GClass1187.int_2 - this.int_0 < 5000 && !this.bool_0)
		{
			this.bool_0 = true;
			this.int_0 = GClass1187.int_2 - 7000;
			List<GClass1357> list_ = this.gclass1405_2.list_2;
			lock (list_)
			{
				foreach (GClass1357 gclass in this.gclass1405_2.list_2)
				{
					foreach (GClass1413 gclass2 in gclass.list_0)
					{
						if (!gclass2.bool_0)
						{
							gclass2.int_0 = this.int_0 - 200;
							gclass2.int_1 = this.int_0 - 100;
						}
					}
				}
			}
			this.gclass1405_3.Remove(this.gclass1360_2);
			return false;
		}
		if (bool_3)
		{
			this.GoBack();
		}
		return true;
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x0001D2AA File Offset: 0x0001B4AA
	protected virtual void GoBack()
	{
		GClass1519.smethod_27("menuback", 1f, (GEnum199)3);
		GClass1187.SetMode(GEnum113.SelectPlay, false);
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x0001D2C4 File Offset: 0x0001B4C4
	protected virtual void CloseRankingDialog()
	{
		if (this.gclass557_0 != null)
		{
			this.gclass557_0.Close(false);
		}
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x000CC3F0 File Offset: 0x000CA5F0
	protected virtual void ShowRankingDialog()
	{
		if (this.gclass557_0 != null && !this.gclass557_0.bool_0)
		{
			this.gclass557_0.Show();
			this.gclass557_0.OnShown();
			this.gclass557_0.gclass1405_0.gstruct84_2 = new GStruct84(0f, (float)GClass1187.gclass1433_0.method_1());
			this.gclass560_0.method_31(this.gclass557_0.gclass1405_0);
			this.gclass557_0.gclass1405_1.gstruct84_2 = this.gclass557_0.gclass1405_0.gstruct84_2;
			this.gclass560_0.method_32(this.gclass557_0.gclass1405_1);
		}
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x0001D2DA File Offset: 0x0001B4DA
	private bool method_11(GClass934 gclass934_1)
	{
		return gclass934_1.long_0 == this.gclass934_0.long_0;
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x0001D2EF File Offset: 0x0001B4EF
	private void method_12(object sender, EventArgs e)
	{
		this.gclass560_0.method_24((float)GClass1187.gclass1433_0.method_1() * 0.875f, -0.99f);
	}

	// Token: 0x040019D3 RID: 6611
	protected readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x040019D4 RID: 6612
	protected List<GClass700> list_1 = new List<GClass700>();

	// Token: 0x040019D5 RID: 6613
	private GClass1538 gclass1538_0;

	// Token: 0x040019D6 RID: 6614
	protected GClass1360 gclass1360_0;

	// Token: 0x040019D7 RID: 6615
	protected GClass1360 gclass1360_1;

	// Token: 0x040019D8 RID: 6616
	protected bool bool_0;

	// Token: 0x040019D9 RID: 6617
	protected bool bool_1;

	// Token: 0x040019DA RID: 6618
	private GClass557 gclass557_0;

	// Token: 0x040019DB RID: 6619
	protected bool bool_2;

	// Token: 0x040019DC RID: 6620
	protected GClass1358 gclass1358_0;

	// Token: 0x040019DD RID: 6621
	protected GClass1368 gclass1368_0;

	// Token: 0x040019DE RID: 6622
	protected GClass1360 gclass1360_2;

	// Token: 0x040019DF RID: 6623
	protected internal GClass934 gclass934_0;

	// Token: 0x040019E0 RID: 6624
	protected GClass1405 gclass1405_1;

	// Token: 0x040019E1 RID: 6625
	protected GClass1405 gclass1405_2;

	// Token: 0x040019E2 RID: 6626
	protected GClass1405 gclass1405_3;

	// Token: 0x040019E3 RID: 6627
	protected GClass1360[] gclass1360_3 = new GClass1360[10];

	// Token: 0x040019E4 RID: 6628
	protected int int_0;

	// Token: 0x040019E5 RID: 6629
	protected string string_0;

	// Token: 0x040019E6 RID: 6630
	private GClass1360 gclass1360_4;

	// Token: 0x040019E7 RID: 6631
	private GClass1360 gclass1360_5;

	// Token: 0x040019E8 RID: 6632
	private GClass560 gclass560_0;

	// Token: 0x040019E9 RID: 6633
	private const float float_0 = 121.875f;

	// Token: 0x040019EA RID: 6634
	private GClass1349 gclass1349_0;

	// Token: 0x040019EB RID: 6635
	private GClass1360 gclass1360_6;

	// Token: 0x020004C0 RID: 1216
	[Serializable]
	public sealed class GClass699
	{
		// Token: 0x060024EF RID: 9455 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal bool method_0(bool bool_0)
		{
			return bool_0;
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000101BD File Offset: 0x0000E3BD
		internal bool method_1(bool bool_0)
		{
			return !bool_0;
		}

		// Token: 0x040019EC RID: 6636
		public static readonly GClass566.GClass699 instance = new GClass566.GClass699();

		// Token: 0x040019ED RID: 6637
		public static Predicate<bool> predicate;

		// Token: 0x040019EE RID: 6638
		public static Predicate<bool> predicate2;
	}
}
