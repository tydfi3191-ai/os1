using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

// Token: 0x02000AE9 RID: 2793
public sealed class GClass584 : GClass562
{
	// Token: 0x06004DE8 RID: 19944 RVA: 0x001F519C File Offset: 0x001F339C
	public GClass584() : base(GClass1187.gclass1187_0)
	{
		this.Initialize();
		GClass1187.smethod_55(delegate
		{
			this.method_5((GEnum94)1, null);
			this.float_0 = 0.6f;
			this.bool_0 = true;
			if (GClass584.gclass1360_0 != null)
			{
				GClass584.gclass1360_0.gstruct84_1 = GStruct84.Zero;
			}
		});
		GClass1187.smethod_59(new GDelegate130(this.method_1));
		GClass1519.smethod_94(new GDelegate130(this.method_8));
	}

	// Token: 0x06004DE9 RID: 19945 RVA: 0x00036565 File Offset: 0x00034765
	internal int method_0()
	{
		if (GClass584.gclass1360_0 == null)
		{
			return 0;
		}
		return GClass584.gclass1360_0.method_27();
	}

	// Token: 0x06004DEA RID: 19946 RVA: 0x0003657A File Offset: 0x0003477A
	private void method_1()
	{
		if (GClass584.gclass1360_0 != null && GClass584.gclass1360_0.GetTexture() != null)
		{
			GClass584.gclass1360_0.SetTexture(null);
		}
	}

	// Token: 0x06004DEB RID: 19947 RVA: 0x0003659A File Offset: 0x0003479A
	protected override void Dispose(bool bool_3)
	{
		this.gclass1405_0.Dispose();
		this.gclass1405_1.Dispose();
		base.Dispose(bool_3);
	}

	// Token: 0x06004DEC RID: 19948 RVA: 0x000365B9 File Offset: 0x000347B9
	public override void Initialize()
	{
		base.Initialize();
	}

	// Token: 0x06004DED RID: 19949 RVA: 0x000365C1 File Offset: 0x000347C1
	public override void Draw()
	{
		if ((double)this.gclass1405_1.float_1 < 0.99)
		{
			this.gclass1405_0.method_21();
			this.gclass1405_1.method_21();
		}
		base.Draw();
	}

	// Token: 0x06004DEE RID: 19950 RVA: 0x00006E54 File Offset: 0x00005054
	public void method_2()
	{
	}

	// Token: 0x06004DEF RID: 19951 RVA: 0x001F523C File Offset: 0x001F343C
	public override void Update()
	{
		float num = 1f - this.float_0 - this.gclass1405_1.float_1;
		if (Math.Abs(num) > 0.001f)
		{
			this.gclass1405_1.float_1 += num * (float)Math.Min(1.0, GClass1187.double_0) * (GClass567.bool_7 ? 0.1f : 0.04f);
		}
		else
		{
			this.gclass1405_1.float_1 = 1f - this.float_0;
		}
		if (GClass1187.int_2 < GClass570.int_4)
		{
			return;
		}
		if (this.bool_0 && GClass1486.gclass1491_102 && !GClass1187.bool_6)
		{
			float num2 = GClass1328.gstruct84_0.X - (float)(GClass1187.gclass1433_0.int_0 / 2);
			float float_ = GClass1328.gstruct84_0.Y - (float)(GClass1187.gclass1433_0.int_1 / 2);
			this.gclass1405_1.gstruct84_0 = new GStruct84(num2, float_) / GClass1187.gclass1433_0.method_2() / 180f;
			if (GClass584.gclass1360_0 != null)
			{
				GClass584.gclass1360_0.gstruct84_2 = new GStruct84(1.01f, 1.01f);
			}
		}
		else
		{
			this.gclass1405_1.gstruct84_0 = GStruct84.Zero;
			if (GClass584.gclass1360_0 != null)
			{
				GClass584.gclass1360_0.gstruct84_2 = GStruct84.One;
			}
		}
		this.gclass1405_0.float_1 = this.gclass1405_1.float_1;
		this.gclass1405_0.gstruct84_0 = this.gclass1405_1.gstruct84_0;
		base.Update();
	}

	// Token: 0x06004DF0 RID: 19952 RVA: 0x001F53CC File Offset: 0x001F35CC
	internal void method_3(bool bool_3, bool bool_4)
	{
		if (bool_4)
		{
			this.bool_1 = false;
		}
		if (GClass584.gclass1360_0 != null)
		{
			GClass584.gclass1360_0.bool_0 = false;
			GClass584.gclass1360_0.method_15(250, (GEnum264)0, 0);
			GClass584.gclass1360_0 = null;
			if (bool_3 && this.gdelegate130_0 != null)
			{
				this.gdelegate130_0();
			}
		}
	}

	// Token: 0x06004DF1 RID: 19953 RVA: 0x000365F8 File Offset: 0x000347F8
	internal void method_4()
	{
		this.method_5(this.genum94_0, this.gdelegate119_0);
	}

	// Token: 0x06004DF2 RID: 19954 RVA: 0x0003660C File Offset: 0x0003480C
	internal void method_5(GEnum94 genum94_1, GClass584.GDelegate119 gdelegate119_1)
	{
		if (GClass1187.genum113_1 != GEnum113.Exit)
		{
			this.gclass1380_0 = null;
			this.bool_1 = true;
			this.int_0++;
			this.Apply(genum94_1, gdelegate119_1, null, false);
		}
	}

	// Token: 0x06004DF3 RID: 19955 RVA: 0x0003663C File Offset: 0x0003483C
	internal static string smethod_0()
	{
		return Path.Combine(GClass527.smethod_3(), "Data", "bg");
	}

	// Token: 0x06004DF4 RID: 19956 RVA: 0x00036652 File Offset: 0x00034852
	public static bool smethod_1()
	{
		return !GClass584.bool_2 && (GClass1486.gclass1494_9.GetValue() == GEnum212.Always || GClass1486.gclass1494_9.GetValue() == GEnum212.Sometimes);
	}

	// Token: 0x06004DF5 RID: 19957 RVA: 0x001F5424 File Offset: 0x001F3624
	private void Apply(GEnum94 genum94_1, GClass584.GDelegate119 gdelegate119_1, GClass1380 gclass1380_1, bool bool_3)
	{
		GClass584.GClass1439 gclass = new GClass584.GClass1439();
		gclass.gclass584_0 = this;
		gclass.genum94_0 = genum94_1;
		gclass.gdelegate119_0 = gdelegate119_1;
		if (this.bool_1)
		{
			if (GClass1187.genum113_1 != GEnum113.Exit)
			{
				if (GClass584.gclass1360_0 != null && GClass1187.int_2 >= GClass570.int_4)
				{
					GClass584.gclass1360_0.method_23(1f, 100, (GEnum264)0);
				}
				if (gclass1380_1 != null && !gclass1380_1.method_4())
				{
					this.gclass1380_0 = gclass1380_1;
					if (GClass584.gclass1360_0 == null || this.gclass1380_0 != GClass584.gclass1360_0.GetTexture() || this.gdelegate119_0 != null || gclass.gdelegate119_0 != null || this.genum94_0 != gclass.genum94_0)
					{
						this.method_3(false, false);
						GClass584.gclass1360_0 = this.method_6(gclass.genum94_0);
						GClass584.gclass1360_0.bool_6 = bool_3;
						if (GClass1187.int_2 >= GClass570.int_4)
						{
							GClass584.gclass1360_0.method_14(50);
						}
						else
						{
							GClass584.gclass1360_0.float_3 = 0f;
						}
						this.method_7(GClass584.gclass1360_0, gclass.genum94_0, gclass.gdelegate119_0);
						(((gclass.genum94_0 & (GEnum94)1) != (GEnum94)0) ? this.gclass1405_1 : this.gclass1405_0).method_11(GClass584.gclass1360_0);
						if (this.gdelegate130_0 != null)
						{
							this.gdelegate130_0();
						}
					}
					return;
				}
				GClass1187.smethod_3(new GDelegate130(new GClass584.GClass1440
				{
					gclass1439_0 = gclass,
					int_0 = this.int_0
				}.method_0));
				return;
			}
		}
	}

	// Token: 0x06004DF6 RID: 19958 RVA: 0x001F55A4 File Offset: 0x001F37A4
	private GClass1360 method_6(GEnum94 genum94_1)
	{
		if (this.gclass1380_0 == null || this.gclass1380_0.method_4())
		{
			this.gclass1380_0 = GClass1422.smethod_1("menu-background", (GEnum199)1, null);
		}
		GEnum196 genum196_ = ((genum94_1 & (GEnum94)2) != (GEnum94)0) ? ((GEnum196)4) : ((GEnum196)10);
		return new GClass1360(this.gclass1380_0, genum196_, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, GClass1405.smethod_4((float)GClass1187.int_2), true, GStruct88.White, null);
	}

	// Token: 0x06004DF7 RID: 19959 RVA: 0x001F5608 File Offset: 0x001F3808
	private void method_7(GClass1360 gclass1360_1, GEnum94 genum94_1, GClass584.GDelegate119 gdelegate119_1)
	{
		if (gclass1360_1 != null && this.gclass1380_0 != null)
		{
			if ((genum94_1 & (GEnum94)2) != (GEnum94)0)
			{
				gclass1360_1.method_45((genum94_1 & (GEnum94)1) > (GEnum94)0, false);
			}
			else
			{
				gclass1360_1.float_2 = (float)GClass1187.gclass1433_0.int_2 / (float)this.gclass1380_0.method_3();
				if ((float)gclass1360_1.int_7 * gclass1360_1.float_2 * GClass1187.gclass1433_0.method_8() < (float)GClass1187.gclass1433_0.int_0)
				{
					gclass1360_1.float_2 = (float)GClass1187.gclass1433_0.int_0 / ((float)gclass1360_1.int_7 * GClass1187.gclass1433_0.method_8());
				}
			}
			if (gdelegate119_1 != null)
			{
				gdelegate119_1(GClass584.gclass1360_0);
			}
			this.genum94_0 = genum94_1;
			this.gdelegate119_0 = gdelegate119_1;
			return;
		}
	}

	// Token: 0x06004DF8 RID: 19960 RVA: 0x00036679 File Offset: 0x00034879
	private void method_8()
	{
		if (GClass1187.genum113_1 == GEnum113.Menu && GClass1187.int_2 > 5000)
		{
			this.method_4();
		}
	}

	// Token: 0x04003A18 RID: 14872
	private GClass1405 gclass1405_0 = new GClass1405
	{
		bool_7 = true
	};

	// Token: 0x04003A19 RID: 14873
	private GClass1405 gclass1405_1 = new GClass1405(true)
	{
		bool_7 = true
	};

	// Token: 0x04003A1A RID: 14874
	internal bool bool_0 = true;

	// Token: 0x04003A1B RID: 14875
	internal GClass1380 gclass1380_0;

	// Token: 0x04003A1C RID: 14876
	internal static GClass1360 gclass1360_0;

	// Token: 0x04003A1D RID: 14877
	internal float float_0 = 1f;

	// Token: 0x04003A1E RID: 14878
	private GEnum94 genum94_0 = (GEnum94)1;

	// Token: 0x04003A1F RID: 14879
	private GClass584.GDelegate119 gdelegate119_0;

	// Token: 0x04003A20 RID: 14880
	private bool bool_1;

	// Token: 0x04003A21 RID: 14881
	private int int_0;

	// Token: 0x04003A22 RID: 14882
	private GDelegate130 gdelegate130_0;

	// Token: 0x04003A23 RID: 14883
	private int int_1 = -1;

	// Token: 0x04003A24 RID: 14884
	private int int_2 = -1;

	// Token: 0x04003A25 RID: 14885
	private GClass1298 gclass1298_0;

	// Token: 0x04003A26 RID: 14886
	private static bool bool_2;

	// Token: 0x04003A27 RID: 14887
	private List<string> list_0;

	// Token: 0x02000AEA RID: 2794
	public sealed class GClass1434
	{
		// Token: 0x04003A28 RID: 14888
		public GClass1380 gclass1380_0;

		// Token: 0x04003A29 RID: 14889
		public GClass584.GClass1438 gclass1438_0;
	}

	// Token: 0x02000AEB RID: 2795
	public sealed class GClass1435
	{
		// Token: 0x06004DFB RID: 19963 RVA: 0x001F56C0 File Offset: 0x001F38C0
		internal void method_0()
		{
			if (this.gclass1440_0.int_0 == this.gclass1440_0.gclass1439_0.gclass584_0.int_0)
			{
				this.gclass1440_0.gclass1439_0.gclass584_0.Apply(this.gclass1440_0.gclass1439_0.genum94_0, this.gclass1440_0.gclass1439_0.gdelegate119_0, this.gclass1380_0, false);
			}
		}

		// Token: 0x04003A2A RID: 14890
		public GClass1380 gclass1380_0;

		// Token: 0x04003A2B RID: 14891
		public GClass584.GClass1440 gclass1440_0;
	}

	// Token: 0x02000AEC RID: 2796
	public sealed class GClass1436
	{
		// Token: 0x06004DFD RID: 19965 RVA: 0x001F572C File Offset: 0x001F392C
		internal void method_0(GClass1298 gclass1298_0, Exception exception_0)
		{
			if (exception_0 != null)
			{
				GClass584.bool_2 = true;
			}
			else
			{
				this.gclass1435_0.gclass1440_0.gclass1439_0.gclass584_0.list_0 = this.gclass1300_0.method_26();
			}
			this.gclass1435_0.gclass1440_0.gclass1439_0.gclass584_0.gclass1298_0 = null;
			this.gclass1435_0.gclass1440_0.gclass1439_0.method_0();
		}

		// Token: 0x04003A2C RID: 14892
		public GClass1300<List<string>> gclass1300_0;

		// Token: 0x04003A2D RID: 14893
		public GClass584.GClass1435 gclass1435_0;
	}

	// Token: 0x02000AED RID: 2797
	public sealed class GClass1437
	{
		// Token: 0x06004DFF RID: 19967 RVA: 0x001F579C File Offset: 0x001F399C
		internal void method_0()
		{
			this.gclass1438_0.gclass1439_0.gclass584_0.gclass1298_0 = null;
			this.gclass1438_0.gclass1439_0.gclass584_0.Apply(this.gclass1438_0.gclass1439_0.genum94_0, this.gclass1438_0.gclass1439_0.gdelegate119_0, this.gclass1380_0, true);
		}

		// Token: 0x04003A2E RID: 14894
		public GClass1380 gclass1380_0;

		// Token: 0x04003A2F RID: 14895
		public GClass584.GClass1438 gclass1438_0;
	}

	// Token: 0x02000AEE RID: 2798
	// (Invoke) Token: 0x06004E02 RID: 19970
	public delegate void GDelegate119(GClass1360 gclass1360_0);

	// Token: 0x02000AEF RID: 2799
	public sealed class GClass1438
	{
		// Token: 0x06004E05 RID: 19973 RVA: 0x001F57FC File Offset: 0x001F39FC
		internal void method_0(GClass1298 gclass1298_0, Exception exception_0)
		{
			GClass584.GClass1437 gclass = new GClass584.GClass1437();
			gclass.gclass1438_0 = this;
			gclass.gclass1380_0 = this.method_1();
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x001F583C File Offset: 0x001F3A3C
		internal GClass1380 method_1()
		{
			GClass1380 gclass = GClass1380.smethod_3(this.string_0, null);
			if (gclass != null)
			{
				gclass.bool_2 = true;
				gclass.method_9();
			}
			else
			{
				try
				{
					File.Delete(this.string_0);
				}
				catch
				{
				}
			}
			return gclass;
		}

		// Token: 0x04003A30 RID: 14896
		public string string_0;

		// Token: 0x04003A31 RID: 14897
		public GClass584.GClass1439 gclass1439_0;
	}

	// Token: 0x02000AF0 RID: 2800
	public sealed class GClass1439
	{
		// Token: 0x06004E08 RID: 19976 RVA: 0x001F588C File Offset: 0x001F3A8C
		internal bool method_0()
		{
			GClass584.GClass1438 gclass = new GClass584.GClass1438();
			gclass.gclass1439_0 = this;
			if (this.gclass584_0.list_0 == null)
			{
				return false;
			}
			if (this.gclass584_0.gclass1298_0 == null)
			{
				if (GClass584.gclass1360_0 != null && GClass584.gclass1360_0.float_3 <= 0f)
				{
					GClass1380 texture = GClass584.gclass1360_0.GetTexture();
					if (texture != null && texture.string_0.Contains("online_background_"))
					{
						goto IL_C7;
					}
				}
				if (this.gclass584_0.int_1 < 0)
				{
					this.gclass584_0.int_1 = GClass1545.smethod_1(0, this.gclass584_0.list_0.Count);
				}
				else
				{
					this.gclass584_0.int_1 = Math.Max(0, (this.gclass584_0.int_1 + 1) % this.gclass584_0.list_0.Count);
				}
			}
			IL_C7:
			string text = this.gclass584_0.list_0[this.gclass584_0.int_1];
			string text2 = GClass584.smethod_0();
			string text3 = "online_background_";
			string s = text;
			byte[] array = GClass1547.utf8Encoding_0.GetBytes(s);
			string str = text3;
			string path = text2;
			GClass584.GClass1438 gclass2 = gclass;
			MD5 md5_ = GClass1547.md5_0;
			string text4;
			lock (md5_)
			{
				try
				{
					array = GClass1547.md5_0.ComputeHash(array);
					goto IL_144;
				}
				catch (Exception)
				{
					text4 = "fail";
				}
			}
			string text5 = text4;
			goto IL_191;
			IL_144:
			char[] array2 = new char[array.Length * 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
			}
			text5 = new string(array2);
			IL_191:
			string str2 = text5;
			gclass2.string_0 = Path.Combine(path, str + str2 + ".jpg");
			if (this.gclass584_0.gclass1298_0 == null)
			{
				if (File.Exists(gclass.string_0))
				{
					GClass584.GClass1434 loadNextClosure = new GClass584.GClass1434();
					loadNextClosure.gclass1438_0 = gclass;
					loadNextClosure.gclass1380_0 = loadNextClosure.gclass1438_0.method_1();
					if (loadNextClosure.gclass1380_0 == null)
					{
						return false;
					}
					GClass1187.gclass621_0.Schedule(delegate()
					{
						loadNextClosure.gclass1438_0.gclass1439_0.gclass584_0.Apply(loadNextClosure.gclass1438_0.gclass1439_0.genum94_0, loadNextClosure.gclass1438_0.gclass1439_0.gdelegate119_0, loadNextClosure.gclass1380_0, true);
					}, false);
					return true;
				}
				else
				{
					Directory.CreateDirectory(GClass584.smethod_0());
					this.gclass584_0.gclass1298_0 = new GClass1299(gclass.string_0, text);
					this.gclass584_0.gclass1298_0.method_8(new GClass1298.GDelegate105(gclass.method_0));
					this.gclass584_0.gclass1298_0.Start();
				}
			}
			return true;
		}

		// Token: 0x04003A32 RID: 14898
		public GClass584 gclass584_0;

		// Token: 0x04003A33 RID: 14899
		public GEnum94 genum94_0;

		// Token: 0x04003A34 RID: 14900
		public GClass584.GDelegate119 gdelegate119_0;
	}

	// Token: 0x02000AF2 RID: 2802
	public sealed class GClass1440
	{
		// Token: 0x06004E0C RID: 19980 RVA: 0x001F5B98 File Offset: 0x001F3D98
		internal void method_0()
		{
			GClass584.GClass1435 gclass = new GClass584.GClass1435();
			gclass.gclass1440_0 = this;
			if (this.int_0 != this.gclass1439_0.gclass584_0.int_0)
			{
				return;
			}
			gclass.gclass1380_0 = null;
			if (GClass1507.smethod_4() != null && !string.IsNullOrEmpty(GClass1507.smethod_4().string_7))
			{
				GEnum113 genum113_ = GClass1187.genum113_1;
				switch (genum113_)
				{
				case GEnum113.Edit:
				case GEnum113.Play:
				case GEnum113.SelectEdit:
				case GEnum113.SelectPlay:
				case GEnum113.Rank:
					break;
				case GEnum113.Exit:
				case GEnum113.SelectDrawings:
					goto IL_A8;
				default:
					if (genum113_ - GEnum113.SelectMulti > 1 && genum113_ - GEnum113.RankingTagCoop > 1)
					{
						goto IL_A8;
					}
					break;
				}
				gclass.gclass1380_0 = GClass1422.smethod_1(GClass1507.smethod_4().string_7, (GEnum199)4, null);
				if (gclass.gclass1380_0 != null)
				{
					gclass.gclass1380_0.bool_2 = true;
				}
			}
			IL_A8:
			if (gclass.gclass1380_0 == null && GClass584.smethod_1())
			{
				if (this.gclass1439_0.gclass584_0.list_0 == null)
				{
					if (this.gclass1439_0.gclass584_0.gclass1298_0 == null)
					{
						GClass584.GClass1436 gclass2 = new GClass584.GClass1436();
						gclass2.gclass1435_0 = gclass;
						gclass2.gclass1300_0 = new GClass1300<List<string>>(GClass526.string_2 + "/web/osu-getseasonal.php", Array.Empty<object>());
						this.gclass1439_0.gclass584_0.gclass1298_0 = gclass2.gclass1300_0;
						gclass2.gclass1300_0.method_8(new GClass1298.GDelegate105(gclass2.method_0));
						this.gclass1439_0.gclass584_0.gclass1298_0.Start();
					}
				}
				else if (this.gclass1439_0.method_0() && GClass584.gclass1360_0 != null)
				{
					return;
				}
			}
			if (gclass.gclass1380_0 == null && Class156.bool_0 && !GClass651.smethod_19())
			{
				gclass.gclass1380_0 = GClass1422.smethod_1("menu-background.jpg", (GEnum199)2, null);
			}
			if (gclass.gclass1380_0 == null)
			{
				if (this.gclass1439_0.gclass584_0.int_2 < 0)
				{
					this.gclass1439_0.gclass584_0.int_2 = GClass1545.smethod_1(1, 8);
				}
				else if (GClass1187.genum113_1 == GEnum113.Menu && (double)GClass1187.int_2 > (double)GClass570.int_4 * 1.2)
				{
					this.gclass1439_0.gclass584_0.int_2 = Math.Max(1, (this.gclass1439_0.gclass584_0.int_2 + 1) % 8);
				}
				gclass.gclass1380_0 = GClass1422.smethod_1("menu-background-" + this.gclass1439_0.gclass584_0.int_2.ToString(), (GEnum199)1, null);
			}
			if (gclass.gclass1380_0 == null)
			{
				gclass.gclass1380_0 = GClass1422.smethod_1("menu-background", (GEnum199)1, null);
			}
			if (gclass.gclass1380_0 != null)
			{
				GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
			}
		}

		// Token: 0x04003A36 RID: 14902
		public int int_0;

		// Token: 0x04003A37 RID: 14903
		public GClass584.GClass1439 gclass1439_0;
	}
}
