using System;
using System.Collections.Generic;
using System.Threading;
using OpenTK;

// Token: 0x02000480 RID: 1152
public sealed class GClass575 : GClass562
{
	// Token: 0x060022FE RID: 8958 RVA: 0x000BB7F8 File Offset: 0x000B99F8
	internal GClass575(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		GClass348 gclass = new GClass348();
		gclass.SetMaxWorkerThreads(1);
		gclass.Method9344(true);
		gclass.SetIdleTimeout(1000);
		gclass.SetThreadPriority(ThreadPriority.Normal);
		this.gclass364_0 = new GClass364(gclass);
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_62), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, delegate(object object_0, EventArgs eventArgs_0)
		{
			this.bool_5 = false;
			this.double_3 += 0.4 * (1.0 + Math.Min(Math.Abs(this.double_3) / 2.0, 5.0));
			this.double_5 = 0.994;
			return true;
		}, GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)6, delegate(object object_0, EventArgs eventArgs_0)
		{
			bool flag = this.bool_3;
			if (GClass1328.genum103_0 != GEnum103.Pressed)
			{
				if (this.bool_6)
				{
					this.double_3 *= Math.Pow(0.95, Math.Max(0.0, this.double_4 - 66.0));
					this.double_4 = 0.0;
				}
				this.bool_3 = false;
				this.bool_6 = false;
			}
			if (!this.bool_1)
			{
				return false;
			}
			if (this.int_11 < 0 || this.int_11 >= this.list_0.Count)
			{
				return false;
			}
			if (!flag && this.list_0.Count != 0 && this.list_0[this.int_11].method_8(GClass1340.smethod_16()))
			{
				this.bool_5 = false;
				GClass675 gclass2 = this.list_0[this.int_11];
				if (!(gclass2 is GClass676))
				{
					if (this.int_11 == this.int_7)
					{
						if (!GClass1328.bool_22 && this.gdelegate74_2 != null)
						{
							this.gdelegate74_2(this, gclass2);
							goto IL_143;
						}
						goto IL_143;
					}
				}
				if (gclass2.method_24() <= (GEnum124)1)
				{
					this.method_85(this.int_11, true);
				}
				else
				{
					this.method_87(this.int_11, true);
				}
				IL_143:
				if (GClass1328.bool_22 && this.gdelegate74_1 != null)
				{
					this.gdelegate74_1(this, gclass2);
				}
				this.int_11 = -1;
				return false;
			}
			return false;
		}, GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_28), GEnum192.Default, (GEnum193)0);
		GClass1595.smethod_4(new GClass1595.GDelegate114(this.method_29));
		GClass1594.smethod_0(new GClass1594.GDelegate112(this.method_30));
		GClass1507.smethod_1(new GClass1507.GDelegate123(this.method_80));
		this.gclass1405_0 = new GClass1405(true);
		this.gclass1494_0 = GClass1486.gclass1494_26;
		this.gclass1494_1 = GClass1486.gclass1494_27;
		this.icomparer_0 = new GClass674(delegate(GClass1051 gclass1051_0, GClass1051 gclass1051_1)
		{
			if (gclass1051_0 == gclass1051_1)
			{
				return 0;
			}
			if (!gclass1051_0.bool_4)
			{
				return 1;
			}
			if (!gclass1051_1.bool_4)
			{
				return -1;
			}
			int num = 0;
			switch (this.gclass1494_1.GetValue())
			{
			case GEnum125.Artist:
				num = gclass1051_0.string_0.CompareTo(gclass1051_1.string_0);
				if (num != 0)
				{
					return num;
				}
				break;
			case GEnum125.BPM:
				num = gclass1051_0.method_83().CompareTo(gclass1051_1.method_83());
				goto IL_173;
			case GEnum125.Creator:
				num = gclass1051_0.string_12.CompareTo(gclass1051_1.string_12);
				goto IL_173;
			case GEnum125.Date:
				num = ((gclass1051_0.string_11 != gclass1051_1.string_11 || (gclass1051_0.bool_10 && gclass1051_1.bool_10) || Math.Abs((gclass1051_0.dateTime_1 - gclass1051_1.dateTime_1).TotalSeconds) > 10.0) ? gclass1051_0.dateTime_1.CompareTo(gclass1051_1.dateTime_1) : 0);
				goto IL_173;
			case GEnum125.Difficulty:
				num = gclass1051_0.method_32(true).CompareTo(gclass1051_1.method_32(true));
				goto IL_173;
			case GEnum125.Length:
				num = (gclass1051_0.int_17 / 1000).CompareTo(gclass1051_1.int_17 / 1000);
				goto IL_173;
			case GEnum125.Rank:
				num = gclass1051_1.method_70().CompareTo(gclass1051_0.method_70());
				goto IL_173;
			case GEnum125.Title:
				break;
			default:
				goto IL_173;
			}
			num = gclass1051_0.string_3.CompareTo(gclass1051_1.string_3);
			IL_173:
			if (num != 0)
			{
				return num;
			}
			num = gclass1051_0.string_11.CompareTo(gclass1051_1.string_11);
			if (num != 0)
			{
				return num;
			}
			num = gclass1051_0.method_37().CompareTo(gclass1051_1.method_37());
			if (num != 0)
			{
				return num;
			}
			num = gclass1051_0.method_32(false).CompareTo(gclass1051_1.method_32(false));
			if (num != 0)
			{
				return num;
			}
			num = gclass1051_0.string_16.CompareTo(gclass1051_1.string_16);
			if (num == 0)
			{
				return 0;
			}
			return num;
		});
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x000BB984 File Offset: 0x000B9B84
	protected override void Dispose(bool bool_8)
	{
		this.gclass364_0.Method4890(false, 0);
		this.gclass364_0.Dispose();
		GClass1595.smethod_5(new GClass1595.GDelegate114(this.method_29));
		GClass1594.smethod_1(new GClass1594.GDelegate112(this.method_30));
		GClass1507.smethod_2(new GClass1507.GDelegate123(this.method_80));
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.Dispose();
		}
		this.method_0(this.list_0);
		base.Dispose(bool_8);
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x000BBA04 File Offset: 0x000B9C04
	private void method_0(List<GClass675> list_3)
	{
		foreach (GClass675 gclass in list_3)
		{
			gclass.method_7();
		}
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x0001BC61 File Offset: 0x00019E61
	public override void Draw()
	{
		base.Draw();
		this.gclass1405_0.method_21();
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x0001BC75 File Offset: 0x00019E75
	public override void Update()
	{
		this.method_55();
		if (this.bool_1)
		{
			this.method_66();
		}
		this.method_67();
		if (this.int_7 >= 0)
		{
			this.method_94(this.int_7);
		}
		this.method_50();
		base.Update();
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x000BBA50 File Offset: 0x000B9C50
	internal void method_1()
	{
		this.float_0 = 0.6f;
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].method_10(this.float_0);
			this.float_0 += 3E-05f;
		}
		this.method_39();
		this.method_47();
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x000BBAB4 File Offset: 0x000B9CB4
	internal void method_2(GClass575.GDelegate75 gdelegate75_1)
	{
		GClass575.GDelegate75 gdelegate = this.gdelegate75_0;
		GClass575.GDelegate75 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate75 value = (GClass575.GDelegate75)Delegate.Combine(gdelegate2, gdelegate75_1);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate75>(ref this.gdelegate75_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x000BBAEC File Offset: 0x000B9CEC
	internal void method_3(GClass575.GDelegate75 gdelegate75_1)
	{
		GClass575.GDelegate75 gdelegate = this.gdelegate75_0;
		GClass575.GDelegate75 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate75 value = (GClass575.GDelegate75)Delegate.Remove(gdelegate2, gdelegate75_1);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate75>(ref this.gdelegate75_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x000BBB24 File Offset: 0x000B9D24
	internal void method_4(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_0;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Combine(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x000BBB5C File Offset: 0x000B9D5C
	internal void method_5(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_0;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Remove(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x000BBB94 File Offset: 0x000B9D94
	internal void method_6(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_1;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Combine(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x000BBBCC File Offset: 0x000B9DCC
	internal void method_7(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_1;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Remove(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x000BBC04 File Offset: 0x000B9E04
	internal void method_8(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_2;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Combine(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x000BBC3C File Offset: 0x000B9E3C
	internal void method_9(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_2;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Remove(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x000BBC74 File Offset: 0x000B9E74
	internal void method_10(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_3;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Combine(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_3, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x000BBCAC File Offset: 0x000B9EAC
	internal void method_11(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_3;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Remove(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_3, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x000BBCE4 File Offset: 0x000B9EE4
	internal void method_12(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_4;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Combine(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_4, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x000BBD1C File Offset: 0x000B9F1C
	internal void method_13(GClass575.GDelegate74 gdelegate74_5)
	{
		GClass575.GDelegate74 gdelegate = this.gdelegate74_4;
		GClass575.GDelegate74 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass575.GDelegate74 value = (GClass575.GDelegate74)Delegate.Remove(gdelegate2, gdelegate74_5);
			gdelegate = Interlocked.CompareExchange<GClass575.GDelegate74>(ref this.gdelegate74_4, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x000BBD54 File Offset: 0x000B9F54
	internal void method_14(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x000BBD8C File Offset: 0x000B9F8C
	internal void method_15(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Remove(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002312 RID: 8978 RVA: 0x000BBDC4 File Offset: 0x000B9FC4
	internal void method_16(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x000BBDFC File Offset: 0x000B9FFC
	internal void method_17(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Remove(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x000BBE34 File Offset: 0x000BA034
	internal List<GClass1051> method_18()
	{
		if (GClass1486.gclass1492_6.method_4() && GClass1486.gclass1492_7.method_4())
		{
			return GClass1507.list_0;
		}
		return GClass1507.list_0.FindAll(delegate(GClass1051 gclass1051_0)
		{
			double num = gclass1051_0.method_17(gclass1051_0.method_37(), GEnum148.None);
			return (num > 10.0 && GClass1486.gclass1492_7.GetValue() == 10.0) || gclass1051_0.method_35() || (num >= GClass1486.gclass1492_6.GetValue() && num <= GClass1486.gclass1492_7.GetValue());
		});
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x0001BCB2 File Offset: 0x00019EB2
	internal GClass675 method_19(GClass1051 gclass1051_0, GClass675 gclass675_0, GEnum149? nullable_0)
	{
		return new GClass675(gclass1051_0, gclass675_0, nullable_0);
	}

	// Token: 0x06002316 RID: 8982 RVA: 0x0001BCBC File Offset: 0x00019EBC
	internal GClass676 method_20(string string_0)
	{
		return new GClass676(string_0);
	}

	// Token: 0x06002317 RID: 8983 RVA: 0x000BBE88 File Offset: 0x000BA088
	internal void method_21(GEnum123 genum123_0, bool bool_8, GDelegate130 gdelegate130_2)
	{
		GClass575.GClass667 gclass = new GClass575.GClass667();
		gclass.gclass575_0 = this;
		gclass.genum123_0 = genum123_0;
		gclass.bool_0 = bool_8;
		gclass.gdelegate130_0 = gdelegate130_2;
		this.int_1++;
		gclass.int_0 = this.int_1;
		this.gclass364_0.Method36622(new Action(gclass.method_0), (GEnum59)2);
	}

	// Token: 0x06002318 RID: 8984 RVA: 0x000BBEF0 File Offset: 0x000BA0F0
	private void method_22(List<GClass675> list_3, GEnum123 genum123_0, bool bool_8)
	{
		List<GClass1051> list = bool_8 ? GClass1507.list_0 : this.method_18();
		switch (genum123_0)
		{
		case GEnum123.Artist:
			this.method_23(list_3, list, bool_8, (GClass1051 gclass1051_0) => gclass1051_0.string_0);
			return;
		case GEnum123.BPM:
		{
			GClass575.GClass669 gclass = new GClass575.GClass669();
			gclass.int_0 = 1;
			while (gclass.int_0 < 6)
			{
				string string_ = string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_UnderBPM), gclass.int_0 * 60);
				this.method_26(list_3, string_, list.FindAll(new Predicate<GClass1051>(gclass.method_0)), bool_8);
				gclass.int_0++;
			}
			this.method_26(list_3, string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_OverBPM), 300), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_8)), bool_8);
			return;
		}
		case GEnum123.Creator:
			this.method_23(list_3, list, bool_8, new GClass575.GDelegate76(GClass575.GClass662.beatmapTreeCallbacks.method_3));
			return;
		case GEnum123.Date:
			this.method_24(list_3, list, bool_8, (GClass1051 gclass1051_0) => gclass1051_0.dateTime_1);
			return;
		case GEnum123.Difficulty:
		{
			this.method_26(list_3, "Below 1 star", list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_4)), bool_8);
			GClass575.GClass664 gclass2 = new GClass575.GClass664();
			gclass2.double_0 = 1.0;
			while (gclass2.double_0 <= 10.0)
			{
				string string_2 = gclass2.double_0.ToString() + " Star" + ((gclass2.double_0 != 1.0) ? "s" : string.Empty);
				this.method_26(list_3, string_2, list.FindAll(new Predicate<GClass1051>(gclass2.method_0)), bool_8);
				gclass2.double_0 += 1.0;
			}
			this.method_26(list_3, "Above 10 stars", list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_5)), bool_8);
			return;
		}
		case GEnum123.Length:
		{
			GClass575.GClass663 gclass3 = new GClass575.GClass663();
			gclass3.int_0 = 1;
			while (gclass3.int_0 < 6)
			{
				string string_3 = string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_MinutesOrLess), gclass3.int_0);
				this.method_26(list_3, string_3, list.FindAll(new Predicate<GClass1051>(gclass3.method_0)), bool_8);
				gclass3.int_0++;
			}
			this.method_26(list_3, string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_MinutesOrLess), 10), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_6)), bool_8);
			this.method_26(list_3, string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_OverMinutes), 10), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_7)), bool_8);
			return;
		}
		case GEnum123.Rank:
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_SilverSS), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_1)), bool_8);
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_SilverS), list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.method_70() == GEnum146.SH), bool_8);
			this.method_26(list_3, "SS", list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.method_70() == GEnum146.X), bool_8);
			for (int i = 3; i < 8; i++)
			{
				GClass575.GClass666 gradeMatcher = new GClass575.GClass666();
				gradeMatcher.genum146_0 = (GEnum146)i;
				this.method_26(list_3, gradeMatcher.genum146_0.ToString(), list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.method_70() == gradeMatcher.genum146_0), bool_8);
			}
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_NoRankAchieved), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_2)), bool_8);
			return;
		case GEnum123.My_Maps:
			this.method_25(list_3, list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.string_12.ToLower() == GClass1486.gclass1494_23.GetValue().ToLower()), bool_8);
			return;
		case (GEnum123)9:
		case (GEnum123)10:
		case (GEnum123)11:
			break;
		case GEnum123.Search:
			this.method_25(list_3, list, bool_8);
			return;
		case GEnum123.Title:
			this.method_23(list_3, list, bool_8, (GClass1051 gclass1051_0) => gclass1051_0.string_3);
			return;
		case GEnum123.Last_Played:
			this.method_24(list_3, list, bool_8, new GClass575.GDelegate77(GClass575.GClass662.beatmapTreeCallbacks.method_9));
			return;
		case GEnum123.Online_Favourites:
			this.method_25(list_3, list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_0)), bool_8);
			return;
		case GEnum123.Mania_Keys:
		{
			list = list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_14));
			GClass575.GClass668 gclass4 = new GClass575.GClass668();
			gclass4.int_0 = 1;
			while (gclass4.int_0 <= 18)
			{
				this.method_26(list_3, string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_Keys), gclass4.int_0), list.FindAll(new Predicate<GClass1051>(gclass4.method_0)), bool_8);
				gclass4.int_0++;
			}
			return;
		}
		case GEnum123.Mode:
			this.method_26(list_3, GClass944.smethod_0(GEnum149.Osu), list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.method_2() == GEnum149.Osu), bool_8);
			this.method_26(list_3, GClass944.smethod_0(GEnum149.Taiko), list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.method_2() == GEnum149.Taiko), bool_8);
			this.method_26(list_3, GClass944.smethod_0(GEnum149.CatchTheBeat), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_15)), bool_8);
			this.method_26(list_3, GClass944.smethod_0(GEnum149.OsuMania), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_16)), bool_8);
			return;
		case GEnum123.Collection:
			list = new List<GClass1051>();
			foreach (KeyValuePair<string, List<string>> keyValuePair in GClass1496.smethod_0())
			{
				list.Clear();
				foreach (string string_4 in keyValuePair.Value)
				{
					GClass1051 gclass5 = GClass1507.smethod_7(string_4);
					if (gclass5 != null)
					{
						list.Add(gclass5);
					}
				}
				if (list.Count > 0)
				{
					this.method_26(list_3, keyValuePair.Key, list, bool_8);
				}
			}
			break;
		case GEnum123.RankedStatus:
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.MapStatus_Ranked), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_10)), bool_8);
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.MapStatus_Qualified), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_11)), bool_8);
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.MapStatus_Pending), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_12)), bool_8);
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.MapStatus_NotSubmitted), list.FindAll(new Predicate<GClass1051>(GClass575.GClass662.beatmapTreeCallbacks.method_13)), bool_8);
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.MapStatus_Unknown), list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.genum215_0 == (GEnum215)0), bool_8);
			this.method_26(list_3, GClass1311.smethod_0(GEnum116.MapStatus_Loved), list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.genum215_0 == (GEnum215)7), bool_8);
			return;
		default:
			return;
		}
	}

	// Token: 0x06002319 RID: 8985 RVA: 0x000BC6AC File Offset: 0x000BA8AC
	private void method_23(List<GClass675> list_3, List<GClass1051> list_4, bool bool_8, GClass575.GDelegate76 gdelegate76_0)
	{
		List<GClass1051> list = new List<GClass1051>();
		List<List<GClass1051>> list2 = new List<List<GClass1051>>();
		for (char c = 'A'; c <= 'Z'; c += '\u0001')
		{
			list2.Add(new List<GClass1051>());
		}
		List<GClass1051> list3 = new List<GClass1051>();
		foreach (GClass1051 gclass in list_4)
		{
			string text = gdelegate76_0(gclass);
			if (text.Length > 0)
			{
				char c2 = text[0];
				if (char.IsNumber(c2))
				{
					list.Add(gclass);
					continue;
				}
				char c3 = char.ToUpper(c2);
				if (c3 >= 'A' && c3 <= 'Z')
				{
					list2[(int)(c3 - 'A')].Add(gclass);
					continue;
				}
			}
			list3.Add(gclass);
		}
		this.method_26(list_3, "0-9", list, bool_8);
		for (char c4 = 'A'; c4 <= 'Z'; c4 += '\u0001')
		{
			this.method_26(list_3, c4.ToString(), list2[(int)(c4 - 'A')], bool_8);
		}
		this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_Other), list3, bool_8);
	}

	// Token: 0x0600231A RID: 8986 RVA: 0x000BC7D4 File Offset: 0x000BA9D4
	private void method_24(List<GClass675> list_3, List<GClass1051> list_4, bool bool_8, GClass575.GDelegate77 gdelegate77_0)
	{
		DateTime now = DateTime.Now;
		List<GClass1051> list = new List<GClass1051>();
		List<GClass1051> list2 = new List<GClass1051>();
		List<GClass1051> list3 = new List<GClass1051>();
		List<List<GClass1051>> list4 = new List<List<GClass1051>>();
		int i;
		for (i = 1; i <= 5; i++)
		{
			list4.Add(new List<GClass1051>());
		}
		List<GClass1051> list5 = new List<GClass1051>();
		List<GClass1051> list6 = new List<GClass1051>();
		using (List<GClass1051>.Enumerator enumerator = list_4.GetEnumerator())
		{
			IL_179:
			while (enumerator.MoveNext())
			{
				GClass1051 gclass = enumerator.Current;
				DateTime dateTime = gdelegate77_0(gclass);
				if (dateTime < new DateTime(1999, 1, 1))
				{
					list6.Add(gclass);
				}
				else
				{
					if (!(now - dateTime >= new TimeSpan(30 * (i - 1), 0, 0, 0)))
					{
						int j = i - 1;
						while (j >= 2)
						{
							if (!(now - dateTime >= new TimeSpan(30 * (j - 1), 0, 0, 0)))
							{
								j--;
							}
							else
							{
								list4[j - 1].Add(gclass);
								IL_FF:
								if (j >= 2)
								{
									goto IL_179;
								}
								if (now - dateTime >= new TimeSpan(7, 0, 0, 0))
								{
									list4[0].Add(gclass);
									goto IL_179;
								}
								if (now - dateTime >= new TimeSpan(2, 0, 0, 0))
								{
									list3.Add(gclass);
									goto IL_179;
								}
								if (now - dateTime >= new TimeSpan(24, 0, 0))
								{
									list2.Add(gclass);
									goto IL_179;
								}
								list.Add(gclass);
								goto IL_179;
							}
						}
						goto IL_FF;
					}
					list5.Add(gclass);
				}
			}
		}
		this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_Today), list, bool_8);
		this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_Yesterday), list2, bool_8);
		this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_LastWeek), list3, bool_8);
		for (i = 1; i <= 5; i++)
		{
			string string_ = string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_MonthsAgo), i);
			this.method_26(list_3, string_, list4[i - 1], bool_8);
		}
		this.method_26(list_3, string.Format(GClass1311.smethod_0(GEnum116.BeatmapTreeManager_OverMonthsAgo), i - 1), list5, bool_8);
		this.method_26(list_3, GClass1311.smethod_0(GEnum116.BeatmapTreeManager_Never), list6, bool_8);
	}

	// Token: 0x0600231B RID: 8987 RVA: 0x000BCA40 File Offset: 0x000BAC40
	private void method_25(List<GClass675> list_3, List<GClass1051> list_4, bool bool_8)
	{
		foreach (GClass1051 gclass in list_4)
		{
			if (gclass.bool_4 || bool_8)
			{
				list_3.Add(this.method_19(gclass, null, null));
			}
		}
	}

	// Token: 0x0600231C RID: 8988 RVA: 0x000BCAAC File Offset: 0x000BACAC
	private void method_26(List<GClass675> list_3, string string_0, List<GClass1051> list_4, bool bool_8)
	{
		GClass676 gclass = this.method_20(string_0);
		foreach (GClass1051 gclass2 in list_4)
		{
			if (gclass2.bool_4 || bool_8)
			{
				gclass.list_2.Add(this.method_19(gclass2, gclass, null));
			}
		}
		if (gclass.list_2.Count > 0)
		{
			list_3.Add(gclass);
			list_3.AddRange(gclass.list_2);
		}
	}

	// Token: 0x0600231D RID: 8989 RVA: 0x0001BCC4 File Offset: 0x00019EC4
	private bool method_27()
	{
		return this.int_5 >= 0;
	}

	// Token: 0x0600231E RID: 8990 RVA: 0x0001BCD2 File Offset: 0x00019ED2
	private bool method_28(object object_0, EventArgs eventArgs_0)
	{
		if (!this.bool_1)
		{
			return false;
		}
		this.method_31();
		this.int_11 = this.int_5;
		this.bool_5 = false;
		if (!this.method_27() && GClass1328.genum103_5 == GEnum103.Pressed)
		{
			this.bool_7 = true;
		}
		return false;
	}

	// Token: 0x0600231F RID: 8991 RVA: 0x000BCB44 File Offset: 0x000BAD44
	private bool method_29(object object_0, GEnum104 genum104_0, bool bool_8)
	{
		if (!this.bool_1)
		{
			return false;
		}
		if (GClass1595.bool_0 && (genum104_0 == GEnum104.Up || genum104_0 == GEnum104.Down))
		{
			return false;
		}
		switch (genum104_0)
		{
		case GEnum104.PageUp:
			this.method_34(-10, true, false);
			return true;
		case GEnum104.PageDown:
			this.method_34(10, true, false);
			return true;
		case GEnum104.End:
		case GEnum104.Home:
			break;
		case GEnum104.Left:
		case GEnum104.Right:
			if (bool_8)
			{
				if (GClass1595.bool_2)
				{
					this.method_33((genum104_0 != GEnum104.Left) ? 1 : -1);
				}
				else if (this.method_78())
				{
					this.method_85(this.int_8, true);
				}
				else
				{
					this.method_34((genum104_0 != GEnum104.Left) ? 1 : -1, false, true);
				}
			}
			return true;
		case GEnum104.Up:
			goto IL_D7;
		case GEnum104.Down:
			goto IL_127;
		default:
			if (genum104_0 == (GEnum104)342)
			{
				goto IL_D7;
			}
			if (genum104_0 == (GEnum104)343)
			{
				goto IL_127;
			}
			break;
		}
		if (!bool_8 || genum104_0 != GEnum104.Enter)
		{
			return false;
		}
		if (GClass1187.gclass582_0.method_10())
		{
			return true;
		}
		if (GClass1595.bool_2 && !GClass1595.bool_0)
		{
			this.method_32();
		}
		else if (this.method_78())
		{
			this.method_85(this.int_8, true);
		}
		else if (this.gdelegate74_2 != null)
		{
			this.gdelegate74_2(this, this.method_74());
		}
		return true;
		IL_D7:
		this.method_34(-1, true, false);
		return true;
		IL_127:
		this.method_34(1, true, false);
		return true;
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x0001BD0F File Offset: 0x00019F0F
	private void method_30(object object_0, List<GEnum104> list_3)
	{
		if (list_3[0] == (GEnum104)341)
		{
			this.method_29(null, GEnum104.Enter, true);
		}
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x000BCC84 File Offset: 0x000BAE84
	private void method_31()
	{
		if (!this.bool_6 && !this.bool_7)
		{
			bool flag = false;
			for (int i = this.int_9; i < this.int_10; i++)
			{
				GClass675 gclass = this.list_0[i];
				if (gclass.method_14() && gclass.method_15())
				{
					if (this.int_5 != i && gclass.method_26())
					{
						this.int_5 = i;
						if (GClass1187.gclass1187_0.method_1())
						{
							GClass1519.smethod_19(null, "menuclick", 1f, false);
						}
						gclass.method_27(GClass1607.smethod_1(gclass.gstruct88_13, 0.3f), 1000);
					}
					flag = true;
				}
			}
			if (!flag)
			{
				this.int_5 = -1;
			}
			return;
		}
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x000BCD44 File Offset: 0x000BAF44
	private void method_32()
	{
		int num = (this.method_72() == null) ? this.int_7 : this.int_6;
		if (num != -1)
		{
			if (this.list_0[num].gclass675_1 == null)
			{
				if (!(this.list_0[num] is GClass676))
				{
					return;
				}
			}
			while (!(this.list_0[num] is GClass676))
			{
				num--;
			}
			this.method_82();
			this.method_87(num, true);
		}
	}

	// Token: 0x06002323 RID: 8995 RVA: 0x000BCDBC File Offset: 0x000BAFBC
	private void method_33(int int_13)
	{
		int num = (this.method_72() == null) ? this.int_7 : this.int_6;
		if (num != -1)
		{
			if (this.list_0[num].gclass675_1 != null || this.list_0[num] is GClass676)
			{
				while (!(this.list_0[num] is GClass676))
				{
					num--;
				}
				this.method_82();
				int num2 = num;
				int num3 = Math.Sign(int_13);
				int num4 = 0;
				do
				{
					num2 = (this.list_0.Count + num2 + num3) % this.list_0.Count;
					GClass675 gclass = this.list_0[num2];
					if (!gclass.bool_4 && gclass is GClass676)
					{
						num4++;
					}
					if (num == num2)
					{
						break;
					}
				}
				while (num4 < Math.Abs(int_13));
				this.method_87(num2, true);
				return;
			}
		}
	}

	// Token: 0x06002324 RID: 8996 RVA: 0x000BCE98 File Offset: 0x000BB098
	private void method_34(int int_13, bool bool_8, bool bool_9)
	{
		if (int_13 == 0 || this.list_0.Count == 0)
		{
			return;
		}
		int num = this.method_79();
		if (num >= 0 && !this.method_71(num).method_14() && this.method_72() != null && this.method_72().method_20())
		{
			num = this.int_6;
		}
		if (num == -1)
		{
			return;
		}
		int num2 = num;
		int num3 = this.method_76() ? this.method_74().int_1 : -1;
		int num4 = Math.Sign(int_13);
		int num5 = 0;
		do
		{
			num2 = (this.list_0.Count + num2 + num4) % this.list_0.Count;
			GClass675 gclass = this.list_0[num2];
			if (!gclass.bool_4 && (bool_8 || (!(gclass is GClass676) && gclass.int_1 != num3)) && (!bool_8 || !gclass.method_16()))
			{
				num5++;
			}
			if (num == num2)
			{
				break;
			}
		}
		while (num5 < Math.Abs(int_13));
		if (bool_9)
		{
			this.method_85(num2, true);
			return;
		}
		this.method_35(num2);
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x000BCFA0 File Offset: 0x000BB1A0
	internal void method_35(int int_13)
	{
		this.method_82();
		GClass675 gclass = this.list_0[int_13];
		this.bool_5 = true;
		if (this.method_76() && gclass.int_1 == this.method_74().int_1)
		{
			this.method_87(int_13, true);
			return;
		}
		this.int_8 = int_13;
		GClass1519.smethod_19(null, "menuclick", 1f, false);
		this.method_84();
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x0001BD2A File Offset: 0x00019F2A
	internal int method_36(int int_13)
	{
		return this.list_0.FindIndex(int_13, (GClass675 gclass675_0) => gclass675_0.gclass1051_0 != null && !gclass675_0.method_16() && gclass675_0.gclass1051_0.bool_4);
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x0001BD57 File Offset: 0x00019F57
	internal static double smethod_0()
	{
		return (double)((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2() - 340f);
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x000BD014 File Offset: 0x000BB214
	internal void method_37()
	{
		foreach (GClass675 gclass in this.list_0)
		{
			if (gclass.gclass1051_0 != null && gclass.gclass1360_1 != null)
			{
				if (gclass.gclass1051_0.method_70() <= GEnum146.D && gclass.gclass1051_0.bool_13)
				{
					gclass.gclass1051_0.bool_13 = false;
				}
				gclass.method_12();
			}
		}
	}

	// Token: 0x06002329 RID: 9001 RVA: 0x0001BD76 File Offset: 0x00019F76
	internal void method_38(object sender, EventArgs e)
	{
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (this.list_0 != null)
			{
				this.method_37();
				GClass1507.smethod_10();
				this.method_39();
			}
		}, false);
	}

	// Token: 0x0600232A RID: 9002 RVA: 0x000BD0A0 File Offset: 0x000BB2A0
	internal void method_39()
	{
		int num = 0;
		GClass675 gclass = null;
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass675 gclass2 = this.list_0[i];
			GClass676 gclass3 = gclass2 as GClass676;
			if (gclass3 != null)
			{
				gclass = null;
				gclass3.bool_4 = (gclass3.method_33() == 0);
				gclass3.method_34(false);
			}
			else if (gclass2.bool_4)
			{
				gclass2.gclass675_0 = null;
				gclass2.int_1 = -1;
				gclass2.method_25((GEnum124)0);
			}
			else
			{
				if (gclass == null || gclass.gclass1051_0.string_11 != gclass2.gclass1051_0.string_11)
				{
					gclass = gclass2;
				}
				gclass2.gclass675_0 = gclass;
				if (gclass2.method_3())
				{
					num++;
					gclass2.bool_5 = true;
				}
				else
				{
					gclass2.gclass675_0.bool_5 = false;
					gclass2.bool_5 = false;
				}
				gclass2.int_1 = num;
				if (!gclass2.gclass1051_0.bool_13)
				{
					gclass2.gclass675_0.method_1(true);
				}
			}
		}
		this.method_40();
		this.method_41();
		this.method_84();
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x000BD1A8 File Offset: 0x000BB3A8
	internal void method_40()
	{
		this.int_2 = 0;
		this.int_3 = 0;
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass675 gclass = this.list_0[i];
			if (!(gclass is GClass676) && !gclass.bool_4)
			{
				this.method_51(gclass);
				if (!gclass.method_16())
				{
					this.int_2++;
					if (gclass.method_3())
					{
						this.int_3++;
					}
				}
			}
		}
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x000BD22C File Offset: 0x000BB42C
	private void method_41()
	{
		int num = 0;
		this.list_1.Clear();
		this.list_1.Capacity = this.list_0.Count;
		GClass675 gclass = null;
		double num2 = 0.0;
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass675 gclass2 = this.list_0[i];
			if (gclass2.method_14())
			{
				if (gclass2 is GClass676)
				{
					if (gclass != null && !(gclass is GClass676))
					{
						num2 += 10.0;
					}
				}
				else if (gclass2.gclass1051_0 != null && gclass != null && (gclass.method_20() || (!gclass.method_20() && gclass2.method_20())))
				{
					num2 += 10.0;
				}
				gclass = gclass2;
				num++;
			}
			this.list_1.Add(200.0 + num2 + (double)((num - 1) * 48));
		}
		if (num <= 0)
		{
			this.double_0 = -1.0;
			return;
		}
		double num3 = this.method_59() * this.double_0;
		this.double_0 = num2 + (double)((num - 1) * 48);
		this.method_60((this.double_0 <= 0.0) ? 0.0 : GClass1614.smethod_19(num3 / this.double_0, 0.0, 1.0));
	}

	// Token: 0x0600232D RID: 9005 RVA: 0x0001BD90 File Offset: 0x00019F90
	private static double smethod_1(double double_7)
	{
		return Math.Min(200.0, Math.Abs(double_7 / 480.0 - 0.5) * 75.0);
	}

	// Token: 0x0600232E RID: 9006 RVA: 0x000BD388 File Offset: 0x000BB588
	private double method_42(int int_13)
	{
		double num = 0.0;
		GClass675 gclass = this.list_0[int_13];
		if (gclass is GClass676)
		{
			num -= 50.0;
		}
		if (gclass.gclass1051_0 != null && gclass.method_20())
		{
			num -= 50.0;
		}
		if (int_13 == this.int_5)
		{
			num -= 45.0;
		}
		return num;
	}

	// Token: 0x0600232F RID: 9007 RVA: 0x0001BDC4 File Offset: 0x00019FC4
	private double method_43(int int_13)
	{
		return this.method_42(int_13) + GClass575.smethod_1(this.list_0[int_13].vector2d_0.Y + this.method_61() + this.method_68());
	}

	// Token: 0x06002330 RID: 9008 RVA: 0x000BD3F4 File Offset: 0x000BB5F4
	private double method_44(int int_13)
	{
		if (this.method_27())
		{
			if (this.int_5 < int_13)
			{
				return this.list_1[int_13] + 10.0;
			}
			if (this.int_5 > int_13)
			{
				return this.list_1[int_13] - 10.0;
			}
		}
		return this.list_1[int_13];
	}

	// Token: 0x06002331 RID: 9009 RVA: 0x0001BDF7 File Offset: 0x00019FF7
	private Vector2d method_45(int int_13)
	{
		return new Vector2d(this.method_43(int_13), this.method_44(int_13));
	}

	// Token: 0x06002332 RID: 9010 RVA: 0x0001BE0C File Offset: 0x0001A00C
	private static bool smethod_2(double double_7)
	{
		return double_7 < -20.0;
	}

	// Token: 0x06002333 RID: 9011 RVA: 0x0001BE1A File Offset: 0x0001A01A
	private static bool smethod_3(double double_7)
	{
		return double_7 > 640.0;
	}

	// Token: 0x06002334 RID: 9012 RVA: 0x000BD458 File Offset: 0x000BB658
	private void method_46(Vector2d vector2d_0)
	{
		this.method_48();
		int num = -1;
		Vector2d vector2d = GClass675.smethod_0();
		for (int i = this.int_9; i < this.int_10; i++)
		{
			GClass675 gclass = this.list_0[i];
			if (gclass.method_14())
			{
				num = i;
				vector2d = gclass.vector2d_0;
				IL_159:
				while (this.int_9 > 0)
				{
					GClass675 gclass2 = this.list_0[this.int_9 - 1];
					if (GClass575.smethod_2(this.method_44(this.int_9 - 1) + vector2d_0.Y))
					{
						break;
					}
					gclass2.method_9(true);
					this.int_9--;
					if (gclass2.method_14())
					{
						if (num >= 0)
						{
							double num2 = this.method_42(this.int_9);
							vector2d.Y += this.list_1[this.int_9] - this.list_1[num];
							vector2d.X = Math.Min(vector2d.X - this.method_42(num) + num2, num2 + vector2d_0.X + 200.0);
						}
						else
						{
							vector2d.X = this.method_43(this.int_9) + vector2d_0.X + 200.0;
							vector2d.Y = 0.0 - vector2d_0.Y;
						}
						num = this.int_9;
					}
					gclass2.vector2d_0 = vector2d;
				}
				num = -1;
				vector2d = GClass675.smethod_0();
				for (int j = this.int_10 - 1; j >= this.int_9; j--)
				{
					GClass675 gclass3 = this.list_0[j];
					if (gclass3.method_14())
					{
						num = j;
						vector2d = gclass3.vector2d_0;
						IL_2C7:
						while (this.int_10 < this.list_0.Count)
						{
							GClass675 gclass4 = this.list_0[this.int_10];
							if (GClass575.smethod_3(this.method_44(this.int_10) + vector2d_0.Y))
							{
								break;
							}
							gclass4.method_9(true);
							this.int_10++;
							if (gclass4.method_14())
							{
								if (num >= 0)
								{
									double num3 = this.method_42(this.int_10 - 1);
									vector2d.Y += this.list_1[this.int_10 - 1] - this.list_1[num];
									vector2d.X = Math.Min(vector2d.X - this.method_42(num) + num3, num3 + vector2d_0.X + 200.0);
								}
								else
								{
									vector2d.X = this.method_43(this.int_10 - 1) + vector2d_0.X + 200.0;
									vector2d.Y = 0.0 - vector2d_0.Y;
								}
								num = this.int_10 - 1;
							}
							gclass4.vector2d_0 = vector2d;
						}
						return;
					}
				}
				goto IL_2C7;
			}
		}
		goto IL_159;
	}

	// Token: 0x06002335 RID: 9013 RVA: 0x0001BE28 File Offset: 0x0001A028
	internal void method_47()
	{
		this.int_9 = 0;
		this.int_10 = this.list_0.Count;
	}

	// Token: 0x06002336 RID: 9014 RVA: 0x0001BE42 File Offset: 0x0001A042
	internal void method_48()
	{
		this.int_10 = Math.Min(this.int_10, this.list_0.Count);
		if (this.int_9 > this.int_10)
		{
			this.int_9 = this.int_10;
		}
	}

	// Token: 0x06002337 RID: 9015 RVA: 0x000BD744 File Offset: 0x000BB944
	private void method_49(int int_13, GClass675 gclass675_0, Vector2d vector2d_0)
	{
		Vector2d vector2d = this.method_45(int_13) + new Vector2d(vector2d_0.X, 0.0);
		Vector2d vector2d2;
		if (this.bool_4)
		{
			vector2d2 = vector2d;
		}
		else
		{
			vector2d2 = gclass675_0.vector2d_0;
			double num = vector2d.X - vector2d2.X;
			num *= Math.Pow(0.95, GClass1187.double_0);
			double num2 = vector2d.Y - vector2d2.Y;
			num2 *= Math.Pow(0.875, GClass1187.double_0);
			vector2d2.X = vector2d.X - num;
			vector2d2.Y = vector2d.Y - num2;
		}
		gclass675_0.vector2d_0 = vector2d2;
		bool flag = GClass575.smethod_2(vector2d2.Y + this.method_61());
		bool flag2 = GClass575.smethod_3(vector2d2.Y + this.method_61());
		if (!flag && !flag2)
		{
			gclass675_0.method_23(true);
			gclass675_0.method_9(false);
			gclass675_0.method_19(new Vector2d(0.0, vector2d_0.Y));
			gclass675_0.method_17(this.gclass1405_0);
			return;
		}
		if (GClass575.smethod_3(vector2d.Y + this.method_61()) && flag2)
		{
			for (int i = this.int_10 - 1; i >= int_13; i--)
			{
				this.list_0[i].vector2d_0 = this.method_45(i) + new Vector2d(vector2d_0.X, 0.0);
				this.list_0[i].method_6();
			}
			this.int_10 = Math.Min(int_13, this.int_10);
			return;
		}
		if (GClass575.smethod_2(vector2d.Y + this.method_61()) && flag)
		{
			for (int j = this.int_9; j <= int_13; j++)
			{
				this.list_0[j].vector2d_0 = this.method_45(j) + new Vector2d(vector2d_0.X, 0.0);
				this.list_0[j].method_6();
			}
			this.int_9 = Math.Max(int_13 + 1, this.int_9);
		}
	}

	// Token: 0x06002338 RID: 9016 RVA: 0x000BD964 File Offset: 0x000BBB64
	private void method_50()
	{
		Vector2d vector2d;
		vector2d..ctor(GClass575.smethod_0() + this.double_2, this.method_61());
		this.method_46(vector2d - new Vector2d(0.0, this.method_68()));
		GClass1360 gclass1360_ = this.gclass1405_0.gclass1360_1;
		this.gclass1405_0.method_14(false);
		bool flag = false;
		for (int i = this.int_9; i < this.int_10; i++)
		{
			GClass675 gclass = this.list_0[i];
			if (!gclass.method_14())
			{
				if (gclass.bool_0)
				{
					gclass.method_6();
				}
			}
			else
			{
				this.method_49(i, gclass, vector2d);
				if (!this.bool_6 && !this.bool_7 && gclass.method_15())
				{
					if (this.int_5 != i && gclass.method_26())
					{
						this.int_5 = i;
						if (GClass1187.gclass1187_0.method_1())
						{
							GClass1519.smethod_19(null, "menuclick", 1f, false);
						}
						gclass.method_27(GClass1607.smethod_1(gclass.gstruct88_13, 0.3f), 1000);
					}
					flag = true;
				}
			}
		}
		if (!flag && !this.bool_6 && !this.bool_7)
		{
			this.int_5 = -1;
		}
		if (gclass1360_ != null)
		{
			gclass1360_.SetHovered(false);
		}
		this.bool_4 = false;
	}

	// Token: 0x06002339 RID: 9017 RVA: 0x000BDABC File Offset: 0x000BBCBC
	private void method_51(GClass675 gclass675_0)
	{
		if ((gclass675_0.gclass675_1 != null && !gclass675_0.gclass675_1.method_20()) || gclass675_0.bool_4)
		{
			gclass675_0.method_25((GEnum124)0);
			return;
		}
		GClass675 gclass = this.method_74();
		bool flag = gclass != null && gclass.gclass1051_0 != null && gclass675_0.gclass1051_0 != null && gclass675_0.gclass1051_0.string_11 == gclass.gclass1051_0.string_11;
		if (gclass675_0 == gclass)
		{
			gclass675_0.method_25((GEnum124)4);
		}
		else if (flag)
		{
			gclass675_0.method_25((GEnum124)3);
		}
		else if (gclass675_0.bool_5)
		{
			gclass675_0.method_25((GEnum124)2);
		}
		else if (gclass675_0.method_3())
		{
			gclass675_0.method_25((GEnum124)1);
		}
		else
		{
			gclass675_0.method_25((GEnum124)0);
		}
		if (gclass675_0.method_20() && this.gdelegate74_3 != null)
		{
			this.gdelegate74_3(this, gclass675_0);
		}
	}

	// Token: 0x0600233A RID: 9018 RVA: 0x000BDB88 File Offset: 0x000BBD88
	internal void method_52(int int_13)
	{
		foreach (GClass675 gclass in this.list_0)
		{
			gclass.method_22(int_13);
		}
	}

	// Token: 0x0600233B RID: 9019 RVA: 0x000BDBDC File Offset: 0x000BBDDC
	private void method_53()
	{
		Vector2d vector2d_ = this.method_72().vector2d_0;
		int num = this.int_6 + 1;
		while (num < this.list_0.Count && !(this.list_0[num] is GClass676))
		{
			GClass675 gclass = this.list_0[num];
			if (!GClass575.smethod_3(vector2d_.Y + this.method_61()) && !GClass575.smethod_2(vector2d_.Y + this.method_61()))
			{
				gclass.method_23(false);
			}
			gclass.vector2d_0 = vector2d_;
			if (gclass.method_3() && gclass.method_14())
			{
				vector2d_.Y += 48.0;
			}
			num++;
		}
	}

	// Token: 0x0600233C RID: 9020 RVA: 0x000BDC90 File Offset: 0x000BBE90
	internal bool method_54()
	{
		if (this.list_0.Count < 2 || this.int_2 < 2 || GClass1187.smethod_15())
		{
			return false;
		}
		this.list_2.Clear();
		for (int i = this.method_36(0); i >= 0; i = this.method_36(i + 1))
		{
			this.list_2.Add(i);
		}
		if (this.list_2.Count <= 0)
		{
			return false;
		}
		if (GClass1507.smethod_4() != null)
		{
			LinkedList<GClass575.GStruct114> linkedList = this.linkedList_0;
			GClass575.GStruct114 value = default(GClass575.GStruct114);
			value.gclass1051_0 = GClass1507.smethod_4();
			GClass675 gclass = this.method_74();
			string string_;
			if (gclass == null)
			{
				string_ = null;
			}
			else
			{
				GClass675 gclass675_ = gclass.gclass675_1;
				string_ = ((gclass675_ != null) ? gclass675_.GetDisplayTitle() : null);
			}
			value.string_0 = string_;
			linkedList.AddLast(value);
		}
		if (this.linkedList_0.Count > 20)
		{
			this.linkedList_0.RemoveFirst();
		}
		this.float_1 = 0.0001f;
		this.bool_0 = true;
		if (this.gdelegate130_0 != null)
		{
			this.gdelegate130_0();
		}
		this.method_35(this.list_2[GClass1545.smethod_0(this.list_2.Count)]);
		return true;
	}

	// Token: 0x0600233D RID: 9021 RVA: 0x000BDDB4 File Offset: 0x000BBFB4
	private void method_55()
	{
		if (this.bool_0 && GClass1187.bool_4)
		{
			int num = this.int_4;
			this.int_4 = num + 1;
			if ((float)num > this.float_1)
			{
				if (this.int_2 <= 1)
				{
					this.method_56();
					return;
				}
				int num2 = this.method_79();
				num2 = this.method_36(num2 + 1);
				if (num2 < 0)
				{
					num2 = this.method_36(0);
				}
				if (num2 < 0)
				{
					this.method_56();
					return;
				}
				GClass1519.smethod_19(new int?((int)(Math.Min(50f, this.float_1 + 20f) / 50f * 100f)), "menuclick", 1f, false);
				this.int_4 = 0;
				this.float_1 *= 1.6f;
				if (this.float_1 > (float)GClass1545.smethod_1(20, 50))
				{
					this.method_56();
					this.float_1 = 0.0001f;
					return;
				}
				this.method_35(num2);
				return;
			}
		}
	}

	// Token: 0x0600233E RID: 9022 RVA: 0x000BDEA8 File Offset: 0x000BC0A8
	internal void method_56()
	{
		if (this.bool_0)
		{
			this.bool_0 = false;
			if (this.gdelegate130_1 != null)
			{
				this.gdelegate130_1();
			}
			GClass675 gclass = this.method_71(this.method_79());
			if (gclass != null && gclass.method_24() <= (GEnum124)1)
			{
				this.method_85(this.method_79(), true);
				return;
			}
			this.method_87(this.method_79(), true);
		}
	}

	// Token: 0x0600233F RID: 9023 RVA: 0x000BDF0C File Offset: 0x000BC10C
	internal void method_57()
	{
		if (this.linkedList_0.Count != 0 && !this.bool_0)
		{
			GClass575.GStruct114 value = this.linkedList_0.Last.Value;
			this.method_86(value.gclass1051_0, true, value.string_0, false);
			this.linkedList_0.RemoveLast();
		}
	}

	// Token: 0x06002340 RID: 9024 RVA: 0x000BDF60 File Offset: 0x000BC160
	private double method_58(int int_13, double double_7)
	{
		if (this.double_0 > 0.0 && int_13 >= 0)
		{
			return Math.Max(0.0, this.list_1[int_13] + double_7) / this.double_0;
		}
		return -1.0;
	}

	// Token: 0x06002341 RID: 9025 RVA: 0x0001BE7A File Offset: 0x0001A07A
	internal double method_59()
	{
		return this.double_1;
	}

	// Token: 0x06002342 RID: 9026 RVA: 0x0001BE82 File Offset: 0x0001A082
	private void method_60(double double_7)
	{
		this.double_1 = double_7;
	}

	// Token: 0x06002343 RID: 9027 RVA: 0x0001BE8B File Offset: 0x0001A08B
	internal double method_61()
	{
		return 0.0 - this.double_0 * this.method_59();
	}

	// Token: 0x06002344 RID: 9028 RVA: 0x000BDFB0 File Offset: 0x000BC1B0
	private bool method_62(object object_0, EventArgs eventArgs_0)
	{
		this.bool_5 = false;
		this.double_3 -= 0.4 * (1.0 + Math.Min(Math.Abs(this.double_3) / 2.0, 5.0));
		this.double_5 = 0.994;
		return true;
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x000BE018 File Offset: 0x000BC218
	private void method_63(double double_7, double double_8)
	{
		if (double_8 == 0.0)
		{
			this.double_3 = 0.0;
			this.method_60(double_7);
			return;
		}
		double num = (double_7 - this.method_59()) * this.double_0;
		this.double_5 = double_8;
		this.double_3 = (0.0 - num) * Math.Log(this.double_5);
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x000BE07C File Offset: 0x000BC27C
	internal void method_64(double double_7)
	{
		int int_ = (!this.bool_5 || this.int_8 < 0) ? this.int_7 : this.int_8;
		GClass675 gclass = this.method_71(int_);
		if (gclass != null && gclass.gclass675_1 != null && !gclass.gclass675_1.method_20())
		{
			int_ = this.int_6;
		}
		this.method_65(int_, -220.0, double_7);
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x000BE0E4 File Offset: 0x000BC2E4
	internal void method_65(int int_13, double double_7, double double_8)
	{
		double num = this.method_58(int_13, double_7);
		if (num >= 0.0)
		{
			this.method_63(num, double_8);
		}
	}

	// Token: 0x06002348 RID: 9032 RVA: 0x000BE110 File Offset: 0x000BC310
	public void method_66()
	{
		if (GClass1328.genum103_0 == GEnum103.Pressed)
		{
			if (this.bool_6 && GClass1187.double_8 > 0.0)
			{
				this.double_4 += GClass1187.double_8;
				double num = (double)((float)(this.int_12 - GClass1340.smethod_16().Y) * GClass1187.gclass1433_0.method_7()) / this.double_4;
				this.double_6 = num * this.double_4;
				double num2 = Math.Pow((Math.Sign(num) == -Math.Sign(this.double_3) || Math.Abs(num) > Math.Abs(this.double_3)) ? 0.9 : 0.95, this.double_4);
				if (num != 0.0)
				{
					this.double_4 = 0.0;
					this.double_3 = this.double_3 * num2 + (1.0 - num2) * num;
					this.double_5 = ((this.double_3 == 0.0) ? 0.5 : Math.Max(0.5, 0.9959999918937683 - 0.002 / Math.Abs(this.double_3)));
				}
				if (this.method_27() && (double)(GClass1340.smethod_20().X / GClass1187.gclass1433_0.method_2()) < GClass575.smethod_0() - 200.0 && this.gdelegate74_4 != null)
				{
					this.gdelegate74_4(this, this.method_71(this.int_5));
				}
			}
			if (GClass1328.genum103_1 == GEnum103.Released && (this.bool_2 || this.method_27()))
			{
				this.double_6 = 0.0;
				this.bool_6 = true;
				this.double_4 = 0.0;
			}
		}
		else
		{
			this.bool_6 = false;
		}
		this.int_12 = GClass1340.smethod_16().Y;
		if (GClass1328.genum103_5 != GEnum103.Pressed)
		{
			this.bool_7 = false;
		}
		if ((GClass1340.smethod_18().X < 200f && !this.bool_6) || this.bool_5)
		{
			this.method_64(0.992);
			return;
		}
		if ((GClass1328.genum103_0 == GEnum103.Pressed || GClass1328.genum103_5 == GEnum103.Pressed) && !this.bool_3 && GStruct84.DistanceSquared(GClass1340.gstruct84_0, GClass1340.smethod_20()) > 6400f)
		{
			this.bool_3 = true;
		}
		if (GClass1328.genum103_0 != GEnum103.Pressed && this.bool_7)
		{
			float num3 = GClass1614.smethod_18((GClass1328.gstruct84_0.Y - 70f * GClass1187.gclass1433_0.method_2()) / ((float)GClass1187.gclass1433_0.int_1 - 150f * GClass1187.gclass1433_0.method_2()), 0f, 1f);
			this.method_63((double)num3, 0.992);
		}
	}

	// Token: 0x06002349 RID: 9033 RVA: 0x000BE3DC File Offset: 0x000BC5DC
	private void method_67()
	{
		if (!this.bool_6)
		{
			double num = this.double_3;
			this.double_3 *= Math.Pow(this.double_5, GClass1187.double_8);
			this.double_6 = ((num != this.double_3) ? ((this.double_3 - num) / Math.Log(this.double_5)) : num);
			if (Math.Abs(this.double_3) < 0.01)
			{
				this.double_3 = 0.0;
				this.double_5 = 0.9959999918937683;
			}
		}
		if (this.double_0 > 0.0)
		{
			this.method_60(GClass1614.smethod_19(this.double_6 / this.double_0 + this.method_59(), 0.0, 1.0));
		}
	}

	// Token: 0x0600234A RID: 9034 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
	private double method_68()
	{
		return (0.0 - this.double_3) / Math.Log(this.double_5);
	}

	// Token: 0x0600234B RID: 9035 RVA: 0x000BE4B4 File Offset: 0x000BC6B4
	internal int method_69(int int_13, int int_14, bool bool_8)
	{
		do
		{
			int_13 += int_14;
		}
		while (int_13 >= 0 && int_13 < this.list_0.Count && ((this.list_0[int_13].bool_4 && !bool_8) || this.list_0[int_13] is GClass676));
		return int_13;
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x0001BEC2 File Offset: 0x0001A0C2
	internal int method_70()
	{
		return this.int_7;
	}

	// Token: 0x0600234D RID: 9037 RVA: 0x0001BECA File Offset: 0x0001A0CA
	private GClass675 method_71(int int_13)
	{
		if (int_13 < 0)
		{
			return null;
		}
		return this.list_0[int_13];
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x0001BEDE File Offset: 0x0001A0DE
	internal GClass676 method_72()
	{
		return this.method_71(this.int_6) as GClass676;
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x0001BEF1 File Offset: 0x0001A0F1
	internal GClass1051 method_73()
	{
		if (!this.method_76())
		{
			return null;
		}
		return this.method_74().gclass1051_0;
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x0001BF08 File Offset: 0x0001A108
	internal GClass675 method_74()
	{
		if (!this.method_76())
		{
			return null;
		}
		return this.method_71(this.int_7);
	}

	// Token: 0x06002351 RID: 9041 RVA: 0x0001BF20 File Offset: 0x0001A120
	private void method_75(GClass675 gclass675_0)
	{
		this.int_7 = this.list_0.IndexOf(gclass675_0);
	}

	// Token: 0x06002352 RID: 9042 RVA: 0x0001BF34 File Offset: 0x0001A134
	internal bool method_76()
	{
		return this.int_7 >= 0;
	}

	// Token: 0x06002353 RID: 9043 RVA: 0x0001BF42 File Offset: 0x0001A142
	internal bool method_77()
	{
		return this.method_76() && this.method_71(this.int_7).gclass1051_0 != null;
	}

	// Token: 0x06002354 RID: 9044 RVA: 0x0001BF62 File Offset: 0x0001A162
	private bool method_78()
	{
		return this.int_8 >= 0;
	}

	// Token: 0x06002355 RID: 9045 RVA: 0x0001BF70 File Offset: 0x0001A170
	internal int method_79()
	{
		if (this.int_8 < 0)
		{
			return this.int_7;
		}
		return this.int_8;
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x000BE504 File Offset: 0x000BC704
	private void method_80(object object_0, List<GClass1051> list_3)
	{
		GClass575.GClass670 gclass = new GClass575.GClass670();
		gclass.list_0 = list_3;
		List<GClass675> ienumerable_ = this.list_0.FindAll(new Predicate<GClass675>(gclass.method_0));
		this.method_89(ienumerable_);
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x0001BF88 File Offset: 0x0001A188
	internal void method_81()
	{
		this.int_5 = -1;
		this.method_82();
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x0001BF97 File Offset: 0x0001A197
	internal void method_82()
	{
		if (this.int_8 >= 0)
		{
			GClass675 gclass = this.list_0[this.int_8];
			gclass.method_28(gclass.method_4(), 50);
		}
		this.int_8 = -1;
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x0001BFC7 File Offset: 0x0001A1C7
	internal void method_83()
	{
		this.method_81();
		this.int_7 = -1;
		this.int_6 = -1;
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x0001BFDD File Offset: 0x0001A1DD
	private void method_84()
	{
		if (this.method_78())
		{
			GClass675 gclass = this.list_0[this.int_8];
			gclass.method_28(GClass1607.smethod_0(gclass.method_4(), 0.4f), 50);
		}
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x000BE540 File Offset: 0x000BC740
	internal void method_85(int int_13, bool bool_8)
	{
		if (int_13 != -1 && !(this.list_0[int_13] is GClass676) && !this.list_0[int_13].bool_4)
		{
			double num = GClass1187.gclass1279_0.method_2();
			while (int_13 > 0 && !this.list_0[int_13].method_3())
			{
				int_13--;
			}
			double num2 = double.PositiveInfinity;
			for (int i = int_13; i < this.list_0.Count; i = this.method_69(i, 1, false))
			{
				if (this.list_0[i].int_1 != this.list_0[int_13].int_1)
				{
					break;
				}
				GClass675 gclass = this.list_0[i];
				if (gclass.gclass1051_0 != null && gclass.gclass1051_0.method_37() == GClass567.smethod_0())
				{
					double num3 = Math.Abs(gclass.gclass1051_0.method_36() - num);
					if (num3 < num2)
					{
						num2 = num3;
						int_13 = i;
					}
				}
			}
		}
		this.method_87(int_13, bool_8);
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x000BE648 File Offset: 0x000BC848
	internal void method_86(GClass1051 gclass1051_0, bool bool_8, string string_0, bool bool_9)
	{
		GClass575.GClass671 gclass = new GClass575.GClass671();
		gclass.gclass1051_0 = gclass1051_0;
		gclass.string_0 = string_0;
		int num = this.list_0.FindIndex(new Predicate<GClass675>(gclass.method_0));
		if (gclass.string_0 != null && num == -1)
		{
			this.method_86(gclass.gclass1051_0, bool_8, null, bool_9);
			return;
		}
		if (bool_9)
		{
			this.method_85(num, bool_8);
			return;
		}
		this.method_87(num, bool_8);
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x000BE6B4 File Offset: 0x000BC8B4
	internal void method_87(int int_13, bool bool_8)
	{
		this.int_5 = int_13;
		bool flag = false;
		bool flag2 = true;
		if (int_13 >= 0)
		{
			GClass675 gclass = this.list_0[int_13];
			bool flag3 = gclass is GClass676;
			GClass675 gclass2 = this.method_74();
			if (!flag3)
			{
				this.method_82();
				this.int_7 = int_13;
				if (gclass.gclass675_1 != null && !gclass.gclass675_1.method_20() && bool_8)
				{
					int_13 = this.list_0.IndexOf(gclass.gclass675_1);
				}
				else if (gclass.method_24() == (GEnum124)3)
				{
					flag2 = false;
					if (gclass2 != null)
					{
						this.method_51(gclass2);
					}
					this.method_51(gclass);
				}
				if (this.gdelegate75_0 != null)
				{
					this.gdelegate75_0(this, this.method_74().gclass1051_0);
				}
			}
			gclass = this.list_0[int_13];
			if (gclass is GClass676)
			{
				if (this.int_6 != int_13 && this.method_72() != null)
				{
					this.method_72().method_21(false);
				}
				this.int_6 = int_13;
				this.method_72().method_21(!this.method_72().method_20());
				flag = this.method_72().method_20();
				if (flag3 && gclass2 != null && gclass2.gclass1051_0 != null)
				{
					for (int i = int_13 + 1; i < this.list_0.Count; i++)
					{
						GClass675 gclass3 = this.list_0[i];
						if (gclass3.gclass675_1 != gclass)
						{
							break;
						}
						if (gclass3.gclass1051_0 == gclass2.gclass1051_0)
						{
							this.int_7 = i;
							break;
						}
					}
				}
				if (this.gdelegate74_0 != null)
				{
					this.gdelegate74_0(this, this.method_72());
				}
			}
		}
		else
		{
			this.int_7 = int_13;
			if (this.gdelegate75_0 != null)
			{
				this.gdelegate75_0(this, null);
			}
		}
		if (flag2)
		{
			this.method_40();
			this.method_41();
		}
		this.method_84();
		if (flag)
		{
			this.method_53();
		}
		this.method_64(0.99);
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x0001C00F File Offset: 0x0001A20F
	internal void method_88(int int_13)
	{
		this.method_92(int_13);
		this.method_93();
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x000BE898 File Offset: 0x000BCA98
	internal void method_89(IEnumerable<GClass675> ienumerable_0)
	{
		foreach (GClass675 gclass675_ in ienumerable_0)
		{
			this.method_90(gclass675_);
		}
		this.method_93();
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x0001C01E File Offset: 0x0001A21E
	private void method_90(GClass675 gclass675_0)
	{
		this.method_92(this.list_0.IndexOf(gclass675_0));
	}

	// Token: 0x06002361 RID: 9057 RVA: 0x000BE8E8 File Offset: 0x000BCAE8
	private int method_91(int int_13, bool bool_8)
	{
		int num = this.method_69(int_13, 1, bool_8);
		if (num < this.list_0.Count && this.method_71(num).gclass1051_0.string_11 == this.method_71(int_13).gclass1051_0.string_11)
		{
			return num;
		}
		int num2 = this.method_69(int_13, -1, bool_8);
		if (num2 >= 0)
		{
			return num2;
		}
		if (num < this.list_0.Count)
		{
			return num;
		}
		if (bool_8)
		{
			return -1;
		}
		return this.method_91(int_13, true);
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x000BE968 File Offset: 0x000BCB68
	private void method_92(int int_13)
	{
		if (int_13 >= 0 && this.list_0.Count != 0)
		{
			if (this.method_71(int_13).method_14())
			{
				this.int_2--;
			}
			if (this.int_7 == int_13)
			{
				this.int_7 = this.method_91(int_13, false);
			}
			GClass675 gclass = this.list_0[int_13];
			if (gclass.gclass675_1 != null)
			{
				(gclass.gclass675_1 as GClass676).list_2.Remove(gclass);
			}
			this.list_0.RemoveAt(int_13);
			if (this.int_6 > int_13)
			{
				this.int_6--;
			}
			else if (this.int_6 == int_13 && gclass is GClass676)
			{
				this.int_6 = -1;
			}
			if (this.int_7 > int_13)
			{
				this.int_7--;
			}
		}
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x000BEA40 File Offset: 0x000BCC40
	private void method_93()
	{
		if (this.method_76())
		{
			this.method_81();
			if (this.method_73() != null && GClass1507.smethod_4() != null && this.method_73().string_11 != GClass1507.smethod_4().string_11)
			{
				this.method_85(this.int_7, false);
			}
			else
			{
				this.method_87(this.int_7, false);
			}
		}
		else
		{
			this.method_83();
		}
		this.method_39();
	}

	// Token: 0x06002364 RID: 9060 RVA: 0x000BEAB0 File Offset: 0x000BCCB0
	internal void method_94(int int_13)
	{
		int num = this.list_0[int_13].int_1;
		if (num >= 0)
		{
			int num2 = int_13;
			while (--num2 >= 0)
			{
				if (this.list_0[num2].int_1 != num)
				{
					break;
				}
			}
			num2++;
			int num3 = int_13;
			while (++num3 < this.list_0.Count)
			{
				if (this.list_0[num3].int_1 != num)
				{
					break;
				}
			}
			GClass675 gclass675_ = this.method_74();
			if (this.method_95(this.list_0, num2, num3))
			{
				this.method_75(gclass675_);
				this.method_1();
			}
		}
	}

	// Token: 0x06002365 RID: 9061 RVA: 0x000BEB4C File Offset: 0x000BCD4C
	internal bool method_95(List<GClass675> list_3, int int_13, int int_14)
	{
		for (int i = int_13 + 1; i < int_14; i++)
		{
			if (this.icomparer_0.Compare(list_3[i - 1], list_3[i]) > 0)
			{
				list_3.Sort(int_13, int_14 - int_13, this.icomparer_0);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002366 RID: 9062 RVA: 0x000BEB98 File Offset: 0x000BCD98
	internal void method_96()
	{
		GClass575.GClass673 gclass = new GClass575.GClass673();
		gclass.gclass575_0 = this;
		this.int_1++;
		gclass.int_0 = this.int_1;
		this.gclass364_0.Method36622(new Action(gclass.method_0), (GEnum59)2);
	}

	// Token: 0x06002367 RID: 9063 RVA: 0x000BEBEC File Offset: 0x000BCDEC
	internal void method_97(List<GClass675> list_3)
	{
		for (int i = 0; i < list_3.Count; i++)
		{
			int num = i;
			while (num < list_3.Count && !(list_3[num] is GClass676))
			{
				num++;
			}
			int num2 = num - i;
			if (num2 != 0)
			{
				this.method_95(list_3, i, num);
				i += num2;
			}
		}
	}

	// Token: 0x04001848 RID: 6216
	private IComparer<GClass675> icomparer_0;

	// Token: 0x04001849 RID: 6217
	internal GClass1494<GEnum123> gclass1494_0;

	// Token: 0x0400184A RID: 6218
	internal GClass1494<GEnum125> gclass1494_1;

	// Token: 0x0400184B RID: 6219
	internal readonly GClass1405 gclass1405_0;

	// Token: 0x0400184C RID: 6220
	private float float_0 = 0.6f;

	// Token: 0x0400184D RID: 6221
	private volatile int int_0;

	// Token: 0x0400184E RID: 6222
	private volatile int int_1;

	// Token: 0x0400184F RID: 6223
	internal List<GClass675> list_0 = new List<GClass675>();

	// Token: 0x04001850 RID: 6224
	internal int int_2;

	// Token: 0x04001851 RID: 6225
	internal int int_3;

	// Token: 0x04001852 RID: 6226
	private List<double> list_1 = new List<double>();

	// Token: 0x04001853 RID: 6227
	private double double_0 = -1.0;

	// Token: 0x04001854 RID: 6228
	internal bool bool_0;

	// Token: 0x04001855 RID: 6229
	private int int_4;

	// Token: 0x04001856 RID: 6230
	private float float_1 = 0.0001f;

	// Token: 0x04001857 RID: 6231
	private List<int> list_2 = new List<int>();

	// Token: 0x04001858 RID: 6232
	private LinkedList<GClass575.GStruct114> linkedList_0 = new LinkedList<GClass575.GStruct114>();

	// Token: 0x04001859 RID: 6233
	internal bool bool_1 = true;

	// Token: 0x0400185A RID: 6234
	internal bool bool_2;

	// Token: 0x0400185B RID: 6235
	private bool bool_3;

	// Token: 0x0400185C RID: 6236
	internal bool bool_4;

	// Token: 0x0400185D RID: 6237
	private int int_5 = -1;

	// Token: 0x0400185E RID: 6238
	private int int_6 = -1;

	// Token: 0x0400185F RID: 6239
	private int int_7 = -1;

	// Token: 0x04001860 RID: 6240
	private bool bool_5;

	// Token: 0x04001861 RID: 6241
	private int int_8 = -1;

	// Token: 0x04001862 RID: 6242
	private double double_1;

	// Token: 0x04001863 RID: 6243
	internal double double_2;

	// Token: 0x04001864 RID: 6244
	private int int_9;

	// Token: 0x04001865 RID: 6245
	private int int_10;

	// Token: 0x04001866 RID: 6246
	private bool bool_6;

	// Token: 0x04001867 RID: 6247
	private bool bool_7;

	// Token: 0x04001868 RID: 6248
	private int int_11 = -1;

	// Token: 0x04001869 RID: 6249
	private int int_12;

	// Token: 0x0400186A RID: 6250
	private double double_3;

	// Token: 0x0400186B RID: 6251
	private GClass575.GDelegate75 gdelegate75_0;

	// Token: 0x0400186C RID: 6252
	private GClass575.GDelegate74 gdelegate74_0;

	// Token: 0x0400186D RID: 6253
	private GClass575.GDelegate74 gdelegate74_1;

	// Token: 0x0400186E RID: 6254
	private GClass575.GDelegate74 gdelegate74_2;

	// Token: 0x0400186F RID: 6255
	private GClass575.GDelegate74 gdelegate74_3;

	// Token: 0x04001870 RID: 6256
	private GClass575.GDelegate74 gdelegate74_4;

	// Token: 0x04001871 RID: 6257
	private GDelegate130 gdelegate130_0;

	// Token: 0x04001872 RID: 6258
	private GDelegate130 gdelegate130_1;

	// Token: 0x04001873 RID: 6259
	private GClass364 gclass364_0;

	// Token: 0x04001874 RID: 6260
	private double double_4;

	// Token: 0x04001875 RID: 6261
	private double double_5 = 0.9959999918937683;

	// Token: 0x04001876 RID: 6262
	private double double_6;

	// Token: 0x02000481 RID: 1153
	// (Invoke) Token: 0x0600236D RID: 9069
	public delegate void GDelegate74(object object_0, GClass675 gclass675_0);

	// Token: 0x02000482 RID: 1154
	// (Invoke) Token: 0x06002371 RID: 9073
	public delegate void GDelegate75(object object_0, GClass1051 gclass1051_0);

	// Token: 0x02000483 RID: 1155
	[Serializable]
	public sealed class GClass662
	{
		// Token: 0x06002374 RID: 9076 RVA: 0x0001C04D File Offset: 0x0001A24D
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.bool_19;
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x0001C055 File Offset: 0x0001A255
		internal bool method_1(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_70() == GEnum146.XH;
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x0001C060 File Offset: 0x0001A260
		internal bool method_2(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_70() >= GEnum146.F;
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x0001C06E File Offset: 0x0001A26E
		internal string method_3(GClass1051 gclass1051_0)
		{
			return gclass1051_0.string_12;
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x0001C076 File Offset: 0x0001A276
		internal bool method_4(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_32(true) < 1.0;
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x0001C08A File Offset: 0x0001A28A
		internal bool method_5(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_32(true) >= 11.0;
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x0001C0A1 File Offset: 0x0001A2A1
		internal bool method_6(GClass1051 gclass1051_0)
		{
			return gclass1051_0.int_17 < 600000 && gclass1051_0.int_17 >= 300000;
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x0001C0C2 File Offset: 0x0001A2C2
		internal bool method_7(GClass1051 gclass1051_0)
		{
			return gclass1051_0.int_17 >= 600000;
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x0001C0D4 File Offset: 0x0001A2D4
		internal bool method_8(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_83() > 300.0;
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x0001C0E7 File Offset: 0x0001A2E7
		internal DateTime method_9(GClass1051 gclass1051_0)
		{
			return gclass1051_0.dateTime_0;
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x0001C0EF File Offset: 0x0001A2EF
		internal bool method_10(GClass1051 gclass1051_0)
		{
			return gclass1051_0.genum215_0 == (GEnum215)4 || gclass1051_0.genum215_0 == (GEnum215)5;
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x0001C105 File Offset: 0x0001A305
		internal bool method_11(GClass1051 gclass1051_0)
		{
			return gclass1051_0.genum215_0 == (GEnum215)6;
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x0001C110 File Offset: 0x0001A310
		internal bool method_12(GClass1051 gclass1051_0)
		{
			return gclass1051_0.genum215_0 == (GEnum215)2;
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x0001C11B File Offset: 0x0001A31B
		internal bool method_13(GClass1051 gclass1051_0)
		{
			return gclass1051_0.genum215_0 == (GEnum215)1;
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x0001C126 File Offset: 0x0001A326
		internal bool method_14(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_2() == GEnum149.Osu || gclass1051_0.method_2() == GEnum149.OsuMania;
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x0001C13B File Offset: 0x0001A33B
		internal bool method_15(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_2() == GEnum149.CatchTheBeat;
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x0001C146 File Offset: 0x0001A346
		internal bool method_16(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_2() == GEnum149.OsuMania;
		}

		// Token: 0x04001877 RID: 6263
		public static readonly GClass575.GClass662 beatmapTreeCallbacks = new GClass575.GClass662();

		// Token: 0x04001878 RID: 6264
		public static Predicate<GClass1051> predicate;

		// Token: 0x04001879 RID: 6265
		public static Predicate<GClass675> predicate2;

		// Token: 0x0400187A RID: 6266
		public static Predicate<GClass1051> predicate3;

		// Token: 0x0400187B RID: 6267
		public static GClass575.GDelegate76 beatmapStringSelector;

		// Token: 0x0400187C RID: 6268
		public static Predicate<GClass1051> predicate4;

		// Token: 0x0400187D RID: 6269
		public static Predicate<GClass1051> predicate5;

		// Token: 0x0400187E RID: 6270
		public static Predicate<GClass1051> predicate6;

		// Token: 0x0400187F RID: 6271
		public static Predicate<GClass1051> predicate7;

		// Token: 0x04001880 RID: 6272
		public static GClass575.GDelegate76 beatmapStringSelector2;

		// Token: 0x04001881 RID: 6273
		public static GClass575.GDelegate76 beatmapStringSelector3;

		// Token: 0x04001882 RID: 6274
		public static Predicate<GClass1051> predicate8;

		// Token: 0x04001883 RID: 6275
		public static Predicate<GClass1051> predicate9;

		// Token: 0x04001884 RID: 6276
		public static Predicate<GClass1051> predicate10;

		// Token: 0x04001885 RID: 6277
		public static Predicate<GClass1051> predicate11;

		// Token: 0x04001886 RID: 6278
		public static Predicate<GClass1051> predicate12;

		// Token: 0x04001887 RID: 6279
		public static Predicate<GClass1051> predicate13;

		// Token: 0x04001888 RID: 6280
		public static GClass575.GDelegate77 beatmapDateSelector;

		// Token: 0x04001889 RID: 6281
		public static GClass575.GDelegate77 beatmapDateSelector2;

		// Token: 0x0400188A RID: 6282
		public static Predicate<GClass1051> predicate14;

		// Token: 0x0400188B RID: 6283
		public static Predicate<GClass1051> predicate15;

		// Token: 0x0400188C RID: 6284
		public static Predicate<GClass1051> predicate16;

		// Token: 0x0400188D RID: 6285
		public static Predicate<GClass1051> predicate17;

		// Token: 0x0400188E RID: 6286
		public static Predicate<GClass1051> predicate18;

		// Token: 0x0400188F RID: 6287
		public static Predicate<GClass1051> predicate19;

		// Token: 0x04001890 RID: 6288
		public static Predicate<GClass1051> predicate20;

		// Token: 0x04001891 RID: 6289
		public static Predicate<GClass1051> predicate21;

		// Token: 0x04001892 RID: 6290
		public static Predicate<GClass1051> predicate22;

		// Token: 0x04001893 RID: 6291
		public static Predicate<GClass1051> predicate23;

		// Token: 0x04001894 RID: 6292
		public static Predicate<GClass1051> predicate24;
	}

	// Token: 0x02000484 RID: 1156
	public sealed class GClass663
	{
		// Token: 0x06002387 RID: 9095 RVA: 0x0001C15D File Offset: 0x0001A35D
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.int_17 < this.int_0 * 60000 && gclass1051_0.int_17 >= (this.int_0 - 1) * 60000;
		}

		// Token: 0x04001895 RID: 6293
		public int int_0;
	}

	// Token: 0x02000485 RID: 1157
	public sealed class GClass664
	{
		// Token: 0x06002389 RID: 9097 RVA: 0x0001C18E File Offset: 0x0001A38E
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_32(true) >= this.double_0 && gclass1051_0.method_32(true) < this.double_0 + 1.0;
		}

		// Token: 0x04001896 RID: 6294
		public double double_0;
	}

	// Token: 0x02000486 RID: 1158
	public sealed class GClass665
	{
		// Token: 0x0600238B RID: 9099 RVA: 0x000BF018 File Offset: 0x000BD218
		internal void Apply()
		{
			try
			{
				if (this.list_0 != null)
				{
					this.gclass667_0.gclass575_0.method_56();
					this.gclass667_0.gclass575_0.method_83();
					this.gclass667_0.gclass575_0.method_0(this.gclass667_0.gclass575_0.list_0);
					this.gclass667_0.gclass575_0.list_0 = this.list_0;
					this.gclass667_0.gclass575_0.gclass1494_0.SetValue(this.gclass667_0.genum123_0);
					this.gclass667_0.gclass575_0.method_1();
				}
				if (this.gclass667_0.gdelegate130_0 != null)
				{
					this.gclass667_0.gdelegate130_0();
				}
			}
			finally
			{
				this.gclass667_0.gclass575_0.int_0 = this.gclass667_0.gclass575_0.int_0 + 1;
			}
		}

		// Token: 0x04001897 RID: 6295
		public List<GClass675> list_0;

		// Token: 0x04001898 RID: 6296
		public GClass575.GClass667 gclass667_0;
	}

	// Token: 0x02000487 RID: 1159
	public sealed class GClass666
	{
		// Token: 0x04001899 RID: 6297
		public GEnum146 genum146_0;
	}

	// Token: 0x02000488 RID: 1160
	public sealed class GClass667
	{
		// Token: 0x0600238E RID: 9102 RVA: 0x000BF10C File Offset: 0x000BD30C
		internal void method_0()
		{
			GClass575.GClass665 gclass = new GClass575.GClass665();
			gclass.gclass667_0 = this;
			while (this.int_0 - this.gclass575_0.int_0 > 1)
			{
				Thread.Sleep(1);
			}
			for (int i = 0; i < 3; i++)
			{
				try
				{
					List<GClass675> list = new List<GClass675>(GClass1507.list_0.Count * 2);
					this.gclass575_0.method_22(list, this.genum123_0, this.bool_0);
					this.gclass575_0.method_97(list);
					gclass.list_0 = list;
					break;
				}
				catch (Exception exception_)
				{
					GClass1479.smethod_3(exception_, "grouping the song list", GEnum206.Runtime);
					Thread.Sleep(50);
				}
			}
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.Apply), false);
		}

		// Token: 0x0400189A RID: 6298
		public int int_0;

		// Token: 0x0400189B RID: 6299
		public GClass575 gclass575_0;

		// Token: 0x0400189C RID: 6300
		public GEnum123 genum123_0;

		// Token: 0x0400189D RID: 6301
		public bool bool_0;

		// Token: 0x0400189E RID: 6302
		public GDelegate130 gdelegate130_0;
	}

	// Token: 0x02000489 RID: 1161
	public sealed class GClass668
	{
		// Token: 0x06002390 RID: 9104 RVA: 0x0001C1BA File Offset: 0x0001A3BA
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return GClass1005.smethod_2(gclass1051_0) == this.int_0;
		}

		// Token: 0x0400189F RID: 6303
		public int int_0;
	}

	// Token: 0x0200048A RID: 1162
	public sealed class GClass669
	{
		// Token: 0x06002392 RID: 9106 RVA: 0x0001C1CA File Offset: 0x0001A3CA
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_83() < (double)(this.int_0 * 60) && gclass1051_0.method_83() >= (double)((this.int_0 - 1) * 60);
		}

		// Token: 0x040018A0 RID: 6304
		public int int_0;
	}

	// Token: 0x0200048B RID: 1163
	// (Invoke) Token: 0x06002395 RID: 9109
	public delegate string GDelegate76(GClass1051 gclass1051_0);

	// Token: 0x0200048C RID: 1164
	// (Invoke) Token: 0x06002399 RID: 9113
	public delegate DateTime GDelegate77(GClass1051 gclass1051_0);

	// Token: 0x0200048D RID: 1165
	public struct GStruct114
	{
		// Token: 0x040018A1 RID: 6305
		public GClass1051 gclass1051_0;

		// Token: 0x040018A2 RID: 6306
		public string string_0;
	}

	// Token: 0x0200048E RID: 1166
	public sealed class GClass670
	{
		// Token: 0x0600239C RID: 9116 RVA: 0x0001C1F7 File Offset: 0x0001A3F7
		internal bool method_0(GClass675 gclass675_0)
		{
			return gclass675_0.gclass1051_0 != null && this.list_0.Contains(gclass675_0.gclass1051_0);
		}

		// Token: 0x040018A3 RID: 6307
		public List<GClass1051> list_0;
	}

	// Token: 0x0200048F RID: 1167
	public sealed class GClass671
	{
		// Token: 0x0600239E RID: 9118 RVA: 0x0001C214 File Offset: 0x0001A414
		internal bool method_0(GClass675 gclass675_0)
		{
			return gclass675_0.gclass1051_0 == this.gclass1051_0 && (this.string_0 == null || (gclass675_0.gclass675_1 != null && gclass675_0.gclass675_1.GetDisplayTitle() == this.string_0));
		}

		// Token: 0x040018A4 RID: 6308
		public GClass1051 gclass1051_0;

		// Token: 0x040018A5 RID: 6309
		public string string_0;
	}

	// Token: 0x02000490 RID: 1168
	public sealed class GClass672
	{
		// Token: 0x040018A6 RID: 6310
		public List<GClass675> list_0;

		// Token: 0x040018A7 RID: 6311
		public GClass575.GClass673 gclass673_0;
	}

	// Token: 0x02000491 RID: 1169
	public sealed class GClass673
	{
		// Token: 0x060023A1 RID: 9121 RVA: 0x000BF1D0 File Offset: 0x000BD3D0
		internal void method_0()
		{
			GClass575.GClass672 CS_0024_003C_003E8__locals13 = new GClass575.GClass672();
			CS_0024_003C_003E8__locals13.gclass673_0 = this;
			while (this.int_0 - this.gclass575_0.int_0 > 1)
			{
				Thread.Sleep(1);
			}
			try
			{
				CS_0024_003C_003E8__locals13.list_0 = new List<GClass675>(GClass1507.list_0.Count * 2);
				CS_0024_003C_003E8__locals13.list_0.AddRange(this.gclass575_0.list_0);
				this.gclass575_0.method_97(CS_0024_003C_003E8__locals13.list_0);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "sorting the song list", GEnum206.Runtime);
				GClass1187.gclass621_0.Schedule(delegate()
				{
					this.gclass575_0.int_0 = this.gclass575_0.int_0 + 1;
				}, false);
				return;
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				try
				{
					CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.method_56();
					GClass675 gclass675_ = CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.method_74();
					CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.list_0 = CS_0024_003C_003E8__locals13.list_0;
					CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.method_75(gclass675_);
					CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.method_1();
					CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.method_64(0.0);
				}
				finally
				{
					CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.int_0 = CS_0024_003C_003E8__locals13.gclass673_0.gclass575_0.int_0 + 1;
				}
			}, false);
		}

		// Token: 0x040018A8 RID: 6312
		public int int_0;

		// Token: 0x040018A9 RID: 6313
		public GClass575 gclass575_0;
	}
}
