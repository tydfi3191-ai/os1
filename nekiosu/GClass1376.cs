using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000A8A RID: 2698
public sealed class GClass1376
{
	// Token: 0x06004AC2 RID: 19138 RVA: 0x00034244 File Offset: 0x00032444
	internal GClass1376(GClass1405 gclass1405_1, string string_1, GStruct84 gstruct84_2) : this(gclass1405_1, string_1, gstruct84_2, 118f, 0.98f, false, false)
	{
	}

	// Token: 0x06004AC3 RID: 19139 RVA: 0x0003425B File Offset: 0x0003245B
	internal GClass1376(GClass1405 gclass1405_1, string string_1, GStruct84 gstruct84_2, bool bool_5) : this(gclass1405_1, string_1, gstruct84_2, 118f, 0.98f, bool_5, false)
	{
	}

	// Token: 0x06004AC4 RID: 19140 RVA: 0x00034273 File Offset: 0x00032473
	internal GClass1376(GClass1405 gclass1405_1, string string_1, GStruct84 gstruct84_2, float float_2, float float_3) : this(gclass1405_1, string_1, gstruct84_2, float_2, float_3, false, false)
	{
	}

	// Token: 0x06004AC5 RID: 19141 RVA: 0x001E43EC File Offset: 0x001E25EC
	internal GClass1376(GClass1405 gclass1405_1, string string_1, GStruct84 gstruct84_2, float float_2, float float_3, bool bool_5, bool bool_6 = false)
	{
		this.gclass1405_0 = gclass1405_1;
		this.float_0 = float_2;
		this.bool_1 = bool_5;
		this.bool_0 = bool_6;
		this.gstruct84_0 = gstruct84_2;
		this.float_1 = float_3;
		this.method_13(0);
		this.gclass1367_0 = new GClass1367(string_1, 13f, gstruct84_2, new GStruct84(float_2 + 2f, 15f), float_3 + 0.001f, true, GStruct88.White, false);
		this.gclass1367_0.method_57(new GStruct88(0, 0, 0, 128));
		this.gclass1367_0.gstruct86_0 = GStruct86.GetOne() * 5f;
		this.gclass1367_0.genum270_0 = ((!this.bool_0) ? ((GEnum270)1) : ((GEnum270)2));
		this.gclass1367_0.method_62(true);
		this.gclass1367_0.method_34(delegate(object sender, EventArgs e)
		{
			GClass1367 gclass = sender as GClass1367;
			if (gclass != null)
			{
				if (gclass.object_0 is GStruct88)
				{
					gclass.method_57(GClass1607.smethod_0(gclass.method_56(), 0.1f));
				}
				else
				{
					gclass.method_57(this.gstruct88_1);
				}
				GClass1519.smethod_19(null, "click-short", 1f, false);
				gclass.bool_21 = true;
			}
		});
		this.gclass1367_0.method_36(delegate(object sender, EventArgs e)
		{
			GClass1367 gclass = sender as GClass1367;
			if (gclass != null)
			{
				if (gclass.object_0 is GStruct88)
				{
					gclass.method_57(GClass1607.smethod_2(gclass.method_56(), 0.1f));
				}
				else if (gclass == this.gclass1367_0)
				{
					gclass.method_57(new GStruct88(0, 0, 0, 128));
				}
				else
				{
					gclass.method_57(GClass1376.gstruct88_0);
				}
				gclass.bool_21 = true;
			}
		});
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.method_2(new EventHandler(this.method_14));
		this.list_0.Add(this.gclass1367_0);
		this.gclass1369_0 = new GClass1369(GEnum265.chevron_down, 14f, new GStruct84(gstruct84_2.X + float_2 - 8f, gstruct84_2.Y + 8f))
		{
			float_0 = float_3 + 0.002f
		};
		this.list_0.Add(this.gclass1369_0);
		if (gclass1405_1 != null)
		{
			gclass1405_1.method_13<GClass1360>(this.list_0);
		}
	}

	// Token: 0x06004AC6 RID: 19142 RVA: 0x001E45AC File Offset: 0x001E27AC
	internal void method_0(EventHandler eventHandler_2)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_2);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004AC7 RID: 19143 RVA: 0x001E45E4 File Offset: 0x001E27E4
	internal void method_1(EventHandler eventHandler_2)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_2);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004AC8 RID: 19144 RVA: 0x00034284 File Offset: 0x00032484
	internal bool method_2()
	{
		return this.bool_3;
	}

	// Token: 0x06004AC9 RID: 19145 RVA: 0x0003428C File Offset: 0x0003248C
	private void method_3(bool bool_5)
	{
		this.bool_3 = bool_5;
	}

	// Token: 0x06004ACA RID: 19146 RVA: 0x001E461C File Offset: 0x001E281C
	public void method_4(bool bool_5)
	{
		if (this.bool_2 != bool_5)
		{
			if (this.bool_2)
			{
				this.method_7();
			}
			this.bool_2 = bool_5;
			if (!this.bool_2)
			{
				this.gclass1367_0.SetHovered(false);
			}
			this.gclass1367_0.bool_1 = this.bool_2;
			this.gclass1367_0.method_57(this.bool_2 ? GStruct88.Black : GStruct88.DarkGray);
			this.gclass1367_0.bool_21 = true;
		}
	}

	// Token: 0x06004ACB RID: 19147 RVA: 0x001E4698 File Offset: 0x001E2898
	private bool method_5(object object_1, EventArgs eventArgs_0)
	{
		if (this.gclass1405_0.bool_12)
		{
			this.method_16();
		}
		if (!GClass1340.bool_4)
		{
			return false;
		}
		using (List<GClass1367>.Enumerator enumerator = this.list_1.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsHovered())
				{
					return false;
				}
			}
		}
		if (this.gclass1367_0.IsHovered())
		{
			return false;
		}
		this.method_7();
		this.bool_4 = true;
		GClass1328.smethod_39((GEnum249)6, delegate(object object_1, EventArgs eventArgs_0)
		{
			this.bool_4 = false;
			return false;
		}, GEnum192.Highest, (GEnum193)3);
		return true;
	}

	// Token: 0x06004ACC RID: 19148 RVA: 0x001E4740 File Offset: 0x001E2940
	private void method_6()
	{
		if (!this.method_2() && this.bool_2 && !this.bool_4)
		{
			this.method_3(true);
			GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_5), GEnum192.Highest, (GEnum193)2);
			GClass1328.smethod_39((GEnum249)6, new GDelegate134(this.method_19), GEnum192.Highest, (GEnum193)3);
			GClass1519.smethod_19(null, "select-expand", 1f, false);
			if (this.list_1.Count > 0)
			{
				if (this.bool_1)
				{
					this.list_1[0].gstruct86_0.X = 5f;
					this.list_1[0].gstruct86_0.Y = 5f;
					this.list_1[this.list_1.Count - 2].gstruct86_0.Z = 5f;
					this.list_1[this.list_1.Count - 2].gstruct86_0.W = 5f;
				}
				else
				{
					this.list_1[0].gstruct86_0.Z = 5f;
					this.list_1[0].gstruct86_0.W = 5f;
					this.list_1[this.list_1.Count - 2].gstruct86_0.X = 5f;
					this.list_1[this.list_1.Count - 2].gstruct86_0.Y = 5f;
				}
			}
			int num = 0;
			int num2 = (int)Math.Min(10.0, Math.Max(1.0, Math.Round(100.0 / (double)this.list_1.Count)));
			GStruct84 gstruct = new GStruct84(0f, 0f);
			foreach (GClass1367 gclass in this.list_1)
			{
				bool flag;
				if (!(flag = (gclass is GClass1369)))
				{
					gstruct.Y += (float)((!this.bool_1) ? 1 : -1) * gclass.GetTextSize().Y + (this.bool_1 ? 0.5f : -0.5f);
				}
				int num3 = GClass1187.int_2 + num * num2;
				gclass.method_8(false);
				gclass.list_0.Clear();
				gclass.gstruct84_1 = this.gclass1367_0.gstruct84_1 + (flag ? new GStruct84(6f, 9f) : GStruct84.Zero);
				gclass.method_18(gclass.gstruct84_1 + gstruct, ((num > 0) ? 200 : 0) + num * num2, (GEnum264)22);
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num3, num3 + 200, (GEnum264)1));
				num++;
			}
			if (this.eventHandler_1 != null)
			{
				this.eventHandler_1(this, null);
			}
			return;
		}
	}

	// Token: 0x06004ACD RID: 19149 RVA: 0x001E4A80 File Offset: 0x001E2C80
	internal void method_7()
	{
		if (!this.method_2())
		{
			return;
		}
		this.method_3(false);
		GClass1328.smethod_40((GEnum249)8, new GDelegate134(this.method_5), GEnum192.Highest);
		int num = 0;
		foreach (GClass1367 gclass in this.list_1)
		{
			bool flag;
			if (flag = (gclass is GClass1369))
			{
				gclass.method_15(0, (GEnum264)0, 0);
			}
			else
			{
				gclass.method_18(this.gclass1367_0.gstruct84_1 + (flag ? new GStruct84(6f, 9f) : GStruct84.Zero), 200 + num * 10, (GEnum264)2);
				gclass.method_15(100 + num++ * 10, (GEnum264)0, 0);
			}
		}
		if (this.eventHandler_1 != null)
		{
			this.eventHandler_1(this, null);
		}
		GClass1187.gclass621_0.method_1(new GDelegate130(this.method_20), 100 + num * 10, false);
	}

	// Token: 0x06004ACE RID: 19150 RVA: 0x00034295 File Offset: 0x00032495
	internal GClass1360 method_8(GClass1205 gclass1205_0)
	{
		return this.method_11(gclass1205_0.string_0, gclass1205_0.object_0, 0, GClass1376.gstruct88_0, true);
	}

	// Token: 0x06004ACF RID: 19151 RVA: 0x000342B0 File Offset: 0x000324B0
	internal GClass1360 method_9(string string_1, object object_1)
	{
		return this.method_11(string_1, object_1, 0, GClass1376.gstruct88_0, true);
	}

	// Token: 0x06004AD0 RID: 19152 RVA: 0x000342C1 File Offset: 0x000324C1
	internal GClass1360 method_10(string string_1, object object_1, GStruct88 gstruct88_2)
	{
		return this.method_11(string_1, object_1, 0, gstruct88_2, true);
	}

	// Token: 0x06004AD1 RID: 19153 RVA: 0x001E4B8C File Offset: 0x001E2D8C
	internal GClass1360 method_11(string string_1, object object_1, int int_2, GStruct88 gstruct88_2, bool bool_5)
	{
		GClass1367 gclass = new GClass1367(string_1, this.gclass1367_0.method_64() - 1f, this.gstruct84_1, new GStruct84(this.float_0 + 2f, 17f), this.float_1 + 0.003f, true, GStruct88.TransparentWhite, true);
		gclass.genum270_0 = ((!this.bool_0) ? ((GEnum270)1) : ((GEnum270)2));
		GClass1369 gclass2 = new GClass1369(GEnum265.chevron_right, 10f, this.gstruct84_1 + new GStruct84(6f, 9f));
		gclass2.float_0 = this.float_1 + 0.004f;
		gclass2.gstruct88_0 = GStruct88.TransparentBlack;
		gclass2.float_3 = 0f;
		gclass2.method_62(false);
		GClass1367 gclass3 = gclass2;
		gclass.method_57(gstruct88_2);
		gclass.gstruct84_10 = new GStruct84(12f, 3f);
		gclass.method_8(true);
		gclass3.method_8(true);
		if (bool_5)
		{
			gclass.bool_1 = true;
			gclass.bool_2 = true;
			if (object_1 != null)
			{
				gclass.method_2(new EventHandler(this.method_14));
				if (int_2 != 400)
				{
					gclass.method_34(delegate(object sender, EventArgs e)
					{
						GClass1367 gclass4 = sender as GClass1367;
						if (gclass4 != null)
						{
							if (gclass4.object_0 is GStruct88)
							{
								gclass4.method_57(GClass1607.smethod_0(gclass4.method_56(), 0.1f));
							}
							else
							{
								gclass4.method_57(this.gstruct88_1);
							}
							GClass1519.smethod_19(null, "click-short", 1f, false);
							gclass4.bool_21 = true;
						}
					});
					gclass.method_36(delegate(object sender, EventArgs e)
					{
						GClass1367 gclass4 = sender as GClass1367;
						if (gclass4 != null)
						{
							if (gclass4.object_0 is GStruct88)
							{
								gclass4.method_57(GClass1607.smethod_2(gclass4.method_56(), 0.1f));
							}
							else if (gclass4 == this.gclass1367_0)
							{
								gclass4.method_57(new GStruct88(0, 0, 0, 128));
							}
							else
							{
								gclass4.method_57(GClass1376.gstruct88_0);
							}
							gclass4.bool_21 = true;
						}
					});
				}
			}
			gclass.object_0 = object_1;
			gclass.int_0 = int_2;
			gclass.float_4 = -1000f;
		}
		this.list_1.Add(gclass);
		this.list_1.Add(gclass3);
		this.list_0.Add(gclass);
		this.list_0.Add(gclass3);
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.method_11(gclass);
			this.gclass1405_0.method_11(gclass3);
		}
		return gclass;
	}

	// Token: 0x06004AD2 RID: 19154 RVA: 0x001E4D34 File Offset: 0x001E2F34
	internal void method_12()
	{
		while (this.list_1.Count > 0)
		{
			GClass1367 gclass = this.list_1[0];
			this.list_1.Remove(gclass);
			this.list_0.Remove(gclass);
			if (this.gclass1405_0 != null)
			{
				this.gclass1405_0.Remove(gclass);
			}
			gclass.Dispose();
		}
		this.method_13(0);
		this.int_1 = 0;
		this.object_0 = null;
		this.string_0 = null;
	}

	// Token: 0x06004AD3 RID: 19155 RVA: 0x001E4DB0 File Offset: 0x001E2FB0
	private void method_13(int int_2)
	{
		if (this.bool_1)
		{
			this.gstruct84_1 = this.gstruct84_0 + new GStruct84(this.float_0 * (float)int_2, 2f);
			return;
		}
		this.gstruct84_1 = this.gstruct84_0 + new GStruct84(this.float_0 * (float)int_2, 17f);
	}

	// Token: 0x06004AD4 RID: 19156 RVA: 0x000342CE File Offset: 0x000324CE
	private void method_14(object sender, EventArgs e)
	{
		if (sender == this.gclass1367_0 || this.method_2())
		{
			this.method_15(sender, false);
		}
	}

	// Token: 0x06004AD5 RID: 19157 RVA: 0x001E4E10 File Offset: 0x001E3010
	private void method_15(object object_1, bool bool_5)
	{
		if (object_1 == null)
		{
			object_1 = this.gclass1367_0;
		}
		GClass1367 gclass = (GClass1367)object_1;
		if (gclass == this.gclass1367_0)
		{
			if (this.method_2())
			{
				this.method_7();
				return;
			}
			this.method_6();
			return;
		}
		else
		{
			this.method_7();
			if (gclass.GetText() != this.gclass1367_0.GetText())
			{
				this.gclass1367_0.bool_21 = true;
			}
			if (this.gclass1367_1 != null && gclass != this.gclass1367_0)
			{
				this.gclass1367_1.method_53(false);
				this.gclass1367_1.bool_21 = true;
			}
			if (gclass != null)
			{
				gclass.method_53(true);
				this.gclass1367_0.object_0 = gclass.object_0;
			}
			if (gclass.object_0 == null)
			{
				return;
			}
			this.object_0 = gclass.object_0;
			this.string_0 = gclass.GetText();
			this.int_1 = gclass.int_0;
			if (gclass != this.gclass1367_0)
			{
				this.gclass1367_1 = gclass;
			}
			this.gclass1367_0.SetText(string.IsNullOrEmpty(gclass.GetText()) ? " " : gclass.GetText());
			if (!bool_5)
			{
				GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			}
			if (gclass.object_0 is GStruct88)
			{
				GStruct88 gstruct = (GStruct88)gclass.object_0;
				if (gstruct.A < 1)
				{
					this.gclass1367_0.method_57(GStruct88.Black);
				}
				else
				{
					this.gclass1367_0.method_57(gstruct);
				}
			}
			if (gclass.object_0 != null && gclass != this.gclass1367_0 && !bool_5 && this.eventHandler_0 != null)
			{
				this.eventHandler_0(gclass.object_0, null);
			}
			return;
		}
	}

	// Token: 0x06004AD6 RID: 19158 RVA: 0x000342E9 File Offset: 0x000324E9
	public void method_16()
	{
		GClass1328.smethod_40((GEnum249)8, new GDelegate134(this.method_5), GEnum192.Highest);
	}

	// Token: 0x06004AD7 RID: 19159 RVA: 0x001E4FA8 File Offset: 0x001E31A8
	public bool method_17(object object_1, bool bool_5)
	{
		GClass1360 gclass = this.method_18(object_1);
		if (gclass != null)
		{
			this.method_15(gclass, bool_5);
			return true;
		}
		return false;
	}

	// Token: 0x06004AD8 RID: 19160 RVA: 0x001E4FCC File Offset: 0x001E31CC
	public GClass1360 method_18(object object_1)
	{
		foreach (GClass1367 gclass in this.list_1)
		{
			if (gclass.object_0 != null && gclass.object_0.Equals(object_1))
			{
				return gclass;
			}
		}
		return null;
	}

	// Token: 0x06004AD9 RID: 19161 RVA: 0x001E5038 File Offset: 0x001E3238
	private bool method_19(object object_1, EventArgs eventArgs_0)
	{
		if (!this.method_2())
		{
			return false;
		}
		if (this.gclass1405_0 != null && this.gclass1405_0.gclass1360_1 != null && this.gclass1405_0.gclass1360_1 != this.gclass1367_0)
		{
			this.gclass1405_0.gclass1360_1.method_0(true);
			return true;
		}
		return false;
	}

	// Token: 0x06004ADA RID: 19162 RVA: 0x000342FE File Offset: 0x000324FE
	private void method_20()
	{
		if (!this.method_2())
		{
			this.list_1.ForEach(delegate(GClass1367 gclass1367_0)
			{
				gclass1367_0.method_8(true);
			});
		}
	}

	// Token: 0x040037C4 RID: 14276
	private static GStruct88 gstruct88_0 = new GStruct88(0, 0, 0, 240);

	// Token: 0x040037C5 RID: 14277
	private EventHandler eventHandler_0;

	// Token: 0x040037C6 RID: 14278
	private EventHandler eventHandler_1;

	// Token: 0x040037C7 RID: 14279
	internal bool bool_0;

	// Token: 0x040037C8 RID: 14280
	internal int int_0;

	// Token: 0x040037C9 RID: 14281
	internal GClass1405 gclass1405_0;

	// Token: 0x040037CA RID: 14282
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x040037CB RID: 14283
	internal List<GClass1367> list_1 = new List<GClass1367>();

	// Token: 0x040037CC RID: 14284
	private GClass1369 gclass1369_0;

	// Token: 0x040037CD RID: 14285
	internal GClass1367 gclass1367_0;

	// Token: 0x040037CE RID: 14286
	internal GStruct88 gstruct88_1 = GClass651.gstruct88_2;

	// Token: 0x040037CF RID: 14287
	private GStruct84 gstruct84_0;

	// Token: 0x040037D0 RID: 14288
	private GStruct84 gstruct84_1;

	// Token: 0x040037D1 RID: 14289
	private bool bool_1;

	// Token: 0x040037D2 RID: 14290
	private bool bool_2 = true;

	// Token: 0x040037D3 RID: 14291
	private float float_0;

	// Token: 0x040037D4 RID: 14292
	private float float_1;

	// Token: 0x040037D5 RID: 14293
	internal object object_0;

	// Token: 0x040037D6 RID: 14294
	internal string string_0;

	// Token: 0x040037D7 RID: 14295
	internal int int_1;

	// Token: 0x040037D8 RID: 14296
	private bool bool_3;

	// Token: 0x040037D9 RID: 14297
	private bool bool_4;

	// Token: 0x040037DA RID: 14298
	private GClass1367 gclass1367_1;

	// Token: 0x02000A8B RID: 2699
	[Serializable]
	public sealed class GClass1377
	{
		// Token: 0x040037DB RID: 14299
		public static readonly GClass1376.GClass1377 instance = new GClass1376.GClass1377();

		// Token: 0x040037DC RID: 14300
		public static Action<GClass1367> action;
	}
}
