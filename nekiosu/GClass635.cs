using System;
using System.Collections.Generic;

// Token: 0x0200045A RID: 1114
public sealed class GClass635 : IDisposable
{
	// Token: 0x06002225 RID: 8741 RVA: 0x000B6C94 File Offset: 0x000B4E94
	internal GClass635(GClass1095 gclass1095_1)
	{
		GClass635.GClass636 storyboardManagerClosure = new GClass635.GClass636();
		GClass635.gclass635_0 = this;
		this.gclass1095_0 = gclass1095_1;
		GClass635.gstruct88_0 = new GStruct88(163, 162, byte.MaxValue);
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f), 0.9f, true, GStruct88.TransparentBlack, null);
		this.gclass1360_1.bool_15 = false;
		this.gclass1360_1.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1 * 0.125f);
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 420f), 0.9f, true, GStruct88.TransparentBlack, null);
		this.gclass1360_0.bool_15 = false;
		this.gclass1360_0.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1 * 0.125f);
		this.gclass1405_4.method_11(new GClass1360(GClass1422.smethod_1("masking-border", (GEnum199)3, null), (GEnum196)7, GEnum275.TopRight, (GEnum263)0, new GStruct84(-319.5f, 0f))
		{
			bool_0 = true,
			nullable_2 = new bool?(true)
		});
		GClass1405 gclass = this.gclass1405_4;
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("masking-border", (GEnum199)3, null), (GEnum196)7, GEnum275.TopLeft, (GEnum263)0, new GStruct84(319.5f, 0f));
		gclass2.method_44(true);
		gclass2.bool_0 = true;
		gclass2.nullable_2 = new bool?(true);
		gclass.method_11(gclass2);
		storyboardManagerClosure.float_0 = 1f + Math.Max(0f, (float)GClass1187.gclass1433_0.method_0() * 1.6f / 2f - 172f - 512f) / 170f;
		this.gclass1405_4.list_2.ForEach(delegate(GClass1357 gclass1357_0)
		{
			GClass1360 gclass3 = gclass1357_0 as GClass1360;
			if (gclass3 != null)
			{
				gclass1357_0.gstruct84_2 = new GStruct84((gclass1357_0.gstruct84_2.X < 0f) ? (0f - storyboardManagerClosure.float_0) : storyboardManagerClosure.float_0, 768f / (float)gclass3.int_6);
			}
		});
		this.Reset();
	}

	// Token: 0x06002226 RID: 8742 RVA: 0x0001B3A3 File Offset: 0x000195A3
	internal static bool smethod_0()
	{
		return GClass635.bool_2;
	}

	// Token: 0x06002227 RID: 8743 RVA: 0x0001B3AA File Offset: 0x000195AA
	internal static void smethod_1(bool bool_15)
	{
		if (bool_15 != GClass635.bool_2)
		{
			GClass635.bool_2 = bool_15;
			if (GClass635.gclass635_0 != null)
			{
				GClass635.gclass635_0.method_24();
			}
		}
	}

	// Token: 0x06002228 RID: 8744 RVA: 0x0001B3CB File Offset: 0x000195CB
	internal static bool smethod_2()
	{
		return GClass635.bool_3;
	}

	// Token: 0x06002229 RID: 8745 RVA: 0x000B6ED8 File Offset: 0x000B50D8
	internal static void smethod_3(bool bool_15)
	{
		if (bool_15 == GClass635.bool_3)
		{
			return;
		}
		GClass635.bool_3 = bool_15;
		if (GClass635.gclass635_0 == null)
		{
			return;
		}
		foreach (GClass1374 gclass in GClass635.gclass635_0.list_5)
		{
			gclass.method_8(!GClass635.bool_3);
		}
	}

	// Token: 0x0600222A RID: 8746 RVA: 0x0001B3D2 File Offset: 0x000195D2
	internal bool method_0()
	{
		return this.gclass1405_2.method_4();
	}

	// Token: 0x0600222B RID: 8747 RVA: 0x000B6F4C File Offset: 0x000B514C
	internal void method_1(bool bool_15)
	{
		this.gclass1405_3.method_5(bool_15, new bool?(true));
		this.gclass1405_2.method_5(bool_15, new bool?(true));
		this.gclass1405_0.method_5(bool_15, new bool?(true));
		this.gclass1405_3.bool_7 = !bool_15;
		this.gclass1405_2.bool_7 = !bool_15;
		this.gclass1405_0.bool_7 = !bool_15;
	}

	// Token: 0x0600222C RID: 8748 RVA: 0x000B6FBC File Offset: 0x000B51BC
	private void Reset()
	{
		GClass635.float_0 = 0f;
		this.float_1 = 0.4f;
		this.int_3 = 0;
		float num = (this.gclass1405_0 != null) ? this.gclass1405_0.float_1 : 0f;
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1405_0 = new GClass1405
		{
			bool_7 = true,
			float_0 = 0f
		};
		this.gclass1405_2 = new GClass1405
		{
			bool_7 = true,
			float_0 = 0f
		};
		this.gclass1405_3 = new GClass1405
		{
			bool_7 = true,
			float_0 = 0f
		};
		this.gclass1405_4.float_0 = 0f;
		this.gclass1405_0.float_1 = num;
		this.gclass1405_1.float_1 = num;
		this.gclass1405_2.float_1 = num;
		this.gclass1405_3.float_1 = num;
		GClass635.float_3 = (float)((int)(num * 100f));
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			this.gclass1405_0.bool_4 = true;
			this.gclass1405_1.bool_4 = true;
			this.gclass1405_2.bool_4 = true;
			this.gclass1405_3.bool_4 = true;
		}
		int length = Enum.GetValues(typeof(GEnum120)).Length;
		this.list_3 = new List<GClass629>[length];
		this.list_4 = new List<GClass629>[length];
		this.bool_9 = new bool[length];
		for (int i = 0; i < this.list_3.Length; i++)
		{
			this.list_3[i] = new List<GClass629>();
			this.list_4[i] = new List<GClass629>();
			this.bool_9[i] = true;
		}
		this.list_5.Clear();
		this.list_2 = new List<GClass631>();
		this.list_0 = new List<GClass634>();
		if (this.list_1 != null)
		{
			this.list_1 = this.list_1.FindAll(new Predicate<GClass629>(GClass635.GClass637.storyboardManagerCallbacks.method_0));
			using (List<GClass629>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass629 gclass = enumerator.Current;
					if (gclass.gclass1360_0 != null)
					{
						this.gclass1405_1.method_11(gclass.gclass1360_0);
						GClass633 gclass2 = gclass as GClass633;
						if (gclass2 != null && gclass2.gclass1374_0 != null)
						{
							this.list_5.Add(gclass2.gclass1374_0);
						}
					}
				}
				goto IL_25B;
			}
		}
		this.list_1 = new List<GClass629>();
		IL_25B:
		this.gclass1405_1.method_11(this.gclass1360_1);
		this.gclass1405_1.method_11(this.gclass1360_0);
		this.method_1(GClass1507.smethod_4().bool_12);
		GClass635.class17_1.method_1();
		GClass635.class17_0.method_1();
		GClass635.class17_2.method_1();
		GClass635.class17_3.method_1();
	}

	// Token: 0x0600222D RID: 8749 RVA: 0x000B7290 File Offset: 0x000B5490
	public List<GClass629> method_2()
	{
		List<GClass629> list = new List<GClass629>();
		for (int i = 0; i < this.bool_9.Length; i++)
		{
			if (this.bool_9[i])
			{
				list.AddRange(this.list_3[i].FindAll(new Predicate<GClass629>(GClass635.GClass637.storyboardManagerCallbacks.method_1)));
			}
		}
		return list;
	}

	// Token: 0x0600222E RID: 8750 RVA: 0x0001B3DF File Offset: 0x000195DF
	internal void method_3(GStruct88 gstruct88_1)
	{
		GClass635.gstruct88_0 = gstruct88_1;
	}

	// Token: 0x0600222F RID: 8751 RVA: 0x000B72E4 File Offset: 0x000B54E4
	internal void method_4(GClass629 gclass629_1)
	{
		if (gclass629_1.int_0 > this.int_0)
		{
			this.int_0 = gclass629_1.int_0;
		}
		if (gclass629_1.int_2 < this.int_1)
		{
			this.int_1 = gclass629_1.int_2;
		}
		this.list_1.Add(gclass629_1);
		if (gclass629_1.gclass1360_0 != null && this.bool_9[(int)gclass629_1.genum120_0])
		{
			this.bool_11 = true;
			GEnum120 genum120_ = gclass629_1.genum120_0;
			if (genum120_ != GEnum120.Background)
			{
				if (genum120_ != GEnum120.Overlay)
				{
					if (!this.gclass1405_2.bool_4)
					{
						this.gclass1405_2.method_11(gclass629_1.gclass1360_0);
					}
				}
				else if (!this.gclass1405_3.bool_4)
				{
					this.gclass1405_3.method_11(gclass629_1.gclass1360_0);
				}
			}
			else
			{
				if (this.gclass629_0 != null && gclass629_1.string_0 == this.gclass629_0.string_0)
				{
					this.bool_0 = true;
				}
				if (!this.gclass1405_0.bool_4)
				{
					this.gclass1405_0.method_11(gclass629_1.gclass1360_0);
				}
			}
		}
		if (gclass629_1.genum120_0 == GEnum120.Fail || gclass629_1.genum120_0 == GEnum120.Pass)
		{
			this.bool_12 = true;
		}
		switch (gclass629_1.genum119_0)
		{
		case GEnum119.Video:
			this.list_5.Add((GClass1374)gclass629_1.gclass1360_0);
			return;
		case GEnum119.Break:
			this.list_0.Add((GClass634)gclass629_1);
			this.list_0.Sort();
			return;
		case GEnum119.Colour:
			break;
		case GEnum119.Sprite:
		case GEnum119.Animation:
			this.list_3[(int)gclass629_1.genum120_0].Add(gclass629_1);
			break;
		case GEnum119.Sample:
		{
			this.list_4[(int)gclass629_1.genum120_0].Add(gclass629_1);
			GClass631 gclass = (GClass631)gclass629_1;
			GClass1519.gclass1550_0.method_1(gclass.gclass1537_0);
			int num = this.list_2.Count;
			while (num > 0 && this.list_2[num - 1].int_2 > gclass.int_2)
			{
				num--;
			}
			this.list_2.Insert(num, gclass);
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x06002230 RID: 8752 RVA: 0x000B74DC File Offset: 0x000B56DC
	public void method_5(GClass629 gclass629_1, GEnum120 genum120_0, int int_5)
	{
		if (gclass629_1.int_0 > this.int_0)
		{
			this.int_0 = gclass629_1.int_0;
		}
		if (gclass629_1.int_2 < this.int_1)
		{
			this.int_1 = gclass629_1.int_2;
		}
		gclass629_1.genum120_0 = genum120_0;
		this.list_1.Add(gclass629_1);
		if (int_5 > this.list_3[(int)genum120_0].Count - 1)
		{
			this.list_3[(int)genum120_0].Add(gclass629_1);
		}
		else
		{
			this.list_3[(int)genum120_0].Insert(int_5, gclass629_1);
		}
		int count = this.list_3[(int)genum120_0].Count;
		for (int i = int_5; i < count - 1; i++)
		{
			this.list_3[(int)genum120_0][i].gclass1360_0.float_0 = this.list_3[(int)genum120_0][i + 1].gclass1360_0.float_0;
		}
		this.list_3[(int)genum120_0][count - 1].gclass1360_0.float_0 = GClass635.smethod_7(gclass629_1.genum120_0);
		if (gclass629_1.gclass1360_0 != null)
		{
			GEnum120 genum120_ = gclass629_1.genum120_0;
			if (genum120_ == GEnum120.Background)
			{
				this.gclass1405_0.method_11(gclass629_1.gclass1360_0);
				this.gclass1405_0.method_12();
				return;
			}
			if (genum120_ == GEnum120.Overlay)
			{
				this.gclass1405_3.method_11(gclass629_1.gclass1360_0);
				this.gclass1405_3.method_12();
				return;
			}
			this.gclass1405_2.method_11(gclass629_1.gclass1360_0);
			this.gclass1405_2.method_12();
		}
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x000B7644 File Offset: 0x000B5844
	internal GClass629 method_6(string string_0, int int_5)
	{
		this.float_1 += 0.001f;
		try
		{
			GClass1360 gclass = null;
			GEnum114 genum = GClass605.smethod_23(string_0);
			if (genum == (GEnum114)12)
			{
				GClass1380 gclass2 = GClass1422.smethod_1(string_0, (GEnum199)4, null);
				GClass1360 gclass3 = null;
				if (gclass2 == null && GClass1187.genum113_1 == GEnum113.Play && !GClass1187.bool_15)
				{
					GClass1507.smethod_4().object_0 = false;
				}
				else
				{
					gclass3 = new GClass1360(gclass2, (GEnum196)4, GEnum275.Centre, (GEnum263)1, GStruct84.Zero);
				}
				GClass629 gclass4 = new GClass632(gclass3, string_0, -100000, 1000 * GClass1519.smethod_8());
				if (gclass4.gclass1360_0 == null)
				{
					GClass1233.smethod_1("This beatmap is missing some files and may not be displayed correctly", 5000, (GEnum197)0);
				}
				else
				{
					gclass4.gclass1360_0.bool_0 = true;
					gclass4.gclass1360_0.float_0 = this.float_1;
				}
				gclass4.genum119_0 = GEnum119.Background;
				gclass4.bool_2 = true;
				this.gclass629_0 = gclass4;
				this.list_1.Add(gclass4);
				gclass4.bool_1 = true;
				if (gclass4.gclass1360_0 != null)
				{
					this.gclass1405_1.method_10(gclass4.gclass1360_0);
				}
				return gclass4;
			}
			if (genum != (GEnum114)13)
			{
				throw new Exception("moo");
			}
			if (!GClass1507.smethod_4().method_50(string_0))
			{
				return null;
			}
			if (GClass635.smethod_2() && ((GClass1187.genum113_1 != GEnum113.Edit && !GClass1187.bool_15) || GClass1486.gclass1491_63))
			{
				try
				{
					gclass = new GClass1374(string_0, int_5);
					gclass.float_2 = 640f / (float)gclass.int_3;
					this.list_5.Add((GClass1374)gclass);
				}
				catch (Exception)
				{
					GClass1233.smethod_3("Video playback failed.  This could be due to missing dll files (try running the updater).");
				}
			}
			GClass629 gclass5 = new GClass633(gclass as GClass1374, string_0, int_5);
			if (gclass != null)
			{
				gclass.float_0 = this.float_1;
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, int_5, int_5 + 1000, (GEnum264)0)
				{
					byte_0 = 149
				});
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, ((GClass1374)gclass).int_8 - 1000, ((GClass1374)gclass).int_8, (GEnum264)0)
				{
					byte_0 = 149
				});
				this.gclass1405_1.method_10(gclass);
				gclass5.gclass1360_0.float_0 = this.float_1;
			}
			gclass5.bool_2 = true;
			this.list_1.Add(gclass5);
			return gclass5;
		}
		catch (Exception)
		{
			GClass1233.smethod_3("An error occurred while adding this file.");
		}
		return null;
	}

	// Token: 0x06002232 RID: 8754 RVA: 0x000B78EC File Offset: 0x000B5AEC
	internal void method_7(GClass629 gclass629_1)
	{
		if (!this.list_1.Contains(gclass629_1))
		{
			return;
		}
		this.list_1.Remove(gclass629_1);
		switch (gclass629_1.genum119_0)
		{
		case GEnum119.Background:
		case GEnum119.Sprite:
		case GEnum119.Animation:
		{
			GEnum120 genum120_ = gclass629_1.genum120_0;
			if (genum120_ != GEnum120.Background)
			{
				if (genum120_ != GEnum120.Overlay)
				{
					this.gclass1405_2.Remove(gclass629_1.gclass1360_0);
				}
				else
				{
					this.gclass1405_3.Remove(gclass629_1.gclass1360_0);
				}
			}
			else
			{
				this.gclass1405_0.Remove(gclass629_1.gclass1360_0);
				this.gclass1405_1.Remove(gclass629_1.gclass1360_0);
			}
			this.list_3[(int)gclass629_1.genum120_0].Remove(gclass629_1);
			return;
		}
		case GEnum119.Video:
			this.list_5.Remove((GClass1374)gclass629_1.gclass1360_0);
			return;
		case GEnum119.Break:
			this.list_0.Remove((GClass634)gclass629_1);
			return;
		case GEnum119.Colour:
			break;
		case GEnum119.Sample:
		{
			GClass631 gclass = (GClass631)gclass629_1;
			GClass1519.gclass1550_0.method_0(gclass.gclass1537_0);
			this.list_2.Remove(gclass);
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06002233 RID: 8755 RVA: 0x0001B3E7 File Offset: 0x000195E7
	internal void method_8()
	{
		this.gclass1405_1.method_21();
		this.gclass1405_0.method_21();
	}

	// Token: 0x06002234 RID: 8756 RVA: 0x0001B401 File Offset: 0x00019601
	internal void method_9()
	{
		this.gclass1405_2.method_21();
		if (this.bool_11 && GClass635.bool_2)
		{
			this.gclass1405_4.method_21();
		}
	}

	// Token: 0x06002235 RID: 8757 RVA: 0x0001B42A File Offset: 0x0001962A
	internal void method_10()
	{
		this.gclass1405_3.method_21();
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000B79FC File Offset: 0x000B5BFC
	public void Dispose()
	{
		foreach (GClass1374 gclass in this.list_5)
		{
			gclass.Dispose();
		}
		this.list_5.Clear();
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.Dispose();
		}
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.Dispose();
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.Dispose();
		}
		if (this.gclass1405_4 != null)
		{
			this.gclass1405_4.Dispose();
		}
		GClass635.class17_1.method_1();
		GClass635.class17_0.method_1();
		GClass635.class17_2.method_1();
		GClass635.class17_3.method_1();
		GClass635.gclass635_0 = null;
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x000B7AE8 File Offset: 0x000B5CE8
	internal void method_11()
	{
		float num = (float)((!this.bool_8 || !GClass635.bool_2) ? 0 : 1);
		float num2 = this.method_0() ? 0f : num;
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			this.gclass1405_2.float_0 = (this.gclass1405_0.float_0 = (this.gclass1405_3.float_0 = num));
			this.gclass1405_4.float_0 = num2;
		}
		else
		{
			if (this.gclass1405_2.float_0 != num)
			{
				this.gclass1405_0.float_0 = (this.gclass1405_2.float_0 = (this.gclass1405_3.float_0 = GClass1614.smethod_18(this.gclass1405_2.float_0 + ((num < this.gclass1405_2.float_0) ? -0.07f : 0.07f) * (float)GClass1187.double_0, 0f, 1f)));
			}
			if (this.gclass1405_4.float_0 != num2)
			{
				this.gclass1405_4.float_0 = GClass1614.smethod_18(this.gclass1405_4.float_0 + ((num2 < this.gclass1405_4.float_0) ? -0.07f : 0.07f) * (float)GClass1187.double_0, 0f, 1f);
			}
		}
		bool flag = false;
		if (this.gclass1095_0.int_18 > 0)
		{
			if (this.bool_6 && GClass1519.int_4 > this.gclass1095_0.GetFirstGameplayHitObject()._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000() - this.gclass1095_0.int_0)
			{
				this.bool_6 = false;
			}
			else if (!this.bool_7 && GClass1519.int_4 > this.gclass1095_0.GetLastGameplayHitObject()._0005_200B_2002_2000_2005_200A_2005_2008_2004_2007_2005_2007_2006_2008_2007_2004_2001_2002_2007_2007_2007_2004_2002_2003_2009_2009_2001() + this.gclass1095_0.int_1)
			{
				this.bool_7 = true;
			}
		}
		else
		{
			this.bool_6 = true;
			this.bool_7 = false;
		}
		if (GClass1187.genum113_1 == GEnum113.Play && (this.bool_6 || this.bool_7))
		{
			flag = true;
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass634 gclass = this.list_0[i];
			if (GClass1519.int_4 >= gclass.int_2 && GClass1519.int_4 <= gclass.int_0)
			{
				flag = true;
				GClass635.gclass634_0 = gclass;
				IL_21D:
				if (GClass1187.genum113_1 == GEnum113.Play && GClass567.bool_5 != this.bool_5)
				{
					this.bool_5 = GClass567.bool_5;
					if (this.bool_5)
					{
						GClass635.smethod_11();
					}
					else
					{
						GClass635.smethod_13();
					}
					for (int j = 0; j < this.list_3[1].Count; j++)
					{
						this.list_3[1][j].gclass1360_0.method_8(this.bool_5);
					}
					for (int k = 0; k < this.list_4[1].Count; k++)
					{
						GClass631 gclass2 = (GClass631)this.list_4[1][k];
						if (this.bool_5)
						{
							GClass1519.gclass1550_0.method_0(gclass2.gclass1537_0);
						}
						else
						{
							GClass1519.gclass1550_0.method_1(gclass2.gclass1537_0);
						}
					}
					if (!this.bool_4)
					{
						for (int l = 0; l < this.list_3[2].Count; l++)
						{
							this.list_3[2][l].gclass1360_0.method_8(!this.bool_5);
						}
						for (int m = 0; m < this.list_4[2].Count; m++)
						{
							GClass631 gclass3 = (GClass631)this.list_4[2][m];
							if (this.bool_5)
							{
								GClass1519.gclass1550_0.method_1(gclass3.gclass1537_0);
							}
							else
							{
								GClass1519.gclass1550_0.method_0(gclass3.gclass1537_0);
							}
						}
					}
					this.bool_4 = false;
				}
				if (GClass1187.genum113_1 == GEnum113.Play && GClass567.bool_36 && flag != GClass635.bool_1 && !GClass1328.smethod_0() && !flag)
				{
					GClass1233.smethod_2();
				}
				GClass635.bool_1 = flag;
				if (!flag)
				{
					GClass635.gclass634_0 = null;
				}
				this.method_12();
				this.method_14();
				if (GClass1187.bool_4 && GClass635.bool_2)
				{
					this.method_20(false, true);
				}
				return;
			}
		}
		goto IL_21D;
	}

	// Token: 0x06002238 RID: 8760 RVA: 0x000B7EEC File Offset: 0x000B60EC
	private void method_12()
	{
		this.bool_10 = false;
		if (GClass635.bool_3)
		{
			foreach (GClass1374 gclass in this.list_5)
			{
				this.float_2 = 1f - gclass.float_3;
				gclass.method_53();
				if (gclass.gclass1432_0 != null && Math.Abs(gclass.gclass1432_0.method_3() - (double)(GClass1519.int_5 - gclass.method_48())) > 250.0 * GClass1519.smethod_37() / 100.0)
				{
					gclass.method_54(GClass635.bool_13);
					GClass635.bool_13 = false;
				}
			}
			return;
		}
		this.float_2 = 1f;
	}

	// Token: 0x06002239 RID: 8761 RVA: 0x0001B438 File Offset: 0x00019638
	private static bool smethod_4()
	{
		return !GClass1486.gclass1491_119;
	}

	// Token: 0x0600223A RID: 8762 RVA: 0x0001B447 File Offset: 0x00019647
	internal void method_13(float float_4)
	{
		if (GClass635.int_2 != 100)
		{
			GClass635.float_3 -= (float)Math.Ceiling((double)((GClass635.float_3 - (float)GClass635.smethod_5()) * Math.Min(1f, float_4)));
		}
	}

	// Token: 0x0600223B RID: 8763 RVA: 0x0001B47C File Offset: 0x0001967C
	private static int smethod_5()
	{
		if (!GClass635.smethod_4())
		{
			return Math.Min(100, GClass635.int_2);
		}
		return Math.Max(0, GClass635.int_2 - 30);
	}

	// Token: 0x0600223C RID: 8764 RVA: 0x0001B4A0 File Offset: 0x000196A0
	private static int smethod_6()
	{
		return Math.Max(GClass635.smethod_5(), Math.Min(100, GClass635.int_2));
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x000B7FC0 File Offset: 0x000B61C0
	private void method_14()
	{
		if (!GClass1187.bool_4)
		{
			return;
		}
		if (GClass635.float_3 > (float)GClass635.smethod_6() + 1E-45f)
		{
			GClass635.float_3 -= (GClass635.float_3 - (float)GClass635.smethod_6()) / 15f;
		}
		else if (!GClass635.bool_1 && GClass635.float_3 < (float)GClass635.smethod_6())
		{
			GClass635.float_3 += ((float)GClass635.smethod_6() - GClass635.float_3) / 15f;
			if (GClass1187.genum113_1 == GEnum113.Play && this.gclass1360_1.int_0 == 1 && GClass1507.smethod_4().bool_11)
			{
				this.gclass1360_1.method_15(200, (GEnum264)0, 0);
				this.gclass1360_0.method_15(200, (GEnum264)0, 0);
			}
			this.gclass1360_1.int_0 = 0;
		}
		else if (GClass635.bool_1 && (GClass635.float_3 != (float)GClass635.smethod_5() || this.gclass1360_1.int_0 == 0))
		{
			if (GClass635.float_3 > (float)GClass635.smethod_5())
			{
				GClass635.float_3 -= (GClass635.float_3 - (float)GClass635.smethod_5()) / 15f;
			}
			else
			{
				GClass635.float_3 += ((float)GClass635.smethod_5() - GClass635.float_3) / 15f;
			}
			if (GClass1187.genum113_1 == GEnum113.Play && this.gclass1360_1.int_0 == 0 && !this.bool_7 && !this.bool_6 && GClass1507.smethod_4().bool_11)
			{
				this.gclass1360_1.FadeIn(200, (GEnum264)0, 0);
				this.gclass1360_0.FadeIn(200, (GEnum264)0, 0);
			}
			this.gclass1360_1.int_0 = 1;
		}
		float num = GClass635.float_3 / 100f;
		this.gclass1405_1.float_1 = num;
		this.gclass1405_0.float_1 = num;
		this.gclass1405_2.float_1 = num;
		this.gclass1405_3.float_1 = num;
		this.gclass1405_4.float_1 = num;
		GClass1187.gclass584_0.float_0 = (1f - num) * this.float_2;
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x0001B4B8 File Offset: 0x000196B8
	internal void method_15()
	{
		if (GClass1187.genum113_1 != GEnum113.Edit)
		{
			this.list_1.Sort();
		}
		this.list_0.Sort(new Comparison<GClass634>(GClass635.GClass637.storyboardManagerCallbacks.method_2));
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x0001B4E8 File Offset: 0x000196E8
	internal static float smethod_7(GEnum120 genum120_0)
	{
		GClass635.float_0 += 0.0001f;
		return 0.5f + (float)genum120_0 * 0.1f + GClass635.float_0;
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x000B81C8 File Offset: 0x000B63C8
	internal void method_16(GEnum120 genum120_0)
	{
		if (this.bool_9[(int)genum120_0])
		{
			using (List<GClass629>.Enumerator enumerator = this.list_3[(int)genum120_0].FindAll((GClass629 gclass629_0) => gclass629_0.gclass1360_0 != null).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass629 gclass = enumerator.Current;
					gclass.gclass1360_0.method_8(true);
				}
				goto IL_BB;
			}
		}
		foreach (GClass629 gclass2 in this.list_3[(int)genum120_0].FindAll(new Predicate<GClass629>(GClass635.GClass637.storyboardManagerCallbacks.method_3)))
		{
			gclass2.gclass1360_0.method_8(false);
		}
		IL_BB:
		this.bool_9[(int)genum120_0] = !this.bool_9[(int)genum120_0];
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x0001B50E File Offset: 0x0001970E
	private void method_17()
	{
		if (this.gclass629_0 != null && this.gclass629_0.gclass1360_0 != null)
		{
			this.gclass629_0.gclass1360_0.method_8(true);
		}
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x0001B536 File Offset: 0x00019736
	internal bool method_18()
	{
		return this.bool_14;
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x0001B53E File Offset: 0x0001973E
	private void method_19(bool bool_15)
	{
		this.bool_14 = bool_15;
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x000B82C0 File Offset: 0x000B64C0
	public void method_20(bool bool_15, bool bool_16)
	{
		GClass635.GClass639 preloadTexturesClosure = new GClass635.GClass639();
		preloadTexturesClosure.gclass635_0 = this;
		try
		{
			GClass634 gclass = this.list_0.Find(new Predicate<GClass634>(GClass635.GClass637.storyboardManagerCallbacks.method_4));
			int num = (!bool_16 || gclass == null) ? int.MaxValue : gclass.int_0;
			if (bool_15)
			{
				this.method_15();
				if (GClass635.bool_2 || !bool_16)
				{
					foreach (GClass629 gclass2 in this.list_1)
					{
						if (gclass2.gclass1360_0 != null)
						{
							if (gclass2.gclass1360_0.list_0.Count != 0 && gclass2.gclass1360_0.list_0[0].int_0 > num)
							{
								break;
							}
							if (!gclass2.gclass1360_0.method_7() || !bool_16)
							{
								gclass2.LoadTextures();
							}
						}
						this.int_3++;
					}
				}
				this.method_19(true);
				if (bool_16)
				{
					this.int_3 = 0;
				}
				else
				{
					this.int_4 = this.int_3;
				}
			}
			else if (this.int_3 < this.list_1.Count)
			{
				if (!this.method_18() || this.int_4 < this.int_3)
				{
					return;
				}
				bool flag = GClass635.gclass634_0 != null && GClass635.gclass634_0.int_2 + 1000 < GClass1519.int_4 && GClass1519.int_4 < GClass635.gclass634_0.int_0 - 1000;
				bool flag2 = false;
				preloadTexturesClosure.int_0 = this.int_3;
				preloadTexturesClosure.int_1 = preloadTexturesClosure.int_0;
				while (preloadTexturesClosure.int_1 < this.list_1.Count)
				{
					GClass629 gclass3 = this.list_1[preloadTexturesClosure.int_1];
					if (!gclass3.bool_0 && gclass3.gclass1360_0 != null && gclass3.gclass1360_0.list_0.Count != 0)
					{
						flag2 = true;
						if (gclass3.int_2 >= GClass1519.int_4 + (flag ? 10000 : 2000))
						{
							if (gclass3.int_2 > num || preloadTexturesClosure.int_1 - preloadTexturesClosure.int_0 >= ((!flag) ? 1 : 4))
							{
								break;
							}
						}
					}
					else if (!flag2)
					{
						preloadTexturesClosure.int_0++;
					}
					preloadTexturesClosure.int_1++;
				}
				int num2 = preloadTexturesClosure.int_1 - preloadTexturesClosure.int_0;
				if (flag2 && num2 > 0)
				{
					GClass1187.smethod_3(delegate
					{
						for (int i = preloadTexturesClosure.int_0; i < preloadTexturesClosure.int_1; i++)
						{
							GClass629 gclass4 = preloadTexturesClosure.gclass635_0.list_1[i];
							if (!gclass4.bool_0)
							{
								gclass4.LoadTextures();
							}
						}
						preloadTexturesClosure.gclass635_0.int_4 = preloadTexturesClosure.int_1;
					});
				}
				else
				{
					this.int_4 = preloadTexturesClosure.int_1;
				}
				this.int_3 = preloadTexturesClosure.int_1;
			}
			this.int_3 = Math.Min(this.int_3, this.list_1.Count);
		}
		catch
		{
			this.int_3++;
		}
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x0001B547 File Offset: 0x00019747
	internal static void smethod_8(GDelegate86 gdelegate86_0)
	{
		GClass635.class17_0.method_0(gdelegate86_0);
	}

	// Token: 0x06002246 RID: 8774 RVA: 0x000B8614 File Offset: 0x000B6814
	internal void method_21(GClass1056 gclass1056_0)
	{
		GDelegate86[] array = GClass635.class17_0.method_2();
		for (int i = 0; i < array.Length; i++)
		{
			array[i](gclass1056_0);
		}
	}

	// Token: 0x06002247 RID: 8775 RVA: 0x0001B554 File Offset: 0x00019754
	internal static void smethod_9(GDelegate72 gdelegate72_0)
	{
		GClass635.class17_1.method_0(gdelegate72_0);
	}

	// Token: 0x06002248 RID: 8776 RVA: 0x000B8644 File Offset: 0x000B6844
	internal void method_22(GStruct146 gstruct146_0)
	{
		GDelegate72[] array = GClass635.class17_1.method_2();
		for (int i = 0; i < array.Length; i++)
		{
			array[i](gstruct146_0);
		}
	}

	// Token: 0x06002249 RID: 8777 RVA: 0x0001B561 File Offset: 0x00019761
	internal static void smethod_10(GDelegate130 gdelegate130_0)
	{
		GClass635.class17_2.method_0(gdelegate130_0);
	}

	// Token: 0x0600224A RID: 8778 RVA: 0x000B8674 File Offset: 0x000B6874
	private static void smethod_11()
	{
		GDelegate130[] array = GClass635.class17_2.method_2();
		for (int i = 0; i < array.Length; i++)
		{
			array[i]();
		}
	}

	// Token: 0x0600224B RID: 8779 RVA: 0x0001B56E File Offset: 0x0001976E
	internal static void smethod_12(GDelegate130 gdelegate130_0)
	{
		GClass635.class17_3.method_0(gdelegate130_0);
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x000B86A4 File Offset: 0x000B68A4
	private static void smethod_13()
	{
		GDelegate130[] array = GClass635.class17_3.method_2();
		for (int i = 0; i < array.Length; i++)
		{
			array[i]();
		}
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x0001B57B File Offset: 0x0001977B
	public void method_23()
	{
		new List<GClass634>(this.list_0).ForEach(new Action<GClass634>(this.method_7));
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x000B86D4 File Offset: 0x000B68D4
	internal void method_24()
	{
		GClass635.GClass638 gclass = new GClass635.GClass638();
		gclass.gclass635_0 = this;
		if (this.bool_0 && GClass635.bool_2)
		{
			GClass1187.gclass584_0.method_3(true, true);
			this.bool_8 = true;
			return;
		}
		gclass.gclass722_0 = GClass722.gclass722_0;
		gclass.gclass1360_0 = ((this.gclass629_0 != null) ? this.gclass629_0.gclass1360_0 : null);
		bool flag = this.bool_11 && GClass635.bool_2;
		gclass.bool_0 = (gclass.gclass1360_0 != null && gclass.gclass1360_0.gstruct84_1 != GStruct84.Zero);
		gclass.bool_1 = (gclass.gclass722_0 != null && !this.bool_11);
		GEnum94 genum = (!flag) ? ((GEnum94)1) : (this.method_0() ? ((GEnum94)3) : ((GEnum94)2));
		if (gclass.bool_0 && (genum & (GEnum94)2) == (GEnum94)0)
		{
			genum = (GEnum94)3;
		}
		this.bool_8 = false;
		GClass1187.gclass584_0.method_5(genum, new GClass584.GDelegate119(gclass.method_0));
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x000B87C8 File Offset: 0x000B69C8
	internal void method_25()
	{
		this.method_17();
		foreach (GClass1357 gclass in this.gclass1405_1.list_2)
		{
			GClass1360 gclass2 = (GClass1360)gclass;
			if (gclass2.GetTexture() != GClass1187.gclass1380_0)
			{
				gclass2.method_45(!this.bool_11 || this.method_0() || GClass1507.smethod_4().bool_25, false);
			}
		}
	}

	// Token: 0x04001791 RID: 6033
	internal static GClass635 gclass635_0;

	// Token: 0x04001792 RID: 6034
	internal static GStruct88 gstruct88_0;

	// Token: 0x04001793 RID: 6035
	internal bool bool_0;

	// Token: 0x04001794 RID: 6036
	internal GClass629 gclass629_0;

	// Token: 0x04001795 RID: 6037
	internal static GClass634 gclass634_0;

	// Token: 0x04001796 RID: 6038
	internal static bool bool_1;

	// Token: 0x04001797 RID: 6039
	private static bool bool_2 = true;

	// Token: 0x04001798 RID: 6040
	private static bool bool_3 = true;

	// Token: 0x04001799 RID: 6041
	private static float float_0;

	// Token: 0x0400179A RID: 6042
	private float float_1;

	// Token: 0x0400179B RID: 6043
	private readonly GClass1360 gclass1360_0;

	// Token: 0x0400179C RID: 6044
	private readonly GClass1360 gclass1360_1;

	// Token: 0x0400179D RID: 6045
	internal List<GClass634> list_0;

	// Token: 0x0400179E RID: 6046
	internal List<GClass629> list_1;

	// Token: 0x0400179F RID: 6047
	internal List<GClass631> list_2;

	// Token: 0x040017A0 RID: 6048
	private bool bool_4 = true;

	// Token: 0x040017A1 RID: 6049
	private bool bool_5;

	// Token: 0x040017A2 RID: 6050
	private bool bool_6 = true;

	// Token: 0x040017A3 RID: 6051
	private bool bool_7;

	// Token: 0x040017A4 RID: 6052
	private bool bool_8;

	// Token: 0x040017A5 RID: 6053
	internal GClass1405 gclass1405_0;

	// Token: 0x040017A6 RID: 6054
	internal GClass1405 gclass1405_1;

	// Token: 0x040017A7 RID: 6055
	internal GClass1405 gclass1405_2;

	// Token: 0x040017A8 RID: 6056
	internal GClass1405 gclass1405_3;

	// Token: 0x040017A9 RID: 6057
	internal GClass1405 gclass1405_4 = new GClass1405(true)
	{
		float_0 = 0f
	};

	// Token: 0x040017AA RID: 6058
	internal List<GClass629>[] list_3;

	// Token: 0x040017AB RID: 6059
	internal List<GClass629>[] list_4;

	// Token: 0x040017AC RID: 6060
	internal bool[] bool_9;

	// Token: 0x040017AD RID: 6061
	internal bool bool_10;

	// Token: 0x040017AE RID: 6062
	internal List<GClass1374> list_5 = new List<GClass1374>();

	// Token: 0x040017AF RID: 6063
	public int int_0;

	// Token: 0x040017B0 RID: 6064
	public int int_1;

	// Token: 0x040017B1 RID: 6065
	private readonly GClass1095 gclass1095_0;

	// Token: 0x040017B2 RID: 6066
	private float float_2 = 1f;

	// Token: 0x040017B3 RID: 6067
	internal static int int_2 = GClass1486.gclass1493_5;

	// Token: 0x040017B4 RID: 6068
	private static float float_3 = 0f;

	// Token: 0x040017B5 RID: 6069
	public bool bool_11;

	// Token: 0x040017B6 RID: 6070
	public bool bool_12;

	// Token: 0x040017B7 RID: 6071
	internal static bool bool_13;

	// Token: 0x040017B8 RID: 6072
	private int int_3;

	// Token: 0x040017B9 RID: 6073
	private int int_4;

	// Token: 0x040017BA RID: 6074
	private bool bool_14;

	// Token: 0x040017BB RID: 6075
	private static readonly GClass635.Class17<GDelegate86> class17_0 = new GClass635.Class17<GDelegate86>();

	// Token: 0x040017BC RID: 6076
	private static readonly GClass635.Class17<GDelegate72> class17_1 = new GClass635.Class17<GDelegate72>();

	// Token: 0x040017BD RID: 6077
	private static readonly GClass635.Class17<GDelegate130> class17_2 = new GClass635.Class17<GDelegate130>();

	// Token: 0x040017BE RID: 6078
	private static readonly GClass635.Class17<GDelegate130> class17_3 = new GClass635.Class17<GDelegate130>();

	// Token: 0x0200045B RID: 1115
	public sealed class GClass636
	{
		// Token: 0x040017BF RID: 6079
		public float float_0;
	}

	// Token: 0x0200045C RID: 1116
	[Serializable]
	public sealed class GClass637
	{
		// Token: 0x06002252 RID: 8786 RVA: 0x0001B599 File Offset: 0x00019799
		internal bool method_0(GClass629 gclass629_0)
		{
			return gclass629_0.bool_1;
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0001B5A1 File Offset: 0x000197A1
		internal bool method_1(GClass629 gclass629_0)
		{
			return gclass629_0.gclass1360_0 != null;
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0001B5AC File Offset: 0x000197AC
		internal int method_2(GClass634 gclass634_0, GClass634 gclass634_1)
		{
			return gclass634_0.int_2.CompareTo(gclass634_1.int_2);
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x0001B5A1 File Offset: 0x000197A1
		internal bool method_3(GClass629 gclass629_0)
		{
			return gclass629_0.gclass1360_0 != null;
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0001B5BF File Offset: 0x000197BF
		internal bool method_4(GClass634 gclass634_0)
		{
			return gclass634_0.int_2 > GClass1519.int_4;
		}

		// Token: 0x040017C0 RID: 6080
		public static readonly GClass635.GClass637 storyboardManagerCallbacks = new GClass635.GClass637();

		// Token: 0x040017C1 RID: 6081
		public static Predicate<GClass629> predicate;

		// Token: 0x040017C2 RID: 6082
		public static Predicate<GClass629> predicate2;

		// Token: 0x040017C3 RID: 6083
		public static Comparison<GClass634> comparison;

		// Token: 0x040017C4 RID: 6084
		public static Predicate<GClass629> predicate3;

		// Token: 0x040017C5 RID: 6085
		public static Predicate<GClass629> predicate4;

		// Token: 0x040017C6 RID: 6086
		public static Action<GClass1357> action;

		// Token: 0x040017C7 RID: 6087
		public static Action<GClass1357> action2;

		// Token: 0x040017C8 RID: 6088
		public static Action<GClass1357> action3;

		// Token: 0x040017C9 RID: 6089
		public static Predicate<GClass634> predicate5;
	}

	// Token: 0x0200045D RID: 1117
	public sealed class GClass638
	{
		// Token: 0x06002259 RID: 8793 RVA: 0x0001B5DA File Offset: 0x000197DA
		internal void method_0(GClass1360 gclass1360_1)
		{
			if (this.bool_0)
			{
				gclass1360_1.gstruct84_1 = this.gclass1360_0.gstruct84_1;
			}
			if (this.bool_1)
			{
				this.gclass722_0.AdjustStoryboardSprite(gclass1360_1);
			}
			this.gclass635_0.bool_8 = true;
		}

		// Token: 0x040017CA RID: 6090
		public GClass635 gclass635_0;

		// Token: 0x040017CB RID: 6091
		public bool bool_0;

		// Token: 0x040017CC RID: 6092
		public GClass1360 gclass1360_0;

		// Token: 0x040017CD RID: 6093
		public bool bool_1;

		// Token: 0x040017CE RID: 6094
		public GClass722 gclass722_0;
	}

	// Token: 0x0200045E RID: 1118
	public sealed class GClass639
	{
		// Token: 0x040017CF RID: 6095
		public GClass635 gclass635_0;

		// Token: 0x040017D0 RID: 6096
		public int int_0;

		// Token: 0x040017D1 RID: 6097
		public int int_1;
	}

	// Token: 0x0200045F RID: 1119
	private sealed class Class17<THandler> where THandler : class
	{
		// Token: 0x0600225C RID: 8796 RVA: 0x000B88B4 File Offset: 0x000B6AB4
		internal void method_0(THandler gparam_1)
		{
			if (gparam_1 == null)
			{
				return;
			}
			List<THandler> obj = this.list_0;
			lock (obj)
			{
				this.list_0.Add(gparam_1);
				this.gparam_0 = null;
			}
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000B890C File Offset: 0x000B6B0C
		internal void method_1()
		{
			List<THandler> obj = this.list_0;
			lock (obj)
			{
				this.list_0.Clear();
				this.gparam_0 = new THandler[0];
			}
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x000B8960 File Offset: 0x000B6B60
		internal THandler[] method_2()
		{
			THandler[] array = this.gparam_0;
			if (array != null)
			{
				return array;
			}
			List<THandler> obj = this.list_0;
			THandler[] array3;
			lock (obj)
			{
				THandler[] array2;
				if ((array2 = this.gparam_0) == null)
				{
					array3 = (this.gparam_0 = this.list_0.ToArray());
					array2 = array3;
				}
				array3 = array2;
			}
			return array3;
		}

		// Token: 0x040017D2 RID: 6098
		private readonly List<THandler> list_0 = new List<THandler>();

		// Token: 0x040017D3 RID: 6099
		private volatile THandler[] gparam_0 = new THandler[0];
	}
}
