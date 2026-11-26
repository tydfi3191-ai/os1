using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020005BA RID: 1466
public sealed class GClass769 : GClass759
{
	// Token: 0x06002D8C RID: 11660 RVA: 0x00022A86 File Offset: 0x00020C86
	public override GEnum131 _0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000()
	{
		return GEnum131.Mapset;
	}

	// Token: 0x06002D8D RID: 11661 RVA: 0x0011D2AC File Offset: 0x0011B4AC
	protected override void _000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(GClass1094 gclass1094_1)
	{
		GClass769.GClass821 gclass = new GClass769.GClass821();
		gclass.gclass1051_0 = GClass1507.smethod_4();
		this.gclass1094_0 = gclass1094_1;
		this.list_1 = GClass1507.list_0.FindAll(new Predicate<GClass1051>(gclass.method_0));
		this.method_3();
		for (int i = 0; i < this.list_1.Count; i++)
		{
			GClass1051 gclass2 = this.list_1[i];
			this.method_2(gclass2);
			if (!(gclass2.string_8 == gclass.gclass1051_0.string_8))
			{
				gclass2.method_63();
				this.method_0(gclass.gclass1051_0, gclass2);
				this.method_5(gclass.gclass1051_0, gclass2);
			}
		}
		this.method_1();
		this.method_6(this.list_1);
	}

	// Token: 0x06002D8E RID: 11662 RVA: 0x0011D368 File Offset: 0x0011B568
	protected void method_0(GClass1051 gclass1051_0, GClass1051 gclass1051_1)
	{
		if (gclass1051_1.string_0 != gclass1051_0.string_0)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingArtist), gclass1051_1.string_21)));
		}
		if (gclass1051_1.string_3 != gclass1051_0.string_3)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingTitle), gclass1051_1.string_21)));
		}
		if (gclass1051_1.string_1 != gclass1051_0.string_1)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingUnicodeArtist), gclass1051_1.string_21)));
		}
		if (gclass1051_1.string_4 != gclass1051_0.string_4)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingUnicodeTitle), gclass1051_1.string_21)));
		}
		if (gclass1051_1.string_20 != gclass1051_0.string_20)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingSource), gclass1051_1.string_21)));
		}
		if (gclass1051_1.string_2 != gclass1051_0.string_2)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingTags), gclass1051_1.string_21)));
		}
		if (gclass1051_1.string_6 != gclass1051_0.string_6)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingAudioFile), gclass1051_1.string_21)));
		}
		if (gclass1051_1.int_1 != gclass1051_0.int_1)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingLeadin), gclass1051_1.string_21)));
		}
		if (gclass1051_1.int_15 != gclass1051_0.int_15)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingPreviewTime), gclass1051_1.string_21)));
		}
		if (gclass1051_1.genum216_0 != gclass1051_0.genum216_0)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingCountdown), gclass1051_1.string_21)));
		}
		if (gclass1051_1.bool_11 != gclass1051_0.bool_11)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format(GClass1311.smethod_0(GEnum116.AIMapset_ConflictingLetterbox), gclass1051_1.string_21)));
		}
	}

	// Token: 0x06002D8F RID: 11663 RVA: 0x0011D5D4 File Offset: 0x0011B7D4
	protected void method_1()
	{
		List<GClass1055> list = this.gclass1094_0.CloneHitObjectData();
		double num = 2.7;
		if (list.Count > 0)
		{
			int num2 = list[list.Count - 1].int_1 - list[0].int_0;
			if (num2 > 300000)
			{
				num = 999.0;
			}
			else if (num2 > 255000)
			{
				num = 5.3;
			}
			else if (num2 > 210000)
			{
				num = 4.0;
			}
		}
		if (this.int_0 == 1)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMapset_MissingStandardDiff)));
		}
		if (this.double_0 > num && this.int_0 > 0)
		{
			this.list_0.Add(new GClass789((GEnum137)1, "This mapset needs an easier difficulty."));
		}
		if (this.int_1 == 1)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMapset_MissingTaikoDiff)));
		}
		if (this.int_3 == 1)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMapset_MissingManiaDiff)));
		}
	}

	// Token: 0x06002D90 RID: 11664 RVA: 0x0011D6F4 File Offset: 0x0011B8F4
	private void method_2(GClass1051 gclass1051_0)
	{
		GEnum149 genum = gclass1051_0.method_2();
		this.method_4(genum);
		if (genum == GEnum149.Osu && gclass1051_0.method_17(genum, GEnum148.None) < this.double_0)
		{
			this.double_0 = gclass1051_0.method_17(genum, GEnum148.None);
		}
	}

	// Token: 0x06002D91 RID: 11665 RVA: 0x0011D730 File Offset: 0x0011B930
	private void method_3()
	{
		this.int_3 = 0;
		this.int_2 = 0;
		this.int_1 = 0;
		this.int_0 = 0;
		this.double_0 = 10.0;
	}

	// Token: 0x06002D92 RID: 11666 RVA: 0x0011D768 File Offset: 0x0011B968
	private void method_4(GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			this.int_1++;
			return;
		case GEnum149.CatchTheBeat:
			this.int_2++;
			return;
		case GEnum149.OsuMania:
			this.int_3++;
			return;
		default:
			this.int_0++;
			return;
		}
	}

	// Token: 0x06002D93 RID: 11667 RVA: 0x0011D7C4 File Offset: 0x0011B9C4
	private void method_5(GClass1051 gclass1051_0, GClass1051 gclass1051_1)
	{
		if (gclass1051_0.string_6 != gclass1051_1.string_6)
		{
			return;
		}
		List<GClass1539> list = gclass1051_0.method_82();
		List<GClass1539> list2 = gclass1051_1.method_82();
		bool flag;
		if (flag = (list.Count == list2.Count))
		{
			int i = 0;
			while (i < list.Count)
			{
				GClass1539 gclass = list[i];
				GClass1539 gclass2 = list2[i];
				if ((int)gclass.double_1 == (int)gclass2.double_1)
				{
					if (gclass.double_0 == gclass2.double_0)
					{
						i++;
						continue;
					}
				}
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			this.list_0.Add(new GClass789((GEnum137)1, "Uninherited timing points conflict with " + gclass1051_1.string_21 + " diff."));
		}
	}

	// Token: 0x06002D94 RID: 11668 RVA: 0x0011D87C File Offset: 0x0011BA7C
	private void method_6(List<GClass1051> list_2)
	{
		FileInfo[] files = new DirectoryInfo(GClass1507.smethod_4().method_42()).GetFiles("*", SearchOption.AllDirectories);
		long num = 0L;
		bool flag = false;
		int num2 = 0;
		foreach (FileInfo fileInfo in files)
		{
			num += fileInfo.Length;
			if (!flag)
			{
				flag = (GClass605.smethod_23(fileInfo.Name) == (GEnum114)13);
			}
			if (GClass605.smethod_23(fileInfo.Name) == (GEnum114)7)
			{
				using (Stream stream = File.OpenRead(fileInfo.FullName))
				{
					try
					{
						GClass1532 gclass = new GClass1532(stream, true, false);
						if (gclass.double_0 > 20000.0)
						{
							num2++;
						}
						gclass.Dispose();
					}
					catch (GException25)
					{
						this.list_0.Add(new GClass789((GEnum137)1, "Beatmap audio has unsupported format."));
					}
				}
			}
		}
		list_2.Sort(new Comparison<GClass1051>(GClass769.GClass820.mapsetCheckerCallbacks.method_0));
		long num3 = (long)(list_2[0].int_17 / 1000) * 166667L + 5242880L;
		if (num > num3)
		{
			this.list_0.Add(new GClass789((GEnum137)1, string.Format("Beatmap exceeds allowed upload size ({0:n0}kb allowed)", num3 / 1024L)));
		}
		if (num2 > 1)
		{
			this.list_0.Add(new GClass789((GEnum137)1, "There are " + num2.ToString() + " song files in your map directory!"));
		}
	}

	// Token: 0x0400216A RID: 8554
	protected GClass1094 gclass1094_0;

	// Token: 0x0400216B RID: 8555
	protected List<GClass1051> list_1;

	// Token: 0x0400216C RID: 8556
	private int int_0;

	// Token: 0x0400216D RID: 8557
	private int int_1;

	// Token: 0x0400216E RID: 8558
	private int int_2;

	// Token: 0x0400216F RID: 8559
	private int int_3;

	// Token: 0x04002170 RID: 8560
	private double double_0;

	// Token: 0x020005BB RID: 1467
	[Serializable]
	public sealed class GClass820
	{
		// Token: 0x06002D96 RID: 11670 RVA: 0x00022A89 File Offset: 0x00020C89
		internal int method_0(GClass1051 gclass1051_0, GClass1051 gclass1051_1)
		{
			return gclass1051_1.int_17.CompareTo(gclass1051_0.int_17);
		}

		// Token: 0x04002171 RID: 8561
		public static readonly GClass769.GClass820 mapsetCheckerCallbacks = new GClass769.GClass820();

		// Token: 0x04002172 RID: 8562
		public static Comparison<GClass1051> comparison;
	}

	// Token: 0x020005BC RID: 1468
	public sealed class GClass821
	{
		// Token: 0x06002D99 RID: 11673 RVA: 0x00022AA8 File Offset: 0x00020CA8
		internal bool method_0(GClass1051 gclass1051_1)
		{
			return gclass1051_1.string_11 == this.gclass1051_0.string_11;
		}

		// Token: 0x04002173 RID: 8563
		public GClass1051 gclass1051_0;
	}
}
