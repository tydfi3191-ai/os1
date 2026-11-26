using System;
using System.Collections.Generic;
using System.IO;
using OpenTK;

// Token: 0x02000497 RID: 1175
public class GClass675
{
	// Token: 0x060023B8 RID: 9144 RVA: 0x000BF40C File Offset: 0x000BD60C
	internal GClass675(GClass1051 gclass1051_1 = null, GClass675 gclass675_2 = null, GEnum149? nullable_1 = null)
	{
		this.gclass675_1 = gclass675_2;
		if (nullable_1 != null)
		{
			this.nullable_0 = nullable_1;
		}
		this.method_5(GClass675.gstruct88_3);
		this.gclass1051_0 = gclass1051_1;
		if (gclass1051_1 != null)
		{
			if (!gclass1051_1.bool_4)
			{
				this.method_5(GClass675.gstruct88_8);
			}
			this.bool_1 = !gclass1051_1.bool_13;
		}
		this.gstruct88_13 = this.method_4();
	}

	// Token: 0x060023B9 RID: 9145 RVA: 0x0001C36A File Offset: 0x0001A56A
	internal static Vector2d smethod_0()
	{
		return new Vector2d(GClass575.smethod_0() + 500.0, (double)(GClass1187.gclass1433_0.method_1() / 2));
	}

	// Token: 0x060023BA RID: 9146 RVA: 0x0001C38D File Offset: 0x0001A58D
	internal bool method_0()
	{
		return this.bool_1;
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x0001C395 File Offset: 0x0001A595
	internal void method_1(bool bool_7)
	{
		if (this.bool_1 != bool_7)
		{
			this.bool_1 = bool_7;
			this.method_30(300);
		}
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x0001C3B2 File Offset: 0x0001A5B2
	private bool method_2()
	{
		return (!GClass675.bool_6 && this.gclass1051_0.int_3 > 0 && GClass1486.gclass1491_129.method_0()) || GClass1187.bool_8;
	}

	// Token: 0x060023BD RID: 9149 RVA: 0x0001C3DC File Offset: 0x0001A5DC
	internal bool method_3()
	{
		return this == this.gclass675_0;
	}

	// Token: 0x060023BE RID: 9150 RVA: 0x0001C3E7 File Offset: 0x0001A5E7
	public GStruct88 method_4()
	{
		return this.gstruct88_12;
	}

	// Token: 0x060023BF RID: 9151 RVA: 0x0001C3EF File Offset: 0x0001A5EF
	protected void method_5(GStruct88 gstruct88_14)
	{
		this.gstruct88_12 = gstruct88_14;
	}

	// Token: 0x060023C0 RID: 9152 RVA: 0x000BF4A8 File Offset: 0x000BD6A8
	internal void method_6()
	{
		if (!this.bool_0)
		{
			return;
		}
		this.bool_0 = false;
		if (this.list_0 != null)
		{
			foreach (GClass1357 gclass in this.list_0)
			{
				GClass1360 gclass2 = (GClass1360)gclass;
				GClass1367 gclass3 = gclass2 as GClass1367;
				if (gclass3 != null && gclass2.gclass1380_0 != null)
				{
					gclass3.gclass1380_0.Dispose();
					gclass3.gclass1380_0 = null;
				}
			}
			this.list_0 = null;
		}
		this.list_1.Clear();
		this.gclass1360_0 = null;
		this.gclass1367_0 = null;
		this.gclass1367_1 = null;
		this.gclass1367_2 = null;
		this.gclass1360_1 = null;
		this.gclass1360_2 = null;
		this.gclass1371_0 = null;
		this.float_0 = 0f;
		this.double_0 = -1.0;
	}

	// Token: 0x060023C1 RID: 9153 RVA: 0x0001C3F8 File Offset: 0x0001A5F8
	internal void method_7()
	{
		this.method_6();
	}

	// Token: 0x060023C2 RID: 9154 RVA: 0x0001C400 File Offset: 0x0001A600
	internal virtual string GetDisplayTitle()
	{
		return this.gclass1051_0.method_8();
	}

	// Token: 0x060023C3 RID: 9155 RVA: 0x0001C40D File Offset: 0x0001A60D
	internal bool method_8(GStruct82 gstruct82_0)
	{
		return this.gclass1360_0 != null && this.gclass1360_0.gstruct182_0.method_7(gstruct82_0);
	}

	// Token: 0x060023C4 RID: 9156 RVA: 0x000BF594 File Offset: 0x000BD794
	internal void method_9(bool bool_7)
	{
		if (!this.bool_0 || this.gclass1051_0 == null || this.genum124_0 < (GEnum124)2)
		{
			return;
		}
		double num = Math.Min(this.gclass1051_0.method_30(), 10.0);
		if (this.double_0 == num)
		{
			return;
		}
		double num2 = this.double_0;
		this.double_0 = num;
		this.method_11();
		if (num < 0.0)
		{
			num = 0.0;
			int num3 = this.int_2 + GClass675.int_0;
			for (int i = this.int_2; i < num3; i++)
			{
				this.list_0[i].method_15((!bool_7) ? (GClass675.bool_6 ? 1000 : 600) : 0, (GEnum264)0, 0);
			}
		}
		else
		{
			int num4 = this.int_2 + GClass675.int_0;
			for (int j = this.int_2; j < num4; j++)
			{
				this.list_0[j].FadeIn((!bool_7) ? (GClass675.bool_6 ? 1000 : 600) : 0, (GEnum264)0, 0);
			}
		}
		int num5 = this.int_2 + GClass675.int_0 * 2;
		for (int k = this.int_2 + GClass675.int_0; k < num5; k++)
		{
			int num6 = k - (this.int_2 + GClass675.int_0);
			double num7 = num - (double)num6;
			GClass1360 gclass = this.list_0[k] as GClass1360;
			gclass.list_0.Clear();
			if (GClass675.bool_6)
			{
				int int_ = (int)((double)gclass.int_7 * num7);
				gclass.method_46(int_, (!bool_7) ? 500 : 0, (GEnum264)7);
			}
			else
			{
				float num8 = (num7 <= 0.0) ? 0f : (0.6f * (float)Math.Max(0.5, Math.Min(1.0, num7) + (double)((float)num6 * 0.04f)));
				int num9 = (int)Math.Floor((double)num6 - Math.Min(num, num2));
				if (bool_7)
				{
					gclass.method_24(num8, 0, (GEnum264)0);
				}
				else
				{
					int num10 = (num2 <= num) ? num9 : ((int)Math.Floor(num2 - num) - num9 - 1);
					int num11 = GClass1187.int_2 + num10 * 80 + 50;
					gclass.list_0.Add(new GClass1413(GEnum201.Scale, gclass.float_2, num8, num11, num11 + 500, (GEnum264)30));
				}
			}
		}
	}

	// Token: 0x060023C5 RID: 9157 RVA: 0x000BF804 File Offset: 0x000BDA04
	internal void method_10(float float_2)
	{
		this.float_1 = float_2;
		if (this.list_0 == null)
		{
			return;
		}
		foreach (GClass1357 gclass in this.list_0)
		{
			((GClass1360)gclass).float_0 = float_2;
			float_2 += 1E-06f;
		}
	}

	// Token: 0x060023C6 RID: 9158 RVA: 0x000BF874 File Offset: 0x000BDA74
	protected virtual void CreateSprites()
	{
		this.list_0 = new List<GClass1357>();
		if (this.gclass1051_0 != null)
		{
			GEnum149? genum = this.nullable_0;
			if (this.gclass1051_0 != null && this.gclass1051_0.method_2() != GEnum149.Osu)
			{
				genum = new GEnum149?(this.gclass1051_0.method_2());
			}
			GClass675.bool_6 = (GClass651.gclass646_0.Version < 2.2 && GClass1422.smethod_1("menu-button-background", (GEnum199)7, null).genum199_0 != (GEnum199)1);
			this.gclass1051_0.method_10();
			if (this.gclass1051_0.string_12.Length <= 0)
			{
			}
			this.gclass1360_0 = new GClass1360(GClass675.gclass1380_0, (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, new GStruct84((float)this.vector2d_0.X, (float)this.vector2d_0.Y), this.float_1, true, this.gstruct88_13, this);
			this.gclass1360_0.bool_1 = true;
			this.list_0.Add(this.gclass1360_0);
			bool flag = this.method_2();
			float num = (float)(GClass675.bool_6 ? 15 : 5);
			float num2 = (float)(flag ? 75 : 5);
			float num3 = (float)(GClass675.bool_6 ? -3 : 0);
			float float_ = (float)(GClass1187.bool_8 ? 22 : 16);
			this.gclass1367_0 = new GClass1367(this.GetDisplayTitle(), float_, GStruct84.Zero, GStruct84.Zero, this.float_1 + 1E-06f, true, GClass675.gstruct88_10, false);
			this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
			this.gclass1367_0.object_0 = new GStruct84(num2, num3 - (float)((!GClass1187.bool_6) ? 16 : 0));
			this.list_1.Add(this.gclass1367_0);
			this.list_0.Add(this.gclass1367_0);
			this.gclass1367_1 = new GClass1367(this.gclass1051_0.method_9() + " // " + this.gclass1051_0.string_12, 12f, GStruct84.Zero, GStruct84.Zero, this.float_1 + 1E-06f, true, GClass675.gstruct88_10, false);
			this.gclass1367_1.genum275_0 = GEnum275.CentreLeft;
			this.gclass1367_1.object_0 = new GStruct84(num2 + 1f, num3 - 4f);
			this.list_1.Add(this.gclass1367_1);
			if (!GClass1187.bool_8)
			{
				this.list_0.Add(this.gclass1367_1);
			}
			if (flag)
			{
				bool flag2 = GClass1187.gclass1433_0.int_1 >= 768;
				string[] array = new string[5];
				array[0] = GClass526.string_4;
				array[1] = "/thumb/";
				int num4 = this.gclass1051_0.int_3;
				array[2] = num4.ToString();
				array[3] = (flag2 ? "l" : string.Empty);
				array[4] = ".jpg";
				string string_ = string.Concat(array);
				string path = GClass527.smethod_3();
				string path2 = "Data";
				string path3 = "bt";
				num4 = this.gclass1051_0.int_3;
				this.gclass1371_0 = new GClass1371(string_, Path.Combine(path, path2, path3, num4.ToString() + (flag2 ? "l" : string.Empty) + ".jpg"), 500, GStruct84.Zero, this.float_1 + 1E-06f);
				if (GClass1187.bool_8)
				{
					this.gclass1371_0.method_52(string.Empty);
					this.gclass1371_0.method_54(Path.Combine(this.gclass1051_0.method_42(), this.gclass1051_0.string_7));
					this.gclass1371_0.genum203_0 = (GEnum203)3;
					this.gclass1371_0.method_48(new GDelegate130(this.method_31));
				}
				this.gclass1371_0.method_55(delegate
				{
					this.gclass1371_0.method_14(400);
					if (GClass1187.bool_8)
					{
						this.gclass1371_0.gstruct84_2 = GStruct84.One;
						this.gclass1371_0.float_2 = Math.Min(114f / (float)this.gclass1371_0.int_7, 85.5f / (float)this.gclass1371_0.int_6);
					}
				});
				this.gclass1371_0.gstruct88_0 = new GStruct88(50, 50, 50, byte.MaxValue);
				this.gclass1371_0.bool_7 = true;
				this.gclass1371_0.gstruct84_2 = new GStruct84(1.425f, 1.425f) * (flag2 ? 0.5f : 1f);
				this.gclass1371_0.genum275_0 = GEnum275.CentreLeft;
				this.gclass1371_0.object_0 = new GStruct84(5.2f, 0.25f);
				this.list_0.Add(this.gclass1371_0);
			}
			this.int_4 = this.list_0.Count;
			this.gclass1367_2 = new GClass1367(string.Empty, 12f, GStruct84.Zero, GStruct84.Zero, this.float_1 + 1E-06f, true, GClass675.gstruct88_10, false);
			this.gclass1367_2.genum275_0 = GEnum275.CentreLeft;
			this.gclass1367_2.method_53(true);
			this.gclass1367_2.object_0 = new GStruct84(num2 + 1f, num3 + 7f);
			this.list_1.Add(this.gclass1367_2);
			this.list_0.Add(this.gclass1367_2);
			this.method_11();
			if (genum != null)
			{
				this.bool_2 = true;
				GClass1380 gclass = null;
				if (genum != null)
				{
					switch (genum.GetValueOrDefault())
					{
					case GEnum149.Osu:
						gclass = GClass1422.smethod_1("mode-osu-small", (GEnum199)1, null);
						break;
					case GEnum149.Taiko:
						gclass = GClass1422.smethod_1("mode-taiko-small", (GEnum199)1, null);
						break;
					case GEnum149.CatchTheBeat:
						gclass = GClass1422.smethod_1("mode-fruits-small", (GEnum199)1, null);
						break;
					case GEnum149.OsuMania:
						gclass = GClass1422.smethod_1("mode-mania-small", (GEnum199)1, null);
						break;
					}
				}
				this.gclass1360_2 = new GClass1360(gclass, (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, GStruct84.Zero, this.float_1 + 1E-06f, true, GStruct88.White, null);
				this.gclass1360_2.gstruct84_2 = new GStruct84(0.8f, 0.8f);
				this.gclass1360_2.object_0 = new GStruct84(num + num2 + 1f, num3 - 13f);
				this.list_1.Add(this.gclass1360_2);
				this.list_0.Add(this.gclass1360_2);
			}
			this.gclass1360_1 = new GClass1360(null, GEnum275.CentreLeft, GStruct84.Zero, this.float_1 + 1E-06f, true, GStruct88.White);
			this.gclass1360_1.object_0 = new GStruct84(num + num2 - 1f, num3 + (float)(this.bool_2 ? 14 : 0));
			this.list_0.Add(this.gclass1360_1);
			this.method_12();
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].float_3 = 0f;
		}
	}

	// Token: 0x060023C7 RID: 9159 RVA: 0x000BFF04 File Offset: 0x000BE104
	internal void method_11()
	{
		if (this.gclass1051_0 != null)
		{
			this.gclass1367_2.SetText(this.gclass1051_0.string_21);
			if ((GClass567.smethod_0() == GEnum149.OsuMania && this.gclass1051_0.method_2() == GEnum149.Osu) || this.gclass1051_0.method_2() == GEnum149.OsuMania)
			{
				GClass1367 gclass = this.gclass1367_2;
				gclass.SetText(gclass.GetText() + string.Format(" ({0}K{1})", GClass1005.smethod_2(this.gclass1051_0), (Math.Round((double)this.gclass1051_0.float_3) <= 4.0) ? "↓" : string.Empty));
			}
		}
	}

	// Token: 0x060023C8 RID: 9160 RVA: 0x000BFFB0 File Offset: 0x000BE1B0
	internal void method_12()
	{
		this.gclass1360_1.SetTexture((this.gclass1051_0.method_70() > GEnum146.D) ? null : GClass1422.smethod_1("ranking-" + this.gclass1051_0.method_70().ToString() + "-small", (GEnum199)7, null));
		this.bool_3 = (this.gclass1360_1.GetTexture() != null);
		this.method_13();
	}

	// Token: 0x060023C9 RID: 9161 RVA: 0x000C0024 File Offset: 0x000BE224
	private void method_13()
	{
		GClass675.GClass679 gclass = new GClass675.GClass679();
		gclass.gclass675_0 = this;
		float num = (float)(GClass675.bool_6 ? 15 : 5);
		float num2 = this.float_0;
		this.float_0 = (float)((this.genum124_0 < (GEnum124)2 || (!this.bool_2 && !this.bool_3)) ? 3 : 20) + num;
		if (num2 != this.float_0 && this.list_0 != null)
		{
			gclass.float_0 = this.float_0 - num2;
			this.list_0.ForEach(new Action<GClass1357>(gclass.method_0));
		}
	}

	// Token: 0x060023CA RID: 9162 RVA: 0x0001C42A File Offset: 0x0001A62A
	internal bool method_14()
	{
		return !this.bool_4 && this.genum124_0 > (GEnum124)0 && (this.gclass675_1 == null || (this.gclass675_1.method_20() && !this.gclass675_1.bool_4));
	}

	// Token: 0x060023CB RID: 9163 RVA: 0x0001C466 File Offset: 0x0001A666
	internal bool method_15()
	{
		return this.gclass1360_0 != null && this.gclass1360_0.IsHovered();
	}

	// Token: 0x060023CC RID: 9164 RVA: 0x0001C47D File Offset: 0x0001A67D
	internal bool method_16()
	{
		return this.genum124_0 <= (GEnum124)0;
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x000C00B0 File Offset: 0x000BE2B0
	public static void smethod_1()
	{
		GClass675.gstruct88_9 = GClass651.dictionary_1["SongSelectActiveText"];
		GClass675.gstruct88_10 = GClass651.dictionary_1["SongSelectInactiveText"];
		GClass675.gstruct88_11 = GClass1607.smethod_7(GClass675.gstruct88_10, 50);
		GClass675.gclass1380_0 = GClass1422.smethod_1("menu-button-background", (GEnum199)7, null);
		GClass675.gclass1380_1 = GClass1422.smethod_1("star", (GEnum199)7, null);
	}

	// Token: 0x060023CE RID: 9166 RVA: 0x0001C48B File Offset: 0x0001A68B
	internal void method_17(GClass1405 gclass1405_0)
	{
		gclass1405_0.method_24(this.list_0);
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x0001C499 File Offset: 0x0001A699
	internal void method_18(GClass1405 gclass1405_0)
	{
		gclass1405_0.method_19<GClass1357>(this.list_0);
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x000C0118 File Offset: 0x000BE318
	internal void method_19(Vector2d vector2d_1)
	{
		Vector2d vector2d = this.vector2d_0 + vector2d_1;
		foreach (GClass1357 gclass in this.list_0)
		{
			GClass1360 gclass2 = (GClass1360)gclass;
			gclass2.gstruct84_1 = new GStruct84((float)vector2d.X, (float)vector2d.Y);
			if (gclass2.object_0 is GStruct84)
			{
				gclass2.gstruct84_1 += (GStruct84)gclass2.object_0;
			}
		}
	}

	// Token: 0x060023D1 RID: 9169 RVA: 0x0001C4A7 File Offset: 0x0001A6A7
	public bool method_20()
	{
		return this.genum124_0 >= (GEnum124)3;
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x0001C4B5 File Offset: 0x0001A6B5
	public void method_21(bool bool_7)
	{
		if (this.method_20() != bool_7)
		{
			if (this.genum124_0 < (GEnum124)3)
			{
				this.method_25((GEnum124)3);
				return;
			}
			if (this.bool_5)
			{
				this.method_25((GEnum124)2);
				return;
			}
			this.method_25((GEnum124)1);
		}
	}

	// Token: 0x060023D3 RID: 9171 RVA: 0x000C01BC File Offset: 0x000BE3BC
	internal void method_22(int int_5)
	{
		if (!this.bool_0)
		{
			return;
		}
		foreach (GClass1357 gclass in this.list_0)
		{
			((GClass1360)gclass).method_15(int_5, (GEnum264)0, 0);
		}
	}

	// Token: 0x060023D4 RID: 9172 RVA: 0x0001C4E8 File Offset: 0x0001A6E8
	internal void method_23(bool bool_7)
	{
		if (!this.bool_0)
		{
			this.CreateSprites();
			this.bool_0 = true;
			this.ApplyStateChange((GEnum124)0, bool_7);
		}
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x000C0220 File Offset: 0x000BE420
	internal virtual void ApplyStateChange(GEnum124 genum124_1, bool bool_7)
	{
		GClass675.GClass678 gclass = new GClass675.GClass678();
		gclass.bool_0 = bool_7;
		gclass.gclass675_0 = this;
		if (this.genum124_0 <= (GEnum124)0)
		{
			if (this.list_0[0].float_3 != 0f)
			{
				this.list_0.ForEach(new Action<GClass1357>(gclass.method_0));
			}
		}
		else if (genum124_1 <= (GEnum124)0)
		{
			int num = (this.genum124_0 >= (GEnum124)2) ? this.list_0.Count : this.int_4;
			for (int i = 0; i < num; i++)
			{
				this.list_0[i].method_14((!gclass.bool_0) ? 200 : 0);
			}
		}
		this.method_13();
		if ((this.genum124_0 >= (GEnum124)2 && genum124_1 < (GEnum124)2) || (this.genum124_0 < (GEnum124)2 && genum124_1 >= (GEnum124)2))
		{
			float num2 = (float)(GClass675.bool_6 ? -3 : 0);
			float num3 = (float)(this.method_2() ? 75 : 5);
			if (this.genum124_0 >= (GEnum124)2)
			{
				this.int_2 = this.list_0.Count;
				this.int_3 = this.list_1.Count;
				GStruct88 gstruct = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 30);
				for (int j = 0; j < GClass675.int_0; j++)
				{
					GClass1360 gclass2 = new GClass1360(GClass675.gclass1380_1, (GEnum196)6, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, this.gclass1367_0.float_0, true, gstruct, this.gclass1051_0)
					{
						gstruct84_2 = new GStruct84(0.6f, 0.6f),
						object_0 = new GStruct84(this.float_0 + num3 + ((float)j + 0.5f) * ((float)GClass675.gclass1380_1.method_2() * 0.625f) * 0.6f, num2 + 18f),
						bool_7 = true,
						float_3 = 0f
					};
					if (!GClass675.bool_6)
					{
						gclass2.float_2 = 0.35f;
					}
					this.list_0.Add(gclass2);
				}
				for (int k = 0; k < GClass675.int_0; k++)
				{
					GClass1360 gclass3 = new GClass1360(GClass675.gclass1380_1, (GEnum196)6, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, this.gclass1367_0.float_0 + 1E-06f, true, GStruct88.White, this.gclass1051_0)
					{
						gstruct84_2 = new GStruct84(0.6f, 0.6f),
						object_0 = new GStruct84(this.float_0 + num3 + ((float)k + 0.5f) * ((float)GClass675.gclass1380_1.method_2() * 0.625f) * 0.6f, num2 + 18f)
					};
					if (GClass675.bool_6)
					{
						gclass3.int_3 = -(gclass3.int_7 * k);
					}
					else
					{
						gclass3.float_2 = 0f;
					}
					this.list_0.Add(gclass3);
					this.list_1.Add(gclass3);
				}
				for (int l = 0; l < this.list_0.Count; l++)
				{
					GClass1360 gclass4 = this.list_0[l] as GClass1360;
					if (l >= this.int_4 && (l < this.int_2 || l >= this.int_2 + GClass675.int_0))
					{
						gclass4.FadeIn((!gclass.bool_0) ? 300 : 0, (GEnum264)0, 0);
					}
				}
				this.method_9(gclass.bool_0);
			}
			else
			{
				for (int m = 0; m < this.list_0.Count; m++)
				{
					GClass1360 gclass5 = this.list_0[m] as GClass1360;
					if (m >= this.int_4)
					{
						gclass5.method_15((!gclass.bool_0) ? 300 : 0, (GEnum264)0, 0);
					}
				}
				int num4 = this.int_2 + GClass675.int_0 * 2;
				for (int n = this.int_2; n < num4; n++)
				{
					this.list_0[n].bool_0 = false;
				}
				this.list_0.RemoveRange(this.int_2, GClass675.int_0 * 2);
				this.list_1.RemoveRange(this.int_3, GClass675.int_0);
				this.double_0 = -1.0;
			}
		}
		if ((this.genum124_0 >= (GEnum124)3 && genum124_1 < (GEnum124)3) || (this.genum124_0 < (GEnum124)3 && genum124_1 >= (GEnum124)3))
		{
			if (this.genum124_0 >= (GEnum124)3)
			{
				if (this.gclass1371_0 != null)
				{
					this.gclass1371_0.bool_7 = false;
					this.gclass1371_0.method_14((!gclass.bool_0) ? 1000 : 0);
					this.gclass1371_0.int_8 = 100;
					this.gclass1371_0.method_38(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), (!gclass.bool_0) ? 300 : 0, false, (GEnum264)0);
				}
			}
			else if (this.gclass1371_0 != null)
			{
				this.gclass1371_0.bool_7 = true;
				this.gclass1371_0.int_8 = 500;
				this.gclass1371_0.method_38(new GStruct88(50, 50, 50, byte.MaxValue), (!gclass.bool_0) ? 300 : 0, false, (GEnum264)0);
			}
			this.method_13();
		}
		this.method_30((!gclass.bool_0) ? 300 : 0);
		if (this.genum124_0 == (GEnum124)4)
		{
			this.list_1.ForEach(new Action<GClass1360>(GClass675.GClass677.Instance.method_0));
			return;
		}
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_1));
	}

	// Token: 0x060023D6 RID: 9174 RVA: 0x000C0794 File Offset: 0x000BE994
	internal virtual void OnStateChanged(GEnum124 genum124_1)
	{
		if (!this.bool_0 && this.method_20())
		{
			this.method_23(false);
		}
		if (genum124_1 <= (GEnum124)0)
		{
			if (!this.method_3() && this.gclass675_0 != null)
			{
				this.vector2d_0 = this.gclass675_0.vector2d_0;
				return;
			}
		}
		else if (this.genum124_0 <= (GEnum124)0)
		{
			this.method_6();
		}
	}

	// Token: 0x060023D7 RID: 9175 RVA: 0x0001C507 File Offset: 0x0001A707
	internal GEnum124 method_24()
	{
		return this.genum124_0;
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x000C07F0 File Offset: 0x000BE9F0
	internal void method_25(GEnum124 genum124_1)
	{
		if (this.genum124_0 != genum124_1)
		{
			GEnum124 genum124_2 = this.genum124_0;
			this.genum124_0 = genum124_1;
			if (this.bool_0)
			{
				this.ApplyStateChange(genum124_2, false);
			}
			this.OnStateChanged(genum124_2);
		}
	}

	// Token: 0x060023D9 RID: 9177 RVA: 0x0001C50F File Offset: 0x0001A70F
	internal bool method_26()
	{
		return this.gclass1360_0 != null && this.gclass1360_0.float_3 == 1f;
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x0001C52D File Offset: 0x0001A72D
	internal void method_27(GStruct88 gstruct88_14, int int_5)
	{
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.method_39(gstruct88_14, int_5);
		}
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x0001C544 File Offset: 0x0001A744
	internal void method_28(GStruct88 gstruct88_14, int int_5)
	{
		this.gstruct88_13 = gstruct88_14;
		this.method_29(int_5);
	}

	// Token: 0x060023DC RID: 9180 RVA: 0x0001C554 File Offset: 0x0001A754
	private void method_29(int int_5)
	{
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.method_38(this.gstruct88_13, int_5, false, (GEnum264)0);
		}
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x000C082C File Offset: 0x000BEA2C
	private void method_30(int int_5)
	{
		GEnum124 genum = this.genum124_0;
		if (genum != (GEnum124)3)
		{
			if (genum == (GEnum124)4)
			{
				this.method_5(GClass675.gstruct88_7);
			}
			else
			{
				this.method_5(this.method_0() ? GClass675.gstruct88_3 : GClass675.gstruct88_4);
			}
		}
		else
		{
			this.method_5(GClass675.gstruct88_5);
		}
		this.method_28(this.method_4(), int_5);
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x0001C573 File Offset: 0x0001A773
	private void method_31()
	{
		if (this.gclass1371_0 != null)
		{
			this.gclass1371_0.genum203_0 = (GEnum203)3;
		}
	}

	// Token: 0x040018CE RID: 6350
	internal static readonly int int_0 = 10;

	// Token: 0x040018CF RID: 6351
	internal static GStruct88 gstruct88_0 = new GStruct88(163, 240, 44, byte.MaxValue);

	// Token: 0x040018D0 RID: 6352
	internal static GStruct88 gstruct88_1 = new GStruct88(35, 50, 143, byte.MaxValue);

	// Token: 0x040018D1 RID: 6353
	internal static GStruct88 gstruct88_2 = new GStruct88(35, 90, 193, byte.MaxValue);

	// Token: 0x040018D2 RID: 6354
	internal static GStruct88 gstruct88_3 = new GStruct88(233, 104, 0, 240);

	// Token: 0x040018D3 RID: 6355
	internal static GStruct88 gstruct88_4 = new GStruct88(235, 73, 153, 240);

	// Token: 0x040018D4 RID: 6356
	internal static GStruct88 gstruct88_5 = new GStruct88(0, 150, 236, 240);

	// Token: 0x040018D5 RID: 6357
	internal static GStruct88 gstruct88_6 = GClass1607.smethod_1(GClass675.gstruct88_5, 0.3f);

	// Token: 0x040018D6 RID: 6358
	internal static GStruct88 gstruct88_7 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 220);

	// Token: 0x040018D7 RID: 6359
	internal static GStruct88 gstruct88_8 = new GStruct88(GStruct88.MediumSlateBlue.R, GStruct88.MediumSlateBlue.G, GStruct88.MediumSlateBlue.B, 240);

	// Token: 0x040018D8 RID: 6360
	public static GStruct88 gstruct88_9;

	// Token: 0x040018D9 RID: 6361
	public static GStruct88 gstruct88_10;

	// Token: 0x040018DA RID: 6362
	public static GStruct88 gstruct88_11;

	// Token: 0x040018DB RID: 6363
	internal GClass1051 gclass1051_0;

	// Token: 0x040018DC RID: 6364
	internal int int_1 = -1;

	// Token: 0x040018DD RID: 6365
	internal bool bool_0;

	// Token: 0x040018DE RID: 6366
	private float float_0;

	// Token: 0x040018DF RID: 6367
	private bool bool_1;

	// Token: 0x040018E0 RID: 6368
	private bool bool_2;

	// Token: 0x040018E1 RID: 6369
	private bool bool_3;

	// Token: 0x040018E2 RID: 6370
	internal GClass675 gclass675_0;

	// Token: 0x040018E3 RID: 6371
	internal GClass675 gclass675_1;

	// Token: 0x040018E4 RID: 6372
	public bool bool_4;

	// Token: 0x040018E5 RID: 6373
	public bool bool_5;

	// Token: 0x040018E6 RID: 6374
	private int int_2;

	// Token: 0x040018E7 RID: 6375
	private int int_3;

	// Token: 0x040018E8 RID: 6376
	private double double_0 = -1.0;

	// Token: 0x040018E9 RID: 6377
	private GStruct88 gstruct88_12;

	// Token: 0x040018EA RID: 6378
	protected List<GClass1357> list_0;

	// Token: 0x040018EB RID: 6379
	internal GClass1360 gclass1360_0;

	// Token: 0x040018EC RID: 6380
	internal GClass1367 gclass1367_0;

	// Token: 0x040018ED RID: 6381
	internal GClass1367 gclass1367_1;

	// Token: 0x040018EE RID: 6382
	private GClass1367 gclass1367_2;

	// Token: 0x040018EF RID: 6383
	internal GClass1360 gclass1360_1;

	// Token: 0x040018F0 RID: 6384
	private static GClass1413 gclass1413_0 = new GClass1413(GEnum201.Scale, 1f, 1.1f, 0, 300, (GEnum264)1);

	// Token: 0x040018F1 RID: 6385
	internal List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x040018F2 RID: 6386
	private GEnum149? nullable_0;

	// Token: 0x040018F3 RID: 6387
	protected static GClass1380 gclass1380_0;

	// Token: 0x040018F4 RID: 6388
	protected static GClass1380 gclass1380_1;

	// Token: 0x040018F5 RID: 6389
	internal GClass1360 gclass1360_2;

	// Token: 0x040018F6 RID: 6390
	private GClass1371 gclass1371_0;

	// Token: 0x040018F7 RID: 6391
	public int int_4;

	// Token: 0x040018F8 RID: 6392
	internal float float_1;

	// Token: 0x040018F9 RID: 6393
	internal Vector2d vector2d_0 = GClass675.smethod_0();

	// Token: 0x040018FA RID: 6394
	internal static bool bool_6;

	// Token: 0x040018FB RID: 6395
	protected GEnum124 genum124_0;

	// Token: 0x040018FC RID: 6396
	internal GStruct88 gstruct88_13;

	// Token: 0x02000498 RID: 1176
	[Serializable]
	public sealed class GClass677
	{
		// Token: 0x060023E1 RID: 9185 RVA: 0x0001C589 File Offset: 0x0001A789
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.gstruct88_0 = GClass675.gstruct88_9;
		}

		// Token: 0x040018FD RID: 6397
		public static readonly GClass675.GClass677 Instance = new GClass675.GClass677();

		// Token: 0x040018FE RID: 6398
		public static Action<GClass1360> action;
	}

	// Token: 0x02000499 RID: 1177
	public sealed class GClass678
	{
		// Token: 0x060023E4 RID: 9188 RVA: 0x0001C5A2 File Offset: 0x0001A7A2
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15((!this.bool_0) ? 200 : 0, (GEnum264)0, 0);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000C0A20 File Offset: 0x000BEC20
		internal void method_1(GClass1360 gclass1360_0)
		{
			GStruct88 gstruct;
			if (this.gclass675_0.genum124_0 > (GEnum124)2)
			{
				if (gclass1360_0 != this.gclass675_0.gclass1367_1)
				{
					if (gclass1360_0 != this.gclass675_0.gclass1367_0)
					{
						gstruct = GClass675.gstruct88_10;
						goto IL_3F;
					}
				}
				gstruct = GClass675.gstruct88_11;
			}
			else
			{
				gstruct = GClass675.gstruct88_10;
			}
			IL_3F:
			GStruct88 gstruct88_ = gstruct;
			gclass1360_0.gstruct88_0 = gstruct88_;
		}

		// Token: 0x040018FF RID: 6399
		public bool bool_0;

		// Token: 0x04001900 RID: 6400
		public GClass675 gclass675_0;
	}

	// Token: 0x0200049A RID: 1178
	public sealed class GClass679
	{
		// Token: 0x060023E7 RID: 9191 RVA: 0x000C0A74 File Offset: 0x000BEC74
		internal void method_0(GClass1357 gclass1357_0)
		{
			if (gclass1357_0.object_0 is GStruct84 && gclass1357_0 != this.gclass675_0.gclass1360_2 && gclass1357_0 != this.gclass675_0.gclass1360_1 && gclass1357_0 != this.gclass675_0.gclass1371_0)
			{
				GStruct84 gstruct = (GStruct84)gclass1357_0.object_0;
				gstruct.X += this.float_0;
				gclass1357_0.object_0 = gstruct;
			}
		}

		// Token: 0x04001901 RID: 6401
		public GClass675 gclass675_0;

		// Token: 0x04001902 RID: 6402
		public float float_0;
	}
}
