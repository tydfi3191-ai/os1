using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

// Token: 0x020006C3 RID: 1731
public static class GClass942
{
	// Token: 0x06003389 RID: 13193 RVA: 0x00153AA4 File Offset: 0x00151CA4
	internal static void smethod_0(GClass942.GDelegate83 gdelegate83_1)
	{
		GClass942.GDelegate83 gdelegate = GClass942.gdelegate83_0;
		GClass942.GDelegate83 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass942.GDelegate83 value = (GClass942.GDelegate83)Delegate.Combine(gdelegate2, gdelegate83_1);
			gdelegate = Interlocked.CompareExchange<GClass942.GDelegate83>(ref GClass942.gdelegate83_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600338A RID: 13194 RVA: 0x00153AD8 File Offset: 0x00151CD8
	internal static void smethod_1(GClass942.GDelegate83 gdelegate83_1)
	{
		GClass942.GDelegate83 gdelegate = GClass942.gdelegate83_0;
		GClass942.GDelegate83 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass942.GDelegate83 value = (GClass942.GDelegate83)Delegate.Remove(gdelegate2, gdelegate83_1);
			gdelegate = Interlocked.CompareExchange<GClass942.GDelegate83>(ref GClass942.gdelegate83_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600338B RID: 13195 RVA: 0x00026670 File Offset: 0x00024870
	internal static void smethod_2()
	{
		if (GClass942.gdelegate83_0 != null)
		{
			GClass942.gdelegate83_0(null, GClass942.genum148_0);
		}
	}

	// Token: 0x0600338C RID: 13196 RVA: 0x00153B0C File Offset: 0x00151D0C
	public static bool smethod_3(GEnum148 genum148_1)
	{
		if (GClass567.smethod_0() == GEnum149.OsuMania)
		{
			if (((GEnum148.HardRock | GEnum148.Random) & genum148_1) > GEnum148.None)
			{
				return false;
			}
			if ((GEnum148.KeyCoop & genum148_1) > GEnum148.None)
			{
				return false;
			}
			if (GClass1507.smethod_4().method_2() == GEnum149.Osu)
			{
				int num = GClass1005.smethod_3(GClass1507.smethod_4(), genum148_1);
				if (num < 4 || num > 9)
				{
					return false;
				}
			}
		}
		return (GEnum148.Autoplay & genum148_1) <= GEnum148.None && (GEnum148.Target & genum148_1) <= GEnum148.None;
	}

	// Token: 0x0600338D RID: 13197 RVA: 0x00026689 File Offset: 0x00024889
	internal static void smethod_4()
	{
		GClass942.genum148_0 = GEnum148.None;
		GClass1124.smethod_14(GClass942.genum148_0);
	}

	// Token: 0x0600338E RID: 13198 RVA: 0x00153B80 File Offset: 0x00151D80
	internal static void smethod_5(GClass934 gclass934_0)
	{
		if (gclass934_0 == null)
		{
			return;
		}
		GEnum149 genum149_ = gclass934_0.genum149_0;
		GClass942.genum148_0 = (gclass934_0.gclass615_0 & ~GEnum148.TouchDevice);
		GClass942.smethod_6(GEnum148.None);
		GClass1118 overrides = gclass934_0.gclass1118_0;
		if (overrides != null && !overrides.IsEmpty)
		{
			GClass1117.smethod_5(true);
			GClass1117.smethod_12();
			GClass1117.smethod_6(overrides.ExtendedLimits);
			if (GClass1117.smethod_13(genum149_).Any((GEnum170 genum170_0) => overrides.Get(genum170_0) != null && GClass1117.smethod_8(genum170_0, overrides.Get(genum170_0).Value)))
			{
				GClass1117.smethod_7(true);
			}
			foreach (GEnum170 genum170_ in GClass1117.smethod_13(genum149_))
			{
				GClass1117.smethod_11(genum170_, overrides.Get(genum170_));
			}
		}
		else
		{
			GClass1117.smethod_5(false);
		}
		GEnum148 genum = ((GClass942.genum148_0 & (GEnum148.DoubleTime | GEnum148.Nightcore)) != GEnum148.None) ? GEnum148.DoubleTime : (((GClass942.genum148_0 & GEnum148.HalfTime) != GEnum148.None) ? GEnum148.HalfTime : GEnum148.None);
		GClass1124.Reset(GEnum148.DoubleTime);
		GClass1124.Reset(GEnum148.HalfTime);
		if (genum != GEnum148.None && gclass934_0.gclass1123_0 != null)
		{
			if (GClass1124.smethod_6(gclass934_0.gclass1123_0.Rate))
			{
				GClass1124.smethod_1(true);
			}
			GClass1124.smethod_11(genum, gclass934_0.gclass1123_0.Rate);
			GClass1124.smethod_13(genum, gclass934_0.gclass1123_0.AdjustPitch);
		}
		GClass1120.smethod_0(gclass934_0.bool_6 && GClass1120.smethod_1(genum149_));
		GClass1116 gclass = GClass1116.smethod_4(genum149_) ? gclass934_0.gclass1116_0 : null;
		if (gclass != null)
		{
			bool flag = genum149_ == GEnum149.Osu;
			GClass1116.smethod_9(gclass.nullable_0 != null, (!flag || gclass.nullable_0 == null) ? GClass1116.SelectedMirrorAxes : gclass.nullable_0.Value);
			GClass1116.smethod_1(gclass.gclass1115_0 != null, (gclass.gclass1115_0 != null) ? new int?(gclass.gclass1115_0.int_0) : GClass1116.SelectedRandomSeed, (!flag || gclass.gclass1115_0 == null) ? GClass1116.SelectedAngleSharpness : gclass.gclass1115_0.float_3);
			if ((genum149_ == GEnum149.Taiko || genum149_ == GEnum149.CatchTheBeat) && gclass.gclass1115_0 != null)
			{
				GClass1116.smethod_3(gclass.gclass1115_0.int_4);
			}
			GClass1116.smethod_10(gclass.genum169_1);
		}
		else
		{
			GClass1116.Reset();
		}
		GClass942.smethod_2();
	}

	// Token: 0x0600338F RID: 13199 RVA: 0x00153DB8 File Offset: 0x00151FB8
	internal static void smethod_6(GEnum148 genum148_1)
	{
		switch (GClass567.smethod_0())
		{
		case GEnum149.Taiko:
			GClass942.genum148_0 &= ~(GEnum148.SpunOut | GEnum148.Relax2 | GEnum148.Target);
			break;
		case GEnum149.CatchTheBeat:
			GClass942.genum148_0 &= ~(GEnum148.SpunOut | GEnum148.Relax2 | GEnum148.Target);
			break;
		case GEnum149.OsuMania:
			GClass942.genum148_0 &= ~(GEnum148.Relax | GEnum148.SpunOut | GEnum148.Relax2 | GEnum148.Target);
			break;
		}
		bool flag;
		if (!(flag = (GClass567.smethod_0() == GEnum149.OsuMania)))
		{
			GClass942.genum148_0 &= ~(GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Random | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2 | GEnum148.Mirror);
		}
		for (long num = (long)((genum148_1 != GEnum148.None) ? genum148_1 : GEnum148.NoFail); num <= (long)((genum148_1 == GEnum148.None) ? GEnum148.Mirror : genum148_1); num *= 2L)
		{
			GEnum148 genum = GClass942.genum148_0 & (GEnum148)num;
			if (genum <= GEnum148.Relax)
			{
				if (genum <= GEnum148.Hidden)
				{
					if (genum != GEnum148.NoFail)
					{
						if (genum != GEnum148.Easy)
						{
							if (genum == GEnum148.Hidden)
							{
								if (flag)
								{
									GClass942.genum148_0 &= ~GEnum148.Flashlight;
									GClass942.genum148_0 &= ~GEnum148.FadeIn;
								}
							}
						}
						else
						{
							GClass942.genum148_0 &= ~GEnum148.HardRock;
						}
					}
					else
					{
						GClass942.genum148_0 &= ~GEnum148.SuddenDeath;
						GClass942.genum148_0 &= ~GEnum148.Perfect;
						GClass942.genum148_0 &= ~GEnum148.Relax2;
						GClass942.genum148_0 &= ~GEnum148.Relax;
					}
				}
				else if (genum <= GEnum148.SuddenDeath)
				{
					if (genum != GEnum148.HardRock)
					{
						if (genum == GEnum148.SuddenDeath)
						{
							GClass942.genum148_0 &= ~GEnum148.NoFail;
							GClass942.genum148_0 &= ~GEnum148.Relax2;
							GClass942.genum148_0 &= ~GEnum148.Relax;
						}
					}
					else
					{
						GClass942.genum148_0 &= ~GEnum148.Easy;
					}
				}
				else if (genum != GEnum148.DoubleTime)
				{
					if (genum == GEnum148.Relax)
					{
						GClass942.genum148_0 &= ~GEnum148.Relax2;
						GClass942.genum148_0 &= ~GEnum148.NoFail;
						GClass942.genum148_0 &= ~GEnum148.SuddenDeath;
						GClass942.genum148_0 &= ~GEnum148.Perfect;
					}
				}
				else
				{
					GClass942.genum148_0 &= ~GEnum148.HalfTime;
				}
			}
			else if (genum <= GEnum148.SpunOut)
			{
				if (genum <= GEnum148.Nightcore)
				{
					if (genum != GEnum148.HalfTime)
					{
						if (genum == GEnum148.Nightcore)
						{
							GClass942.genum148_0 |= GEnum148.DoubleTime;
						}
					}
					else
					{
						GClass942.genum148_0 &= ~GEnum148.DoubleTime;
						GClass942.genum148_0 &= ~GEnum148.Nightcore;
					}
				}
				else if (genum != GEnum148.Flashlight)
				{
					if (genum == GEnum148.SpunOut)
					{
						GClass942.genum148_0 &= ~GEnum148.Relax2;
					}
				}
				else if (flag)
				{
					GClass942.genum148_0 &= ~GEnum148.Hidden;
					GClass942.genum148_0 &= ~GEnum148.FadeIn;
				}
			}
			else if (genum <= GEnum148.Perfect)
			{
				if (genum != GEnum148.Relax2)
				{
					if (genum == GEnum148.Perfect)
					{
						GClass942.genum148_0 |= GEnum148.SuddenDeath;
					}
				}
				else
				{
					GClass942.genum148_0 &= ~GEnum148.SpunOut;
					GClass942.genum148_0 &= ~GEnum148.Relax;
					GClass942.genum148_0 &= ~GEnum148.NoFail;
					GClass942.genum148_0 &= ~GEnum148.SuddenDeath;
					GClass942.genum148_0 &= ~GEnum148.Perfect;
				}
			}
			else if (genum != GEnum148.FadeIn)
			{
				if (genum == GEnum148.Cinema)
				{
					GClass942.genum148_0 |= GEnum148.Autoplay;
				}
			}
			else
			{
				GClass942.genum148_0 &= ~GEnum148.Hidden;
				GClass942.genum148_0 &= ~GEnum148.Flashlight;
			}
		}
		if ((GClass942.genum148_0 & (GEnum148.Easy | GEnum148.HardRock)) > GEnum148.None && GClass1117.Enabled)
		{
			GClass1117.smethod_5(false);
		}
		GClass1124.smethod_14(GClass942.genum148_0);
		GClass1116.smethod_11(GClass942.genum148_0);
		if ((GClass942.genum148_0 & GEnum148.Autoplay) > GEnum148.None)
		{
			GClass942.genum148_0 &= ~GEnum148.SpunOut;
			GClass942.genum148_0 &= ~GEnum148.Relax;
			GClass942.genum148_0 &= ~GEnum148.Relax2;
			GClass942.genum148_0 &= ~GEnum148.SuddenDeath;
			GClass942.genum148_0 &= ~GEnum148.Perfect;
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06003390 RID: 13200 RVA: 0x001541BC File Offset: 0x001523BC
	internal static bool RelaxScoresNormally
	{
		get
		{
			bool? flag = GClass942.nullable_0;
			if (flag == null)
			{
				return GClass1486.gclass1491_21.method_0();
			}
			return flag.GetValueOrDefault();
		}
	}

	// Token: 0x06003391 RID: 13201 RVA: 0x001541EC File Offset: 0x001523EC
	internal static double smethod_7()
	{
		GEnum148 genum = GClass942.genum148_0;
		if ((genum & GEnum148.ScoreV2) <= GEnum148.None)
		{
			if (GClass567.smethod_0() == GEnum149.OsuMania)
			{
				genum &= ~(GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.Flashlight | GEnum148.FadeIn);
			}
			return GClass942.smethod_11(genum, GClass567.smethod_0(), GClass1507.smethod_4());
		}
		return GClass942.smethod_9(genum, GClass567.smethod_0(), GClass1507.smethod_4());
	}

	// Token: 0x06003392 RID: 13202 RVA: 0x0002669B File Offset: 0x0002489B
	internal static double smethod_8(GClass934 gclass934_0, bool bool_0)
	{
		if (bool_0)
		{
			return GClass942.smethod_9(gclass934_0.gclass615_0, gclass934_0.genum149_0, gclass934_0.gclass1051_0);
		}
		return GClass942.smethod_11(gclass934_0.gclass615_0, gclass934_0.genum149_0, gclass934_0.gclass1051_0);
	}

	// Token: 0x06003393 RID: 13203 RVA: 0x0015423C File Offset: 0x0015243C
	internal static double smethod_9(GEnum148 genum148_1, GEnum149 genum149_0, GClass1051 gclass1051_0)
	{
		genum148_1 = GClass942.smethod_10(genum148_1);
		double num = 1.0;
		if (genum149_0 != GEnum149.Osu)
		{
			if (genum149_0 == GEnum149.CatchTheBeat)
			{
				if ((genum148_1 & GEnum148.HardRock) > GEnum148.None)
				{
					genum148_1 &= ~GEnum148.HardRock;
					num = num;
				}
				if ((genum148_1 & GEnum148.Hidden) > GEnum148.None)
				{
					genum148_1 &= ~GEnum148.Hidden;
					num = num;
				}
				if ((genum148_1 & GEnum148.DoubleTime) > GEnum148.None)
				{
					genum148_1 &= ~GEnum148.DoubleTime;
					num = num;
				}
				if ((genum148_1 & GEnum148.Nightcore) > GEnum148.None)
				{
					genum148_1 &= ~GEnum148.Nightcore;
					num = num;
				}
			}
		}
		else
		{
			if ((genum148_1 & GEnum148.HardRock) > GEnum148.None)
			{
				genum148_1 &= ~GEnum148.HardRock;
				num *= 1.1;
			}
			if ((genum148_1 & GEnum148.DoubleTime) > GEnum148.None)
			{
				genum148_1 &= ~GEnum148.DoubleTime;
				num *= 1.2;
			}
		}
		if ((genum148_1 & GEnum148.NoFail) > GEnum148.None)
		{
			genum148_1 &= ~GEnum148.NoFail;
		}
		return num * GClass942.smethod_11(genum148_1, genum149_0, gclass1051_0);
	}

	// Token: 0x06003394 RID: 13204 RVA: 0x000266D9 File Offset: 0x000248D9
	private static GEnum148 smethod_10(GEnum148 genum148_1)
	{
		if (GClass1124.smethod_17(genum148_1) == null)
		{
			return genum148_1;
		}
		return genum148_1 & ~(GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Nightcore);
	}

	// Token: 0x06003395 RID: 13205 RVA: 0x001542F0 File Offset: 0x001524F0
	internal static double smethod_11(GEnum148 genum148_1, GEnum149 genum149_0, GClass1051 gclass1051_0)
	{
		genum148_1 = GClass942.smethod_10(genum148_1);
		double num = 1.0;
		switch (genum149_0)
		{
		case GEnum149.Osu:
		case GEnum149.Taiko:
			if ((genum148_1 & GEnum148.NoFail) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.Easy) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.HalfTime) > GEnum148.None)
			{
				num *= 0.3;
			}
			if ((genum148_1 & GEnum148.Hidden) > GEnum148.None)
			{
				num *= 1.06;
			}
			if ((genum148_1 & GEnum148.HardRock) > GEnum148.None)
			{
				num *= 1.06;
			}
			if ((genum148_1 & GEnum148.DoubleTime) > GEnum148.None)
			{
				num *= 1.12;
			}
			if ((genum148_1 & GEnum148.Flashlight) > GEnum148.None)
			{
				num *= 1.12;
			}
			if ((genum148_1 & GEnum148.SpunOut) > GEnum148.None)
			{
				num *= 0.9;
			}
			if ((genum148_1 & GEnum148.Relax2) > GEnum148.None || ((genum148_1 & GEnum148.Relax) > GEnum148.None && !GClass942.RelaxScoresNormally))
			{
				num *= 0.0;
			}
			break;
		case GEnum149.CatchTheBeat:
			if ((genum148_1 & GEnum148.NoFail) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.Easy) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.HalfTime) > GEnum148.None)
			{
				num *= 0.3;
			}
			if ((genum148_1 & GEnum148.Hidden) > GEnum148.None)
			{
				num *= 1.06;
			}
			if ((genum148_1 & GEnum148.HardRock) > GEnum148.None)
			{
				num *= 1.12;
			}
			if ((genum148_1 & GEnum148.DoubleTime) > GEnum148.None)
			{
				num *= 1.06;
			}
			if ((genum148_1 & GEnum148.Flashlight) > GEnum148.None)
			{
				num *= 1.12;
			}
			if ((genum148_1 & GEnum148.SpunOut) > GEnum148.None)
			{
				num *= 0.9;
			}
			if ((genum148_1 & GEnum148.Relax2) > GEnum148.None || ((genum148_1 & GEnum148.Relax) > GEnum148.None && !GClass942.RelaxScoresNormally))
			{
				num *= 0.0;
			}
			break;
		case GEnum149.OsuMania:
			if ((genum148_1 & GEnum148.NoFail) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.Easy) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.HalfTime) > GEnum148.None)
			{
				num *= 0.5;
			}
			if ((genum148_1 & GEnum148.SpunOut) > GEnum148.None)
			{
				num *= 0.0;
			}
			if ((genum148_1 & GEnum148.Relax) > GEnum148.None)
			{
				num *= 0.0;
			}
			if ((genum148_1 & GEnum148.Relax2) > GEnum148.None)
			{
				num *= 0.0;
			}
			if ((genum148_1 & GEnum148.Random) > GEnum148.None)
			{
				num = num;
			}
			if (gclass1051_0 != null)
			{
				int num2 = GClass1005.smethod_1(gclass1051_0);
				int num3 = GClass1005.smethod_3(gclass1051_0, genum148_1);
				if (num3 > num2)
				{
					num *= 0.9;
				}
				else if (num3 < num2)
				{
					num *= 0.9 - 0.04 * (double)(num2 - num3);
				}
			}
			break;
		}
		return Math.Max(0.0, num);
	}

	// Token: 0x06003396 RID: 13206 RVA: 0x001545AC File Offset: 0x001527AC
	private static string smethod_12(GEnum148 genum148_1, bool bool_0, bool bool_1, bool bool_2, bool bool_3)
	{
		GClass942.GClass943 gclass = new GClass942.GClass943();
		gclass.bool_0 = bool_0;
		if (genum148_1 == GEnum148.None)
		{
			if (!bool_1)
			{
				return string.Empty;
			}
			return "None";
		}
		else
		{
			gclass.string_0 = string.Empty;
			GClass942.GDelegate84 gdelegate = new GClass942.GDelegate84(gclass.method_0);
			GEnum149 genum = (GClass1507.smethod_4() != null) ? GClass1507.smethod_4().method_2() : GEnum149.Osu;
			if ((GEnum148.ScoreV2 & genum148_1) > GEnum148.None)
			{
				gdelegate("ScoreV2", null);
			}
			if ((GEnum148.Cinema & genum148_1) > GEnum148.None)
			{
				gdelegate("Cinema", null);
			}
			else if ((GEnum148.Autoplay & genum148_1) > GEnum148.None)
			{
				gdelegate("Auto", null);
			}
			if (genum == GEnum149.Osu && (GEnum148.Target & genum148_1) > GEnum148.None)
			{
				gdelegate("TP", "TargetPractice");
			}
			if (genum == GEnum149.Osu && (GEnum148.SpunOut & genum148_1) > GEnum148.None)
			{
				gdelegate("SO", "SpunOut");
			}
			if ((GEnum148.Easy & genum148_1) > GEnum148.None)
			{
				gdelegate("EZ", "Easy");
			}
			if ((GEnum148.NoFail & genum148_1) > GEnum148.None)
			{
				gdelegate("NF", "NoFail");
			}
			if ((GEnum148.Hidden & genum148_1) > GEnum148.None)
			{
				gdelegate("HD", "Hidden");
			}
			else if ((genum == GEnum149.Osu || genum == GEnum149.OsuMania) && (GEnum148.FadeIn & genum148_1) > GEnum148.None)
			{
				gdelegate("FI", "FadeIn");
			}
			if ((GEnum148.Nightcore & genum148_1) > GEnum148.None)
			{
				gdelegate("NC", "Nightcore");
			}
			else if ((GEnum148.DoubleTime & genum148_1) > GEnum148.None)
			{
				gdelegate("DT", "DoubleTime");
			}
			if ((GEnum148.HalfTime & genum148_1) > GEnum148.None)
			{
				gdelegate("HT", "HalfTime");
			}
			if ((GEnum148.HardRock & genum148_1) > GEnum148.None)
			{
				gdelegate("HR", "HardRock");
			}
			if (genum != GEnum149.OsuMania && (GEnum148.Relax & genum148_1) > GEnum148.None)
			{
				gdelegate("Relax", null);
			}
			if (genum == GEnum149.Osu && (GEnum148.Relax2 & genum148_1) > GEnum148.None)
			{
				gdelegate("AP", "AutoPilot");
			}
			if ((GEnum148.Perfect & genum148_1) > GEnum148.None)
			{
				gdelegate("PF", "Perfect");
			}
			else if ((GEnum148.SuddenDeath & genum148_1) > GEnum148.None)
			{
				gdelegate("SD", "SuddenDeath");
			}
			if ((GEnum148.Flashlight & genum148_1) > GEnum148.None)
			{
				gdelegate("FL", "Flashlight");
			}
			if ((GEnum148.TouchDevice & genum148_1) > GEnum148.None)
			{
				gdelegate("TD", "TouchDevice");
			}
			if (genum == GEnum149.Osu)
			{
				if ((GEnum148.Key1 & genum148_1) > GEnum148.None)
				{
					gdelegate("1K", null);
				}
				else if ((GEnum148.Key2 & genum148_1) > GEnum148.None)
				{
					gdelegate("2K", null);
				}
				else if ((GEnum148.Key3 & genum148_1) > GEnum148.None)
				{
					gdelegate("3K", null);
				}
				else if ((GEnum148.Key4 & genum148_1) > GEnum148.None)
				{
					gdelegate("4K", null);
				}
				else if ((GEnum148.Key5 & genum148_1) > GEnum148.None)
				{
					gdelegate("5K", null);
				}
				else if ((GEnum148.Key6 & genum148_1) > GEnum148.None)
				{
					gdelegate("6K", null);
				}
				else if ((GEnum148.Key7 & genum148_1) > GEnum148.None)
				{
					gdelegate("7K", null);
				}
				else if ((GEnum148.Key8 & genum148_1) > GEnum148.None)
				{
					gdelegate("8K", null);
				}
				else if ((GEnum148.Key9 & genum148_1) > GEnum148.None)
				{
					gdelegate("9K", null);
				}
			}
			if (genum == GEnum149.Osu || genum == GEnum149.OsuMania)
			{
				if ((GEnum148.KeyCoop & genum148_1) > GEnum148.None)
				{
					gdelegate("2P", "Co-op");
				}
				if ((GEnum148.Random & genum148_1) > GEnum148.None)
				{
					gdelegate("RD", "Random");
				}
				if ((GEnum148.Mirror & genum148_1) > GEnum148.None)
				{
					gdelegate("MR", "Mirror");
				}
			}
			gclass.string_0 = gclass.string_0.Trim(new char[]
			{
				','
			});
			if (gclass.string_0.Length == 0)
			{
				return string.Empty;
			}
			if (bool_2)
			{
				gclass.string_0 = "(" + gclass.string_0 + ")";
			}
			if (bool_3)
			{
				GClass942.GClass943 gclass2 = gclass;
				gclass2.string_0 += " ";
			}
			return gclass.string_0;
		}
	}

	// Token: 0x06003397 RID: 13207 RVA: 0x000266EC File Offset: 0x000248EC
	internal static string smethod_13(GEnum148 genum148_1, bool bool_0)
	{
		return GClass942.smethod_12(genum148_1, false, bool_0, false, false);
	}

	// Token: 0x06003398 RID: 13208 RVA: 0x000266F8 File Offset: 0x000248F8
	internal static string smethod_14(GEnum148 genum148_1, bool bool_0, bool bool_1)
	{
		return GClass942.smethod_12(genum148_1, true, false, bool_0, bool_1);
	}

	// Token: 0x06003399 RID: 13209 RVA: 0x001549D0 File Offset: 0x00152BD0
	internal static List<GClass1360> smethod_15(GEnum148 genum148_1, GStruct84 gstruct84_0, float float_0, string string_0)
	{
		List<GClass1360> list = new List<GClass1360>();
		int num = 0;
		float num2 = 0f;
		foreach (object obj in Enum.GetValues(typeof(GEnum148)))
		{
			GEnum148 genum = (GEnum148)obj;
			GEnum148 genum2 = genum;
			if ((genum148_1 & genum2) > GEnum148.None && (genum != GEnum148.DoubleTime || (genum148_1 & GEnum148.Nightcore) <= GEnum148.None) && (genum != GEnum148.SuddenDeath || (genum148_1 & GEnum148.Perfect) <= GEnum148.None))
			{
				list.Add(new GClass1360(GClass1422.smethod_1("selection-mod-" + genum.ToString().ToLower(), (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_0, 0.975f + num2, true, GStruct88.TransparentWhite, null)
				{
					object_0 = string_0,
					list_0 = 
					{
						new GClass1413(GEnum201.Scale, 2f * float_0, float_0, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
						{
							genum264_0 = (GEnum264)1
						},
						new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + num, GClass1187.int_2 + num + 400, (GEnum264)0)
						{
							genum264_0 = (GEnum264)1
						}
					}
				});
				num += 200;
				num2 += 1E-05f;
				gstruct84_0.X += 20f * float_0;
			}
		}
		return list;
	}

	// Token: 0x04002663 RID: 9827
	internal static GEnum148 genum148_0;

	// Token: 0x04002664 RID: 9828
	private static GClass942.GDelegate83 gdelegate83_0;

	// Token: 0x04002665 RID: 9829
	internal static bool? nullable_0;

	// Token: 0x020006C4 RID: 1732
	// (Invoke) Token: 0x0600339B RID: 13211
	public delegate void GDelegate83(object object_0, GEnum148 genum148_0);

	// Token: 0x020006C5 RID: 1733
	// (Invoke) Token: 0x0600339F RID: 13215
	public delegate void GDelegate84(string string_0, string string_1 = null);

	// Token: 0x020006C6 RID: 1734
	public sealed class GClass943
	{
		// Token: 0x060033A2 RID: 13218 RVA: 0x00026704 File Offset: 0x00024904
		internal void method_0(string string_1, string string_2)
		{
			this.string_0 = this.string_0 + (this.bool_0 ? string_1 : (string_2 ?? string_1)) + ",";
		}

		// Token: 0x04002666 RID: 9830
		public string string_0;

		// Token: 0x04002667 RID: 9831
		public bool bool_0;
	}
}
