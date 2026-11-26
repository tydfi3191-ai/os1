using System;
using System.Collections.Generic;

// Token: 0x02000911 RID: 2321
public sealed class GClass1252
{
	// Token: 0x06004201 RID: 16897 RVA: 0x0002F40D File Offset: 0x0002D60D
	internal GClass1252(string string_2)
	{
		this.method_3(string_2);
		this.gclass1051_0 = GClass1507.smethod_4();
	}

	// Token: 0x06004202 RID: 16898 RVA: 0x0002F43C File Offset: 0x0002D63C
	private bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x06004203 RID: 16899 RVA: 0x0002F444 File Offset: 0x0002D644
	private void method_1(bool bool_3)
	{
		this.bool_0 = bool_3;
		this.method_12();
	}

	// Token: 0x06004204 RID: 16900 RVA: 0x0002F453 File Offset: 0x0002D653
	internal string method_2()
	{
		return this.string_0;
	}

	// Token: 0x06004205 RID: 16901 RVA: 0x0002F45B File Offset: 0x0002D65B
	internal void method_3(string string_2)
	{
		this.string_0 = string_2;
		if (this.string_1 == null)
		{
			this.string_1 = this.method_2();
		}
	}

	// Token: 0x06004206 RID: 16902 RVA: 0x001A9524 File Offset: 0x001A7724
	internal bool method_4(GStruct84 gstruct84_2)
	{
		this.gstruct84_1 = gstruct84_2;
		bool result;
		if (result = (this.list_0 == null))
		{
			this.method_5();
		}
		else
		{
			GStruct84 gstruct = this.list_0[0].gstruct84_0;
			foreach (GClass1360 gclass in this.list_0)
			{
				GStruct84 gstruct84_3 = this.gstruct84_1 + (gclass.gstruct84_0 - gstruct);
				gclass.method_18(gstruct84_3, 500, (GEnum264)1);
			}
		}
		this.method_12();
		return result;
	}

	// Token: 0x06004207 RID: 16903 RVA: 0x0002F478 File Offset: 0x0002D678
	private void method_5()
	{
		this.method_6();
		this.method_7();
		this.method_10();
	}

	// Token: 0x06004208 RID: 16904 RVA: 0x001A95D0 File Offset: 0x001A77D0
	private void method_6()
	{
		if (this.list_0 != null)
		{
			return;
		}
		this.list_0 = new List<GClass1360>();
		List<string> list = GClass1496.smethod_2(this.method_2());
		if (list == null)
		{
			return;
		}
		int count = list.Count;
		int num = 0;
		for (int i = count - 1; i >= 0; i--)
		{
			if (GClass1507.smethod_7(list[i]) == null)
			{
				num++;
			}
		}
		this.int_0 = count - num;
	}

	// Token: 0x06004209 RID: 16905 RVA: 0x001A9634 File Offset: 0x001A7834
	private void method_7()
	{
		if (this.gclass1414_0 != null)
		{
			return;
		}
		this.gclass1414_0 = new GClass1414(string.Empty, 12f, this.gstruct84_1, 448f, 0.95f, false);
		this.gclass1414_0.gclass1367_0.gstruct88_0 = new GStruct88(200, 200, 200);
		this.gclass1414_0.bool_4 = true;
		this.gclass1414_0.float_0 = 11f + 2f * this.gstruct84_0.Y;
		this.gclass1414_0.gstruct88_0 = GStruct88.Yellow;
		this.gclass1414_0.gclass1367_0.method_57(GStruct88.Black);
		this.gclass1414_0.gclass1367_0.int_8 = 1;
		this.gclass1414_0.gclass1367_0.method_2(delegate(object sender, EventArgs e)
		{
			this.bool_1 = true;
			this.method_12();
			GClass553.smethod_0(this);
		});
		this.gclass1414_0.method_3(delegate(GClass1414 gclass1414_1, bool bool_3)
		{
			if (this.method_0())
			{
				if (this.method_2().Length > 25)
				{
					this.method_3(this.method_2().Substring(0, 25));
					this.gclass1414_0.SetText(this.method_2().Substring(0, 25));
				}
				if (this.gclass1414_0.GetText().Length > 25)
				{
					this.gclass1414_0.SetText(this.gclass1414_0.GetText().Substring(0, 25));
				}
			}
		});
		this.gclass1414_0.method_2(new GClass1414.GDelegate118(this.method_9));
		this.gclass1414_0.gclass1367_0.method_34(new EventHandler(this.method_17));
		this.gclass1414_0.gclass1367_0.method_36(new EventHandler(this.method_18));
		this.list_0.AddRange(this.gclass1414_0.list_0);
	}

	// Token: 0x0600420A RID: 16906 RVA: 0x0002F48C File Offset: 0x0002D68C
	internal void method_8()
	{
		GClass1414 gclass = this.gclass1414_0;
		if (gclass == null)
		{
			return;
		}
		gclass.Dispose();
	}

	// Token: 0x0600420B RID: 16907 RVA: 0x001A9790 File Offset: 0x001A7990
	private void method_9(GClass1414 gclass1414_1, bool bool_3)
	{
		if (this.method_0())
		{
			if (this.gclass1414_0.GetText().Length == 0)
			{
				this.method_3((this.string_1.Length > 25) ? this.string_1.Substring(0, 25) : this.string_1);
				this.method_11(this.string_1, this.method_2());
				this.string_1 = this.method_2();
				this.gclass1414_0.SetText(this.method_2());
			}
			else
			{
				this.method_11(this.string_1, this.gclass1414_0.GetText());
				this.string_1 = this.gclass1414_0.GetText();
				this.method_3(this.gclass1414_0.GetText());
			}
			this.method_1(false);
			this.method_12();
			GClass553.smethod_0(this);
		}
	}

	// Token: 0x0600420C RID: 16908 RVA: 0x0002F49E File Offset: 0x0002D69E
	private void OnClick(object sender, EventArgs e)
	{
		this.bool_1 = true;
		this.method_12();
		GClass553.smethod_0(this);
	}

	// Token: 0x0600420D RID: 16909 RVA: 0x001A9864 File Offset: 0x001A7A64
	private void method_10()
	{
		if (this.gclass1367_0 == null)
		{
			this.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.General_Rename), 10f, this.gstruct84_1 + this.gstruct84_0, 0.96f, true, GStruct88.White);
			this.gclass1367_0.bool_1 = true;
			this.gclass1367_0.method_2(delegate(object sender, EventArgs e)
			{
				this.method_1(!this.method_0());
			});
			this.gclass1367_0.genum270_0 = (GEnum270)2;
			this.gclass1367_0.gstruct84_9 = new GStruct84(35f, 11f);
			this.gclass1367_0.gstruct88_0 = GClass1252.gstruct88_1;
			this.gclass1367_0.method_57(GStruct88.Orange);
			this.gclass1367_0.int_8 = 2;
			this.gclass1367_0.method_59(GStruct88.Orange);
			this.list_0.Add(this.gclass1367_0);
			this.gstruct84_0 += new GStruct84(10f + this.gclass1367_0.gstruct84_9.X, 0f);
		}
		if (this.gclass1367_2 == null)
		{
			this.gclass1367_2 = new GClass1367("+Set", 10f, this.gstruct84_1 + this.gstruct84_0, 0.96f, true, GStruct88.White);
			this.gclass1367_2.bool_1 = true;
			this.gclass1367_2.method_2(new EventHandler(this.method_15));
			this.gclass1367_2.string_0 = GClass1311.smethod_0(GEnum116.CollectionSprites_AddSetToCollection);
			this.gclass1367_2.genum270_0 = (GEnum270)2;
			this.gclass1367_2.gstruct84_9 = new GStruct84(30f, 11f);
			this.gclass1367_2.method_57(GStruct88.Green);
			this.gclass1367_2.int_8 = 2;
			this.gclass1367_2.method_59(GStruct88.YellowGreen);
			this.list_0.Add(this.gclass1367_2);
			this.gstruct84_0 += new GStruct84(5f + this.gclass1367_2.gstruct84_9.X, 0f);
		}
		if (this.gclass1367_1 == null)
		{
			this.gclass1367_1 = new GClass1367("+", 10f, this.gstruct84_1 + this.gstruct84_0, 0.96f, true, GStruct88.White);
			this.gclass1367_1.bool_1 = true;
			this.gclass1367_1.method_2(new EventHandler(this.method_15));
			this.gclass1367_1.string_0 = GClass1311.smethod_0(GEnum116.CollectionSprites_AddToCollection);
			this.gclass1367_1.genum270_0 = (GEnum270)2;
			this.gclass1367_1.gstruct84_9 = new GStruct84(20f, 11f);
			this.gclass1367_1.method_57(GStruct88.Green);
			this.gclass1367_1.int_8 = 2;
			this.gclass1367_1.method_59(GStruct88.YellowGreen);
			this.list_0.Add(this.gclass1367_1);
			this.gstruct84_0 += new GStruct84(5f + this.gclass1367_1.gstruct84_9.X, 0f);
		}
		if (this.gclass1367_4 == null)
		{
			this.gclass1367_4 = new GClass1367("-Set", 10f, this.gstruct84_1 + this.gstruct84_0, 0.96f, true, GStruct88.White);
			this.gclass1367_4.bool_1 = true;
			this.gclass1367_4.method_2(new EventHandler(this.method_14));
			this.gclass1367_4.string_0 = GClass1311.smethod_0(GEnum116.CollectionSprites_RemoveSetFromCollection);
			this.gclass1367_4.genum270_0 = (GEnum270)2;
			this.gclass1367_4.gstruct84_9 = new GStruct84(30f, 11f);
			this.gclass1367_4.method_57(GStruct88.OrangeRed);
			this.gclass1367_4.int_8 = 2;
			this.gclass1367_4.method_59(GStruct88.DarkOrange);
			this.list_0.Add(this.gclass1367_4);
			this.gstruct84_0 += new GStruct84(5f + this.gclass1367_4.gstruct84_9.X, 0f);
		}
		if (this.gclass1367_3 == null)
		{
			this.gclass1367_3 = new GClass1367("-", 10f, this.gstruct84_1 + this.gstruct84_0, 0.96f, true, GStruct88.White);
			this.gclass1367_3.bool_1 = true;
			this.gclass1367_3.method_2(new EventHandler(this.method_14));
			this.gclass1367_3.string_0 = GClass1311.smethod_0(GEnum116.CollectionSprites_RemoveFromCollection);
			this.gclass1367_3.genum270_0 = (GEnum270)2;
			this.gclass1367_3.gstruct84_9 = new GStruct84(20f, 11f);
			this.gclass1367_3.method_57(GStruct88.OrangeRed);
			this.gclass1367_3.int_8 = 2;
			this.gclass1367_3.method_59(GStruct88.DarkOrange);
			this.list_0.Add(this.gclass1367_3);
		}
	}

	// Token: 0x0600420E RID: 16910 RVA: 0x001A9D68 File Offset: 0x001A7F68
	private void method_11(string string_2, string string_3)
	{
		List<string> list = GClass1496.smethod_2(string_2);
		GClass1496.smethod_9(string_2);
		GClass1496.smethod_7(string_3);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				GClass1496.smethod_8(string_3, list[i]);
			}
		}
	}

	// Token: 0x0600420F RID: 16911 RVA: 0x001A9DAC File Offset: 0x001A7FAC
	internal void method_12()
	{
		if (!this.method_0())
		{
			this.gclass1414_0.method_17(false);
			this.gclass1414_0.bool_4 = true;
			try
			{
				this.bool_2 = GClass1496.smethod_2(this.string_1).Contains(GClass1507.smethod_4().string_8);
			}
			catch
			{
				return;
			}
			this.gclass1414_0.gclass1367_0.method_59(this.bool_2 ? GStruct88.YellowGreen : GStruct88.White);
			string arg = this.method_2();
			if (this.method_2().Length > 40)
			{
				arg = this.method_2().Substring(0, 40) + "...";
			}
			this.gclass1414_0.SetText(string.Format("{0} ({1})", arg, this.int_0));
			if (this.bool_1 != this.gclass1414_0.gclass1367_0.method_52())
			{
				this.gclass1414_0.gclass1367_0.method_53(this.bool_1);
				this.gclass1414_0.gclass1367_0.bool_21 = true;
			}
			this.gclass1367_1.gstruct88_0 = (this.gclass1367_2.gstruct88_0 = (this.bool_2 ? GClass1252.gstruct88_0 : GClass1252.gstruct88_1));
			this.gclass1367_3.gstruct88_0 = (this.gclass1367_4.gstruct88_0 = (this.bool_2 ? GClass1252.gstruct88_1 : GClass1252.gstruct88_0));
			return;
		}
		this.gclass1414_0.gclass1367_0.method_59(GStruct88.Yellow);
		this.gclass1414_0.SetText(this.method_2());
		this.gclass1414_0.bool_4 = false;
		this.gclass1414_0.method_16(false);
	}

	// Token: 0x06004210 RID: 16912 RVA: 0x0002F4B3 File Offset: 0x0002D6B3
	internal void method_13()
	{
		this.bool_1 = false;
		this.method_1(false);
	}

	// Token: 0x06004211 RID: 16913 RVA: 0x0002F4C3 File Offset: 0x0002D6C3
	private void method_14(object sender, EventArgs e)
	{
		if (this.method_0())
		{
			this.method_1(false);
		}
		this.method_16(true, sender == this.gclass1367_4);
	}

	// Token: 0x06004212 RID: 16914 RVA: 0x0002F4E4 File Offset: 0x0002D6E4
	private void method_15(object sender, EventArgs e)
	{
		if (this.method_0())
		{
			this.method_1(false);
		}
		this.method_16(false, sender == this.gclass1367_2);
	}

	// Token: 0x06004213 RID: 16915 RVA: 0x001A9F60 File Offset: 0x001A8160
	private void method_16(bool bool_3, bool bool_4)
	{
		bool flag = false;
		if (bool_4)
		{
			using (List<GClass1051>.Enumerator enumerator = GClass1507.list_0.FindAll(new Predicate<GClass1051>(this.method_19)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass1051 gclass = enumerator.Current;
					if (bool_3)
					{
						if (GClass1496.smethod_10(this.method_2(), gclass.string_8))
						{
							this.int_0--;
							flag = true;
						}
					}
					else if (GClass1496.smethod_8(this.method_2(), gclass.string_8))
					{
						this.int_0++;
						flag = true;
					}
				}
				goto IL_E8;
			}
		}
		if (bool_3)
		{
			if (GClass1496.smethod_10(this.method_2(), this.gclass1051_0.string_8))
			{
				this.int_0--;
				flag = true;
			}
		}
		else if (GClass1496.smethod_8(this.method_2(), this.gclass1051_0.string_8))
		{
			this.int_0++;
			flag = true;
		}
		IL_E8:
		if (flag)
		{
			GClass1233.smethod_1(string.Format(bool_3 ? GClass1311.smethod_0(GEnum116.CollectionSprites_Removed) : GClass1311.smethod_0(GEnum116.CollectionSprites_Added), bool_4 ? this.gclass1051_0.string_19 : this.gclass1051_0.string_14, this.method_2()), 1500, (GEnum197)0);
			this.method_12();
		}
	}

	// Token: 0x06004214 RID: 16916 RVA: 0x0002F505 File Offset: 0x0002D705
	private void method_17(object sender, EventArgs e)
	{
		if (this.gclass1414_0.gclass1367_0.bool_3 && this.gclass1414_0.gclass1367_0.float_3 == 1f)
		{
			this.gclass1414_0.gclass1367_0.gstruct88_0 = GStruct88.White;
		}
	}

	// Token: 0x06004215 RID: 16917 RVA: 0x001AA0B8 File Offset: 0x001A82B8
	private void method_18(object sender, EventArgs e)
	{
		if (this.gclass1414_0.gclass1367_0.bool_3 && this.gclass1414_0.gclass1367_0.float_3 == 1f)
		{
			this.gclass1414_0.gclass1367_0.gstruct88_0 = new GStruct88(200, 200, 200);
		}
	}

	// Token: 0x06004216 RID: 16918 RVA: 0x0002F545 File Offset: 0x0002D745
	private bool method_19(GClass1051 gclass1051_1)
	{
		return gclass1051_1.string_11 == this.gclass1051_0.string_11;
	}

	// Token: 0x0400302E RID: 12334
	private GStruct84 gstruct84_0 = new GStruct84(280f, 2f);

	// Token: 0x0400302F RID: 12335
	internal static GStruct88 gstruct88_0 = new GStruct88(150, 150, 150);

	// Token: 0x04003030 RID: 12336
	internal static GStruct88 gstruct88_1 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x04003031 RID: 12337
	private GClass1414 gclass1414_0;

	// Token: 0x04003032 RID: 12338
	private GClass1367 gclass1367_0;

	// Token: 0x04003033 RID: 12339
	private GClass1367 gclass1367_1;

	// Token: 0x04003034 RID: 12340
	private GClass1367 gclass1367_2;

	// Token: 0x04003035 RID: 12341
	private GClass1367 gclass1367_3;

	// Token: 0x04003036 RID: 12342
	private GClass1367 gclass1367_4;

	// Token: 0x04003037 RID: 12343
	private bool bool_0;

	// Token: 0x04003038 RID: 12344
	private string string_0;

	// Token: 0x04003039 RID: 12345
	private string string_1;

	// Token: 0x0400303A RID: 12346
	internal List<GClass1360> list_0;

	// Token: 0x0400303B RID: 12347
	internal int int_0;

	// Token: 0x0400303C RID: 12348
	internal bool bool_1;

	// Token: 0x0400303D RID: 12349
	private bool bool_2;

	// Token: 0x0400303E RID: 12350
	private GStruct84 gstruct84_1;

	// Token: 0x0400303F RID: 12351
	private readonly GClass1051 gclass1051_0;
}
