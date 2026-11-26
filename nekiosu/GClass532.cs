using System;

// Token: 0x020004F8 RID: 1272
[Attribute2]
public sealed class GClass532 : GClass531
{
	// Token: 0x060026E3 RID: 9955 RVA: 0x000E113C File Offset: 0x000DF33C
	public GClass532(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		this.Initialize();
		this.method_3();
	}

	// Token: 0x060026E4 RID: 9956 RVA: 0x0001E5B6 File Offset: 0x0001C7B6
	internal int method_0()
	{
		return GClass1187.gclass1433_0.method_0();
	}

	// Token: 0x060026E5 RID: 9957 RVA: 0x0001E5C2 File Offset: 0x0001C7C2
	private int method_1()
	{
		return GClass1187.gclass1433_0.method_1() - (this.bool_0 ? this.int_0 : 45);
	}

	// Token: 0x060026E6 RID: 9958 RVA: 0x00009E06 File Offset: 0x00008006
	public bool method_2()
	{
		return true;
	}

	// Token: 0x060026E7 RID: 9959 RVA: 0x000E1190 File Offset: 0x000DF390
	private void method_3()
	{
		bool flag = this.method_2();
		if (GClass1507.smethod_4().bool_27)
		{
			this.gclass1401_0.method_22((double)(GClass635.int_2 = (GClass1507.smethod_4().nullable_0 ?? GClass1486.gclass1493_5.method_5())), true, false);
			GClass1352 gclass = this.gclass1352_0;
			bool flag2;
			GClass635.smethod_1(flag2 = ((!flag && !GClass1507.smethod_4().bool_22) || !GClass1507.smethod_4().bool_25));
			gclass.method_6(!flag2);
			GClass1352 gclass2 = this.gclass1352_1;
			bool flag3;
			GClass635.smethod_3(flag3 = (GClass1486.gclass1491_116 && !GClass1507.smethod_4().bool_26));
			gclass2.method_6(!flag3);
			this.gclass1352_2.method_6(GClass651.bool_0 = (flag && GClass1507.smethod_4().bool_24));
			this.gclass1352_3.method_6(GClass1519.bool_1 = (flag && GClass1507.smethod_4().bool_23));
		}
		else
		{
			this.gclass1401_0.method_22((double)(GClass635.int_2 = GClass1486.gclass1493_5.method_5()), true, false);
			GClass1352 gclass3 = this.gclass1352_0;
			bool flag4;
			GClass635.smethod_1(flag4 = GClass1486.gclass1491_101);
			gclass3.method_6(!flag4);
			GClass1352 gclass4 = this.gclass1352_1;
			bool flag5;
			GClass635.smethod_3(flag5 = GClass1486.gclass1491_116);
			gclass4.method_6(!flag5);
			this.gclass1352_2.method_6(GClass651.bool_0 = GClass1486.gclass1491_78);
			this.gclass1352_3.method_6(GClass1519.bool_1 = GClass1486.gclass1491_77);
		}
		this.method_18();
	}

	// Token: 0x060026E8 RID: 9960 RVA: 0x000E133C File Offset: 0x000DF53C
	internal void method_4()
	{
		if (GClass567.gclass567_0 != null)
		{
			GClass635 gclass635_ = GClass567.gclass567_0.gclass635_0;
			if (gclass635_ != null)
			{
				GClass1352 gclass = this.gclass1352_0;
				gclass.method_1(gclass.method_0() & (this.gclass1352_0.method_3() || gclass635_.bool_11));
				this.gclass1352_1.method_1(GClass1486.gclass1491_116 && (this.gclass1352_1.method_3() || gclass635_.list_5.Count > 0));
			}
		}
	}

	// Token: 0x060026E9 RID: 9961 RVA: 0x000E13C0 File Offset: 0x000DF5C0
	protected override void Dispose(bool bool_8)
	{
		if (this.bool_4)
		{
			GClass1507.list_0.FindAll(new Predicate<GClass1051>(GClass532.GClass716.visualSettingsPanelCallbacks.method_0)).ForEach(new Action<GClass1051>(this.method_24));
		}
		GClass1328.smethod_40((GEnum249)1, new GDelegate134(this.method_5), GEnum192.Highest);
		GClass1328.smethod_40((GEnum249)0, new GDelegate134(this.method_6), GEnum192.Highest);
		this.gclass1405_0.Dispose();
		this.gclass1401_0.Dispose();
		this.gclass1401_1.Dispose();
		this.gclass1401_2.Dispose();
		if (this.bool_1)
		{
			Class164.Save();
		}
		base.Dispose(bool_8);
		Class18.Reset();
		if (this.bool_2)
		{
			GClass1422.smethod_7(true);
			GClass567.bool_21 = false;
		}
		if (this.bool_3)
		{
			GClass1519.smethod_56();
		}
		GClass635.smethod_1(true);
		GClass635.smethod_3(GClass1486.gclass1491_116);
		GClass651.bool_0 = false;
		GClass1519.bool_1 = false;
		GClass635.int_2 = 30;
	}

	// Token: 0x060026EA RID: 9962 RVA: 0x000E14B4 File Offset: 0x000DF6B4
	public override void Initialize()
	{
		int num = this.method_1() + 45;
		this.gstruct84_0 = GClass1340.smethod_20();
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, (float)num), 0.68f, true, this.method_2() ? new GStruct88(0, 78, 155) : GStruct88.DarkGray, null);
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.gstruct84_2 = new GStruct84((float)this.method_0(), 3f);
		this.gclass1405_0.method_11(this.gclass1360_0);
		num += 3;
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, (float)num), 0.68f, true, new GStruct88(0, 0, 0, 180), null);
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.gstruct84_2 = new GStruct84((float)this.method_0(), (float)this.int_0);
		this.gclass1405_0.method_11(this.gclass1360_0);
		GClass1405 gclass = this.gclass1405_0;
		GClass1367 gclass2 = new GClass1367("Visual", 24f, new GStruct84((float)GClass532.int_2, (float)num), GStruct84.Zero, 0.99f, true, GStruct88.LightBlue, true);
		gclass2.method_53(true);
		gclass.method_11(gclass2);
		num += 15;
		GClass1405 gclass3 = this.gclass1405_0;
		GClass1367 gclass4 = new GClass1367("Settings", 22f, new GStruct84((float)(GClass532.int_3 + 50), (float)num), GStruct84.Zero, 1f, true, GStruct88.White, true);
		gclass4.method_53(true);
		gclass3.method_11(gclass4);
		bool flag = this.method_2();
		if (!this.method_2())
		{
			GClass1405 gclass5 = this.gclass1405_0;
			GClass1367 gclass6 = new GClass1367(GClass1311.smethod_0(GEnum116.FunSpoiler_PlayFirst), 15f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), (float)num), new GStruct84(480f, 0f), 1f, true, GStruct88.OrangeRed, true);
			gclass6.method_63(true);
			gclass6.genum275_0 = GEnum275.Centre;
			gclass6.method_53(true);
			gclass6.bool_17 = false;
			gclass5.method_11(gclass6);
		}
		num += 30;
		GClass1405 gclass7 = this.gclass1405_0;
		GClass1367 gclass8 = new GClass1367(GClass1311.smethod_0(GEnum116.FunSpoiler_BackgroundDim), 10f, new GStruct84((float)(GClass532.int_2 + 20), (float)num), new GStruct84((float)this.method_0(), 20f), 0.99f, true, GStruct88.White, true);
		gclass8.method_53(true);
		gclass8.bool_17 = false;
		gclass7.method_11(gclass8);
		GClass1405 gclass9 = this.gclass1405_0;
		GClass1367 gclass10 = new GClass1367(GClass1311.smethod_0(GEnum116.FunSpoiler_Toggles), 10f, new GStruct84((float)(GClass532.int_2 + 20 + 240), (float)num), new GStruct84((float)this.method_0(), 20f), 0.99f, true, flag ? GStruct88.White : GStruct88.DarkGray, true);
		gclass10.method_53(true);
		gclass10.bool_17 = false;
		gclass9.method_11(gclass10);
		num += 20;
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, 0.0, (double)(flag ? 100 : 60), (double)(GClass1507.smethod_4().nullable_0 ?? GClass1486.gclass1493_5.method_5()), new GStruct84((float)(GClass532.int_2 + 20), (float)num), 200);
		GClass1401 gclass11 = this.gclass1401_0;
		gclass11.gdelegate116_0 = (GClass1401.GDelegate116)Delegate.Combine(gclass11.gdelegate116_0, new GClass1401.GDelegate116(this.method_12));
		this.method_18();
		int num2 = num + 25;
		GClass1367 gclass12 = new GClass1367("Gamma", 10f, new GStruct84((float)(GClass532.int_2 + 20), (float)num2), new GStruct84((float)this.method_0(), 20f), 0.99f, true, GStruct88.White, true);
		gclass12.method_53(true);
		gclass12.bool_17 = false;
		this.gclass1405_0.method_11(gclass12);
		GClass1367 gclass13 = new GClass1367("edit by AR", 10f, new GStruct84((float)(GClass532.int_2 + 20) + gclass12.GetTextSize().X + 8f, (float)num2), new GStruct84((float)this.method_0(), 20f), 0.99f, true, GStruct88.Gray, true);
		gclass13.bool_17 = false;
		gclass13.bool_1 = true;
		gclass13.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
		gclass13.method_2(delegate(object sender, EventArgs e)
		{
			if (!Class12.IsOpen)
			{
				GClass1187.smethod_10(new Class12(null));
			}
		});
		this.gclass1405_0.method_11(gclass13);
		this.gclass1401_1 = new GClass1401(this.gclass1405_0, 0.1, 3.0, Class152.smethod_0(), new GStruct84((float)(GClass532.int_2 + 20), (float)(num2 + 20)), 200);
		this.gclass1401_1.gdelegate116_0 = (GClass1401.GDelegate116)Delegate.Combine(this.gclass1401_1.gdelegate116_0, new GClass1401.GDelegate116(this.method_13));
		GClass1367 gclass14 = new GClass1367("reset", 10f, new GStruct84((float)(GClass532.int_2 + 232), (float)(num2 + 20)), 0.99f, true, GStruct88.Gray);
		gclass14.genum275_0 = GEnum275.CentreLeft;
		gclass14.bool_1 = true;
		gclass14.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
		gclass14.method_2(delegate(object sender, EventArgs e)
		{
			Class150.Set(GClass1507.smethod_4(), (Class152.smethod_1() != null) ? null : new double?(1.0));
			Class150.Save();
			this.method_14();
		});
		this.gclass1405_0.method_11(gclass14);
		this.method_14();
		int num3 = num2 + 45;
		GClass1367 gclass15 = new GClass1367("Hitsound volume", 10f, new GStruct84((float)(GClass532.int_2 + 20), (float)num3), new GStruct84((float)this.method_0(), 20f), 0.99f, true, GStruct88.White, true);
		gclass15.method_53(true);
		gclass15.bool_17 = false;
		this.gclass1405_0.method_11(gclass15);
		this.gclass1401_2 = new GClass1401(this.gclass1405_0, 0.0, 300.0, (double)Class164.Get(GClass1507.smethod_4()), new GStruct84((float)(GClass532.int_2 + 20), (float)(num3 + 20)), 200);
		this.gclass1401_2.gdelegate116_0 = (GClass1401.GDelegate116)Delegate.Combine(this.gclass1401_2.gdelegate116_0, new GClass1401.GDelegate116(this.method_15));
		this.method_16();
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.FunSpoiler_Storyboard), 0.8f, new GStruct84((float)(GClass532.int_2 + 20 + 240), (float)num), 0.99f, false, 0f);
		this.gclass1352_0.method_1(flag || GClass1507.smethod_4().bool_22);
		this.gclass1352_0.method_8(new GDelegate127(this.method_10));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.gclass1352_1 = new GClass1352(GClass1311.smethod_0(GEnum116.FunSpoiler_Video), 0.8f, new GStruct84((float)(GClass532.int_2 + 40 + 480), (float)num), 0.99f, false, 0f);
		this.gclass1352_1.method_1(false);
		this.gclass1352_1.method_8(new GDelegate127(this.method_11));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
		num += 20;
		this.gclass1352_2 = new GClass1352(GClass1311.smethod_0(GEnum116.FunSpoiler_Skin), 0.8f, new GStruct84((float)(GClass532.int_2 + 20 + 240), (float)num), 0.99f, false, 0f);
		this.gclass1352_2.method_8(new GDelegate127(this.method_9));
		this.gclass1352_2.method_1(flag);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_2.list_0);
		if (GClass1328.smethod_0())
		{
			GClass1352 gclass16 = new GClass1352("Hit markers", 0.8f, new GStruct84((float)(GClass532.int_2 + 40 + 480), (float)num), 0.99f, GClass1486.gclass1491_45.method_0(), 0f);
			gclass16.method_5("An X where each key was pressed: green K1, orange K2");
			gclass16.method_8(delegate(object object_0, bool bool_0)
			{
				GClass1486.gclass1491_45.method_1(bool_0);
			});
			this.gclass1405_0.method_13<GClass1360>(gclass16.list_0);
		}
		num += 20;
		this.gclass1352_3 = new GClass1352(GClass1311.smethod_0(GEnum116.FunSpoiler_Hitsounds), 0.8f, new GStruct84((float)(GClass532.int_2 + 20 + 240), (float)num), 0.99f, false, 0f);
		this.gclass1352_3.method_8(new GDelegate127(this.method_8));
		this.gclass1352_3.method_1(flag);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_3.list_0);
		this.gclass1405_0.bool_1 = false;
		this.gclass1401_0.double_5 = 5.0;
		this.gclass1401_1.double_5 = 0.05;
		this.gclass1401_2.double_5 = 5.0;
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_5), GEnum192.Highest, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.method_6), GEnum192.Highest, (GEnum193)0);
		base.Initialize();
	}

	// Token: 0x060026EB RID: 9963 RVA: 0x0001E5E1 File Offset: 0x0001C7E1
	private bool method_5(object object_0, EventArgs eventArgs_0)
	{
		return this.method_7(1);
	}

	// Token: 0x060026EC RID: 9964 RVA: 0x0001E5EA File Offset: 0x0001C7EA
	private bool method_6(object object_0, EventArgs eventArgs_0)
	{
		return this.method_7(-1);
	}

	// Token: 0x060026ED RID: 9965 RVA: 0x0001E5F3 File Offset: 0x0001C7F3
	private bool method_7(int int_4)
	{
		return this.bool_0 && GClass1187.gclass539_0 == null && (this.gclass1401_0.method_25(int_4) || this.gclass1401_1.method_25(int_4) || this.gclass1401_2.method_25(int_4));
	}

	// Token: 0x060026EE RID: 9966 RVA: 0x0001E630 File Offset: 0x0001C830
	private void method_8(object object_0, bool bool_8)
	{
		this.method_19();
		GClass1507.smethod_4().bool_23 = bool_8;
		this.bool_3 = true;
		this.bool_4 = true;
		this.method_20();
	}

	// Token: 0x060026EF RID: 9967 RVA: 0x000E1E00 File Offset: 0x000E0000
	private void method_9(object object_0, bool bool_8)
	{
		this.method_19();
		GClass1507.smethod_4().bool_24 = bool_8;
		this.bool_2 = true;
		this.bool_4 = true;
		if (GClass567.bool_36 && GClass567.gclass567_0 != null)
		{
			Class18.Apply(GClass567.gclass567_0, bool_8);
			return;
		}
		this.method_20();
	}

	// Token: 0x060026F0 RID: 9968 RVA: 0x0001E657 File Offset: 0x0001C857
	private void method_10(object object_0, bool bool_8)
	{
		this.method_19();
		GClass1507.smethod_4().bool_25 = bool_8;
		GClass635.smethod_1(!bool_8);
		this.bool_4 = true;
	}

	// Token: 0x060026F1 RID: 9969 RVA: 0x0001E67A File Offset: 0x0001C87A
	private void method_11(object object_0, bool bool_8)
	{
		this.method_19();
		GClass1507.smethod_4().bool_26 = bool_8;
		GClass635.smethod_3(!bool_8);
		this.bool_4 = true;
		this.method_20();
	}

	// Token: 0x060026F2 RID: 9970 RVA: 0x000E1E4C File Offset: 0x000E004C
	private void method_12(bool bool_8)
	{
		this.method_19();
		GClass635.int_2 = (int)this.gclass1401_0.double_1;
		if (GClass635.int_2 != GClass1486.gclass1493_5.method_5())
		{
			GClass1507.smethod_4().nullable_0 = new int?(GClass635.int_2);
		}
		this.bool_4 = true;
		this.method_18();
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x000E1EA4 File Offset: 0x000E00A4
	private void method_13(bool bool_8)
	{
		Class150.Set(GClass1507.smethod_4(), new double?(Math.Round(this.gclass1401_1.double_1 * 20.0) / 20.0));
		if (bool_8)
		{
			Class150.Save();
		}
		this.method_17();
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x000E1EF4 File Offset: 0x000E00F4
	private void method_14()
	{
		double num = Class152.smethod_0();
		double? num2 = Class152.smethod_2();
		if (Math.Abs(num - this.double_0) <= 0.0001)
		{
			double? num3 = num2;
			double? num4 = this.nullable_0;
			if (num3.GetValueOrDefault() == num4.GetValueOrDefault() & num3 != null == (num4 != null))
			{
				return;
			}
		}
		this.gclass1401_1.method_22(num, true, false);
		this.double_0 = num;
		this.nullable_0 = num2;
		this.method_17();
	}

	// Token: 0x060026F5 RID: 9973 RVA: 0x000E1F74 File Offset: 0x000E0174
	private void method_15(bool bool_8)
	{
		Class164.Set(GClass1507.smethod_4(), (int)(Math.Round(this.gclass1401_2.double_1 / 5.0) * 5.0));
		this.bool_1 = true;
		if (bool_8)
		{
			Class164.Save();
		}
		this.method_16();
	}

	// Token: 0x060026F6 RID: 9974 RVA: 0x0001E6A3 File Offset: 0x0001C8A3
	private void method_16()
	{
		this.gclass1401_2.method_7(string.Format("Hitsound volume for this beatmap: {0}% of its own", Class164.Get(GClass1507.smethod_4())));
	}

	// Token: 0x060026F7 RID: 9975 RVA: 0x000E1FC8 File Offset: 0x000E01C8
	private void method_17()
	{
		double? num = Class152.smethod_2();
		this.gclass1401_1.method_7(string.Format(GClass1187.numberFormatInfo_0, "Gamma: {0:0.00}x", Class152.smethod_0()) + ((num != null) ? (" (AR " + Class152.smethod_3(num.Value) + ")") : string.Empty));
	}

	// Token: 0x060026F8 RID: 9976 RVA: 0x0001E6C9 File Offset: 0x0001C8C9
	private void method_18()
	{
		this.gclass1401_0.method_7(string.Format(GClass1311.smethod_0(GEnum116.FunSpoiler_Dim_Tooltip), GClass635.int_2, this.gclass1401_0.double_2));
	}

	// Token: 0x060026F9 RID: 9977 RVA: 0x000E2030 File Offset: 0x000E0230
	private void method_19()
	{
		if (!GClass1507.smethod_4().bool_27)
		{
			GClass1507.smethod_4().bool_27 = true;
			GClass1507.smethod_4().bool_26 = !GClass1486.gclass1491_116;
			GClass1507.smethod_4().bool_25 = !GClass1486.gclass1491_101;
			GClass1507.smethod_4().bool_24 = GClass1486.gclass1491_78;
			GClass1507.smethod_4().bool_23 = GClass1486.gclass1491_77;
		}
	}

	// Token: 0x060026FA RID: 9978 RVA: 0x0001E6FF File Offset: 0x0001C8FF
	private void method_20()
	{
		if (!GClass567.bool_36)
		{
			GClass567.bool_45 = true;
			return;
		}
		GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.FunSpoiler_Restart), 1000, (GEnum197)0);
	}

	// Token: 0x060026FB RID: 9979 RVA: 0x000E20AC File Offset: 0x000E02AC
	internal void method_21(bool bool_8, bool bool_9)
	{
		if (GClass1187.bool_6)
		{
			return;
		}
		if (this.int_1 == 0)
		{
			this.gclass1405_0.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				GClass1367 gclass = gclass1357_0 as GClass1367;
				if (gclass != null && gclass.gclass1380_0 == null)
				{
					gclass.GetTextSize();
				}
			});
		}
		this.bool_6 = bool_8;
		this.int_1 = GClass1187.int_2;
		if (bool_8)
		{
			this.int_1 += 500;
		}
		if (!this.bool_0)
		{
			if (bool_9)
			{
				this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(this.method_25));
			}
			else
			{
				this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(this.method_26));
			}
			this.bool_0 = true;
		}
	}

	// Token: 0x060026FC RID: 9980 RVA: 0x000E216C File Offset: 0x000E036C
	internal void method_22(bool bool_8)
	{
		if (GClass1187.int_2 >= this.int_1 && (bool_8 != this.bool_7 || this.bool_0))
		{
			this.bool_7 = bool_8;
			float num = (float)((!this.bool_7) ? 45 : 0);
			foreach (GClass1357 gclass in this.gclass1405_0.list_2)
			{
				GClass1360 gclass2 = (GClass1360)gclass;
				float num2 = gclass2.gstruct84_0.Y - num;
				bool flag = gclass2.gstruct84_1.Y >= num2;
				gclass2.method_20(num2, flag ? 400 : 600, flag ? ((GEnum264)2) : ((GEnum264)33));
			}
			this.gclass1401_0.method_20();
			this.gclass1401_1.method_20();
			this.gclass1401_2.method_20();
			this.bool_0 = false;
			return;
		}
	}

	// Token: 0x060026FD RID: 9981 RVA: 0x000E2264 File Offset: 0x000E0464
	internal void method_23()
	{
		if (this.bool_0 || !this.bool_7 || !(this.gclass1360_0.gstruct84_1 == this.gclass1360_0.gstruct84_0))
		{
			this.gclass1405_0.method_21();
			GClass567.gclass567_0.gclass1405_9.float_0 = 1f - Math.Max(0f, (this.gclass1360_0.gstruct84_0.Y - this.gclass1360_0.gstruct84_1.Y - 45f - 30f) / (float)(this.int_0 - 45 - 30));
		}
	}

	// Token: 0x060026FE RID: 9982 RVA: 0x000E2304 File Offset: 0x000E0504
	public override void Update()
	{
		if (!this.bool_5 && GStruct84.Distance(this.gstruct84_0, GClass1340.smethod_20()) > 30f)
		{
			this.bool_5 = true;
		}
		bool flag = GClass1340.smethod_18().Y > (float)this.method_1() && GClass1340.smethod_18().Y < (float)(GClass1187.gclass1433_0.method_1() + 20) && GClass1340.smethod_20().X >= 0f && GClass1340.smethod_20().X < (float)GClass1187.gclass1433_0.int_0 && this.bool_5;
		bool bool_;
		if (!(bool_ = ((!GClass1328.smethod_0() && GClass567.bool_36 && !GClass567.bool_6) || (GClass1328.smethod_0() && !flag))) && flag && !GClass567.gclass567_0.method_56() && GClass1187.gclass1187_0.method_1())
		{
			this.method_21(false, false);
		}
		else
		{
			this.method_22(bool_);
		}
		this.method_14();
		base.Update();
	}

	// Token: 0x060026FF RID: 9983 RVA: 0x000E23FC File Offset: 0x000E05FC
	private void method_24(GClass1051 gclass1051_0)
	{
		gclass1051_0.bool_23 = this.gclass1352_3.method_3();
		gclass1051_0.bool_24 = this.gclass1352_2.method_3();
		gclass1051_0.bool_25 = this.gclass1352_0.method_3();
		if (GClass1486.gclass1491_116 && GClass1187.genum113_1 != GEnum113.Edit && !GClass1187.bool_15)
		{
			gclass1051_0.bool_26 = GClass1507.smethod_4().bool_26;
		}
		gclass1051_0.nullable_0 = new int?((int)this.gclass1401_0.double_1);
	}

	// Token: 0x06002700 RID: 9984 RVA: 0x0001E724 File Offset: 0x0001C924
	private void method_25(GClass1357 gclass1357_0)
	{
		gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_0.Y - (float)this.int_0;
	}

	// Token: 0x06002701 RID: 9985 RVA: 0x0001E744 File Offset: 0x0001C944
	private void method_26(GClass1357 gclass1357_0)
	{
		gclass1357_0.method_20(gclass1357_0.gstruct84_0.Y - (float)this.int_0, 400, (GEnum264)1);
	}

	// Token: 0x04001BE7 RID: 7143
	private int int_0 = 180;

	// Token: 0x04001BE8 RID: 7144
	private readonly GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04001BE9 RID: 7145
	private GClass1360 gclass1360_0;

	// Token: 0x04001BEA RID: 7146
	private int int_1;

	// Token: 0x04001BEB RID: 7147
	internal bool bool_0;

	// Token: 0x04001BEC RID: 7148
	private GClass1401 gclass1401_0;

	// Token: 0x04001BED RID: 7149
	private GClass1401 gclass1401_1;

	// Token: 0x04001BEE RID: 7150
	private GClass1401 gclass1401_2;

	// Token: 0x04001BEF RID: 7151
	private bool bool_1;

	// Token: 0x04001BF0 RID: 7152
	private GClass1352 gclass1352_0;

	// Token: 0x04001BF1 RID: 7153
	private GClass1352 gclass1352_1;

	// Token: 0x04001BF2 RID: 7154
	private GClass1352 gclass1352_2;

	// Token: 0x04001BF3 RID: 7155
	private GClass1352 gclass1352_3;

	// Token: 0x04001BF4 RID: 7156
	private bool bool_2;

	// Token: 0x04001BF5 RID: 7157
	private bool bool_3;

	// Token: 0x04001BF6 RID: 7158
	private bool bool_4;

	// Token: 0x04001BF7 RID: 7159
	private GStruct84 gstruct84_0;

	// Token: 0x04001BF8 RID: 7160
	internal bool bool_5;

	// Token: 0x04001BF9 RID: 7161
	public static int int_2;

	// Token: 0x04001BFA RID: 7162
	public static int int_3;

	// Token: 0x04001BFB RID: 7163
	private bool bool_6;

	// Token: 0x04001BFC RID: 7164
	internal bool bool_7 = GClass1328.smethod_0();

	// Token: 0x04001BFD RID: 7165
	private double double_0 = double.NaN;

	// Token: 0x04001BFE RID: 7166
	private double? nullable_0;

	// Token: 0x020004F9 RID: 1273
	[Attribute2]
	[Serializable]
	public sealed class GClass716
	{
		// Token: 0x06002703 RID: 9987 RVA: 0x0001CFD9 File Offset: 0x0001B1D9
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.string_11 == GClass1507.smethod_4().string_11;
		}

		// Token: 0x04001BFF RID: 7167
		public static readonly GClass532.GClass716 visualSettingsPanelCallbacks = new GClass532.GClass716();

		// Token: 0x04001C00 RID: 7168
		public static Predicate<GClass1051> predicate;

		// Token: 0x04001C01 RID: 7169
		public static Action<GClass1357> action;
	}
}
