using System;
using System.Collections.Generic;

// Token: 0x0200082F RID: 2095
public sealed class GClass1116
{
	// Token: 0x06003CBD RID: 15549 RVA: 0x0002B7AB File Offset: 0x000299AB
	public GClass1116(GEnum168? nullable_2, GEnum169 genum169_2, GClass1115 gclass1115_1)
	{
		this.nullable_0 = nullable_2;
		this.genum169_1 = genum169_2;
		this.gclass1115_0 = gclass1115_1;
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06003CBE RID: 15550 RVA: 0x0002B7C8 File Offset: 0x000299C8
	public bool IsEmpty
	{
		get
		{
			return this.nullable_0 == null && this.genum169_1 == GEnum169.None && this.gclass1115_0 == null;
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06003CBF RID: 15551 RVA: 0x00193E94 File Offset: 0x00192094
	public bool FlipsHorizontally
	{
		get
		{
			GEnum168? genum = this.nullable_0;
			return (genum.GetValueOrDefault() == GEnum168.Horizontal & genum != null) || this.nullable_0.GetValueOrDefault() == GEnum168.Both;
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x0002B7EA File Offset: 0x000299EA
	public bool FlipsVertically
	{
		get
		{
			return this.nullable_0.GetValueOrDefault() == GEnum168.Vertical || this.nullable_0.GetValueOrDefault() == GEnum168.Both;
		}
	}

	// Token: 0x06003CC1 RID: 15553 RVA: 0x0002B80A File Offset: 0x00029A0A
	public IEnumerable<string> method_0()
	{
		if (this.nullable_0 != null)
		{
			yield return "MR";
		}
		if (this.gclass1115_0 != null)
		{
			yield return "RD";
		}
		if (this.genum169_1 == GEnum169.Alternate)
		{
			yield return "AL";
		}
		else if (this.genum169_1 == GEnum169.SingleTap)
		{
			yield return "SG";
		}
		yield break;
	}

	// Token: 0x06003CC2 RID: 15554 RVA: 0x0002B81A File Offset: 0x00029A1A
	public IEnumerable<string> method_1()
	{
		if (this.nullable_0 != null)
		{
			yield return (this.nullable_0.Value == GEnum168.Horizontal) ? "Mirror" : ("Mirror (" + GClass1116.smethod_0(this.nullable_0.Value) + ")");
		}
		if (this.gclass1115_0 != null)
		{
			yield return this.gclass1115_0.HasDefaultStrength ? "Random" : ("Random (" + this.gclass1115_0.int_4.ToString() + "%)");
		}
		if (this.genum169_1 == GEnum169.Alternate)
		{
			yield return "Alternate";
		}
		else if (this.genum169_1 == GEnum169.SingleTap)
		{
			yield return "SingleTap";
		}
		yield break;
	}

	// Token: 0x06003CC3 RID: 15555 RVA: 0x0002B82A File Offset: 0x00029A2A
	public static string smethod_0(GEnum168 genum168_1)
	{
		if (genum168_1 == GEnum168.Both)
		{
			return "both axes";
		}
		if (genum168_1 != GEnum168.Vertical)
		{
			return "horizontal";
		}
		return "vertical";
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x0002B845 File Offset: 0x00029A45
	public static bool MirrorEnabled
	{
		get
		{
			return GClass1116.bool_0;
		}
	}

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x0002B84C File Offset: 0x00029A4C
	public static GEnum168 SelectedMirrorAxes
	{
		get
		{
			return GClass1116.genum168_0;
		}
	}

	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x0002B853 File Offset: 0x00029A53
	public static GEnum169 SelectedInput
	{
		get
		{
			return GClass1116.genum169_0;
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x0002B85A File Offset: 0x00029A5A
	public static bool RandomEnabled
	{
		get
		{
			return GClass1116.bool_1;
		}
	}

	// Token: 0x170002BB RID: 699
	// (get) Token: 0x06003CC8 RID: 15560 RVA: 0x0002B861 File Offset: 0x00029A61
	public static int? SelectedRandomSeed
	{
		get
		{
			return GClass1116.nullable_1;
		}
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x0002B868 File Offset: 0x00029A68
	public static float SelectedAngleSharpness
	{
		get
		{
			return GClass1116.float_0;
		}
	}

	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06003CCA RID: 15562 RVA: 0x0002B86F File Offset: 0x00029A6F
	public static int SelectedRandomStrength
	{
		get
		{
			return GClass1116.int_0;
		}
	}

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x06003CCB RID: 15563 RVA: 0x0002B876 File Offset: 0x00029A76
	internal static GEnum149 SelectedPlayMode
	{
		get
		{
			GClass1051 gclass = GClass1507.smethod_4();
			if (gclass == null)
			{
				return GClass567.smethod_0();
			}
			return gclass.method_37();
		}
	}

	// Token: 0x06003CCC RID: 15564 RVA: 0x00193ECC File Offset: 0x001920CC
	public static void smethod_1(bool bool_2, int? nullable_2, float float_1)
	{
		float_1 = Math.Max(1f, Math.Min(10f, (float)Math.Round((double)float_1, 1)));
		if (GClass1116.bool_1 == bool_2)
		{
			int? num = GClass1116.nullable_1;
			int? num2 = nullable_2;
			if ((num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)) && GClass1116.float_0 == float_1)
			{
				return;
			}
		}
		GClass1116.bool_1 = bool_2;
		GClass1116.nullable_1 = nullable_2;
		GClass1116.float_0 = float_1;
		if (bool_2)
		{
			if (GClass1116.SelectedPlayMode == GEnum149.Osu)
			{
				GClass942.genum148_0 &= ~GEnum148.Target;
			}
			else if (GClass1116.SelectedPlayMode == GEnum149.Taiko)
			{
				GClass1116.bool_0 = false;
			}
		}
		GClass942.smethod_2();
	}

	// Token: 0x06003CCD RID: 15565 RVA: 0x00193F78 File Offset: 0x00192178
	public static int smethod_2()
	{
		int num = GClass1116.random_0.Next();
		GClass1116.smethod_1(true, new int?(num), GClass1116.float_0);
		return num;
	}

	// Token: 0x06003CCE RID: 15566 RVA: 0x0002B88C File Offset: 0x00029A8C
	public static void smethod_3(int int_1)
	{
		int_1 = Math.Max(1, Math.Min(100, int_1));
		if (GClass1116.int_0 == int_1)
		{
			return;
		}
		GClass1116.int_0 = int_1;
		GClass942.smethod_2();
	}

	// Token: 0x06003CCF RID: 15567 RVA: 0x0002B8B2 File Offset: 0x00029AB2
	public static bool smethod_4(GEnum149 genum149_0)
	{
		return GClass1116.smethod_5(genum149_0) || GClass1116.smethod_6(genum149_0) || GClass1116.smethod_7(genum149_0);
	}

	// Token: 0x06003CD0 RID: 15568 RVA: 0x0002B8CC File Offset: 0x00029ACC
	public static bool smethod_5(GEnum149 genum149_0)
	{
		return genum149_0 == GEnum149.Osu || genum149_0 == GEnum149.Taiko || genum149_0 == GEnum149.CatchTheBeat;
	}

	// Token: 0x06003CD1 RID: 15569 RVA: 0x0002B8CC File Offset: 0x00029ACC
	public static bool smethod_6(GEnum149 genum149_0)
	{
		return genum149_0 == GEnum149.Osu || genum149_0 == GEnum149.Taiko || genum149_0 == GEnum149.CatchTheBeat;
	}

	// Token: 0x06003CD2 RID: 15570 RVA: 0x0002B8DB File Offset: 0x00029ADB
	public static bool smethod_7(GEnum149 genum149_0)
	{
		return genum149_0 == GEnum149.Osu;
	}

	// Token: 0x06003CD3 RID: 15571 RVA: 0x0002B8DB File Offset: 0x00029ADB
	public static bool smethod_8(GEnum149 genum149_0)
	{
		return genum149_0 == GEnum149.Osu;
	}

	// Token: 0x06003CD4 RID: 15572 RVA: 0x00193FA4 File Offset: 0x001921A4
	public static void smethod_9(bool bool_2, GEnum168 genum168_1)
	{
		if (GClass1116.bool_0 == bool_2 && GClass1116.genum168_0 == genum168_1)
		{
			return;
		}
		GClass1116.bool_0 = bool_2;
		GClass1116.genum168_0 = genum168_1;
		if (bool_2)
		{
			if (GClass1116.SelectedPlayMode == GEnum149.Osu)
			{
				GClass942.genum148_0 &= ~GEnum148.HardRock;
			}
			else if (GClass1116.SelectedPlayMode == GEnum149.Taiko)
			{
				GClass1116.bool_1 = false;
			}
		}
		GClass942.smethod_2();
	}

	// Token: 0x06003CD5 RID: 15573 RVA: 0x0002B8E1 File Offset: 0x00029AE1
	public static void smethod_10(GEnum169 genum169_2)
	{
		if (GClass1116.genum169_0 == genum169_2)
		{
			return;
		}
		GClass1116.genum169_0 = genum169_2;
		if (genum169_2 != GEnum169.None)
		{
			GClass942.genum148_0 &= ~(GEnum148.Relax | GEnum148.Autoplay | GEnum148.Cinema);
		}
		GClass942.smethod_2();
	}

	// Token: 0x06003CD6 RID: 15574 RVA: 0x0002B90A File Offset: 0x00029B0A
	public static void Reset()
	{
		if (GClass1116.bool_0 || GClass1116.genum169_0 != GEnum169.None || GClass1116.bool_1)
		{
			GClass1116.bool_0 = false;
			GClass1116.bool_1 = false;
			GClass1116.genum169_0 = GEnum169.None;
			GClass942.smethod_2();
		}
	}

	// Token: 0x06003CD7 RID: 15575 RVA: 0x0002B938 File Offset: 0x00029B38
	public static void smethod_11(GEnum148 genum148_1)
	{
		if ((genum148_1 & GEnum148.HardRock) > GEnum148.None && GClass1116.SelectedPlayMode == GEnum149.Osu)
		{
			GClass1116.bool_0 = false;
		}
		if ((genum148_1 & (GEnum148.Relax | GEnum148.Autoplay | GEnum148.Cinema)) > GEnum148.None)
		{
			GClass1116.genum169_0 = GEnum169.None;
		}
		if ((genum148_1 & GEnum148.Target) > GEnum148.None)
		{
			GClass1116.bool_1 = false;
		}
	}

	// Token: 0x06003CD8 RID: 15576 RVA: 0x00193FFC File Offset: 0x001921FC
	public static GClass1116 smethod_12(GEnum149 genum149_0, GEnum148 genum148_1)
	{
		if (!GClass1116.smethod_4(genum149_0))
		{
			return null;
		}
		bool flag = genum149_0 == GEnum149.Osu;
		GEnum168? nullable_ = null;
		if (GClass1116.bool_0 && GClass1116.smethod_5(genum149_0))
		{
			nullable_ = ((!flag) ? new GEnum168?(GEnum168.Horizontal) : (((genum148_1 & GEnum148.HardRock) == GEnum148.None) ? new GEnum168?(GClass1116.genum168_0) : null));
		}
		GEnum169 genum169_ = (!GClass1116.smethod_7(genum149_0) || (genum148_1 & (GEnum148.Relax | GEnum148.Autoplay | GEnum148.Cinema)) != GEnum148.None) ? GEnum169.None : GClass1116.genum169_0;
		GClass1115 gclass = null;
		if (GClass1116.bool_1 && GClass1116.smethod_6(genum149_0) && (!flag || (genum148_1 & GEnum148.Target) == GEnum148.None))
		{
			if (GClass1116.nullable_1 == null)
			{
				GClass1116.nullable_1 = new int?(GClass1116.random_0.Next());
			}
			gclass = (flag ? new GClass1115(GClass1116.nullable_1.Value, GClass1116.float_0, 100) : new GClass1115(GClass1116.nullable_1.Value, 7f, GClass1116.int_0));
		}
		if (genum149_0 == GEnum149.Taiko && gclass != null)
		{
			nullable_ = null;
		}
		GClass1116 gclass2 = new GClass1116(nullable_, genum169_, gclass);
		if (!gclass2.IsEmpty)
		{
			return gclass2;
		}
		return null;
	}

	// Token: 0x04002CE1 RID: 11489
	private const GEnum148 genum148_0 = GEnum148.Relax | GEnum148.Autoplay | GEnum148.Cinema;

	// Token: 0x04002CE2 RID: 11490
	private static bool bool_0;

	// Token: 0x04002CE3 RID: 11491
	private static GEnum168 genum168_0 = GEnum168.Horizontal;

	// Token: 0x04002CE4 RID: 11492
	private static GEnum169 genum169_0 = GEnum169.None;

	// Token: 0x04002CE5 RID: 11493
	public readonly GEnum168? nullable_0;

	// Token: 0x04002CE6 RID: 11494
	public readonly GEnum169 genum169_1;

	// Token: 0x04002CE7 RID: 11495
	public readonly GClass1115 gclass1115_0;

	// Token: 0x04002CE8 RID: 11496
	private static bool bool_1;

	// Token: 0x04002CE9 RID: 11497
	private static int? nullable_1;

	// Token: 0x04002CEA RID: 11498
	private static float float_0 = 7f;

	// Token: 0x04002CEB RID: 11499
	private static int int_0 = 100;

	// Token: 0x04002CEC RID: 11500
	private static readonly Random random_0 = new Random();
}
