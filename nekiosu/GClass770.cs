using System;
using System.Collections.Generic;

// Token: 0x020005C9 RID: 1481
public class GClass770 : GClass759
{
	// Token: 0x06002DC2 RID: 11714 RVA: 0x0000A9FA File Offset: 0x00008BFA
	public override GEnum131 _0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000()
	{
		return GEnum131.Timing;
	}

	// Token: 0x06002DC3 RID: 11715 RVA: 0x00022BDC File Offset: 0x00020DDC
	protected override void _000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(GClass1094 gclass1094_1)
	{
		this.gclass1094_0 = gclass1094_1;
		this._0006_2000_2007_200B_2007_2009_200A_2004_2003_2006_200B_2009_200B_2006();
	}

	// Token: 0x06002DC4 RID: 11716 RVA: 0x0011E504 File Offset: 0x0011C704
	protected virtual void _0006_2000_2007_200B_2007_2009_200A_2004_2003_2006_200B_2009_200B_2006()
	{
		List<GClass1055> list = this.gclass1094_0.CloneHitObjectData();
		int num = 0;
		int num2 = 0;
		if (list.Count > 0)
		{
			num = list[list.Count - 1].int_1;
			num2 = num - list[0].int_0;
			if (num2 > 360000)
			{
				this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_BeatmapTooLong), -1, null));
			}
			else if (num2 < 45000)
			{
				this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_BeatmapTooShort), -1, null));
			}
			if ((double)num2 / (double)(GClass1519.smethod_8() - list[0].int_0) < 0.8)
			{
				this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_Mp3LongerThanMap), -1, null));
			}
		}
		List<GClass1539> list2 = GClass1519.smethod_80();
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		double num5 = 0.0;
		int num6 = 0;
		int num7 = 0;
		bool flag2 = false;
		for (int i = 0; i < list2.Count; i++)
		{
			GClass1539 gclass = list2[i];
			int num8 = (int)gclass.double_1;
			int num9 = ((i == list2.Count - 1) ? num : ((int)list2[i + 1].double_1)) - num8;
			if (num9 > 0 && gclass.method_2())
			{
				num4 += num9;
				if (i > 0 && !list2[i - 1].method_2())
				{
					num3++;
				}
			}
			if (!flag2)
			{
				if (!gclass.method_0())
				{
					this.list_0.Add(new GClass789(num8, (GEnum137)2, "Inherited timing point before the first uninherited timing point!", 0, null));
				}
				else
				{
					flag2 = true;
					if (gclass.method_2())
					{
						this.list_0.Add(new GClass789(num8, (GEnum137)2, "First uninherited timing point toggles kiai!", 0, null));
					}
				}
			}
			if (i > 0 && num8 == (int)list2[i - 1].double_1)
			{
				num7++;
				for (int j = 1; j <= num7; j++)
				{
					if (gclass.method_0() == list2[i - j].method_0())
					{
						this.list_0.Add(new GClass789(num8, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_OverlappingTimingPoints), 0, null));
						break;
					}
				}
			}
			else
			{
				num7 = 0;
			}
			if (gclass.method_2() && !flag)
			{
				flag = true;
				if (GClass920.smethod_0(num8, false, 1.0))
				{
					this.list_0.Add(new GClass789(num8, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_UnsnappedKiai), 0, null));
				}
				if (gclass.double_1 - num5 < 15000.0 && gclass.double_1 - num5 > 10.0)
				{
					this.list_0.Add(new GClass789(num8, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_KiaiTooShort), -1, null));
				}
			}
			else if (!gclass.method_2() && flag)
			{
				flag = false;
				if (GClass920.smethod_0(num8, false, 1.0))
				{
					this.list_0.Add(new GClass789(num8, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_UnsnappedKiaiEnd), 0, null));
				}
				num5 = gclass.double_1;
			}
			if (gclass.int_0 < 5)
			{
				num6++;
			}
		}
		if (num6 == list2.Count)
		{
			this.list_0.Add(new GClass789((GEnum137)2, GClass1311.smethod_0(GEnum116.AITiming_AllTimingSectionsQuiet)));
		}
		else if (num6 > 0)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AITiming_SomeTimingSectionsQuiet), num6, list2.Count)));
		}
		if (num2 > 180000 && num4 > num2 / 3)
		{
			this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_TooMuchKiai), -1, null));
		}
		else if (num2 < 90000 && num4 > num2 / 2)
		{
			this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_TooMuchKiaiTvSize), -1, null));
		}
		if (GClass1507.smethod_4().int_15 < 0)
		{
			this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_NoPreviewPoint), -1, null));
		}
		if (flag)
		{
			this.list_0.Add(new GClass789(-1, (GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_NoKiaiEnd), -1, null));
		}
		GClass1631 gclass2 = GClass1519.smethod_99();
		if (gclass2 != null)
		{
			if (gclass2.int_2 < 128)
			{
				this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_LowAudioBitrate)));
				return;
			}
			if (gclass2.int_2 > 192)
			{
				this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AITiming_HighAudioBitrate)));
			}
		}
	}

	// Token: 0x04002196 RID: 8598
	protected GClass1094 gclass1094_0;
}
