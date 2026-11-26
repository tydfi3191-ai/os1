using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x0200097D RID: 2429
public sealed class GClass1279 : IDisposable, ICloneable, IComparable<GClass1279>
{
	// Token: 0x0600442B RID: 17451 RVA: 0x001BB6A0 File Offset: 0x001B98A0
	internal GClass1279()
	{
	}

	// Token: 0x0600442C RID: 17452 RVA: 0x001BB718 File Offset: 0x001B9918
	internal GClass1279(int int_7, string string_11 = null)
	{
		this.bool_4 = false;
		this.int_1 = int_7;
		this.method_1(string_11 ?? GClass1279.string_9);
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x00030CBB File Offset: 0x0002EEBB
	internal GClass1279(string string_11) : this(-1, string_11)
	{
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x00030CC5 File Offset: 0x0002EEC5
	internal GClass1279(GClass1282 gclass1282_0) : this(gclass1282_0, null)
	{
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x001BB7B0 File Offset: 0x001B99B0
	internal GClass1279(GClass1282 gclass1282_0, GClass1283 gclass1283_0)
	{
		this.bool_4 = gclass1282_0.bool_0;
		this.bool_1 = true;
		this.method_10(gclass1282_0);
		if (gclass1283_0 != null)
		{
			this.method_11(gclass1283_0);
		}
	}

	// Token: 0x06004430 RID: 17456 RVA: 0x00030CCF File Offset: 0x0002EECF
	internal static string smethod_0()
	{
		return Path.Combine(GClass527.smethod_3(), "Data", "a");
	}

	// Token: 0x06004431 RID: 17457 RVA: 0x00030CE5 File Offset: 0x0002EEE5
	public string method_0()
	{
		return this.string_6;
	}

	// Token: 0x06004432 RID: 17458 RVA: 0x00030CED File Offset: 0x0002EEED
	public void method_1(string string_11)
	{
		this.string_6 = string_11;
		this.string_4 = string_11.Replace(' ', '_');
	}

	// Token: 0x06004433 RID: 17459 RVA: 0x00030D06 File Offset: 0x0002EF06
	internal double method_2()
	{
		if (this.bool_5 && this.int_4 > 0)
		{
			return Math.Pow((double)this.int_4, 0.4) * 0.195;
		}
		return 0.0;
	}

	// Token: 0x06004434 RID: 17460 RVA: 0x001BB84C File Offset: 0x001B9A4C
	private void method_3()
	{
		GStruct84 gstruct = this.gstruct84_0;
		GStruct84 gstruct84_ = new GStruct84(23f, 23f);
		float float_ = (this.gclass1360_2 != null) ? (this.gclass1360_2.float_0 + 1E-06f) : 0f;
		if (this.gclass1371_0 != null)
		{
			this.gclass1371_0.gstruct84_0 = gstruct + gstruct84_;
			if (this.gclass1371_0.GetTexture() == null)
			{
				this.gclass1371_0.method_55(new GDelegate130(this.method_25));
			}
			this.gclass1371_0.float_2 = 74f / (float)Math.Max(this.gclass1371_0.int_7, this.gclass1371_0.int_6);
		}
		else
		{
			this.gclass1371_0 = this.method_4(gstruct + gstruct84_, float_, 74f);
			if (this.list_0 != null)
			{
				this.list_0.Add(this.gclass1371_0);
			}
		}
		this.gclass1371_0.gstruct84_1 = this.gstruct84_0 + gstruct84_;
		this.gclass1371_0.genum275_0 = GEnum275.Centre;
	}

	// Token: 0x06004435 RID: 17461 RVA: 0x001BB954 File Offset: 0x001B9B54
	internal GClass1371 method_4(GStruct84 gstruct84_1, float float_3, float float_4)
	{
		GClass1279.GClass1281 createAvatarClosure = new GClass1279.GClass1281();
		createAvatarClosure.float_0 = float_4;
		bool flag = this.int_1 == GClass1187.gclass1279_0.int_1;
		string text = this.method_6();
		createAvatarClosure.gclass1371_0 = ((text != null) ? new GClass1371("nekiosu-profile-picture", text, 0, gstruct84_1, float_3) : new GClass1371((this.int_1 < 0) ? null : string.Format((this.int_1 == GClass1187.gclass1279_0.int_1) ? GClass1285.smethod_17() : GClass1285.smethod_16(), this.int_1), Path.Combine(GClass1279.smethod_0(), this.int_1.ToString()), (!flag) ? 500 : 0, gstruct84_1, float_3));
		createAvatarClosure.gclass1371_0.method_55(delegate
		{
			createAvatarClosure.gclass1371_0.float_2 = createAvatarClosure.float_0 / (float)Math.Max(createAvatarClosure.gclass1371_0.int_7, createAvatarClosure.gclass1371_0.int_6);
		});
		return createAvatarClosure.gclass1371_0;
	}

	// Token: 0x06004436 RID: 17462 RVA: 0x001BBA40 File Offset: 0x001B9C40
	public bool method_5(GClass1371 gclass1371_1, float float_3)
	{
		gclass1371_1.genum275_0 = GEnum275.Centre;
		string text = this.method_6();
		if (text != null)
		{
			gclass1371_1.method_54(text);
			gclass1371_1.method_52("nekiosu-profile-picture");
		}
		else
		{
			gclass1371_1.method_52((this.int_1 <= 0) ? null : string.Format((this.int_1 == GClass1187.gclass1279_0.int_1) ? GClass1285.smethod_17() : GClass1285.smethod_16(), this.int_1));
			gclass1371_1.method_54(Path.Combine(GClass1279.smethod_0(), this.int_1.ToString()));
		}
		gclass1371_1.float_9 = float_3;
		return gclass1371_1.genum203_0 == (GEnum203)0;
	}

	// Token: 0x06004437 RID: 17463 RVA: 0x001BBAE0 File Offset: 0x001B9CE0
	private string method_6()
	{
		if (this != GClass1187.gclass1279_0)
		{
			return null;
		}
		string value = GClass1486.gclass1494_23.GetValue();
		if (!Class78.smethod_1(value))
		{
			return null;
		}
		return Class78.smethod_0(value);
	}

	// Token: 0x06004438 RID: 17464 RVA: 0x00030D42 File Offset: 0x0002EF42
	internal void method_7()
	{
		if (this.gclass1371_0 != null)
		{
			this.gclass1371_0.method_52(null);
			this.method_5(this.gclass1371_0, this.gclass1371_0.float_9);
		}
	}

	// Token: 0x06004439 RID: 17465 RVA: 0x001BBB14 File Offset: 0x001B9D14
	public int CompareTo(GClass1279 other)
	{
		int num = this.method_0().CompareTo(other.method_0());
		if (num != 0)
		{
			return num;
		}
		return this.int_1.CompareTo(other.int_1);
	}

	// Token: 0x0600443A RID: 17466 RVA: 0x00030D70 File Offset: 0x0002EF70
	public void Dispose()
	{
		this.method_8(false);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600443B RID: 17467 RVA: 0x001BBB4C File Offset: 0x001B9D4C
	~GClass1279()
	{
		this.method_8(true);
	}

	// Token: 0x0600443C RID: 17468 RVA: 0x001BBB7C File Offset: 0x001B9D7C
	internal void method_8(bool bool_11)
	{
		if (this.gclass1367_1 != null)
		{
			this.gclass1367_1.Dispose();
		}
		if (this.gclass1367_0 != null)
		{
			this.gclass1367_0.Dispose();
		}
		if (this.gclass1367_3 != null)
		{
			this.gclass1367_3.Dispose();
		}
		if (this.gclass1367_2 != null)
		{
			this.gclass1367_2.Dispose();
		}
	}

	// Token: 0x0600443D RID: 17469 RVA: 0x001BBBD8 File Offset: 0x001B9DD8
	internal bool method_9(bool bool_11)
	{
		if (this.bool_5 && !bool_11)
		{
			return true;
		}
		if (this.bool_6)
		{
			return false;
		}
		string text = GClass1486.gclass1494_23.GetValue() ?? string.Empty;
		if (this != GClass1187.gclass1279_0 && this.method_0().Length != 0 && !(this.method_0() == "Guest") && !(this.method_0() == text))
		{
			if (this.method_0().Length > 0)
			{
				this.bool_6 = true;
				if (this.list_0 != null)
				{
					this.gclass1360_2.method_39(GStruct88.Crimson, 3000);
					this.gclass1367_1.SetText(this.method_0());
					if (this.bool_2)
					{
						this.gclass1367_0.SetText(string.Empty);
					}
				}
			}
			else
			{
				this.method_1("Guest");
				this.float_0 = 0f;
				this.int_1 = -1;
				this.genum182_0 = (GEnum182)1;
				this.string_3 = GClass1311.smethod_0(GEnum116.Options_Online_ClickToLogin);
				this.gclass1367_1.SetText(this.method_0());
				this.gclass1367_0.SetText(this.string_3);
				this.gclass1367_2.SetText(string.Empty);
				this.gclass1360_4.SetTexture(null);
				this.method_5(this.gclass1371_0, this.gclass1371_0.float_9);
				this.method_13();
			}
			return true;
		}
		this.method_1((text.Length > 0) ? text : "Guest");
		GClass1283 currentStats = Class62.CurrentStats;
		if (currentStats != null)
		{
			this.int_1 = -1;
			this.genum182_0 = (GEnum182)1;
			if (this.list_0 != null)
			{
				this.gclass1367_1.SetText(this.method_0());
			}
			this.method_11(currentStats);
			return true;
		}
		this.float_0 = 0f;
		this.int_1 = -1;
		this.genum182_0 = (GEnum182)1;
		this.string_3 = ((text.Length > 0) ? "Click to change your username" : "Click to set your username");
		if (this.list_0 != null)
		{
			this.gclass1367_1.SetText(this.method_0());
			this.gclass1367_0.SetText(this.string_3);
			this.gclass1367_2.SetText(string.Empty);
			this.gclass1360_4.SetTexture(null);
			this.method_5(this.gclass1371_0, this.gclass1371_0.float_9);
			this.method_13();
		}
		return true;
	}

	// Token: 0x0600443E RID: 17470 RVA: 0x001BBE30 File Offset: 0x001BA030
	internal void method_10(GClass1282 gclass1282_0)
	{
		this.int_1 = gclass1282_0.int_1;
		this.method_1(gclass1282_0.string_0);
		this.int_5 = gclass1282_0.int_0;
		if (!this.bool_4 || gclass1282_0.bool_0)
		{
			this.bool_4 = gclass1282_0.bool_0;
		}
		this.int_6 = (int)gclass1282_0.byte_0;
		this.string_5 = GClass1279.string_0[(int)gclass1282_0.byte_0];
		this.float_1 = gclass1282_0.float_0;
		this.float_2 = gclass1282_0.float_1;
		this.genum182_0 = gclass1282_0.genum182_0;
		this.int_3 = gclass1282_0.int_2;
		if (!this.bool_5)
		{
			this.genum149_0 = gclass1282_0.genum149_0;
		}
		if (this.gclass1371_0 != null)
		{
			this.method_5(this.gclass1371_0, this.gclass1371_0.float_9);
		}
		this.method_12();
		this.method_19();
		if (!this.bool_9)
		{
			this.bool_9 = true;
		}
	}

	// Token: 0x0600443F RID: 17471 RVA: 0x001BBF1C File Offset: 0x001BA11C
	internal void method_11(GClass1283 gclass1283_0)
	{
		this.bool_5 = true;
		long num = this.long_1;
		double num2 = this.double_0;
		int num3 = this.int_3;
		long num4 = gclass1283_0.long_1;
		float num5 = 0f;
		while (num4 > 0L)
		{
			long num6 = GClass1279.long_0[Math.Min(GClass1279.long_0.Length - 1, (int)Math.Round((double)num5))];
			num5 += Math.Min(1f, (float)num4 / (float)num6);
			num4 -= num6;
		}
		this.float_0 = num5 + 1f;
		this.long_1 = gclass1283_0.long_0;
		this.double_0 = Math.Round((double)(gclass1283_0.float_0 * 100f), 2);
		this.int_2 = gclass1283_0.int_1;
		this.int_4 = (int)gclass1283_0.short_0;
		if (this.int_4 < 0)
		{
			this.int_4 = (int)((ushort)gclass1283_0.short_0);
		}
		this.int_3 = gclass1283_0.int_2;
		bool flag = this.genum149_0 != gclass1283_0.gclass1284_0.genum149_0;
		this.genum149_0 = gclass1283_0.gclass1284_0.genum149_0;
		if (this.list_0 != null && !this.bool_2 && (!this.bool_1 || this.gclass1360_2.bool_3) && !flag)
		{
			if (this.long_1 != num)
			{
				GClass1367 gclass = new GClass1367(((num < this.long_1) ? "+" : string.Empty) + (this.long_1 - num).ToString("0,0", GClass1187.numberFormatInfo_0), 10f, this.gclass1367_0.gstruct84_1 + new GStruct84(this.gclass1367_0.GetTextSize().X, 0f) / 2f, GStruct84.Zero, 0.98f, false, GStruct88.YellowGreen, true);
				gclass.method_67(true);
				gclass.object_0 = this;
				gclass.method_18(this.gclass1367_0.gstruct84_1 + new GStruct84(this.gclass1367_0.GetTextSize().X + 2f, 0f), 1000, (GEnum264)1);
				gclass.method_15(6000, (GEnum264)0, 0);
				this.gclass1405_0.method_11(gclass);
				this.gclass1367_4 = gclass;
			}
			if (this.double_0 != num2)
			{
				bool flag2 = num2 < this.double_0;
				GClass1367 gclass2 = new GClass1367("\n" + (flag2 ? "+" : string.Empty) + string.Format("{0:n}%", Math.Round(this.double_0 - num2, 2)), 10f, this.gclass1367_0.gstruct84_1 + new GStruct84(this.gclass1367_0.GetTextSize().X, 0f) / 2f, GStruct84.Zero, 0.98f, false, flag2 ? GStruct88.YellowGreen : GStruct88.OrangeRed, true);
				gclass2.method_67(true);
				gclass2.method_18(this.gclass1367_0.gstruct84_1 + new GStruct84(this.gclass1367_0.GetTextSize().X + 2f, 0f), 1000, (GEnum264)1);
				gclass2.object_0 = this;
				gclass2.method_15(6000, (GEnum264)0, 0);
				this.gclass1405_0.method_11(gclass2);
				this.gclass1367_4 = gclass2;
			}
			if (this.int_3 != num3 && this.int_3 > 0 && num3 > 0)
			{
				GClass1367 gclass3 = new GClass1367(((num3 > this.int_3) ? "+" : string.Empty) + (-this.int_3 + num3).ToString(), 30f, this.gclass1367_2.gstruct84_1, GStruct84.Zero, 0.976f, true, GStruct88.White, false);
				gclass3.method_67(true);
				gclass3.genum275_0 = GEnum275.TopRight;
				gclass3.method_21(new GStruct84(0f, -19f), 1000, (GEnum264)1);
				gclass3.object_0 = this;
				gclass3.method_15(4000, (GEnum264)0, 0);
				this.gclass1405_0.method_11(gclass3);
				this.gclass1367_4 = gclass3;
			}
		}
		this.string_1 = gclass1283_0.gclass1284_0.string_1;
		this.int_0 = gclass1283_0.gclass1284_0.int_0;
		this.string_2 = gclass1283_0.gclass1284_0.string_0;
		this.genum148_0 = gclass1283_0.gclass1284_0.genum148_0;
		this.genum181_0 = gclass1283_0.gclass1284_0.genum181_0;
		if (this.gclass1360_4 != null && (this.gclass1360_4.GetTexture() == null || flag))
		{
			this.gclass1360_4.SetTexture(this.method_16());
		}
		switch (gclass1283_0.gclass1284_0.genum181_0)
		{
		case GEnum181.Afk:
			this.gstruct88_0 = new GStruct88(10, 10, 10);
			goto IL_5DE;
		case GEnum181.Playing:
		case GEnum181.Paused:
			this.gstruct88_0 = new GStruct88(140, 160, 160);
			goto IL_5DE;
		case GEnum181.Editing:
			this.gstruct88_0 = new GStruct88(160, 60, 60);
			goto IL_5DE;
		case GEnum181.Modding:
			this.gstruct88_0 = new GStruct88(60, 160, 60);
			goto IL_5DE;
		case GEnum181.Multiplayer:
		case GEnum181.Lobby:
			this.gstruct88_0 = new GStruct88(164, 108, 28);
			goto IL_5DE;
		case GEnum181.Watching:
			this.gstruct88_0 = new GStruct88(60, 60, 160);
			goto IL_5DE;
		case GEnum181.Testing:
			this.gstruct88_0 = new GStruct88(160, 60, 160);
			goto IL_5DE;
		case GEnum181.Submitting:
			this.gstruct88_0 = new GStruct88(139, 238, 180);
			goto IL_5DE;
		case GEnum181.Multiplaying:
			this.gstruct88_0 = new GStruct88(221, 190, 0);
			goto IL_5DE;
		}
		this.gstruct88_0 = new GStruct88(10, 29, 75);
		IL_5DE:
		if (!this.bool_1)
		{
			this.gstruct88_0 = new GStruct88(1, 1, 1);
		}
		string a = string.Format("{1:HH:mm} @ {3}\n{0} {4}", new object[]
		{
			this.genum181_0,
			DateTime.UtcNow.AddHours((double)this.int_5),
			((this.int_5 >= 0) ? "+" : string.Empty) + this.int_5.ToString(),
			this.string_5,
			this.string_1
		});
		bool flag3 = a != this.string_8;
		this.string_8 = a;
		if (flag3)
		{
			this.method_14();
		}
		this.bool_2 = false;
		this.method_19();
		this.method_12();
		this.bool_6 = false;
	}

	// Token: 0x06004440 RID: 17472 RVA: 0x001BC5CC File Offset: 0x001BA7CC
	private void method_12()
	{
		if (!this.bool_5)
		{
			this.string_3 = string.Empty;
		}
		else
		{
			if (this.int_4 > 0)
			{
				this.string_3 = string.Format(GClass1187.numberFormatInfo_0, "Performance:{0}pp\nAccuracy:{1:0.00}%\n" + (this.bool_1 ? "Play Count: {2} (Lv{3:0})" : "Lv{3}"), new object[]
				{
					this.int_4.ToString("#,0", GClass1187.numberFormatInfo_0),
					this.double_0,
					this.int_2,
					(int)this.float_0,
					this.int_4
				});
			}
			else if (this.long_1 > 0L)
			{
				float num = (float)this.long_1;
				string str = string.Empty;
				if (num > 1E+09f)
				{
					str = "b";
					num /= 1E+09f;
				}
				else if (num > 1000000f)
				{
					str = "m";
					num /= 1000000f;
				}
				else if (num > 0f)
				{
					str = "k";
					num /= 1000f;
				}
				string text = ((num % 1f != 0f) ? num.ToString("#,0.0", GClass1187.numberFormatInfo_0) : num.ToString("#,0", GClass1187.numberFormatInfo_0)) + str;
				this.string_3 = string.Format(GClass1187.numberFormatInfo_0, "Score:{0}\nAccuracy:{1:0.00}%\n" + (this.bool_1 ? "Play Count: {2} (Lv{3:0})" : "Lv{3}"), new object[]
				{
					text,
					this.double_0,
					this.int_2,
					(int)this.float_0
				});
			}
			else
			{
				this.string_3 = GClass1311.smethod_0(GEnum116.User_Neverplayed);
			}
			this.string_7 = ((this.int_3 == 0) ? string.Empty : ("#" + this.int_3.ToString()));
		}
		if (this.list_0 != null)
		{
			this.gclass1367_0.SetText(this.string_3);
			this.gclass1367_1.SetText(this.method_0());
			if (this.gclass1367_3 != null)
			{
				this.gclass1367_3.SetText(this.string_8);
			}
			this.method_13();
			this.gclass1367_2.SetText(this.string_7);
		}
	}

	// Token: 0x06004441 RID: 17473 RVA: 0x00030D7F File Offset: 0x0002EF7F
	private void method_13()
	{
		if (this.gclass1360_1 != null)
		{
			this.gclass1360_1.int_3 = (int)(198f * (this.float_0 - (float)((int)this.float_0)));
		}
	}

	// Token: 0x06004442 RID: 17474 RVA: 0x001BC824 File Offset: 0x001BAA24
	private void method_14()
	{
		if (this.bool_7 && this.gclass1367_3 != null)
		{
			this.gclass1367_0.method_15(100, (GEnum264)0, 0);
			this.gclass1367_3.FadeIn(100, (GEnum264)0, 0);
			this.gclass1367_3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 4000, GClass1187.int_2 + 5000, (GEnum264)0));
			this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 4000, GClass1187.int_2 + 5000, (GEnum264)0));
		}
	}

	// Token: 0x06004443 RID: 17475 RVA: 0x001BC8D4 File Offset: 0x001BAAD4
	internal bool method_15(GStruct84 gstruct84_1, bool bool_11, int int_7)
	{
		this.bool_1 = bool_11;
		this.gstruct84_0 = gstruct84_1;
		if (this.list_0 == null)
		{
			this.list_0 = new List<GClass1360>();
			float num = 0.92f + (float)int_7 * 0.0001f;
			GStruct84 gstruct84_2 = new GStruct84(-4f, -4f);
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("user-bg", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_1 + gstruct84_2, num, true, new GStruct88(this.gstruct88_0.R, this.gstruct88_0.G, this.gstruct88_0.B, this.bool_7 ? 200 : 0), null);
			this.gclass1360_2.method_2(delegate(object sender, EventArgs e)
			{
				GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			});
			this.list_0.Add(this.gclass1360_2);
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("user-border", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_1 + gstruct84_2, num + 2E-06f, true, new GStruct88(0, 0, 0, this.bool_7 ? byte.MaxValue : 0), null);
			this.list_0.Add(this.gclass1360_3);
			this.gclass1367_1 = new GClass1367(this.method_0(), 14f, gstruct84_1 + new GStruct84(48f, -2f), GStruct84.Zero, num + 3E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.bool_7 ? byte.MaxValue : 0), true);
			this.list_0.Add(this.gclass1367_1);
			this.gclass1367_1.method_67(true);
			this.gclass1367_0 = new GClass1367(this.string_3, 10f, gstruct84_1 + new GStruct84(48f, 12f), new GStruct84(150f, 33f), num + 3E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.bool_7 ? byte.MaxValue : 0), true);
			this.gclass1367_0.method_67(true);
			this.gclass1367_0.int_0 = 2;
			this.list_0.Add(this.gclass1367_0);
			this.gclass1367_2 = new GClass1367(this.string_7, 36f, gstruct84_1 + new GStruct84(204f, (float)(this.bool_1 ? 14 : 7)), GStruct84.Zero, num + 1E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.bool_7 ? byte.MaxValue : 0), false);
			this.gclass1367_2.genum275_0 = GEnum275.TopRight;
			this.gclass1367_2.method_67(true);
			this.list_0.Add(this.gclass1367_2);
			this.gclass1360_4 = new GClass1360(this.method_16(), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_1 + new GStruct84(176f, 0f), num + 2E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.bool_7 ? 70 : 0), null)
			{
				int_0 = 1
			};
			this.list_0.Add(this.gclass1360_4);
			this.method_3();
			if (this.bool_1)
			{
				this.gclass1367_3 = new GClass1367(this.string_8, 10f, gstruct84_1 + new GStruct84(48f, 12f), new GStruct84(150f, 32f), num + 4E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0), true);
				this.gclass1367_3.method_67(true);
				this.gclass1367_3.int_0 = 1;
				this.list_0.Add(this.gclass1367_3);
			}
			else
			{
				this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("levelbar-bg", (GEnum199)1, null), gstruct84_1, num + 3E-06f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, (!this.bool_7 || bool_11) ? 0 : byte.MaxValue));
				this.gclass1360_0.gstruct84_5 = new GStruct84(-120f, -62f);
				this.list_0.Add(this.gclass1360_0);
				this.gclass1360_0.int_0 = 1;
				this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("levelbar", (GEnum199)1, null), gstruct84_1, num + 3.5E-06f, true, new GStruct88(252, 184, 6, (!this.bool_7 || bool_11) ? 0 : byte.MaxValue));
				this.gclass1360_1.gstruct84_5 = new GStruct84(-120f, -62f);
				this.method_13();
				this.list_0.Add(this.gclass1360_1);
				this.gclass1360_1.int_0 = 1;
				this.gclass1360_0.bool_7 = true;
				this.gclass1360_0.float_3 = 0.4f;
				this.gclass1360_1.bool_7 = true;
				this.gclass1360_1.float_3 = 0.7f;
				this.gclass1360_2.bool_7 = true;
				this.gstruct88_0 = (this.gclass1360_2.gstruct88_0 = new GStruct88(1, 1, 1));
				this.gclass1360_3.method_8(true);
			}
			this.gclass1360_2.method_34(new EventHandler(this.method_21));
			this.gclass1360_2.method_36(new EventHandler(this.method_20));
			this.method_19();
			return true;
		}
		GStruct84 gstruct84_3 = this.list_0[0].gstruct84_0;
		bool flag = false;
		foreach (GClass1360 gclass in this.list_0)
		{
			GStruct84 gstruct84_4 = gstruct84_1 + (gclass.gstruct84_0 - gstruct84_3);
			if (!(gstruct84_4 == gclass.gstruct84_1) || gclass.list_0.Count != 0)
			{
				flag = true;
				if (this.bool_1 && this.bool_7 && this.gclass1405_0.float_0 > 0f && this.gclass1360_2.bool_3)
				{
					gclass.method_18(gstruct84_4, 500, (GEnum264)26);
				}
				else
				{
					gclass.method_17(gstruct84_4, 0);
				}
				gclass.gstruct84_0 = gstruct84_4;
				if (gclass.int_0 == 0)
				{
					gclass.float_3 = (this.bool_7 > false);
				}
			}
		}
		this.method_19();
		if (flag && this.gclass1367_4 != null)
		{
			if (!this.gclass1367_4.bool_3)
			{
				this.gclass1367_4 = null;
			}
			else
			{
				this.gclass1367_4.method_18(gstruct84_1 + (this.gclass1367_4.gstruct84_1 - gstruct84_3), 500, (GEnum264)1);
			}
		}
		return false;
	}

	// Token: 0x06004444 RID: 17476 RVA: 0x001BCFA4 File Offset: 0x001BB1A4
	private GClass1380 method_16()
	{
		if (this.long_1 > 0L || this.genum181_0 == GEnum181.Playing || this.genum181_0 == GEnum181.Multiplaying || this.genum181_0 == GEnum181.Testing)
		{
			switch (this.genum149_0)
			{
			case GEnum149.Osu:
				return GClass1422.smethod_1("mode-osu-small", (GEnum199)1, null);
			case GEnum149.Taiko:
				return GClass1422.smethod_1("mode-taiko-small", (GEnum199)1, null);
			case GEnum149.CatchTheBeat:
				return GClass1422.smethod_1("mode-fruits-small", (GEnum199)1, null);
			case GEnum149.OsuMania:
				return GClass1422.smethod_1("mode-mania-small", (GEnum199)1, null);
			}
		}
		return null;
	}

	// Token: 0x06004445 RID: 17477 RVA: 0x00030DAA File Offset: 0x0002EFAA
	private GStruct88 method_17()
	{
		if (!this.gclass1360_2.IsHovered())
		{
			return GClass1607.smethod_2(this.gstruct88_0, 0.2f);
		}
		return GStruct88.White;
	}

	// Token: 0x06004446 RID: 17478 RVA: 0x001BD030 File Offset: 0x001BB230
	private GStruct88 method_18()
	{
		GStruct88 result = new GStruct88((byte)Math.Min(255, (int)(this.gstruct88_0.R + 40)), (byte)Math.Min(255, (int)(this.gstruct88_0.G + 40)), (byte)Math.Min(255, (int)(this.gstruct88_0.B + 40)));
		if (!this.gclass1360_2.IsHovered())
		{
			return this.gstruct88_0;
		}
		return result;
	}

	// Token: 0x06004447 RID: 17479 RVA: 0x001BD0A4 File Offset: 0x001BB2A4
	private void method_19()
	{
		if (this.gclass1360_2 != null)
		{
			if (this.bool_7 && this.gclass1405_0.float_0 > 0f && this.gclass1360_2.bool_3)
			{
				this.gclass1360_2.method_38(this.method_18(), 300, true, (GEnum264)0);
				this.gclass1360_3.method_38(this.method_17(), 300, true, (GEnum264)0);
			}
			else
			{
				this.gclass1360_2.list_0.RemoveAll(new Predicate<GClass1413>(GClass1279.GClass1280.instance.method_0));
				this.gclass1360_2.gstruct88_0 = (this.gclass1360_2.gstruct88_1 = this.method_18());
				this.gclass1360_3.list_0.RemoveAll(new Predicate<GClass1413>(GClass1279.GClass1280.instance.method_1));
				this.gclass1360_3.gstruct88_0 = (this.gclass1360_3.gstruct88_1 = this.method_17());
			}
			if (this.int_3 > 200000)
			{
				this.gclass1367_2.method_61(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20));
			}
			if (this.int_3 > 100000)
			{
				this.gclass1367_2.method_61(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 40));
				return;
			}
			if (this.int_3 > 50000)
			{
				this.gclass1367_2.method_61(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 60));
				return;
			}
			if (this.int_3 > 1000)
			{
				this.gclass1367_2.method_61(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 80));
				return;
			}
			if (this.int_3 > 10)
			{
				this.gclass1367_2.method_61(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 100));
				return;
			}
			if (this.int_3 > 1)
			{
				this.gclass1367_2.method_61(new GStruct88(244, 218, 73, 120));
				return;
			}
			this.gclass1367_2.method_61(new GStruct88(88, 171, 248, 120));
		}
	}

	// Token: 0x06004448 RID: 17480 RVA: 0x001BD2C8 File Offset: 0x001BB4C8
	private void method_20(object sender, EventArgs e)
	{
		if (this.gclass1367_3 != null)
		{
			this.gclass1367_0.FadeIn(100, (GEnum264)0, 0);
			this.gclass1367_0.bool_3 = true;
			this.gclass1367_3.method_15(100, (GEnum264)0, 0);
		}
		this.gclass1360_3.method_38(this.method_17(), 200, false, (GEnum264)0);
		this.gclass1360_2.method_38(this.method_18(), 200, false, (GEnum264)0);
	}

	// Token: 0x06004449 RID: 17481 RVA: 0x001BD33C File Offset: 0x001BB53C
	private void method_21(object sender, EventArgs e)
	{
		if (this.gclass1367_3 != null)
		{
			this.gclass1367_0.method_15(100, (GEnum264)0, 0);
			this.gclass1367_3.FadeIn(100, (GEnum264)0, 0);
			this.gclass1367_3.bool_3 = true;
		}
		GClass1519.smethod_19(null, "click-short", 1f, false);
		this.gclass1360_3.method_38(this.method_17(), 200, false, (GEnum264)0);
		this.gclass1360_2.method_38(this.method_18(), 200, false, (GEnum264)0);
	}

	// Token: 0x0600444A RID: 17482 RVA: 0x00030DCF File Offset: 0x0002EFCF
	internal void method_22()
	{
		this.method_9(true);
	}

	// Token: 0x0600444B RID: 17483 RVA: 0x001BD3C8 File Offset: 0x001BB5C8
	internal void Hide()
	{
		this.bool_7 = false;
		if (this.list_0 != null)
		{
			this.gclass1360_2.method_8(true);
			this.gclass1360_3.method_8(true);
			this.gclass1367_0.method_8(true);
			this.gclass1367_3.method_8(true);
			this.gclass1367_1.method_8(true);
			this.gclass1371_0.method_8(true);
			this.gclass1367_2.method_8(true);
			this.gclass1360_4.method_8(true);
		}
	}

	// Token: 0x0600444C RID: 17484 RVA: 0x001BD444 File Offset: 0x001BB644
	internal void Show()
	{
		this.bool_7 = true;
		if (this.list_0 != null)
		{
			this.gclass1360_2.method_8(false);
			this.gclass1360_3.method_8(false);
			this.gclass1367_0.method_8(false);
			this.gclass1367_1.method_8(false);
			this.gclass1371_0.method_8(false);
			this.gclass1367_2.method_8(false);
			this.gclass1360_4.method_8(false);
			this.gclass1367_3.method_8(false);
		}
	}

	// Token: 0x0600444D RID: 17485 RVA: 0x00030DD9 File Offset: 0x0002EFD9
	public void method_23(bool bool_11)
	{
		this.list_0[0].bool_1 = bool_11;
	}

	// Token: 0x0600444E RID: 17486 RVA: 0x00030DED File Offset: 0x0002EFED
	public object Clone()
	{
		GClass1279 gclass = base.MemberwiseClone() as GClass1279;
		gclass.method_24();
		return gclass;
	}

	// Token: 0x0600444F RID: 17487 RVA: 0x00030E00 File Offset: 0x0002F000
	private void method_24()
	{
		this.list_0 = null;
		this.gclass1371_0 = null;
	}

	// Token: 0x06004450 RID: 17488 RVA: 0x00030E10 File Offset: 0x0002F010
	private void method_25()
	{
		this.gclass1371_0.float_2 = 74f / (float)Math.Max(this.gclass1371_0.int_7, this.gclass1371_0.int_6);
	}

	// Token: 0x04003218 RID: 12824
	internal static readonly long[] long_0 = new long[]
	{
		30000L,
		100000L,
		210000L,
		360000L,
		550000L,
		780000L,
		1050000L,
		1360000L,
		1710000L,
		2100000L,
		2530000L,
		3000000L,
		3510000L,
		4060000L,
		4650000L,
		5280000L,
		5950000L,
		6660000L,
		7410000L,
		8200000L,
		9030000L,
		9900000L,
		10810000L,
		11760000L,
		12750000L,
		13780000L,
		14850000L,
		15960000L,
		17110000L,
		18300000L,
		19530000L,
		20800000L,
		22110000L,
		23460000L,
		24850000L,
		26280000L,
		27750000L,
		29260000L,
		30810000L,
		32400000L,
		34030000L,
		35700000L,
		37410000L,
		39160000L,
		40950000L,
		42780000L,
		44650000L,
		46560000L,
		48510000L,
		50500000L,
		52530000L,
		54600000L,
		56710000L,
		58860000L,
		61050000L,
		63280000L,
		65550000L,
		67860000L,
		70210001L,
		72600001L,
		75030002L,
		77500003L,
		80010006L,
		82560010L,
		85150019L,
		87780034L,
		90450061L,
		93160110L,
		95910198L,
		98700357L,
		101530643L,
		104401157L,
		107312082L,
		110263748L,
		113256747L,
		116292144L,
		119371859L,
		122499346L,
		125680824L,
		128927482L,
		132259468L,
		135713043L,
		139353477L,
		143298259L,
		147758866L,
		153115959L,
		160054726L,
		169808506L,
		184597311L,
		208417160L,
		248460887L,
		317675597L,
		439366075L,
		655480935L,
		1041527682L,
		1733419828L,
		2975801691L,
		5209033044L,
		9225761479L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L,
		99999999999L
	};

	// Token: 0x04003219 RID: 12825
	private static string[] string_0 = new string[]
	{
		"Unknown",
		"Oceania",
		"Europe",
		"Andorra",
		"UAE",
		"Afghanistan",
		"Antigua",
		"Anguilla",
		"Albania",
		"Armenia",
		"Netherlands Antilles",
		"Angola",
		"Antarctica",
		"Argentina",
		"American Samoa",
		"Austria",
		"Australia",
		"Aruba",
		"Azerbaijan",
		"Bosnia",
		"Barbados",
		"Bangladesh",
		"Belgium",
		"Burkina Faso",
		"Bulgaria",
		"Bahrain",
		"Burundi",
		"Benin",
		"Bermuda",
		"Brunei Darussalam",
		"Bolivia",
		"Brazil",
		"Bahamas",
		"Bhutan",
		"Bouvet Island",
		"Botswana",
		"Belarus",
		"Belize",
		"Canada",
		"Cocos Islands",
		"Congo",
		"Central African Republic",
		"Congo",
		"Switzerland",
		"Cote D'Ivoire",
		"Cook Islands",
		"Chile",
		"Cameroon",
		"China",
		"Colombia",
		"Costa Rica",
		"Cuba",
		"Cabo Verde",
		"Christmas Island",
		"Cyprus",
		"Czechia",
		"Germany",
		"Djibouti",
		"Denmark",
		"Dominica",
		"Dominican Republic",
		"Algeria",
		"Ecuador",
		"Estonia",
		"Egypt",
		"Western Sahara",
		"Eritrea",
		"Spain",
		"Ethiopia",
		"Finland",
		"Fiji",
		"Falkland Islands",
		"Micronesia, Federated States of",
		"Faroe Islands",
		"France",
		"France, Metropolitan",
		"Gabon",
		"United Kingdom",
		"Grenada",
		"Georgia",
		"French Guiana",
		"Ghana",
		"Gibraltar",
		"Greenland",
		"Gambia",
		"Guinea",
		"Guadeloupe",
		"Equatorial Guinea",
		"Greece",
		"South Georgia",
		"Guatemala",
		"Guam",
		"Guinea-Bissau",
		"Guyana",
		"Hong Kong",
		"Heard Island",
		"Honduras",
		"Croatia",
		"Haiti",
		"Hungary",
		"Indonesia",
		"Ireland",
		"Israel",
		"India",
		"British Indian Ocean Territory",
		"Iraq",
		"Iran, Islamic Republic of",
		"Iceland",
		"Italy",
		"Jamaica",
		"Jordan",
		"Japan",
		"Kenya",
		"Kyrgyzstan",
		"Cambodia",
		"Kiribati",
		"Comoros",
		"St. Kitts and Nevis",
		"Korea, Democratic People's Republic of",
		"Korea",
		"Kuwait",
		"Cayman Islands",
		"Kazakhstan",
		"Lao",
		"Lebanon",
		"St. Lucia",
		"Liechtenstein",
		"Sri Lanka",
		"Liberia",
		"Lesotho",
		"Lithuania",
		"Luxembourg",
		"Latvia",
		"Libyan Arab Jamahiriya",
		"Morocco",
		"Monaco",
		"Moldova, Republic of",
		"Madagascar",
		"Marshall Islands",
		"North Macedonia",
		"Mali",
		"Myanmar",
		"Mongolia",
		"Macau",
		"Northern Mariana Islands",
		"Martinique",
		"Mauritania",
		"Montserrat",
		"Malta",
		"Mauritius",
		"Maldives",
		"Malawi",
		"Mexico",
		"Malaysia",
		"Mozambique",
		"Namibia",
		"New Caledonia",
		"Niger",
		"Norfolk Island",
		"Nigeria",
		"Nicaragua",
		"Netherlands",
		"Norway",
		"Nepal",
		"Nauru",
		"Niue",
		"New Zealand",
		"Oman",
		"Panama",
		"Peru",
		"French Polynesia",
		"Papua New Guinea",
		"Philippines",
		"Pakistan",
		"Poland",
		"St. Pierre",
		"Pitcairn",
		"Puerto Rico",
		"Palestinian Territory",
		"Portugal",
		"Palau",
		"Paraguay",
		"Qatar",
		"Reunion",
		"Romania",
		"Russian Federation",
		"Rwanda",
		"Saudi Arabia",
		"Solomon Islands",
		"Seychelles",
		"Sudan",
		"Sweden",
		"Singapore",
		"St. Helena",
		"Slovenia",
		"Svalbard and Jan Mayen",
		"Slovakia",
		"Sierra Leone",
		"San Marino",
		"Senegal",
		"Somalia",
		"Suriname",
		"Sao Tome and Principe",
		"El Salvador",
		"Syrian Arab Republic",
		"Eswatini",
		"Turks and Caicos Islands",
		"Chad",
		"French Southern Territories",
		"Togo",
		"Thailand",
		"Tajikistan",
		"Tokelau",
		"Turkmenistan",
		"Tunisia",
		"Tonga",
		"Timor-Leste",
		"Turkiye",
		"Trinidad and Tobago",
		"Tuvalu",
		"Taiwan",
		"Tanzania",
		"Ukraine",
		"Uganda",
		"US (Island)",
		"United States",
		"Uruguay",
		"Uzbekistan",
		"Holy See",
		"St. Vincent",
		"Venezuela",
		"Virgin Islands, British",
		"Virgin Islands, U.S.",
		"Vietnam",
		"Vanuatu",
		"Wallis and Futuna",
		"Samoa",
		"Yemen",
		"Mayotte",
		"Serbia",
		"South Africa",
		"Zambia",
		"Montenegro",
		"Zimbabwe",
		"Unknown",
		"Satellite Provider",
		"Other",
		"Aland Islands",
		"Guernsey",
		"Isle of Man",
		"Jersey",
		"St. Barthelemy",
		"Saint Martin"
	};

	// Token: 0x0400321A RID: 12826
	internal double double_0;

	// Token: 0x0400321B RID: 12827
	private GStruct88 gstruct88_0 = new GStruct88(10, 29, 75);

	// Token: 0x0400321C RID: 12828
	internal int int_0;

	// Token: 0x0400321D RID: 12829
	internal string string_1 = string.Empty;

	// Token: 0x0400321E RID: 12830
	internal bool bool_0;

	// Token: 0x0400321F RID: 12831
	internal string string_2 = string.Empty;

	// Token: 0x04003220 RID: 12832
	internal GEnum148 genum148_0;

	// Token: 0x04003221 RID: 12833
	private bool bool_1;

	// Token: 0x04003222 RID: 12834
	private bool bool_2 = true;

	// Token: 0x04003223 RID: 12835
	internal int int_1;

	// Token: 0x04003224 RID: 12836
	private string string_3 = string.Empty;

	// Token: 0x04003225 RID: 12837
	internal string string_4;

	// Token: 0x04003226 RID: 12838
	internal bool bool_3;

	// Token: 0x04003227 RID: 12839
	internal bool bool_4;

	// Token: 0x04003228 RID: 12840
	internal float float_0;

	// Token: 0x04003229 RID: 12841
	private GClass1360 gclass1360_0;

	// Token: 0x0400322A RID: 12842
	private GClass1360 gclass1360_1;

	// Token: 0x0400322B RID: 12843
	internal string string_5;

	// Token: 0x0400322C RID: 12844
	private string string_6;

	// Token: 0x0400322D RID: 12845
	internal GEnum182 genum182_0;

	// Token: 0x0400322E RID: 12846
	internal int int_2;

	// Token: 0x0400322F RID: 12847
	internal GEnum149 genum149_0;

	// Token: 0x04003230 RID: 12848
	internal int int_3;

	// Token: 0x04003231 RID: 12849
	private long long_1;

	// Token: 0x04003232 RID: 12850
	private int int_4;

	// Token: 0x04003233 RID: 12851
	private string string_7;

	// Token: 0x04003234 RID: 12852
	private GClass1371 gclass1371_0;

	// Token: 0x04003235 RID: 12853
	internal GClass1360 gclass1360_2;

	// Token: 0x04003236 RID: 12854
	private GClass1360 gclass1360_3;

	// Token: 0x04003237 RID: 12855
	internal GClass1367 gclass1367_0;

	// Token: 0x04003238 RID: 12856
	internal GClass1405 gclass1405_0 = GClass1187.gclass1405_2;

	// Token: 0x04003239 RID: 12857
	private GClass1367 gclass1367_1;

	// Token: 0x0400323A RID: 12858
	private GClass1367 gclass1367_2;

	// Token: 0x0400323B RID: 12859
	internal List<GClass1360> list_0;

	// Token: 0x0400323C RID: 12860
	private GClass1367 gclass1367_3;

	// Token: 0x0400323D RID: 12861
	internal bool bool_5;

	// Token: 0x0400323E RID: 12862
	internal bool bool_6;

	// Token: 0x0400323F RID: 12863
	internal GEnum181 genum181_0;

	// Token: 0x04003240 RID: 12864
	private string string_8 = string.Empty;

	// Token: 0x04003241 RID: 12865
	internal int int_5;

	// Token: 0x04003242 RID: 12866
	internal bool bool_7 = true;

	// Token: 0x04003243 RID: 12867
	internal bool bool_8 = true;

	// Token: 0x04003244 RID: 12868
	private GClass1367 gclass1367_4;

	// Token: 0x04003245 RID: 12869
	private GClass1360 gclass1360_4;

	// Token: 0x04003246 RID: 12870
	internal static string string_9 = GClass1311.smethod_0(GEnum116.General_Loading);

	// Token: 0x04003247 RID: 12871
	internal bool bool_9;

	// Token: 0x04003248 RID: 12872
	internal float float_1;

	// Token: 0x04003249 RID: 12873
	internal float float_2;

	// Token: 0x0400324A RID: 12874
	public int int_6;

	// Token: 0x0400324B RID: 12875
	private GStruct84 gstruct84_0;

	// Token: 0x0400324C RID: 12876
	public bool bool_10 = true;

	// Token: 0x0400324D RID: 12877
	private const string string_10 = "nekiosu-profile-picture";

	// Token: 0x0200097E RID: 2430
	[Serializable]
	public sealed class GClass1280
	{
		// Token: 0x06004452 RID: 17490 RVA: 0x0001F088 File Offset: 0x0001D288
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Colour;
		}

		// Token: 0x06004453 RID: 17491 RVA: 0x0001F088 File Offset: 0x0001D288
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Colour;
		}

		// Token: 0x0400324E RID: 12878
		public static readonly GClass1279.GClass1280 instance = new GClass1279.GClass1280();

		// Token: 0x0400324F RID: 12879
		public static EventHandler eventHandler;

		// Token: 0x04003250 RID: 12880
		public static Predicate<GClass1413> predicate;

		// Token: 0x04003251 RID: 12881
		public static Predicate<GClass1413> predicate2;
	}

	// Token: 0x0200097F RID: 2431
	public sealed class GClass1281
	{
		// Token: 0x04003252 RID: 12882
		public GClass1371 gclass1371_0;

		// Token: 0x04003253 RID: 12883
		public float float_0;
	}
}
