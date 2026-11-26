using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Token: 0x02000576 RID: 1398
public sealed class GClass572 : GClass563
{
	// Token: 0x06002B10 RID: 11024 RVA: 0x00020DFB File Offset: 0x0001EFFB
	internal bool method_0()
	{
		return this.isUndoCommitDeferred;
	}

	// Token: 0x06002B11 RID: 11025 RVA: 0x00020E03 File Offset: 0x0001F003
	internal void method_1(bool bool_15)
	{
		this.bool_12 = bool_15;
		this.gclass902_0.bool_7 = !bool_15;
		this.isUndoCommitDeferred = bool_15;
	}

	// Token: 0x06002B12 RID: 11026 RVA: 0x001067D8 File Offset: 0x001049D8
	internal bool method_2(GClass634 gclass634_0, bool bool_15)
	{
		if (gclass634_0 == null)
		{
			return false;
		}
		if (gclass634_0.GetDuration() < 650)
		{
			return false;
		}
		int num;
		int num2;
		this.method_6(gclass634_0, out num, out num2);
		return num >= 0 && num2 >= 0 && gclass634_0.int_2 - num >= 200 && num2 - gclass634_0.int_0 >= this.gclass1095_0.int_0 && this.method_3(num, num2, bool_15);
	}

	// Token: 0x06002B13 RID: 11027 RVA: 0x0010683C File Offset: 0x00104A3C
	internal bool method_3(int int_10, int int_11, bool bool_15)
	{
		int int_12 = bool_15 ? 5000 : 1200;
		return this.method_5(int_10, int_11, int_12);
	}

	// Token: 0x06002B14 RID: 11028 RVA: 0x00106864 File Offset: 0x00104A64
	internal bool method_4(int int_10, int int_11, bool bool_15)
	{
		int int_12 = bool_15 ? 50 : 1200;
		return this.method_5(int_10, int_11, int_12);
	}

	// Token: 0x06002B15 RID: 11029 RVA: 0x00020E22 File Offset: 0x0001F022
	internal bool method_5(int int_10, int int_11, int int_12)
	{
		return int_10 >= 0 && int_11 >= 0 && int_11 - int_10 >= int_12;
	}

	// Token: 0x06002B16 RID: 11030 RVA: 0x00106888 File Offset: 0x00104A88
	internal bool method_6(GClass634 gclass634_0, out int int_10, out int int_11)
	{
		int num = this.gclass1095_0.method_54(gclass634_0);
		int int_12 = num - 1;
		GClass1056 gclass = this.gclass1095_0.method_43(int_12);
		int num2 = (gclass == null) ? this.gclass1095_0.method_50(gclass634_0.int_2, num) : this.gclass1095_0.method_50(Math.Min(gclass.int_1, gclass634_0.int_2), num);
		if (num2 >= 0)
		{
			int_12 = num2;
		}
		gclass = this.gclass1095_0.method_43(int_12);
		GClass1056 gclass1056_ = this.gclass1095_0.method_43(num);
		int_10 = this.method_7(gclass);
		int_11 = this.method_8(gclass1056_);
		return int_10 >= 0 && int_11 >= 0;
	}

	// Token: 0x06002B17 RID: 11031 RVA: 0x00020E37 File Offset: 0x0001F037
	private int method_7(GClass1056 gclass1056_0)
	{
		if (gclass1056_0 == null)
		{
			return -1;
		}
		return gclass1056_0.int_1;
	}

	// Token: 0x06002B18 RID: 11032 RVA: 0x00020E44 File Offset: 0x0001F044
	private int method_8(GClass1056 gclass1056_0)
	{
		if (gclass1056_0 == null)
		{
			return -1;
		}
		return gclass1056_0.int_0;
	}

	// Token: 0x06002B19 RID: 11033 RVA: 0x0010692C File Offset: 0x00104B2C
	internal GClass634 method_9(int int_10)
	{
		GClass572.GClass779 gclass = new GClass572.GClass779();
		gclass.int_0 = int_10;
		return this.gclass635_0.list_0.Find(new Predicate<GClass634>(gclass.method_0));
	}

	// Token: 0x06002B1A RID: 11034 RVA: 0x00106964 File Offset: 0x00104B64
	internal GClass634 method_10(int int_10, int int_11)
	{
		GClass572.GClass780 match = new GClass572.GClass780();
		match.int_0 = int_10;
		match.int_1 = int_11;
		return this.gclass635_0.list_0.Find((GClass634 gclass634_0) => (gclass634_0.int_2 <= match.int_0 && gclass634_0.int_0 > match.int_0) || (gclass634_0.int_0 > match.int_0 && gclass634_0.int_0 <= match.int_1));
	}

	// Token: 0x06002B1B RID: 11035 RVA: 0x00020E51 File Offset: 0x0001F051
	internal void method_11(bool bool_15)
	{
		if (this.bool_2)
		{
			this.method_12(bool_15, true);
			this.bool_12 = false;
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002B1C RID: 11036 RVA: 0x001069B8 File Offset: 0x00104BB8
	internal void method_12(bool bool_15, bool bool_16)
	{
		for (int i = 0; i < this.gclass635_0.list_0.Count; i++)
		{
			GClass634 gclass634_ = this.gclass635_0.list_0[i];
			if (!this.method_2(gclass634_, false))
			{
				this.method_20(gclass634_, bool_15);
				i--;
			}
		}
		for (int j = 1; j < this.gclass635_0.list_0.Count; j++)
		{
			GClass634 gclass = this.gclass635_0.list_0[j - 1];
			int num = gclass.int_0;
			gclass = this.gclass635_0.list_0[j];
			int num2 = this.gclass1095_0.method_43(this.gclass1095_0.method_51(gclass.int_2) - 1).int_1;
			if (gclass.int_2 <= num || num2 <= num)
			{
				this.method_20(gclass, bool_15);
				j--;
			}
		}
		if (bool_16)
		{
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002B1D RID: 11037 RVA: 0x00106AA8 File Offset: 0x00104CA8
	internal void method_13(bool bool_15)
	{
		if (bool_15)
		{
			this.gclass902_0.method_14((GEnum142)2, (GEnum141)9, null);
		}
		if (this.gclass635_0.list_0.Count > 0)
		{
			if (bool_15)
			{
				this.gclass902_0.method_23<GClass634>(this.gclass635_0.list_0, false);
			}
			this.gclass635_0.method_23();
		}
		this.method_17(bool_15);
		if (this.method_0())
		{
			this.method_1(false);
			this.gclass902_0.method_19(false, false);
		}
		this.bool_12 = false;
	}

	// Token: 0x06002B1E RID: 11038 RVA: 0x00106B34 File Offset: 0x00104D34
	internal bool method_14(GClass634 gclass634_0, bool bool_15, int int_10)
	{
		if (this.bool_12 && gclass634_0 != null)
		{
			this.bool_12 = false;
			if (bool_15)
			{
				int num = gclass634_0.int_0;
				if (int_10 == num)
				{
					return false;
				}
				if (int_10 < num)
				{
					int num2;
					int num3;
					if (!this.method_6(gclass634_0, out num2, out num3))
					{
						this.method_20(gclass634_0, true);
						return true;
					}
					int num4 = num2 + 200;
					int num5 = Math.Max(int_10, num4 + 50);
					if (num5 < this.int_9)
					{
						return false;
					}
					gclass634_0.SetEndTime(num5);
				}
				else
				{
					if (!gclass634_0.bool_4)
					{
						return false;
					}
					int num2;
					int num3;
					if (!this.method_6(gclass634_0, out num2, out num3))
					{
						this.method_20(gclass634_0, true);
						return true;
					}
					int val = num3 - this.gclass1095_0.int_0;
					int num5 = Math.Min(int_10, val);
					gclass634_0.SetEndTime(num5);
				}
			}
			else
			{
				int num6 = gclass634_0.int_2;
				if (int_10 == num6)
				{
					return false;
				}
				if (int_10 < num6)
				{
					if (!gclass634_0.bool_3)
					{
						return false;
					}
					int num2;
					int num3;
					if (!this.method_6(gclass634_0, out num2, out num3))
					{
						this.method_20(gclass634_0, true);
						return true;
					}
					int val2 = num2 + 200;
					int num7 = Math.Max(int_10, val2);
					gclass634_0.SetStartTime(num7);
				}
				else
				{
					int num2;
					int num3;
					if (!this.method_6(gclass634_0, out num2, out num3))
					{
						this.method_20(gclass634_0, true);
						return true;
					}
					int num8 = num3 - this.gclass1095_0.int_0;
					int num7 = Math.Min(int_10, num8 - 50);
					if (num7 > this.int_9)
					{
						return false;
					}
					gclass634_0.SetStartTime(num7);
				}
			}
			gclass634_0.method_10(!bool_15, true, true, false);
			return true;
		}
		return false;
	}

	// Token: 0x06002B1F RID: 11039 RVA: 0x00020E77 File Offset: 0x0001F077
	internal void method_15(bool bool_15)
	{
		this.method_16(true, false, this.bool_13, bool_15);
	}

	// Token: 0x06002B20 RID: 11040 RVA: 0x00106CAC File Offset: 0x00104EAC
	internal void method_16(bool bool_15, bool bool_16, bool bool_17, bool bool_18)
	{
		if (!this.bool_12)
		{
			return;
		}
		if (bool_18)
		{
			this.gclass902_0.method_18((GEnum142)2, null);
			this.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
		}
		if (this.gclass1095_0.int_18 > 1)
		{
			for (int i = 0; i < this.gclass635_0.list_0.Count; i++)
			{
				if (!this.gclass635_0.list_0[i].method_10(bool_15, bool_16, bool_17, bool_18))
				{
					i--;
				}
			}
			if (this.bool_14)
			{
				this.method_12(bool_18, false);
			}
			this.method_17(bool_18);
		}
		else if (this.gclass635_0.list_0.Count > 0)
		{
			if (bool_18)
			{
				this.gclass902_0.method_12((GEnum141)9, (GEnum140)0);
				this.gclass902_0.method_23<GClass634>(this.gclass635_0.list_0, false);
			}
			this.gclass635_0.method_23();
		}
		this.bool_12 = false;
		this.bool_13 = false;
		this.bool_14 = false;
		if (bool_18 && this.method_0())
		{
			this.method_1(false);
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002B21 RID: 11041 RVA: 0x00106DD0 File Offset: 0x00104FD0
	private void method_17(bool bool_15)
	{
		for (int i = 1; i < this.gclass1095_0.int_18; i++)
		{
			int num = this.gclass1095_0.list_3[i - 1].int_1;
			int int_ = this.gclass1095_0.list_3[i].int_0;
			if (this.method_3(num, int_, true) && this.method_10(num, int_) == null)
			{
				int num2 = this.gclass1095_0.method_50(num, i - 1);
				if (num2 >= 0)
				{
					num = this.gclass1095_0.list_3[num2].int_1;
				}
				if (this.method_3(num, int_, true))
				{
					this.method_18(new GClass634(num, int_, false), bool_15);
				}
			}
		}
	}

	// Token: 0x06002B22 RID: 11042 RVA: 0x00020E88 File Offset: 0x0001F088
	internal void method_18(GClass634 gclass634_0, bool bool_15)
	{
		if (gclass634_0.GetDuration() >= 650)
		{
			if (bool_15)
			{
				this.gclass902_0.method_17((GEnum142)2, (GEnum141)8, gclass634_0);
			}
			this.gclass635_0.method_4(gclass634_0);
		}
	}

	// Token: 0x06002B23 RID: 11043 RVA: 0x00106E84 File Offset: 0x00105084
	internal void method_19(int int_10, bool bool_15, bool bool_16)
	{
		bool flag;
		int num = this.gclass1095_0.method_52(int_10, out flag);
		if (!flag && num > 0 && num < this.gclass1095_0.int_18)
		{
			int num2 = this.gclass1095_0.method_43(num - 1).int_1;
			int num3 = this.gclass1095_0.method_43(num).int_0;
			int num4 = this.gclass1095_0.method_50(num2, num);
			if (num4 >= 0)
			{
				num2 = this.gclass1095_0.method_43(num4).int_1;
			}
			if (num2 < int_10 && num3 > int_10)
			{
				bool flag2 = false;
				if (this.method_3(num2, num3, false) && !(flag2 = (this.method_10(num2, num3) != null)))
				{
					GClass634 gclass = new GClass634(num2, num3, false);
					if (gclass.GetDuration() >= 650)
					{
						this.method_18(gclass, bool_16);
						return;
					}
				}
				if (flag2)
				{
					return;
				}
			}
		}
		if (bool_15)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeCompose_NotEnoughRoomMessage), 3000, (GEnum197)0);
		}
	}

	// Token: 0x06002B24 RID: 11044 RVA: 0x00020EB4 File Offset: 0x0001F0B4
	internal void method_20(GClass634 gclass634_0, bool bool_15)
	{
		if (bool_15)
		{
			this.gclass902_0.method_17((GEnum142)2, (GEnum141)9, gclass634_0);
		}
		this.gclass635_0.method_7(gclass634_0);
	}

	// Token: 0x06002B25 RID: 11045 RVA: 0x00106F70 File Offset: 0x00105170
	internal GClass572(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		if (GClass1187.editorControl_0 == null)
		{
			GClass1187.editorControl_0 = new EditorControl();
		}
		GClass572.gclass572_0 = this;
	}

	// Token: 0x06002B26 RID: 11046 RVA: 0x00020ED4 File Offset: 0x0001F0D4
	internal bool method_21()
	{
		return this.gclass807_0 != null && this.gclass807_0.HasGrid();
	}

	// Token: 0x06002B27 RID: 11047 RVA: 0x00020EEB File Offset: 0x0001F0EB
	internal static bool smethod_0()
	{
		return GClass1519.smethod_80().Count > 0;
	}

	// Token: 0x06002B28 RID: 11048 RVA: 0x001070DC File Offset: 0x001052DC
	public override void Initialize()
	{
		GClass1519.smethod_1(true);
		GClass1519.bool_3 = false;
		GClass1187.gclass1187_0.gclass738_0.method_5(this, 20);
		GClass1051 gclass = GClass1507.smethod_4();
		if (gclass == null)
		{
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Player_CantLoadBeatmap), GStruct88.Red, 2000, null);
			this.method_31(false);
			return;
		}
		GClass635.int_2 = 30;
		this.gclass1405_4 = new GClass1405(true);
		this.gclass1095_0 = new GClass1102(false, true);
		this.gclass902_0 = new GClass902(this);
		GClass902 gclass2 = this.gclass902_0;
		gclass2.gdelegate128_0 = (GDelegate128)Delegate.Combine(gclass2.gdelegate128_0, new GDelegate128(GClass572.GClass781.Instance.method_0));
		GClass902 gclass3 = this.gclass902_0;
		gclass3.gdelegate128_1 = (GDelegate128)Delegate.Combine(gclass3.gdelegate128_1, new GDelegate128(delegate(bool bool_0)
		{
			if (GClass1187.editorControl_0 != null)
			{
				GClass1187.editorControl_0.menuItemRedo.Enabled = bool_0;
			}
		}));
		GClass942.smethod_4();
		GClass942.genum148_0 &= ~GEnum148.DoubleTime;
		GClass567.gclass934_0 = null;
		GClass1187.editorControl_0.method_9(this);
		this.method_58();
		try
		{
			if (!gclass.bool_4)
			{
				GClass1519.smethod_102();
				string text = Path.GetExtension(gclass.string_6);
				if (string.IsNullOrEmpty(text))
				{
					text = ".mp3";
				}
				string text2 = "audio" + text;
				if (gclass.string_6 != text2)
				{
					int num = 1;
					while (gclass.method_50(text2))
					{
						text2 = "audio-" + num.ToString() + text;
						num++;
					}
					if (gclass.method_48(gclass.string_6, text2))
					{
						gclass.string_6 = text2;
					}
				}
				GClass1519.smethod_98(gclass, true, false, true, false);
				gclass.string_3 = GClass605.smethod_20(GClass1519.string_0, true);
				gclass.string_4 = GClass1519.string_0;
				gclass.string_0 = GClass605.smethod_20(GClass1519.string_1, true);
				gclass.string_1 = GClass1519.string_1;
			}
			else
			{
				GClass1519.smethod_98(gclass, false, false, true, false);
			}
		}
		catch (GException25)
		{
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Player_CantLoadAudio), GStruct88.Red, 2000, null);
			this.method_31(false);
			return;
		}
		if (this.method_32(gclass, false, false))
		{
			this.method_90(GClass1614.smethod_18(gclass.float_6, 0.1f, 8f));
			this.method_57();
			this.method_46();
			if (GClass568.list_7 != null && GClass568.list_7 != this.gclass1095_0.list_1)
			{
				this.gclass1095_0.list_1 = GClass568.list_7;
				this.gclass902_0.bool_3 = true;
			}
			GClass568.list_7 = null;
			this.genum149_0 = gclass.method_2();
			this.method_22();
			GClass1187.editorControl_0.method_5(100.0);
			GClass1187.editorControl_0.method_8(GClass808.dictionary_0[GEnum139.GridSnap]);
			base.Initialize();
			GClass1519.smethod_45(100, false);
			if (GClass1519.smethod_80().Count == 0)
			{
				this.method_25(GEnum134.Timing);
			}
			else
			{
				this.method_25((GClass572.genum134_1 == GEnum134.None) ? GEnum134.Compose : GClass572.genum134_1);
			}
			GClass1187.editorControl_0.method_4(this.genum134_0);
			if (!GClass1187.bool_15 && GClass1187.int_7 <= 0)
			{
				if (gclass.int_8 > 0)
				{
					GClass1519.smethod_3(gclass.int_8, false, false);
				}
				else
				{
					GClass1519.smethod_3(0, false, false);
				}
			}
			else
			{
				GClass1519.smethod_3(GClass1187.int_7, false, false);
				GClass1187.int_7 = 0;
				GClass1187.bool_15 = false;
			}
			this.method_71(GClass1519.smethod_37());
			GClass1187.editorControl_0.method_13(GClass1519.smethod_83());
			GClass1233.smethod_2();
			GClass1187.gclass584_0.bool_0 = false;
		}
	}

	// Token: 0x06002B29 RID: 11049 RVA: 0x0010745C File Offset: 0x0010565C
	private void method_22()
	{
		switch (GClass1507.smethod_4().method_2())
		{
		case GEnum149.Taiko:
			this.gclass808_0 = new GClass811(this);
			break;
		case GEnum149.CatchTheBeat:
			this.gclass808_0 = new GClass809(this);
			break;
		case GEnum149.OsuMania:
			this.gclass808_0 = new GClass810(this);
			break;
		default:
			this.gclass808_0 = new GClass808(this);
			break;
		}
		this.gclass813_0 = new GClass813(this);
		this.gclass812_0 = new GClass812(this);
		this.gclass808_0.Initialize();
		this.gclass813_0.Initialize();
		this.gclass812_0.Initialize();
	}

	// Token: 0x06002B2A RID: 11050 RVA: 0x001074F8 File Offset: 0x001056F8
	protected override void Dispose(bool bool_15)
	{
		GClass572.GClass782 gclass = new GClass572.GClass782();
		GClass1519.smethod_1(false);
		GClass1187.gclass1187_0.gclass738_0.method_5(this, 0);
		GClass1519.smethod_97();
		gclass.gclass1051_0 = this.gclass1095_0.gclass1051_0;
		if (gclass.gclass1051_0 != null)
		{
			List<GClass1051> list = GClass1507.list_0.FindAll(new Predicate<GClass1051>(gclass.method_0));
			foreach (GClass1051 gclass2 in list)
			{
				gclass2.bool_8 = false;
			}
			gclass.gclass1051_0.method_63();
			foreach (GClass1051 gclass3 in list)
			{
				gclass3.genum215_0 = (GEnum215)0;
			}
			GClass1291.smethod_5(list);
		}
		if (this.gclass807_0 != null)
		{
			this.gclass807_0.Deactivate();
		}
		GClass572.gclass572_0 = null;
		if (this.gclass1405_4 != null)
		{
			this.gclass1405_4.Dispose();
		}
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.Dispose();
		}
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.Dispose();
		}
		if (this.gclass1095_0 != null)
		{
			this.gclass1095_0.Dispose();
		}
		GClass1187.gclass1387_0.method_11(1f, false);
		GClass1340.smethod_25();
		if (this.gclass813_0 != null)
		{
			this.gclass813_0.Dispose();
		}
		if (this.gclass808_0 != null)
		{
			this.gclass808_0.Dispose();
		}
		if (this.gclass812_0 != null)
		{
			this.gclass812_0.Dispose();
		}
		SampleImport.smethod_3();
		GClass1486.gclass1493_6.method_6(this.method_87());
		this.method_35();
		GClass1595.smethod_5(new GClass1595.GDelegate114(this.method_51));
		base.Dispose(bool_15);
	}

	// Token: 0x06002B2B RID: 11051 RVA: 0x001076E4 File Offset: 0x001058E4
	public override void Update()
	{
		if (this.gclass635_0 != null && this.gclass807_0 != null)
		{
			base.Update();
			this.gclass635_0.method_11();
			if (!GClass1187.gclass1187_0.method_1())
			{
				this.bool_2 = false;
			}
			this.gclass808_0.method_64();
			this.gclass807_0.Update();
			this.method_84();
			this.bool_9 = (GClass1187.gclass1387_0.method_21(GClass1328.gstruct84_0) && GClass1187.gclass539_0 == null);
			this.bool_10 = (this.gstruct83_2.Contains(GClass1328.gstruct82_0) && GClass1187.gclass539_0 == null);
			this.bool_11 = this.gstruct83_1.Contains(GClass1328.gstruct82_0);
			if (!this.bool_2)
			{
				this.genum133_0 = (GEnum133)0;
			}
			if (this.genum133_0 == (GEnum133)3 && (GClass1187.int_2 % 125 < 16 || GClass1519.genum277_0 == (GEnum277)0))
			{
				GClass1519.smethod_3((int)((float)GClass1519.smethod_8() * ((float)(GClass1328.gstruct82_0.X - this.gstruct83_1.GetLeft()) / (float)this.gstruct83_1.Width)), false, false);
			}
			if (!this.bool_0 && this.gclass807_0.IsEditingSliderPath())
			{
				this.gclass1405_1.bool_6 = false;
				if (this.gclass807_0.gclass1405_0 != null)
				{
					this.gclass807_0.gclass1405_0.bool_6 = false;
				}
			}
			else
			{
				this.gclass1405_1.bool_6 = true;
				if (this.gclass807_0.gclass1405_0 != null)
				{
					this.gclass807_0.gclass1405_0.bool_6 = true;
				}
			}
			if (GClass1187.bool_4)
			{
				bool flag;
				if ((flag = GClass1519.smethod_62()) != this.bool_4)
				{
					this.bool_4 = flag;
					if (flag)
					{
						this.gclass1360_4.list_0.RemoveAll(new Predicate<GClass1413>(GClass572.GClass781.Instance.method_1));
						this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
						this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.MovementX, -40f, 0f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
						this.gclass1360_5.method_23(0.4f, 100, (GEnum264)0);
						this.gclass1360_5.list_0.RemoveAll(new Predicate<GClass1413>(GClass572.GClass781.Instance.method_2));
						this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.MovementX, -40f, 0f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
					}
					else
					{
						this.gclass1360_4.method_15(100, (GEnum264)0, 0);
						this.gclass1360_4.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.MovementX);
						this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.MovementX, 0f, -40f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
						this.gclass1360_5.method_15(100, (GEnum264)0, 0);
						this.gclass1360_5.list_0.RemoveAll(new Predicate<GClass1413>(GClass572.GClass781.Instance.method_3));
						this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.MovementX, 0f, -40f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
					}
				}
				if (flag && this.gclass1360_5.list_0.Count == 0)
				{
					this.gclass1360_5.float_3 = 0.4f - (float)GClass1519.double_3 * 0.6f;
				}
			}
			if (this.bool_11 && !GClass572.smethod_1() && !this.gclass807_0.IsEditingSliderPath())
			{
				if (this.gclass1360_0.list_0.Count == 0)
				{
					this.gclass1360_0.FadeIn(200, (GEnum264)0, 0);
					this.gclass1360_8.FadeIn(200, (GEnum264)0, 0);
					this.gclass1360_2.FadeIn(200, (GEnum264)0, 0);
					this.gclass1360_1.FadeIn(200, (GEnum264)0, 0);
					this.gclass1360_3.FadeIn(200, (GEnum264)0, 0);
				}
				this.bool_0 = false;
			}
			else if (!GClass572.gstruct83_0.Contains(GClass1328.gstruct82_0) && this.gclass1360_0.float_3 == 1f)
			{
				this.gclass1360_0.method_15(200, (GEnum264)0, 0);
				this.gclass1360_8.method_15(200, (GEnum264)0, 0);
				this.gclass1360_2.method_15(200, (GEnum264)0, 0);
				this.gclass1360_1.method_15(200, (GEnum264)0, 0);
				this.gclass1360_3.method_15(200, (GEnum264)0, 0);
				this.bool_0 = false;
			}
			else if (this.gclass1360_0.bool_3)
			{
				this.gclass808_0.method_64();
				this.bool_0 = true;
			}
			else
			{
				this.bool_0 = false;
			}
			if (GClass1187.bool_4)
			{
				if (GClass1519.int_4 >= 0)
				{
					this.gclass1367_0.SetText(string.Format("{0:00}:{1:00}:{2:000}", GClass1519.int_4 / 60000, GClass1519.int_4 % 60000 / 1000, Math.Max(0, GClass1519.int_4) % 1000));
				}
				else
				{
					this.gclass1367_0.SetText(string.Format("-{0:00}:{1:00}:{2:000}", -GClass1519.int_4 / 60000, -GClass1519.int_4 % 60000 / 1000, Math.Max(0, -GClass1519.int_4) % 1000));
					this.gclass1367_1.SetText("intro");
				}
				if (GClass1519.int_4 < 0)
				{
					this.gclass1367_1.SetText("intro");
				}
				else if (GClass1519.int_4 > GClass1519.smethod_8())
				{
					this.gclass1367_1.SetText("outro");
				}
				else
				{
					this.gclass1367_1.SetText(string.Format("{0:0.0}%", (float)GClass1519.int_4 / (float)GClass1519.smethod_8() * 100f));
				}
			}
			this.gclass1360_7.gstruct84_1 = new GStruct84((float)this.gstruct83_1.GetLeft() + (float)GClass1519.int_4 / (float)GClass1519.smethod_8() * (float)this.gstruct83_1.Width, (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height / 2));
			return;
		}
	}

	// Token: 0x06002B2C RID: 11052 RVA: 0x00107D5C File Offset: 0x00105F5C
	public override void Draw()
	{
		if (this.gclass635_0 != null && this.gclass807_0 != null)
		{
			base.Draw();
			this.gclass635_0.method_8();
			this.gclass635_0.method_9();
			if (this.genum134_0 != GEnum134.Timing && this.genum149_0 != GEnum149.OsuMania)
			{
				this.gclass1095_0.method_6();
				this.gclass635_0.method_10();
			}
			if (this.aiModWindow_0 != null)
			{
				this.aiModWindow_0.method_11();
			}
			this.gclass1405_2.method_21();
			this.method_91();
			this.method_70();
			this.gclass1405_3.method_21();
			this.gclass807_0.Draw();
			this.gclass1405_1.method_21();
		}
	}

	// Token: 0x06002B2D RID: 11053 RVA: 0x00107E14 File Offset: 0x00106014
	internal void method_23()
	{
		if (this.gclass1095_0.int_18 != 0)
		{
			this.method_52();
			if (MessageBox.Show("Are you sure you want to clear all objects in the current difficulty?", "osu!", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.OK)
			{
				this.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)9, this.gclass1095_0.list_3);
				this.gclass1095_0.method_5();
				this.method_1(true);
			}
		}
	}

	// Token: 0x06002B2E RID: 11054 RVA: 0x00006E54 File Offset: 0x00005054
	internal void method_24()
	{
	}

	// Token: 0x06002B2F RID: 11055 RVA: 0x00107E78 File Offset: 0x00106078
	internal void method_25(GEnum134 genum134_2)
	{
		if (this.bool_3)
		{
			this.method_24();
		}
		GClass1340.smethod_25();
		if (GClass1519.smethod_80().Count == 0 && genum134_2 != GEnum134.Timing)
		{
			MessageBox.Show("Please time the song first!  This is imperative to creating a good beatmap.  Read the guide on the site if you don't understand timing, or ask in the Beatmap Help forum.", "denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (genum134_2 != this.genum134_0)
		{
			this.genum134_0 = genum134_2;
			this.gclass1360_9.method_18(new GStruct84((float)((this.genum134_0 - GEnum134.Compose) * 100), 0f), 300, (GEnum264)1);
			if (this.gclass807_0 != null)
			{
				this.gclass807_0.Deactivate();
			}
			this.gclass1095_0.list_4.ForEach(new Action<GClass1056>(GClass572.GClass781.Instance.method_4));
			this.method_11(true);
			this.gclass902_0.method_19(false, false);
			switch (genum134_2)
			{
			case GEnum134.Compose:
				this.gclass807_0 = this.gclass808_0;
				break;
			case GEnum134.Design:
				this.gclass807_0 = this.gclass812_0;
				break;
			case GEnum134.Timing:
				this.gclass807_0 = this.gclass813_0;
				break;
			}
			this.gclass807_0.Activate();
			this.method_59();
			GClass1187.editorControl_0.method_4(genum134_2);
		}
	}

	// Token: 0x06002B30 RID: 11056 RVA: 0x00020EFA File Offset: 0x0001F0FA
	internal void method_26(GEnum135 genum135_0, bool bool_15)
	{
		this.gclass807_0.method_0(genum135_0, bool_15);
	}

	// Token: 0x06002B31 RID: 11057 RVA: 0x00020F09 File Offset: 0x0001F109
	internal void method_27()
	{
		this.gclass807_0.CopySelection();
	}

	// Token: 0x06002B32 RID: 11058 RVA: 0x00020F16 File Offset: 0x0001F116
	internal void Paste()
	{
		this.gclass807_0.Paste();
	}

	// Token: 0x06002B33 RID: 11059 RVA: 0x00020F23 File Offset: 0x0001F123
	internal void method_28()
	{
		this.gclass807_0.SelectAll();
	}

	// Token: 0x06002B34 RID: 11060 RVA: 0x00020F30 File Offset: 0x0001F130
	internal void method_29()
	{
		if (this.gclass807_0 != null)
		{
			this.gclass807_0.ClearSelection();
		}
	}

	// Token: 0x06002B35 RID: 11061 RVA: 0x00020F45 File Offset: 0x0001F145
	internal bool method_30()
	{
		return this.method_31(true);
	}

	// Token: 0x06002B36 RID: 11062 RVA: 0x00107F98 File Offset: 0x00106198
	internal bool method_31(bool bool_15)
	{
		this.bool_1 = true;
		GClass572.genum134_1 = GEnum134.None;
		this.method_43();
		if (this.gotoTime_0 != null)
		{
			this.gotoTime_0.Close();
			this.gotoTime_0 = null;
		}
		GClass1187.smethod_65(true);
		if (this.gclass808_0 != null)
		{
			this.gclass808_0.method_64();
		}
		this.method_37();
		if (ErrorDialog.bool_1 && this.gclass1095_0 != null && this.gclass1095_0.list_3.Count == 0)
		{
			return false;
		}
		if (this.gclass902_0.bool_3 && !this.gclass1095_0.method_38(bool_15, false, false, false))
		{
			GClass1187.smethod_65(false);
			this.bool_1 = false;
			return false;
		}
		GClass1187.SetMode(GEnum113.SelectEdit, false);
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		if (gclass1051_ != null)
		{
			if (gclass1051_.bool_2)
			{
				if (gclass1051_.method_53() != null && gclass1051_.method_53().method_16().Length != 0)
				{
					GClass1507.smethod_5(gclass1051_.method_53().method_16()[0], true);
				}
				else
				{
					GClass1507.SetCurrentBeatmap(GClass1507.list_0.Find(new Predicate<GClass1051>(GClass572.GClass781.Instance.method_5)));
				}
			}
			GClass1507.list_0.FindAll(new Predicate<GClass1051>(GClass572.GClass781.Instance.method_6)).ForEach(new Action<GClass1051>(GClass572.GClass781.Instance.method_7));
			gclass1051_.int_8 = GClass1519.int_4;
		}
		GClass1187.int_7 = 0;
		GClass1187.bool_15 = false;
		GClass1187.smethod_65(false);
		return true;
	}

	// Token: 0x06002B37 RID: 11063 RVA: 0x001080FC File Offset: 0x001062FC
	internal bool method_32(GClass1051 gclass1051_0, bool bool_15, bool bool_16)
	{
		this.method_11(true);
		this.gclass902_0.method_19(false, false);
		if (bool_15 && this.method_62())
		{
			DialogResult dialogResult = GClass1233.smethod_8(GClass1311.smethod_0(GEnum116.Editor_FileOperations_RevertFileToLastSavedState), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.Cancel)
			{
				return false;
			}
			if (dialogResult == DialogResult.No)
			{
				return false;
			}
		}
		GClass1187.smethod_82(Path.GetFileName(gclass1051_0.string_16));
		GClass572.gclass572_0.method_29();
		this.gclass902_0.bool_8 = true;
		GClass651.smethod_17();
		if (bool_16)
		{
			GClass1422.smethod_7(true);
		}
		GClass1519.smethod_98(gclass1051_0, false, false, true, false);
		this.method_71(100.0);
		GClass635.smethod_3(GClass1486.gclass1491_63);
		GClass635.smethod_1(GClass1486.gclass1491_63);
		bool flag;
		bool result;
		try
		{
			this.gclass1095_0.method_4(gclass1051_0, GEnum148.None);
			flag = this.gclass1095_0.method_32();
			goto IL_E2;
		}
		catch (GException17)
		{
			GClass1187.smethod_71(GEnum113.SelectEdit, true, 0);
			this.gclass902_0.bool_8 = false;
			result = false;
		}
		return result;
		IL_E2:
		if (this.gclass808_0 != null && gclass1051_0.method_2() != this.genum149_0)
		{
			GClass1187.SetMode(GEnum113.Edit, true);
			this.gclass902_0.bool_8 = false;
			return false;
		}
		this.gclass635_0 = this.gclass1095_0.gclass635_0;
		this.gclass635_0.gclass1405_1.bool_2 = true;
		this.gclass635_0.gclass1405_0.bool_2 = true;
		this.gclass635_0.gclass1405_2.bool_2 = true;
		this.gclass635_0.gclass1405_3.bool_2 = true;
		this.gclass902_0.method_9();
		if (!flag || gclass1051_0.string_12.Length == 0)
		{
			if (this.gclass808_0 != null)
			{
				this.gclass808_0.method_25(GClass1486.gclass1492_3.double_3);
			}
			this.method_42(false);
		}
		gclass1051_0.int_6 = 14;
		this.gclass1095_0.method_15(false);
		if (this.gclass812_0 != null)
		{
			this.gclass812_0.OnBeatmapLoaded();
		}
		if (this.gclass807_0 != null)
		{
			this.gclass807_0.Activate();
		}
		this.gclass902_0.method_33();
		if (this.aiModWindow_0 != null)
		{
			this.aiModWindow_0.method_9();
		}
		this.bool_12 = true;
		this.bool_14 = true;
		this.method_16(true, true, false, false);
		GClass1187.editorControl_0.method_2();
		this.gclass902_0.bool_3 = false;
		this.gclass902_0.bool_8 = false;
		return true;
	}

	// Token: 0x06002B38 RID: 11064 RVA: 0x00020F4E File Offset: 0x0001F14E
	internal static bool smethod_1()
	{
		return GClass572.bool_7;
	}

	// Token: 0x06002B39 RID: 11065 RVA: 0x00108350 File Offset: 0x00106550
	internal static void smethod_2(bool bool_15)
	{
		if (GClass572.bool_7 != bool_15)
		{
			GClass572.bool_7 = bool_15;
			if (GClass572.smethod_1() && !GClass1519.smethod_9())
			{
				GClass1519.smethod_106();
			}
			GClass1187.editorControl_0.Enabled = !bool_15;
			GClass572.gclass572_0.gclass807_0.SetInputEnabled(!bool_15);
			GClass572.gclass572_0.gclass1405_1.bool_6 = !bool_15;
			GClass572.gclass572_0.gclass1405_3.bool_6 = !bool_15;
			GClass572.gclass572_0.gclass1405_4.bool_6 = !bool_15;
		}
	}

	// Token: 0x06002B3A RID: 11066 RVA: 0x001083DC File Offset: 0x001065DC
	private void method_33(object sender, EventArgs e)
	{
		if (this.gotoTime_0 == null)
		{
			this.bool_8 = true;
			GClass1187.smethod_65(true);
			this.gotoTime_0 = new GotoTime(this.gclass1367_0.GetText());
			this.gotoTime_0.FormClosing += this.gotoTime_0_FormClosing;
			this.gotoTime_0.method_6(GEnum275.BottomLeft);
		}
	}

	// Token: 0x06002B3B RID: 11067 RVA: 0x00108438 File Offset: 0x00106638
	internal void method_34()
	{
		if (this.aiModWindow_0 == null || this.aiModWindow_0.IsDisposed)
		{
			this.aiModWindow_0 = new AiModWindow(this);
		}
		this.aiModWindow_0.method_9();
		if (!this.aiModWindow_0.Visible)
		{
			this.aiModWindow_0.Show(GClass1187.smethod_0());
		}
	}

	// Token: 0x06002B3C RID: 11068 RVA: 0x00020F55 File Offset: 0x0001F155
	private void method_35()
	{
		if (this.aiModWindow_0 != null)
		{
			this.aiModWindow_0.method_8();
			this.aiModWindow_0 = null;
		}
	}

	// Token: 0x06002B3D RID: 11069 RVA: 0x00020F71 File Offset: 0x0001F171
	public void method_36()
	{
		if (this.sampleImport_0 == null || this.sampleImport_0.IsDisposed)
		{
			this.sampleImport_0 = new SampleImport();
			this.sampleImport_0.Show(GClass1187.smethod_0());
		}
	}

	// Token: 0x06002B3E RID: 11070 RVA: 0x00020FA3 File Offset: 0x0001F1A3
	internal void method_37()
	{
		if (this.sampleImport_0 != null && !this.sampleImport_0.IsDisposed)
		{
			this.sampleImport_0.Close();
			this.sampleImport_0 = null;
		}
	}

	// Token: 0x06002B3F RID: 11071 RVA: 0x00108490 File Offset: 0x00106690
	public void method_38()
	{
		if (this.gclass807_0 == this.gclass808_0 && this.gclass808_0.list_1.Count != 0 && this.rotateBy_0 == null)
		{
			this.rotateBy_0 = new RotateBy();
			this.rotateBy_0.ShowDialog(GClass1187.smethod_0());
			this.rotateBy_0 = null;
		}
	}

	// Token: 0x06002B40 RID: 11072 RVA: 0x001084E8 File Offset: 0x001066E8
	public void method_39()
	{
		if (this.gclass807_0 == this.gclass808_0 && this.gclass808_0.list_1.Count != 0 && this.scaleBy_0 == null)
		{
			float num = this.gclass808_0.method_81(true);
			if (num == -1f)
			{
				num = 5f;
			}
			this.scaleBy_0 = new ScaleBy();
			this.scaleBy_0.method_0(0.5f);
			this.scaleBy_0.method_1(Math.Max(num, 1f));
			this.scaleBy_0.ShowDialog(GClass1187.smethod_0());
			this.scaleBy_0 = null;
		}
	}

	// Token: 0x06002B41 RID: 11073 RVA: 0x00020FCC File Offset: 0x0001F1CC
	public void method_40()
	{
		if (this.gclass807_0 == this.gclass808_0 && this.polygon_0 == null)
		{
			this.polygon_0 = new Polygon();
			this.polygon_0.ShowDialog(GClass1187.smethod_0());
			this.polygon_0 = null;
		}
	}

	// Token: 0x06002B42 RID: 11074 RVA: 0x00108584 File Offset: 0x00106784
	public void method_41()
	{
		if (this.gclass807_0 == this.gclass808_0 && this.gclass808_0.gclass1058_1 != null && this.convertToStream_0 == null)
		{
			this.convertToStream_0 = new ConvertToStream(this.gclass808_0.gclass1058_1);
			this.convertToStream_0.ShowDialog(GClass1187.smethod_0());
			this.convertToStream_0 = null;
		}
	}

	// Token: 0x06002B43 RID: 11075 RVA: 0x001085E4 File Offset: 0x001067E4
	internal void method_42(bool bool_15)
	{
		this.method_43();
		GClass1187.smethod_65(true);
		new SongSetup(false, bool_15).ShowDialog(GClass1187.smethod_0());
		GClass1187.smethod_65(false);
		if (!this.gclass1095_0.gclass1051_0.bool_6)
		{
			GClass651.smethod_17();
		}
		this.gclass1095_0.LoadComboColours(false);
		this.gclass1095_0.method_0(true);
	}

	// Token: 0x06002B44 RID: 11076 RVA: 0x00021007 File Offset: 0x0001F207
	internal bool method_43()
	{
		if (this.openDialog_0 != null)
		{
			this.openDialog_0.Close();
			this.openDialog_0 = null;
			return true;
		}
		return false;
	}

	// Token: 0x06002B45 RID: 11077 RVA: 0x00108648 File Offset: 0x00106848
	internal void method_44(bool bool_15)
	{
		if (this.openDialog_0 != null && !this.openDialog_0.IsDisposed && this.openDialog_0.Visible)
		{
			this.openDialog_0.Focus();
			return;
		}
		this.openDialog_0 = new OpenDialog(bool_15);
		this.openDialog_0.Location = new Point(GClass1187.smethod_0().Location.X + 10, GClass1187.smethod_0().Location.Y + 55);
		this.openDialog_0.Show(GClass1187.smethod_0());
	}

	// Token: 0x06002B46 RID: 11078 RVA: 0x00021026 File Offset: 0x0001F226
	public void method_45()
	{
		GClass1187.smethod_65(false);
		GClass572.smethod_2(false);
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x00021034 File Offset: 0x0001F234
	private void gotoTime_0_FormClosing(object sender, FormClosingEventArgs e)
	{
		GClass1187.smethod_65(false);
		this.bool_8 = false;
		this.gotoTime_0 = null;
	}

	// Token: 0x06002B48 RID: 11080 RVA: 0x001086DC File Offset: 0x001068DC
	private void method_46()
	{
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_54), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)6, delegate(object object_0, EventArgs eventArgs_0)
		{
			this.bool_8 = false;
			return this.gclass807_0.HandleRelease();
		}, GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)5, new GDelegate134(this.method_53), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)3, new GDelegate134(this.method_55), GEnum192.Default, (GEnum193)0);
		GClass1595.smethod_4(new GClass1595.GDelegate114(this.method_51));
		GClass1328.smethod_39((GEnum249)2, new GDelegate134(this.method_56), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_48), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, delegate(object object_0, EventArgs eventArgs_0)
		{
			if (this.gclass807_0.HandleWheelDown())
			{
				return true;
			}
			this.method_50((!GClass1595.bool_2) ? 1 : 4);
			return true;
		}, GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)1, delegate(object object_0, EventArgs eventArgs_0)
		{
			if (GClass1595.bool_1)
			{
				if (this.bool_10)
				{
					this.method_85(null, null);
					return true;
				}
				if (this.gclass807_0.HandleAltWheelUp())
				{
					return true;
				}
			}
			return false;
		}, GEnum192.AltOverrides, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.method_47), GEnum192.AltOverrides, (GEnum193)0);
	}

	// Token: 0x06002B49 RID: 11081 RVA: 0x0002104A File Offset: 0x0001F24A
	private bool method_47(object object_0, EventArgs eventArgs_0)
	{
		if (GClass1595.bool_1)
		{
			if (this.bool_10)
			{
				this.method_86(null, null);
				return true;
			}
			if (this.gclass807_0.HandleAltWheelDown())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002B4A RID: 11082 RVA: 0x00021075 File Offset: 0x0001F275
	private bool method_48(object object_0, EventArgs eventArgs_0)
	{
		if (this.gclass807_0.HandleWheelUp())
		{
			return true;
		}
		this.method_49((!GClass1595.bool_2) ? 1 : 4);
		return true;
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x001087B0 File Offset: 0x001069B0
	private void method_49(int int_10)
	{
		if (GClass1519.smethod_74())
		{
			if (GClass1519.genum277_0 == (GEnum277)1)
			{
				int_10 *= 250 / (int)GClass1519.smethod_75() + 1;
			}
			int num = (GClass1519.genum277_0 == (GEnum277)1) ? 1 : this.method_87();
			int num2 = (int)(GClass1519.smethod_75() / (double)num) * int_10;
			GClass1519.smethod_3(this.gclass813_0.method_27((double)(GClass1519.int_4 - num2), (double)GClass1519.int_4), this.genum134_0 == GEnum134.Design, false);
			return;
		}
		int num3 = 1000 / this.method_87() * int_10;
		int num4 = GClass1519.int_4 - num3;
		num4 -= num4 - 1000 / this.method_87() * Math.DivRem(num4, 1000 / this.method_87(), out num3);
		if (num4 < 0)
		{
			num4 = 0;
		}
		GClass1519.smethod_3(num4, false, false);
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x00108870 File Offset: 0x00106A70
	private void method_50(int int_10)
	{
		if (GClass1519.smethod_74())
		{
			if (GClass1519.genum277_0 == (GEnum277)1)
			{
				int_10 *= 250 / (int)GClass1519.smethod_75() + 1;
			}
			int num = (GClass1519.genum277_0 == (GEnum277)1) ? 1 : this.method_87();
			int num2 = (int)(GClass1519.smethod_75() / (double)num) * int_10;
			GClass1519.smethod_3(this.gclass813_0.method_27((double)(GClass1519.int_4 + num2), (double)GClass1519.int_4), this.genum134_0 == GEnum134.Design, false);
			return;
		}
		int num3 = 1000 / this.method_87() * int_10;
		int num4 = GClass1519.int_4 + num3;
		num4 += 1000 / this.method_87() * Math.DivRem(num4, 1000 / this.method_87(), out num3) - num4;
		GClass1519.smethod_3(num4, false, false);
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x0010892C File Offset: 0x00106B2C
	private bool method_51(object object_0, GEnum104 genum104_0, bool bool_15)
	{
		if (GClass572.bool_7)
		{
			return false;
		}
		if (this.bool_5 && GClass1519.genum277_0 == (GEnum277)1 && genum104_0 == GEnum104.Escape)
		{
			this.method_82();
			return true;
		}
		if (this.gclass807_0.HandleKey(genum104_0, bool_15))
		{
			return false;
		}
		if (GClass1595.bool_0)
		{
			if (genum104_0 == GEnum104.Up)
			{
				this.method_71(Math.Min(100.0, GClass1519.smethod_37() + (double)(GClass1595.bool_2 ? 3 : 25)));
				return true;
			}
			if (genum104_0 == GEnum104.Down)
			{
				this.method_71(Math.Max(25.0, GClass1519.smethod_37() - (double)(GClass1595.bool_2 ? 3 : 25)));
				return true;
			}
		}
		else
		{
			switch (genum104_0)
			{
			case GEnum104.Left:
				this.method_49((!GClass1595.bool_2) ? 1 : 4);
				return true;
			case GEnum104.Up:
				this.method_67();
				return true;
			case GEnum104.Right:
				this.method_50((!GClass1595.bool_2) ? 1 : 4);
				return true;
			case GEnum104.Down:
				this.method_68();
				return true;
			}
		}
		if (bool_15)
		{
			if (GClass1595.bool_0)
			{
				if (genum104_0 == GEnum104.Left)
				{
					this.method_72(null, null);
					return true;
				}
				if (genum104_0 == GEnum104.Right)
				{
					this.method_73(null, null);
					return true;
				}
				switch (genum104_0)
				{
				case GEnum104.A:
					if (GClass1595.bool_2)
					{
						this.method_34();
						return true;
					}
					break;
				case GEnum104.B:
					if (GClass1595.bool_2)
					{
						this.method_75(null, null);
					}
					else
					{
						this.method_76(null, null);
					}
					return true;
				case GEnum104.C:
					this.method_27();
					return true;
				case GEnum104.D:
					if (GClass1595.bool_2)
					{
						this.method_40();
						return true;
					}
					break;
				case GEnum104.F:
					if (GClass1595.bool_2)
					{
						this.method_41();
						return true;
					}
					break;
				case GEnum104.I:
					if (GClass1595.bool_2)
					{
						this.method_36();
						return true;
					}
					this.gclass813_0.method_18();
					return true;
				case GEnum104.L:
					this.method_32(this.gclass1095_0.gclass1051_0, true, GClass1595.bool_2);
					return true;
				case GEnum104.N:
					this.method_23();
					return true;
				case GEnum104.O:
					this.method_44(false);
					return true;
				case GEnum104.P:
					if (GClass1595.bool_2)
					{
						this.gclass813_0.method_17(false, null);
					}
					else
					{
						this.gclass813_0.method_17(true, null);
					}
					return true;
				case GEnum104.S:
					if (GClass1595.bool_2)
					{
						this.method_39();
						return true;
					}
					this.method_60();
					return true;
				case GEnum104.V:
					this.Paste();
					return true;
				case GEnum104.Y:
					this.gclass902_0.Redo();
					return true;
				case GEnum104.Z:
					this.gclass902_0.Undo();
					return true;
				}
				if (this.gclass807_0.HasGrid())
				{
					switch (genum104_0)
					{
					case GEnum104.D1:
						this.gclass807_0.method_0(GEnum135.Tiny, true);
						return true;
					case GEnum104.D2:
						this.gclass807_0.method_0(GEnum135.Small, true);
						return true;
					case GEnum104.D3:
						this.gclass807_0.method_0(GEnum135.Medium, true);
						return true;
					case GEnum104.D4:
						this.gclass807_0.method_0(GEnum135.Large, true);
						return true;
					}
				}
			}
			if (!GClass1595.bool_0)
			{
				switch (GClass1338.smethod_8(genum104_0, GEnum190.Editor))
				{
				case GEnum189.HelpToggle:
					this.method_24();
					break;
				case GEnum189.JumpToBegin:
					this.gclass808_0.method_64();
					if (this.gclass1095_0.int_18 == 0)
					{
						this.method_79(null, null);
						return true;
					}
					if (this.gclass1095_0.list_3[0].int_0 == GClass1519.int_4)
					{
						this.method_79(null, null);
					}
					else
					{
						GClass1519.smethod_3(this.gclass1095_0.list_3[0].int_0, false, false);
					}
					return true;
				case GEnum189.PlayFromBegin:
					GClass1519.Pause();
					return true;
				case GEnum189.AudioPause:
					this.method_82();
					return true;
				case GEnum189.JumpToEnd:
					if (this.gclass1095_0.list_3.Count > 0 && GClass1519.int_4 < this.gclass1095_0.list_3[this.gclass1095_0.list_3.Count - 1].int_1)
					{
						GClass1519.smethod_3(this.gclass1095_0.list_3[this.gclass1095_0.list_3.Count - 1].int_1, false, false);
					}
					else
					{
						GClass1519.smethod_3(Math.Max(0, GClass1519.smethod_8() - 500), false, false);
					}
					return true;
				case GEnum189.GridChange:
					if (this.gclass807_0.HasGrid())
					{
						this.method_26(GClass806.smethod_1(this.gclass807_0.gclass806_0.method_0()), true);
						return true;
					}
					break;
				case GEnum189.TimingSection:
					this.gclass813_0.method_17(true, null);
					return true;
				case GEnum189.InheritingSection:
					this.gclass813_0.method_17(false, null);
					return true;
				case GEnum189.RemoveSection:
					this.gclass813_0.method_18();
					return true;
				}
				if (genum104_0 == GEnum104.Space)
				{
					this.method_82();
					return true;
				}
			}
			if (!GClass1595.bool_1)
			{
				if (genum104_0 != GEnum104.Escape)
				{
					switch (genum104_0)
					{
					case GEnum104.F1:
						this.method_25(GEnum134.Compose);
						return true;
					case GEnum104.F2:
						this.method_25(GEnum134.Design);
						return true;
					case GEnum104.F3:
						this.method_25(GEnum134.Timing);
						return true;
					case GEnum104.F4:
						this.method_42(true);
						return true;
					case GEnum104.F5:
						this.method_83();
						return true;
					case GEnum104.F6:
						this.gclass813_0.method_3((GEnum144)1);
						return true;
					}
				}
				else
				{
					if (this.bool_3)
					{
						this.method_24();
						return true;
					}
					if (this.gclass807_0.HandleEscape())
					{
						if (!this.method_43())
						{
							this.method_30();
						}
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x00021098 File Offset: 0x0001F298
	internal void method_52()
	{
		if (this.genum133_0 - (GEnum133)1 <= 1)
		{
			GClass1328.smethod_18();
		}
	}

	// Token: 0x06002B4F RID: 11087 RVA: 0x000210AA File Offset: 0x0001F2AA
	private bool method_53(object object_0, EventArgs eventArgs_0)
	{
		return !this.bool_0 && this.gclass807_0.HandleDoubleClick();
	}

	// Token: 0x06002B50 RID: 11088 RVA: 0x00108E84 File Offset: 0x00107084
	private bool method_54(object object_0, EventArgs eventArgs_0)
	{
		if (!this.bool_0 && GClass1187.gclass539_0 == null && GClass1187.genum102_0 == (GEnum102)2 && !GClass572.smethod_1())
		{
			if (!this.bool_8)
			{
				if (this.gotoTime_0 != null)
				{
					this.gotoTime_0.Close();
				}
				this.gotoTime_0 = null;
			}
			if (!this.gclass807_0.IsEditingSliderPath())
			{
				if (this.gclass1405_1.gclass1360_1 != null || this.gclass807_0.gclass1405_0.gclass1360_1 != null)
				{
					return false;
				}
				int x = GClass1328.gstruct82_0.X;
				if ((float)GClass1328.gstruct82_0.Y <= GClass1187.gclass1433_0.method_2() * 16f && GClass1328.gstruct82_0.Y >= 0 && (float)x <= GClass1187.gclass1433_0.method_2() * 400f && x >= 0)
				{
					if ((float)x / (GClass1187.gclass1433_0.method_2() * 100f) >= 3f)
					{
						this.method_42(true);
					}
					else
					{
						this.method_25((GEnum134)Math.Max(0f, (float)x / (GClass1187.gclass1433_0.method_2() * 100f) + 1f));
					}
					return true;
				}
				if (this.bool_11)
				{
					GClass1519.smethod_3((int)((float)GClass1519.smethod_8() * ((float)(GClass1328.gstruct82_0.X - this.gstruct83_1.GetLeft()) / (float)this.gstruct83_1.Width)), false, false);
					return true;
				}
			}
			return this.gclass807_0.HandleClick();
		}
		return false;
	}

	// Token: 0x06002B51 RID: 11089 RVA: 0x00109000 File Offset: 0x00107200
	private bool method_55(object object_0, EventArgs eventArgs_0)
	{
		if (GClass1187.gclass539_0 != null || GClass572.smethod_1())
		{
			return false;
		}
		if (this.bool_0)
		{
			return false;
		}
		if (!this.bool_2)
		{
			this.bool_2 = true;
			if (this.gclass807_0.HandleDragStart())
			{
				return true;
			}
			if (this.bool_11)
			{
				this.genum133_0 = (GEnum133)3;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002B52 RID: 11090 RVA: 0x000210C1 File Offset: 0x0001F2C1
	private bool method_56(object object_0, EventArgs eventArgs_0)
	{
		this.gclass807_0.HandleDragEnd();
		this.genum133_0 = (GEnum133)0;
		this.bool_2 = false;
		return false;
	}

	// Token: 0x06002B53 RID: 11091 RVA: 0x00109058 File Offset: 0x00107258
	private void method_57()
	{
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1405_2 = new GClass1405(true);
		this.gclass1405_3 = new GClass1405(true);
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84(10f, 463f), 1f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.TopLeft;
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.string_0 = "Jump to specific time.";
		this.gclass1367_0.method_2(new EventHandler(this.method_33));
		this.gclass1405_1.method_11(this.gclass1367_0);
		this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("editor-kiai", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 66f), 0.98f, true, GStruct88.White, null);
		this.gclass1360_4.float_3 = 0f;
		this.gclass1405_1.method_11(this.gclass1360_4);
		this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("editor-kiai", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 66f), 1f, true, GStruct88.White, null);
		this.gclass1360_5.float_3 = 0f;
		this.gclass1360_5.bool_7 = true;
		this.gclass1405_1.method_11(this.gclass1360_5);
		this.gclass1367_1 = new GClass1367(string.Empty, 12f, new GStruct84(70f, 465f), 1f, true, GStruct88.White);
		this.gclass1405_1.method_11(this.gclass1367_1);
		this.gclass1405_2.method_11(new GClass1360(GClass1422.smethod_1("editor-menu-bg-top", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.White, null)
		{
			gstruct84_2 = new GStruct84(1024f * (float)GClass1187.gclass1433_0.method_0() / 640f, 1f)
		});
		this.gclass1405_2.method_11(new GClass1360(GClass1422.smethod_1("editor-menu-bg-bottom", (GEnum199)1, null), (GEnum196)12, GEnum275.BottomLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.White, null)
		{
			gstruct84_2 = new GStruct84(1024f * (float)GClass1187.gclass1433_0.method_0() / 640f, 1f)
		});
		this.gclass1405_2.method_11(new GClass1360(GClass1422.smethod_1("topmenu-bg", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.1f, true, GStruct88.White, null));
		this.gclass1360_9 = new GClass1360(GClass1422.smethod_1("topmenu-selection", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.8f, true, GStruct88.White, null);
		this.gclass1405_2.method_11(this.gclass1360_9);
		if (GClass1187.bool_20)
		{
			this.gclass1360_9.bool_7 = true;
		}
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("editor-timeline-plus", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(10f, 37f), 1f, true, GStruct88.White, null);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		gclass.method_2(new EventHandler(this.method_85));
		gclass.string_0 = "Increase timeline zoom";
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-timeline-minus", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(10f, 53f), 1f, true, GStruct88.White, null);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		gclass.string_0 = "Decrease timeline zoom";
		gclass.method_2(new EventHandler(this.method_86));
		this.gclass1405_1.method_11(gclass);
		float num = GClass804.smethod_0(GClass1187.smethod_0(), false) / 96f;
		GClass1367 gclass2 = new GClass1367(GClass572.smethod_3(), 10f * num, new GStruct84(70f, 70f), new GStruct84((float)GClass1187.gclass1433_0.int_0 - 140f * GClass1187.gclass1433_0.method_2(), GClass1187.gclass1387_0.method_2()), 1f, false, GStruct88.TransparentWhite, true);
		gclass2.nullable_2 = new bool?(true);
		gclass2.bool_20 = false;
		gclass2.genum270_0 = (GEnum270)2;
		gclass2.bool_17 = false;
		gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 1f, GClass1187.int_2, GClass1187.int_2 + 10000, (GEnum264)0));
		gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 10000, GClass1187.int_2 + 10500, (GEnum264)0));
		this.gclass1405_1.method_11(gclass2);
		this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("seekbar-over", (GEnum199)1, null), (GEnum196)16, GEnum275.Centre, (GEnum263)0, new GStruct84((float)this.gstruct83_1.GetLeft(), (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height / 2)), 1f, true, GStruct88.White, null);
		this.gclass1360_7.bool_7 = true;
		this.gclass1405_3.method_11(this.gclass1360_7);
		int num2 = 0;
		if (this.gclass1095_0.gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			num2 = (int)(25f + 30f * this.gclass1095_0.gclass1051_0.float_1);
			GClass572.gstruct83_0.Width = Math.Max(400 + num2, GClass572.gstruct83_0.Width);
		}
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("editor-timeline-plus", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(150 + num2), 450f), 1f, true, GStruct88.TransparentWhite, "bookmark");
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		this.gclass1360_0.method_2(new EventHandler(this.method_76));
		this.gclass1360_0.string_0 = "Add new bookmark at current location (Ctrl+B)";
		this.gclass1405_1.method_11(this.gclass1360_0);
		this.gclass1360_8 = new GClass1360(GClass1422.smethod_1("editor-timeline-minus", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(170 + num2), 450f), 1f, true, GStruct88.TransparentWhite, "bookmark");
		this.gclass1360_8.bool_1 = true;
		this.gclass1360_8.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		this.gclass1360_8.string_0 = "Remove bookmark at current location (Ctrl+Shift+B)";
		this.gclass1360_8.method_2(new EventHandler(this.method_75));
		this.gclass1405_1.method_11(this.gclass1360_8);
		this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("editor-timeline-left", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(190 + num2), 450f), 1f, true, GStruct88.TransparentWhite, "bookmark");
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		this.gclass1360_2.string_0 = "Seek to previous bookmark (Ctrl-LeftArrow)";
		this.gclass1360_2.method_2(new EventHandler(this.method_72));
		this.gclass1405_1.method_11(this.gclass1360_2);
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("editor-timeline-right", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(210 + num2), 450f), 1f, true, GStruct88.TransparentWhite, "bookmark");
		this.gclass1360_1.bool_1 = true;
		this.gclass1360_1.string_0 = "Seek to next bookmark (Ctrl-RightArrow)";
		this.gclass1360_1.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		this.gclass1360_1.method_2(new EventHandler(this.method_73));
		this.gclass1405_1.method_11(this.gclass1360_1);
		this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("editor-timeline-reset", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(242 + num2), 450f), 1f, true, GStruct88.TransparentWhite, "bookmark");
		this.gclass1360_3.bool_1 = true;
		this.gclass1360_3.string_0 = "Reset all bookmarks";
		this.gclass1360_3.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 200, (GEnum264)0);
		this.gclass1360_3.method_2(new EventHandler(this.method_74));
		this.gclass1405_1.method_11(this.gclass1360_3);
		this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("editor-rate-arrow", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(18f, 483f), 1f, true, GStruct88.White, null);
		this.gclass1405_1.method_11(this.gclass1360_6);
		GClass1413 gclass3 = new GClass1413(GEnum201.Fade, 0.5f, 1f, 0, 100, (GEnum264)0);
		gclass3.genum264_0 = (GEnum264)1;
		gclass = new GClass1360(GClass1422.smethod_1("editor-rate-25", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(85f, 470f), 1f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128), null);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = gclass3;
		gclass.object_0 = 25;
		gclass.method_2(new EventHandler(this.method_81));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-rate-50", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(62f, 470f), 1f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128), null);
		gclass.bool_1 = true;
		gclass.object_0 = 50;
		gclass.gclass1413_1 = gclass3;
		gclass.method_2(new EventHandler(this.method_81));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-rate-75", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(41f, 470f), 1f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128), null);
		gclass.bool_1 = true;
		gclass.object_0 = 75;
		gclass.method_2(new EventHandler(this.method_81));
		gclass.gclass1413_1 = gclass3;
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-rate-100", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(18f, 470f), 1f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128), null);
		gclass.bool_1 = true;
		gclass.object_0 = 100;
		gclass.method_2(new EventHandler(this.method_81));
		gclass.gclass1413_1 = gclass3;
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-rate-bg", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(77f, 470f), 1f, true, GStruct88.White, null);
		this.gclass1405_1.method_11(gclass);
		gclass3 = new GClass1413(GEnum201.Scale, 1f, 1.2f, 0, 100, (GEnum264)0);
		gclass3.genum264_0 = (GEnum264)1;
		GClass1413 gclass4 = new GClass1413(GEnum201.Scale, 1.1f, 1.2f, 0, 100, (GEnum264)0);
		gclass4.genum264_0 = (GEnum264)1;
		gclass = new GClass1360(GClass1422.smethod_1("editor-button-play", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(245f, 470f), 1f, true, GStruct88.White, null);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = gclass4;
		gclass.gclass1413_1 = gclass3;
		gclass.method_2(new EventHandler(this.method_77));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-button-pause", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(225f, 470f), 1f, true, GStruct88.White, null);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = gclass4;
		gclass.gclass1413_1 = gclass3;
		gclass.method_2(new EventHandler(this.method_78));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-button-stop", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(205f, 470f), 1f, true, GStruct88.White, null);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = gclass4;
		gclass.gclass1413_1 = gclass3;
		gclass.method_2(new EventHandler(this.method_79));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-button-test", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(175f, 470f), 1f, true, GStruct88.White, null);
		gclass.bool_1 = true;
		gclass.string_0 = "Enter test mode, where you can play through from the current location.\nThis requires saving your beatmap.";
		gclass.gclass1413_0 = gclass4;
		gclass.gclass1413_1 = gclass3;
		gclass.method_2(new EventHandler(this.method_80));
		this.gclass1405_1.method_11(gclass);
	}

	// Token: 0x06002B54 RID: 11092 RVA: 0x00109D7C File Offset: 0x00107F7C
	private static string smethod_3()
	{
		int num = GClass1486.gclass1493_9 % 34;
		GClass1486.gclass1493_9.method_6((num + 1) % 34);
		return GClass1311.smethod_0(GEnum116.EditorTip_1 + num);
	}

	// Token: 0x06002B55 RID: 11093 RVA: 0x00109DB4 File Offset: 0x00107FB4
	internal void method_58()
	{
		this.method_59();
		this.gstruct83_1 = new GStruct83((int)(110f * GClass1187.gclass1433_0.method_2()), (int)(460f * GClass1187.gclass1433_0.method_2()), (int)(GClass1187.gclass1433_0.method_2() * (float)(GClass1187.gclass1433_0.method_0() - 370)), (int)(GClass1187.gclass1433_0.method_2() * 20f));
		GClass572.gstruct83_0 = new GStruct83((int)(110f * GClass1187.gclass1433_0.method_2()), (int)(430f * GClass1187.gclass1433_0.method_2()), (int)(GClass1187.gclass1433_0.method_2() * (float)(GClass1187.gclass1433_0.method_0() - 440)), (int)(GClass1187.gclass1433_0.method_2() * 40f));
	}

	// Token: 0x06002B56 RID: 11094 RVA: 0x00109E7C File Offset: 0x0010807C
	private void method_59()
	{
		this.gstruct83_2 = new GStruct83((int)(GClass1187.gclass1433_0.method_2() * (float)this.int_1), (int)(GClass1187.gclass1433_0.method_2() * (float)this.int_2), (int)(GClass1187.gclass1433_0.method_2() * (float)this.int_8), (int)(GClass1187.gclass1433_0.method_2() * (float)this.int_0));
	}

	// Token: 0x06002B57 RID: 11095 RVA: 0x00109EE0 File Offset: 0x001080E0
	internal void method_60()
	{
		this.gclass808_0.method_64();
		this.method_16(true, false, false, true);
		this.gclass1095_0.method_38(false, false, false, false);
		GClass1507.smethod_15(this.gclass1095_0.gclass1051_0);
		GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Editor_FileOperations_SavedBeatmap), 1000, (GEnum197)0);
		this.gclass902_0.bool_3 = false;
	}

	// Token: 0x06002B58 RID: 11096 RVA: 0x00109F44 File Offset: 0x00108144
	internal bool method_61(GClass1051 gclass1051_0)
	{
		if (this.gclass808_0.gclass1095_1 != null)
		{
			this.gclass808_0.gclass1095_1.Dispose();
			this.gclass808_0.gclass1095_1 = null;
		}
		bool result;
		try
		{
			if (gclass1051_0 == null)
			{
				this.gclass808_0.OnReferenceBeatmapChanged();
				result = false;
			}
			else
			{
				this.gclass808_0.gclass1095_1 = new GClass1102(true, true);
				this.gclass808_0.gclass1095_1.method_4(gclass1051_0, GEnum148.None);
				this.gclass808_0.gclass1095_1.method_33(true, false);
				this.gclass808_0.gclass1095_1.gclass1005_0 = new GClass1005(this.gclass808_0.gclass1095_1);
				this.gclass808_0.OnReferenceBeatmapChanged();
				result = true;
			}
		}
		catch (Exception)
		{
			this.gclass808_0.OnReferenceBeatmapChanged();
			result = false;
		}
		return result;
	}

	// Token: 0x06002B59 RID: 11097 RVA: 0x000210DD File Offset: 0x0001F2DD
	internal bool method_62()
	{
		this.gclass808_0.method_64();
		return this.gclass1095_0.method_38(false, false, true, false);
	}

	// Token: 0x06002B5A RID: 11098 RVA: 0x000210F9 File Offset: 0x0001F2F9
	internal bool method_63(bool bool_15)
	{
		if (this.gclass902_0.bool_3)
		{
			this.gclass808_0.method_64();
			if (!this.gclass1095_0.method_38(bool_15, false, false, false))
			{
				return false;
			}
			this.gclass902_0.bool_3 = false;
		}
		return true;
	}

	// Token: 0x06002B5B RID: 11099 RVA: 0x0010A014 File Offset: 0x00108214
	internal void method_64()
	{
		this.method_43();
		GClass1187.smethod_65(true);
		if (new SongSetup(true, false).ShowDialog(GClass1187.smethod_0()) == DialogResult.OK)
		{
			GClass1507.list_0.Sort();
			this.gclass1095_0.gclass1051_0.int_2 = 0;
			GClass1507.smethod_35(this.gclass1095_0.gclass1051_0.bool_10 ? this.gclass1095_0.gclass1051_0.method_51() : this.gclass1095_0.gclass1051_0.method_42());
			if (this.gclass1095_0.int_18 > 0 && MessageBox.Show(GClass1311.smethod_0(GEnum116.Editor_FileOperations_SaveAsDialog), "osu!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
			{
				this.gclass1095_0.method_5();
				this.gclass1095_0.method_38(false, false, false, false);
			}
		}
		GClass1187.smethod_65(false);
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x0010A0E4 File Offset: 0x001082E4
	internal void method_65()
	{
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		if (!gclass1051_.bool_10)
		{
			this.method_60();
			this.method_66();
			GClass1187.smethod_49(gclass1051_.string_19 + ".osz", gclass1051_.method_42());
		}
	}

	// Token: 0x06002B5D RID: 11101 RVA: 0x0010A12C File Offset: 0x0010832C
	internal void method_66()
	{
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		if (gclass1051_.bool_10)
		{
			return;
		}
		try
		{
			GClass605.smethod_19(Path.Combine(gclass1051_.method_42(), "Thumbs.db"));
		}
		catch
		{
		}
		List<string> list = new List<string>();
		foreach (string text in Directory.GetFiles(gclass1051_.method_42()))
		{
			GClass572.GClass783 gclass = new GClass572.GClass783();
			GEnum114 genum = GClass605.smethod_23(text);
			gclass.string_0 = Path.GetFileName(text);
			if (genum != (GEnum114)0 && genum != (GEnum114)2)
			{
				switch (genum)
				{
				case (GEnum114)7:
				case (GEnum114)8:
				case (GEnum114)9:
				case (GEnum114)13:
					goto IL_109;
				case (GEnum114)12:
					if (GClass605.smethod_22(text) == "png" || gclass.string_0 == "pause-overlay.jpg" || gclass.string_0 == "spinner-background.jpg" || GClass572.gclass572_0.gclass635_0.list_1.Find(new Predicate<GClass629>(gclass.method_0)) != null)
					{
						goto IL_109;
					}
					break;
				}
				list.Add(text);
			}
			IL_109:;
		}
		if (list.Count <= 0)
		{
			return;
		}
		string text2 = string.Empty;
		foreach (string str in list)
		{
			text2 = text2 + str + "\n";
		}
		text2 = text2.Trim(new char[]
		{
			'\n'
		});
		if (DialogResult.Yes != MessageBox.Show(GClass1311.smethod_0(GEnum116.Editor_FileOperations_UnusedFilesInDirectoryDialog) + "\n\n" + text2, "osu!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
		{
			return;
		}
		foreach (string string_ in list)
		{
			try
			{
				GClass605.smethod_19(string_);
			}
			catch
			{
			}
		}
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x00021133 File Offset: 0x0001F333
	internal void method_67()
	{
		if (GClass1519.int_19 != GClass1519.smethod_80().Count - 1)
		{
			GClass1519.smethod_3((int)GClass1519.smethod_80()[GClass1519.int_19 + 1].double_1, false, false);
		}
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x0010A344 File Offset: 0x00108544
	internal void method_68()
	{
		if (GClass1519.int_19 >= 0)
		{
			if ((double)GClass1519.int_4 - GClass1519.smethod_80()[GClass1519.int_19].double_1 > 1000.0)
			{
				GClass1519.smethod_3((int)GClass1519.smethod_80()[GClass1519.int_19].double_1, false, false);
				return;
			}
			if (GClass1519.int_19 != 0)
			{
				GClass1519.smethod_3((int)GClass1519.smethod_80()[GClass1519.int_19 - 1].double_1, false, false);
			}
		}
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x00021166 File Offset: 0x0001F366
	private float method_69(double double_1)
	{
		return (float)this.gstruct83_1.X + (float)this.gstruct83_1.Width * ((float)double_1 / (float)GClass1519.smethod_8());
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x0010A3C4 File Offset: 0x001085C4
	private void method_70()
	{
		List<GClass1539> list = GClass1519.smethod_80();
		if (list == null)
		{
			return;
		}
		GClass1187.gclass1383_0.method_0();
		for (int i = 0; i < list.Count; i++)
		{
			GClass1539 gclass = list[i];
			if (gclass.method_2())
			{
				float num = this.method_69(gclass.double_1);
				float num2 = this.method_69((i == list.Count - 1) ? ((double)GClass1519.smethod_8()) : list[i + 1].double_1);
				GClass1187.gclass1383_0.method_1(new GStruct84(num, (float)this.gstruct83_1.GetTop() + (float)this.gstruct83_1.Height * 0.36f), new GStruct84(num2, (float)this.gstruct83_1.GetTop() + (float)this.gstruct83_1.Height * 0.64f), GClass572.gstruct88_0);
			}
		}
		foreach (GClass634 gclass2 in this.gclass635_0.list_0)
		{
			float num3 = this.method_69((double)gclass2.int_2);
			float num4 = this.method_69((double)gclass2.int_0);
			GClass1187.gclass1383_0.method_1(new GStruct84(num3, (float)this.gstruct83_1.GetTop() + (float)this.gstruct83_1.Height * 0.4f), new GStruct84(num4, (float)this.gstruct83_1.GetTop() + (float)this.gstruct83_1.Height * 0.6f), GClass572.gstruct88_1);
		}
		GClass1187.gclass1383_0.method_2();
		float float_ = (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height / 2);
		GClass1187.gclass1382_0.method_1();
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gstruct83_1.GetLeft(), float_), GClass572.gstruct88_3);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gstruct83_1.GetRight(), float_), GClass572.gstruct88_3);
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		if (gclass1051_.int_15 >= 0)
		{
			float num5 = this.method_69((double)gclass1051_.int_15);
			GClass1187.gclass1382_0.method_2(new GStruct84(num5, (float)this.gstruct83_1.GetTop()), GClass572.gstruct88_6);
			GClass1187.gclass1382_0.method_2(new GStruct84(num5, (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height)), GClass572.gstruct88_6);
		}
		foreach (int num6 in this.gclass1095_0.list_1)
		{
			float num7 = this.method_69((double)num6);
			GClass1187.gclass1382_0.method_2(new GStruct84(num7, (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height / 2)), GClass572.gstruct88_2);
			GClass1187.gclass1382_0.method_2(new GStruct84(num7, (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height)), GClass572.gstruct88_2);
		}
		for (int j = 0; j < list.Count; j++)
		{
			GClass1539 gclass3 = list[j];
			float num8 = this.method_69(gclass3.double_1);
			GStruct88 gstruct = gclass3.method_0() ? GClass572.gstruct88_4 : GClass572.gstruct88_5;
			GClass1187.gclass1382_0.method_2(new GStruct84(num8, (float)this.gstruct83_1.GetTop()), gstruct);
			GClass1187.gclass1382_0.method_2(new GStruct84(num8, (float)(this.gstruct83_1.GetTop() + this.gstruct83_1.Height / 2)), gstruct);
		}
		GClass1187.gclass1382_0.method_3();
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x0010A7A0 File Offset: 0x001089A0
	internal void method_71(double double_1)
	{
		if (double_1 >= 25.0 && double_1 <= 100.0)
		{
			bool flag = Math.Abs(GClass1519.smethod_37() - double_1) > 10.0;
			GClass1519.smethod_38(double_1);
			if (this.gclass1360_6 != null)
			{
				float num = (float)(double_1 - 25.0) / 75f * 66f + 567f;
				this.gclass1360_6.method_17(new GStruct84(640f - num, 473f), flag ? 300 : 80);
				GClass1187.editorControl_0.method_5(double_1);
			}
		}
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x0010A840 File Offset: 0x00108A40
	private void method_72(object sender, EventArgs e)
	{
		int num = -1;
		foreach (int num2 in this.gclass1095_0.list_1)
		{
			if (num2 >= GClass1519.int_4 - 500)
			{
				break;
			}
			num = num2;
		}
		if (num >= 0)
		{
			GClass1519.smethod_3(num, false, false);
		}
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x0010A8B4 File Offset: 0x00108AB4
	private void method_73(object sender, EventArgs e)
	{
		foreach (int num in this.gclass1095_0.list_1)
		{
			if (num > GClass1519.int_4 + 50)
			{
				GClass1519.smethod_3(num, false, false);
				break;
			}
		}
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x0010A91C File Offset: 0x00108B1C
	private void method_74(object sender, EventArgs e)
	{
		if (MessageBox.Show(GClass1187.smethod_0(), "Remove all bookmarks?", "osu!", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.OK)
		{
			this.gclass902_0.method_16<int>((GEnum142)3, (GEnum141)9, this.gclass1095_0.list_1);
			this.gclass1095_0.list_1.Clear();
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x0010A97C File Offset: 0x00108B7C
	private void method_75(object sender, EventArgs e)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < this.gclass1095_0.list_1.Count; i++)
		{
			int num3 = Math.Abs(this.gclass1095_0.list_1[i] - GClass1519.int_4);
			if (num3 < 2000 && (num3 < num2 || num2 == -1))
			{
				num = i;
				num2 = num3;
			}
		}
		if (num > -1)
		{
			this.gclass902_0.method_17((GEnum142)3, (GEnum141)9, this.gclass1095_0.list_1[num]);
			this.gclass1095_0.list_1.RemoveAt(num);
			this.gclass1095_0.list_1.Sort();
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x0010AA30 File Offset: 0x00108C30
	private void method_76(object sender, EventArgs e)
	{
		int num = this.gclass813_0.method_26((double)GClass1519.int_4);
		if (!this.gclass1095_0.list_1.Contains(num))
		{
			this.gclass902_0.method_17((GEnum142)3, (GEnum141)8, num);
			this.gclass1095_0.list_1.Add(num);
			this.gclass1095_0.list_1.Sort();
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x0002118B File Offset: 0x0001F38B
	private void method_77(object sender, EventArgs e)
	{
		if (GClass1519.genum277_0 == (GEnum277)1)
		{
			GClass1519.Pause();
			return;
		}
		this.method_82();
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x000211A1 File Offset: 0x0001F3A1
	private void method_78(object sender, EventArgs e)
	{
		this.method_82();
	}

	// Token: 0x06002B6A RID: 11114 RVA: 0x0010AAA4 File Offset: 0x00108CA4
	private void method_79(object sender, EventArgs e)
	{
		GClass1519.smethod_4();
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			gclass.StopHitSounds();
		}
	}

	// Token: 0x06002B6B RID: 11115 RVA: 0x000211A9 File Offset: 0x0001F3A9
	private void method_80(object sender, EventArgs e)
	{
		this.method_83();
	}

	// Token: 0x06002B6C RID: 11116 RVA: 0x0010AB00 File Offset: 0x00108D00
	private void method_81(object sender, EventArgs e)
	{
		this.method_71((double)((int)((GClass1360)sender).object_0));
		((GClass1360)sender).list_0.Add(new GClass1413(GEnum201.Scale, 1.2f, 1f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0));
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x0010AB54 File Offset: 0x00108D54
	internal void method_82()
	{
		GClass1519.smethod_106();
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			gclass.StopHitSounds();
		}
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x0010ABB0 File Offset: 0x00108DB0
	internal void method_83()
	{
		GClass572.genum134_1 = this.genum134_0;
		if (this.gclass1095_0.list_3.Count == 0)
		{
			return;
		}
		if (GClass1519.genum277_0 == (GEnum277)1)
		{
			this.method_82();
		}
		if (this.gclass808_0 != null)
		{
			this.gclass808_0.method_65();
			this.gclass808_0.method_64();
		}
		this.method_11(true);
		this.gclass902_0.method_19(false, false);
		if (GClass1519.smethod_75() <= 0.0)
		{
			MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorControl_OneSectionRequiredWarning), "osu!", MessageBoxButtons.OK);
			return;
		}
		this.gclass902_0.bool_8 = true;
		while (!GClass1519.smethod_80()[0].method_0())
		{
			GClass1519.smethod_80().RemoveAt(0);
			GClass1519.smethod_69(false);
		}
		this.gclass902_0.bool_8 = false;
		this.method_35();
		this.method_37();
		GClass1187.bool_15 = true;
		GClass1187.int_7 = GClass1519.int_4;
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		GClass567.smethod_1(gclass1051_.method_2());
		if (this.gclass1095_0.list_3.FindAll(new Predicate<GClass1056>(GClass572.GClass781.Instance.method_8)).Count == 0)
		{
			GClass1187.int_7 = 0;
		}
		if (this.gclass902_0.bool_3 && !this.gclass1095_0.method_38(true, false, false, false))
		{
			GClass1187.bool_15 = false;
			return;
		}
		if (gclass1051_.method_34(gclass1051_.method_2()))
		{
			gclass1051_.method_22(gclass1051_.method_2());
		}
		this.method_43();
		if (GClass1486.gclass1491_64)
		{
			GClass635.int_2 = (GClass1507.smethod_4().nullable_0 ?? GClass1486.gclass1493_5.method_5());
		}
		GClass1187.smethod_71(GEnum113.Play, false, 0);
	}

	// Token: 0x06002B6F RID: 11119 RVA: 0x0010AD68 File Offset: 0x00108F68
	internal static bool smethod_4(string string_0)
	{
		if (GClass572.gclass572_0 != null)
		{
			if (GClass1187.genum113_1 == GEnum113.Edit)
			{
				if (!GClass1519.smethod_9())
				{
					GClass1519.smethod_106();
				}
				int int_ = 0;
				if (int.TryParse(string_0, out int_))
				{
					GClass1519.smethod_3(int_, false, false);
					return true;
				}
				try
				{
					if (string_0.IndexOf('(') <= 0)
					{
						string[] array = string_0.Replace("-", string.Empty).Trim().Split(new char[]
						{
							':'
						});
						int num = 0;
						int i = array.Length;
						int num2;
						int num3;
						if (i != 2)
						{
							if (i != 3)
							{
								return false;
							}
							num2 = int.Parse(array[0]);
							num3 = int.Parse(array[1]);
							num = int.Parse(array[2]);
						}
						else
						{
							num2 = int.Parse(array[0]);
							num3 = int.Parse(array[1]);
						}
						GClass1519.smethod_3(num2 * 60000 + num3 * 1000 + num, false, false);
						return true;
					}
					GClass572.GClass784 gclass = new GClass572.GClass784();
					gclass.int_0 = int.Parse(string_0.Substring(0, 2)) * 60000 + int.Parse(string_0.Substring(3, 2)) * 1000 + int.Parse(string_0.Substring(6, 3)) - 20;
					int num4 = GClass572.gclass572_0.gclass1095_0.list_3.FindIndex(new Predicate<GClass1056>(gclass.method_0));
					if (num4 < 0 || string_0.IndexOf(')') < 0)
					{
						GClass1519.smethod_3(gclass.int_0 + 20, false, false);
						return true;
					}
					GClass1519.smethod_3(GClass572.gclass572_0.gclass1095_0.list_3[num4].int_0, false, false);
					GClass572.gclass572_0.method_29();
					GClass572.gclass572_0.method_25(GEnum134.Compose);
					string[] array2 = string_0.Substring(11, string_0.IndexOf(')') - 11).Split(new char[]
					{
						','
					});
					if (array2.Length != 0 && array2[0].IndexOf('|') > 0)
					{
						string[] array3 = array2;
						for (int j = 0; j < array3.Length; j++)
						{
							string[] array4 = array3[j].Split(new char[]
							{
								'|'
							});
							int num5 = 0;
							int num6 = 0;
							int.TryParse(array4[0], out num5);
							int.TryParse(array4[1], out num6);
							for (int k = num4; k < GClass572.gclass572_0.gclass1095_0.int_18; k++)
							{
								GClass1056 gclass2 = GClass572.gclass572_0.gclass1095_0.list_3[k];
								if (gclass2.int_0 == num5 && GClass572.gclass572_0.gclass1095_0.gclass1005_0.method_48(gclass2.gstruct84_0, false) == num6)
								{
									GClass572.gclass572_0.gclass808_0.SelectObject(gclass2);
								}
							}
						}
					}
					else
					{
						List<int> list = new List<int>();
						foreach (string s in array2)
						{
							list.Add(int.Parse(s));
						}
						if (list.Count == 1)
						{
							GClass572.gclass572_0.gclass808_0.SelectObject(GClass572.gclass572_0.gclass1095_0.list_3[num4]);
						}
						else
						{
							for (int l = num4; l < GClass572.gclass572_0.gclass1095_0.int_18; l++)
							{
								if (GClass572.gclass572_0.gclass1095_0.list_3[l].GetComboNumber() == list[0])
								{
									GClass572.gclass572_0.gclass808_0.SelectObject(GClass572.gclass572_0.gclass1095_0.list_3[l]);
									list.RemoveAt(0);
								}
								if (list.Count == 0)
								{
									break;
								}
							}
						}
					}
				}
				catch (Exception)
				{
					GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Editor_FileOperations_InvalidFormat));
					return false;
				}
				return true;
			}
		}
		GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Editor_FileOperations_LoadSelectionRequirement));
		return false;
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x000211B1 File Offset: 0x0001F3B1
	internal static double smethod_5(double double_1, double double_2, double double_3)
	{
		return double_1 * double_2 * double_3 / 1000.0;
	}

	// Token: 0x06002B71 RID: 11121 RVA: 0x000211C2 File Offset: 0x0001F3C2
	internal static double smethod_6(double double_1, double double_2, double double_3)
	{
		if (double_2 != 0.0)
		{
			if (double_3 != 0.0)
			{
				return double_1 * 1000.0 / double_3 / double_2;
			}
		}
		return 0.0;
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x0010B148 File Offset: 0x00109348
	private void method_84()
	{
		this.gclass1405_4.method_14(false);
		this.int_4 = (int)(6000f / this.method_89());
		this.int_5 = GClass1519.int_4 - this.int_4 / 2;
		this.int_6 = GClass1519.int_4 + this.int_4 / 2;
		this.gclass807_0.UpdateTimelineObjects();
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x0010B1A8 File Offset: 0x001093A8
	private void method_85(object sender, EventArgs e)
	{
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		float float_;
		this.method_90(float_ = GClass1614.smethod_18(this.method_89() + 0.1f, 0.1f, 8f));
		gclass1051_.float_6 = float_;
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x0010B1EC File Offset: 0x001093EC
	private void method_86(object sender, EventArgs e)
	{
		GClass1051 gclass1051_ = this.gclass1095_0.gclass1051_0;
		float float_;
		this.method_90(float_ = GClass1614.smethod_18(this.method_89() - 0.1f, 0.1f, 8f));
		gclass1051_.float_6 = float_;
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x000211F7 File Offset: 0x0001F3F7
	internal int method_87()
	{
		return this.int_3;
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x000211FF File Offset: 0x0001F3FF
	internal void method_88(int int_10)
	{
		this.int_3 = GClass1614.smethod_17(int_10, 1, 128);
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x00021213 File Offset: 0x0001F413
	internal float method_89()
	{
		return GClass572.float_0;
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x0002121A File Offset: 0x0001F41A
	internal void method_90(float float_1)
	{
		GClass572.float_0 = float_1;
		this.method_58();
	}

	// Token: 0x06002B79 RID: 11129 RVA: 0x0010B230 File Offset: 0x00109430
	private void method_91()
	{
		if (GClass1519.smethod_74() && this.method_87() > 0)
		{
			this.double_0 = GClass1519.smethod_75() / (double)this.method_87();
		}
		else
		{
			this.double_0 = 250.0;
		}
		this.gclass807_0.DrawTimelineContent();
		this.gclass1405_4.method_21();
		GClass1187.gclass1382_0.method_1();
		if (this.genum134_0 != GEnum134.Timing && GClass1519.smethod_80() != null)
		{
			int int_ = this.gclass1095_0.gclass1051_0.int_15;
			if (int_ >= 0 && int_ >= this.int_5 && int_ <= this.int_6)
			{
				float num = this.method_93((double)int_);
				GClass1187.gclass1382_0.method_2(new GStruct84(num, (float)this.gstruct83_2.GetTop()), GClass572.gstruct88_6);
				GClass1187.gclass1382_0.method_2(new GStruct84(num, (float)this.gstruct83_2.GetBottom()), GClass572.gstruct88_6);
			}
			foreach (GClass1539 gclass in GClass1519.smethod_80())
			{
				if (gclass.double_1 >= (double)this.int_5 && gclass.double_1 <= (double)this.int_6)
				{
					GStruct88 gstruct = gclass.method_0() ? new GStruct88(180, 20, 20, 150) : new GStruct88(156, byte.MaxValue, 0, 150);
					float num2 = this.method_93(gclass.double_1);
					GClass1187.gclass1382_0.method_2(new GStruct84(num2, (float)this.gstruct83_2.GetTop()), gstruct);
					GClass1187.gclass1382_0.method_2(new GStruct84(num2, (float)this.gstruct83_2.GetBottom()), gstruct);
				}
			}
		}
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gstruct83_2.GetLeft(), (float)this.gstruct83_2.GetBottom()), this.gstruct88_16);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gstruct83_2.GetRight(), (float)this.gstruct83_2.GetBottom()), this.gstruct88_16);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)(this.gstruct83_2.GetLeft() + this.gstruct83_2.Width / 2 - 1), (float)this.gstruct83_2.GetTop()), this.gstruct88_16);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)(this.gstruct83_2.GetLeft() + this.gstruct83_2.Width / 2 - 1), (float)this.gstruct83_2.GetBottom()), this.gstruct88_16);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)(this.gstruct83_2.GetLeft() + this.gstruct83_2.Width / 2 + 1), (float)this.gstruct83_2.GetTop()), this.gstruct88_16);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)(this.gstruct83_2.GetLeft() + this.gstruct83_2.Width / 2 + 1), (float)this.gstruct83_2.GetBottom()), this.gstruct88_16);
		int num3;
		double num4;
		if (GClass1519.smethod_74())
		{
			num3 = (int)Math.Floor(((double)this.int_5 - GClass1519.smethod_78()) / GClass1519.smethod_75());
			num4 = (double)num3 * GClass1519.smethod_75() + GClass1519.smethod_78();
		}
		else
		{
			num3 = 0;
			num4 = (double)this.int_5 / this.double_0;
		}
		int num5 = (int)GClass1519.smethod_83();
		if (this.double_0 > 1E-05)
		{
			int num6 = 0;
			for (double num7 = num4; num7 < (double)this.int_6; num7 += this.double_0)
			{
				int num8 = num6 % this.method_87();
				GStruct88 gstruct2 = (num8 == 0) ? this.gstruct88_13 : ((num8 * 2 % this.method_87() == 0) ? this.gstruct88_11 : ((num8 * 3 % this.method_87() == 0) ? this.gstruct88_12 : ((num8 * 4 % this.method_87() == 0) ? this.gstruct88_9 : ((num8 * 5 % this.method_87() == 0) ? this.gstruct88_10 : ((num8 * 6 % this.method_87() == 0) ? this.gstruct88_14 : ((num8 * 7 % this.method_87() == 0) ? this.gstruct88_10 : ((num8 * 8 % this.method_87() == 0) ? this.gstruct88_10 : ((num8 * 9 % this.method_87() != 0) ? this.gstruct88_15 : this.gstruct88_10))))))));
				int bottom = this.gstruct83_2.GetBottom();
				if (num7 >= (double)this.int_5)
				{
					if (num6 % this.method_87() == 0)
					{
						GClass1187.gclass1382_0.method_2(new GStruct84(this.method_93(num7), (float)(this.gstruct83_2.GetBottom() - this.int_7 * ((num3 % num5 != 0) ? 1 : 2))), gstruct2);
						GClass1187.gclass1382_0.method_2(new GStruct84(this.method_93(num7), (float)bottom), gstruct2);
					}
					else
					{
						GClass1187.gclass1382_0.method_2(new GStruct84(this.method_93(num7), (float)(this.gstruct83_2.GetBottom() - this.int_7 / 8 * 7)), gstruct2);
						GClass1187.gclass1382_0.method_2(new GStruct84(this.method_93(num7), (float)this.gstruct83_2.GetBottom()), gstruct2);
					}
				}
				if (num6 % this.method_87() == 0)
				{
					num3++;
				}
				num6++;
			}
		}
		GStruct88 gstruct3 = new GStruct88(58, 110, 170, 240);
		foreach (int num9 in this.gclass1095_0.list_1)
		{
			if (num9 >= this.int_5 && num9 <= this.int_6)
			{
				GClass1187.gclass1382_0.method_2(new GStruct84(this.method_93((double)num9), (float)this.gstruct83_2.GetTop()), gstruct3);
				GClass1187.gclass1382_0.method_2(new GStruct84(this.method_93((double)num9), (float)this.gstruct83_2.GetBottom()), gstruct3);
			}
		}
		GClass1187.gclass1382_0.method_3();
		this.gclass807_0.DrawTimelineOverlay();
	}

	// Token: 0x06002B7A RID: 11130 RVA: 0x0010B860 File Offset: 0x00109A60
	internal float method_92(double double_1)
	{
		return (float)Math.Min(Math.Max((double)this.int_1 + (double_1 - (double)this.int_5) / (double)this.int_4 * (double)this.int_8, (double)this.int_1), (double)(this.int_1 + this.int_8));
	}

	// Token: 0x06002B7B RID: 11131 RVA: 0x0010B8B0 File Offset: 0x00109AB0
	internal float method_93(double double_1)
	{
		return (float)Math.Min(Math.Max((double)this.gstruct83_2.GetLeft() + (double_1 - (double)this.int_5) / (double)this.int_4 * (double)this.gstruct83_2.Width, (double)this.gstruct83_2.GetLeft()), (double)this.gstruct83_2.GetRight());
	}

	// Token: 0x06002B7C RID: 11132 RVA: 0x00021228 File Offset: 0x0001F428
	internal int method_94(int int_10)
	{
		return (int)((double)this.int_5 + (double)(int_10 - this.gstruct83_2.GetLeft()) / (double)this.gstruct83_2.Width * (double)this.int_4);
	}

	// Token: 0x06002B7D RID: 11133 RVA: 0x00021256 File Offset: 0x0001F456
	internal int method_95()
	{
		if (!GClass1519.smethod_74())
		{
			return GClass1519.int_4;
		}
		return this.gclass813_0.method_26((double)GClass1519.int_4);
	}

	// Token: 0x04001F7B RID: 8059
	internal static GClass572 gclass572_0;

	// Token: 0x04001F7C RID: 8060
	private bool bool_0;

	// Token: 0x04001F7D RID: 8061
	internal GClass635 gclass635_0;

	// Token: 0x04001F7E RID: 8062
	internal GClass1095 gclass1095_0;

	// Token: 0x04001F7F RID: 8063
	internal GClass902 gclass902_0;

	// Token: 0x04001F80 RID: 8064
	internal bool bool_1;

	// Token: 0x04001F81 RID: 8065
	internal bool bool_2;

	// Token: 0x04001F82 RID: 8066
	private GClass1360 gclass1360_0;

	// Token: 0x04001F83 RID: 8067
	private GClass1360 gclass1360_1;

	// Token: 0x04001F84 RID: 8068
	private GClass1360 gclass1360_2;

	// Token: 0x04001F85 RID: 8069
	private GClass1360 gclass1360_3;

	// Token: 0x04001F86 RID: 8070
	internal GEnum149 genum149_0;

	// Token: 0x04001F87 RID: 8071
	private static GStruct88 gstruct88_0 = new GStruct88(byte.MaxValue, 146, 18, 140);

	// Token: 0x04001F88 RID: 8072
	private static GStruct88 gstruct88_1 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 140);

	// Token: 0x04001F89 RID: 8073
	private static GStruct88 gstruct88_2 = new GStruct88(58, 110, 170, 240);

	// Token: 0x04001F8A RID: 8074
	private static GStruct88 gstruct88_3 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128);

	// Token: 0x04001F8B RID: 8075
	private static GStruct88 gstruct88_4 = new GStruct88(180, 20, 20, 150);

	// Token: 0x04001F8C RID: 8076
	private static GStruct88 gstruct88_5 = new GStruct88(156, byte.MaxValue, 0, 100);

	// Token: 0x04001F8D RID: 8077
	private static GStruct88 gstruct88_6 = new GStruct88(byte.MaxValue, 247, 17, 150);

	// Token: 0x04001F8E RID: 8078
	private static GStruct88 gstruct88_7 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 25);

	// Token: 0x04001F8F RID: 8079
	private static GStruct88 gstruct88_8 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 75);

	// Token: 0x04001F90 RID: 8080
	private static GStruct83 gstruct83_0;

	// Token: 0x04001F91 RID: 8081
	internal GEnum134 genum134_0;

	// Token: 0x04001F92 RID: 8082
	private bool bool_3;

	// Token: 0x04001F93 RID: 8083
	private GClass1360 gclass1360_4;

	// Token: 0x04001F94 RID: 8084
	private GClass1360 gclass1360_5;

	// Token: 0x04001F95 RID: 8085
	private bool bool_4;

	// Token: 0x04001F96 RID: 8086
	internal bool bool_5;

	// Token: 0x04001F97 RID: 8087
	internal bool bool_6 = true;

	// Token: 0x04001F98 RID: 8088
	private GClass1360 gclass1360_6;

	// Token: 0x04001F99 RID: 8089
	private GClass1360 gclass1360_7;

	// Token: 0x04001F9A RID: 8090
	private GStruct83 gstruct83_1;

	// Token: 0x04001F9B RID: 8091
	private GClass1360 gclass1360_8;

	// Token: 0x04001F9C RID: 8092
	private GClass1367 gclass1367_0;

	// Token: 0x04001F9D RID: 8093
	private GClass1367 gclass1367_1;

	// Token: 0x04001F9E RID: 8094
	private GClass1360 gclass1360_9;

	// Token: 0x04001F9F RID: 8095
	internal GClass1405 gclass1405_1;

	// Token: 0x04001FA0 RID: 8096
	internal GClass1405 gclass1405_2;

	// Token: 0x04001FA1 RID: 8097
	internal GClass1405 gclass1405_3;

	// Token: 0x04001FA2 RID: 8098
	internal AiModWindow aiModWindow_0;

	// Token: 0x04001FA3 RID: 8099
	private static bool bool_7;

	// Token: 0x04001FA4 RID: 8100
	private GotoTime gotoTime_0;

	// Token: 0x04001FA5 RID: 8101
	private bool bool_8;

	// Token: 0x04001FA6 RID: 8102
	internal readonly GStruct88 gstruct88_9 = new GStruct88(50, 128, byte.MaxValue, 225);

	// Token: 0x04001FA7 RID: 8103
	internal readonly GStruct88 gstruct88_10 = new GStruct88(byte.MaxValue, byte.MaxValue, 0, 225);

	// Token: 0x04001FA8 RID: 8104
	internal readonly GStruct88 gstruct88_11 = new GStruct88(byte.MaxValue, 0, 0, 225);

	// Token: 0x04001FA9 RID: 8105
	internal readonly GStruct88 gstruct88_12 = new GStruct88(200, 0, 200, 225);

	// Token: 0x04001FAA RID: 8106
	internal readonly GStruct88 gstruct88_13 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 220);

	// Token: 0x04001FAB RID: 8107
	internal readonly GStruct88 gstruct88_14 = new GStruct88(144, 64, 144, 225);

	// Token: 0x04001FAC RID: 8108
	internal readonly GStruct88 gstruct88_15 = new GStruct88(160, 160, 160, 225);

	// Token: 0x04001FAD RID: 8109
	internal readonly GStruct88 gstruct88_16 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x04001FAE RID: 8110
	internal readonly int int_0 = 35;

	// Token: 0x04001FAF RID: 8111
	internal readonly int int_1 = 20;

	// Token: 0x04001FB0 RID: 8112
	internal readonly int int_2 = 25;

	// Token: 0x04001FB1 RID: 8113
	private int int_3 = 1;

	// Token: 0x04001FB2 RID: 8114
	internal GEnum133 genum133_0;

	// Token: 0x04001FB3 RID: 8115
	internal double double_0 = 250.0;

	// Token: 0x04001FB4 RID: 8116
	internal int int_4;

	// Token: 0x04001FB5 RID: 8117
	internal int int_5;

	// Token: 0x04001FB6 RID: 8118
	internal int int_6;

	// Token: 0x04001FB7 RID: 8119
	private static float float_0 = 1f;

	// Token: 0x04001FB8 RID: 8120
	internal GClass1405 gclass1405_4;

	// Token: 0x04001FB9 RID: 8121
	internal GStruct83 gstruct83_2;

	// Token: 0x04001FBA RID: 8122
	internal int int_7 = 10;

	// Token: 0x04001FBB RID: 8123
	internal int int_8 = GClass1187.gclass1433_0.method_0() - 220;

	// Token: 0x04001FBC RID: 8124
	internal bool bool_9;

	// Token: 0x04001FBD RID: 8125
	internal bool bool_10;

	// Token: 0x04001FBE RID: 8126
	internal bool bool_11;

	// Token: 0x04001FBF RID: 8127
	internal GEnum136 genum136_0;

	// Token: 0x04001FC0 RID: 8128
	private GClass807 gclass807_0;

	// Token: 0x04001FC1 RID: 8129
	internal GClass808 gclass808_0;

	// Token: 0x04001FC2 RID: 8130
	internal GClass812 gclass812_0;

	// Token: 0x04001FC3 RID: 8131
	internal GClass813 gclass813_0;

	// Token: 0x04001FC4 RID: 8132
	private RotateBy rotateBy_0;

	// Token: 0x04001FC5 RID: 8133
	private ScaleBy scaleBy_0;

	// Token: 0x04001FC6 RID: 8134
	private Polygon polygon_0;

	// Token: 0x04001FC7 RID: 8135
	private ConvertToStream convertToStream_0;

	// Token: 0x04001FC8 RID: 8136
	private SampleImport sampleImport_0;

	// Token: 0x04001FC9 RID: 8137
	private static GEnum134 genum134_1;

	// Token: 0x04001FCA RID: 8138
	private readonly GStruct88 gstruct88_17 = GStruct88.White;

	// Token: 0x04001FCB RID: 8139
	private OpenDialog openDialog_0;

	// Token: 0x04001FCC RID: 8140
	internal bool bool_12;

	// Token: 0x04001FCD RID: 8141
	internal bool bool_13;

	// Token: 0x04001FCE RID: 8142
	internal bool bool_14;

	// Token: 0x04001FCF RID: 8143
	internal int int_9;

	// Token: 0x04001FD0 RID: 8144
	private bool isUndoCommitDeferred;

	// Token: 0x02000577 RID: 1399
	public sealed class GClass779
	{
		// Token: 0x06002B82 RID: 11138 RVA: 0x000212D8 File Offset: 0x0001F4D8
		internal bool method_0(GClass634 gclass634_0)
		{
			return gclass634_0.int_2 >= this.int_0;
		}

		// Token: 0x04001FD1 RID: 8145
		public int int_0;
	}

	// Token: 0x02000578 RID: 1400
	public sealed class GClass780
	{
		// Token: 0x04001FD2 RID: 8146
		public int int_0;

		// Token: 0x04001FD3 RID: 8147
		public int int_1;
	}

	// Token: 0x02000579 RID: 1401
	[Serializable]
	public sealed class GClass781
	{
		// Token: 0x06002B85 RID: 11141 RVA: 0x000212EB File Offset: 0x0001F4EB
		internal void method_0(bool bool_0)
		{
			if (GClass1187.editorControl_0 != null)
			{
				GClass1187.editorControl_0.menuItemUndo.Enabled = bool_0;
			}
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x00021304 File Offset: 0x0001F504
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementX;
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x00021304 File Offset: 0x0001F504
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementX;
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x00021304 File Offset: 0x0001F504
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementX;
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x00021313 File Offset: 0x0001F513
		internal void method_4(GClass1056 gclass1056_0)
		{
			gclass1056_0.StopHitSounds();
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x0002131B File Offset: 0x0001F51B
		internal bool method_5(GClass1051 gclass1051_0)
		{
			return !gclass1051_0.bool_2 && gclass1051_0.method_40();
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x0002132D File Offset: 0x0001F52D
		internal bool method_6(GClass1051 gclass1051_0)
		{
			return gclass1051_0.bool_2;
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x00021335 File Offset: 0x0001F535
		internal void method_7(GClass1051 gclass1051_0)
		{
			GClass1507.smethod_11(gclass1051_0);
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x0002133E File Offset: 0x0001F53E
		internal bool method_8(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_1 > GClass1519.int_4;
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x0002134D File Offset: 0x0001F54D
		internal bool method_9(GClass629 gclass629_0)
		{
			return gclass629_0.genum119_0 == GEnum119.Sprite;
		}

		// Token: 0x04001FD4 RID: 8148
		public static readonly GClass572.GClass781 Instance = new GClass572.GClass781();

		// Token: 0x04001FD5 RID: 8149
		public static GDelegate128 boolDelegate;

		// Token: 0x04001FD6 RID: 8150
		public static GDelegate128 boolDelegate2;

		// Token: 0x04001FD7 RID: 8151
		public static Predicate<GClass1413> predicate;

		// Token: 0x04001FD8 RID: 8152
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04001FD9 RID: 8153
		public static Predicate<GClass1413> predicate3;

		// Token: 0x04001FDA RID: 8154
		public static Predicate<GClass1413> predicate4;

		// Token: 0x04001FDB RID: 8155
		public static Action<GClass1056> action;

		// Token: 0x04001FDC RID: 8156
		public static Predicate<GClass1051> predicate5;

		// Token: 0x04001FDD RID: 8157
		public static Predicate<GClass1051> predicate6;

		// Token: 0x04001FDE RID: 8158
		public static Action<GClass1051> action2;

		// Token: 0x04001FDF RID: 8159
		public static Predicate<GClass1056> predicate7;

		// Token: 0x04001FE0 RID: 8160
		public static Predicate<GClass629> predicate8;

		// Token: 0x04001FE1 RID: 8161
		public static Predicate<GClass629> predicate9;
	}

	// Token: 0x0200057A RID: 1402
	public sealed class GClass782
	{
		// Token: 0x06002B91 RID: 11153 RVA: 0x00021364 File Offset: 0x0001F564
		internal bool method_0(GClass1051 gclass1051_1)
		{
			return this.gclass1051_0.string_11 == gclass1051_1.string_11;
		}

		// Token: 0x04001FE2 RID: 8162
		public GClass1051 gclass1051_0;
	}

	// Token: 0x0200057B RID: 1403
	public sealed class GClass783
	{
		// Token: 0x06002B93 RID: 11155 RVA: 0x0002137C File Offset: 0x0001F57C
		internal bool method_0(GClass629 gclass629_0)
		{
			return gclass629_0.string_0 == this.string_0;
		}

		// Token: 0x04001FE3 RID: 8163
		public string string_0;
	}

	// Token: 0x0200057C RID: 1404
	public sealed class GClass784
	{
		// Token: 0x06002B95 RID: 11157 RVA: 0x0002138F File Offset: 0x0001F58F
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_0 > this.int_0;
		}

		// Token: 0x04001FE4 RID: 8164
		public int int_0;
	}
}
