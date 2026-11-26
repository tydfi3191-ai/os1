using System;
using System.Collections.Generic;

// Token: 0x020004C6 RID: 1222
[Attribute2]
public sealed class GClass568 : GClass567
{
	// Token: 0x06002509 RID: 9481 RVA: 0x000CD028 File Offset: 0x000CB228
	public override void Update()
	{
		if (this.gclass734_0.bool_1 && this.gclass1095_0.int_18 != 0)
		{
			if (GClass568.bool_69 && !this.method_139())
			{
				this.method_140(true);
				GClass568.bool_69 = false;
			}
			float num = GClass1187.gclass1387_0.method_27(GClass1187.gclass584_0.method_0() + this.gclass635_0.gclass1405_1.int_3 + this.gclass635_0.gclass1405_0.int_3 + this.gclass635_0.gclass1405_2.int_3 + this.gclass635_0.gclass1405_3.int_3);
			if (GClass1187.bool_4)
			{
				this.gclass1367_2.gstruct88_0 = ((num > 5f) ? GStruct88.Red : GStruct88.White);
				this.gclass1367_2.method_53(num > 5f);
				this.gclass1367_2.SetText(string.Format("Current: {0:00}:{1:00}:{2:00} | SB Load: {3:0.00}x", new object[]
				{
					GClass1519.int_4 / 1000 / 60,
					GClass1519.int_4 % 60000 / 1000,
					GClass1519.int_4 % 1000 / 10,
					num
				}));
			}
			if (this.int_40 == -1 || (this.gclass1095_0.int_17 >= 0 && GClass1519.int_4 - this.gclass1095_0.list_3[this.gclass1095_0.int_17].int_1 > 200 && GClass1519.int_4 / 200 > this.int_40))
			{
				this.int_40 = GClass1519.int_4 / 200;
				if (GClass567.smethod_0() == GEnum149.OsuMania)
				{
					this.gclass1367_3.SetText(string.Format("300g x {0}\n300 x {1}\n200 x {2}\n100 x {3}\n50 x {4}\nMiss x {5}\nMistimed Hits: {6:#,0}% (ave {7}ms {8})", new object[]
					{
						GClass567.gclass934_0.ushort_3,
						GClass567.gclass934_0.ushort_1,
						GClass567.gclass934_0.ushort_4,
						GClass567.gclass934_0.ushort_0,
						GClass567.gclass934_0.ushort_2,
						GClass567.gclass934_0.ushort_5,
						(this.int_44 > 0) ? ((float)this.int_41 / (float)this.int_44 * 100f) : 0f,
						(this.double_3 > 0.0) ? ((int)Math.Round(Math.Abs(this.double_2 / this.double_3))) : 0,
						(this.double_2 < 0.0) ? GClass1311.smethod_0(GEnum116.PlayerTest_Early) : GClass1311.smethod_0(GEnum116.PlayerTest_Late)
					}));
				}
				else
				{
					this.gclass1367_3.SetText(string.Format("300 x {0}\n100 x {1}\n50 x {2}\nMiss x {3}\n\nMistimed Hits: {4:#,0}% (ave {5}ms {6})", new object[]
					{
						GClass567.gclass934_0.ushort_1,
						GClass567.gclass934_0.ushort_0,
						GClass567.gclass934_0.ushort_2,
						GClass567.gclass934_0.ushort_5,
						(this.int_44 > 0) ? ((float)this.int_41 / (float)this.int_44 * 100f) : 0f,
						(this.double_3 > 0.0) ? ((int)Math.Round(Math.Abs(this.double_2 / this.double_3))) : 0,
						(this.double_2 < 0.0) ? GClass1311.smethod_0(GEnum116.PlayerTest_Early) : GClass1311.smethod_0(GEnum116.PlayerTest_Late)
					}));
				}
			}
			base.Update();
			return;
		}
		base.method_54();
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x0001D3ED File Offset: 0x0001B5ED
	protected override bool ReturnToSongSelect()
	{
		GClass1187.SetMode(GEnum113.Edit, false);
		return true;
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x0001D3F7 File Offset: 0x0001B5F7
	protected override void Dispose(bool bool_70)
	{
		if (GClass1187.genum113_1 != GEnum113.Edit && GClass1187.genum113_1 != GEnum113.Play)
		{
			GClass1187.bool_15 = false;
		}
		GClass568.bool_69 = (GClass567.bool_21 && GClass1328.smethod_0());
		GClass1328.smethod_1(false);
		base.Dispose(bool_70);
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x0001D430 File Offset: 0x0001B630
	private bool method_139()
	{
		return GClass1328.smethod_0();
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x000CD400 File Offset: 0x000CB600
	private void method_140(bool bool_70)
	{
		if (bool_70 != GClass1328.smethod_0() && GClass1187.bool_15 && GClass1519.int_4 < this.gclass1095_0.list_3[this.gclass1095_0.int_18 - 1].int_1 && GClass567.bool_36)
		{
			GClass1328.smethod_1(bool_70);
			if (GClass1328.smethod_0())
			{
				GClass1328.gclass934_0 = this.gclass934_3;
				while (GClass1328.gclass934_0.list_1[GClass1328.int_1].int_0 < GClass1519.int_4)
				{
					GClass1328.int_1++;
				}
				GClass1328.int_1 -= 2;
				if (GClass1328.int_1 < 0)
				{
					GClass1328.int_1 = 0;
				}
				foreach (GClass1056 gclass in this.gclass1095_0.list_3)
				{
					if (gclass.int_1 >= GClass1519.int_4)
					{
						break;
					}
					gclass.bool_1 = true;
				}
			}
			GClass1233.smethod_1("Autoplay mod " + (GClass1328.smethod_0() ? "enabled" : "disabled"), 2000, (GEnum197)0);
			return;
		}
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x000CD540 File Offset: 0x000CB740
	protected override bool HandleGameplayKeyDown(object object_0, GEnum104 genum104_0)
	{
		if (this.method_139() && GClass1338.smethod_17(genum104_0, GClass567.smethod_0()))
		{
			this.method_140(false);
		}
		if (base.HandleGameplayKeyDown(object_0, genum104_0))
		{
			return true;
		}
		if (genum104_0 <= GEnum104.B)
		{
			if (genum104_0 == GEnum104.Tab)
			{
				this.method_140(!this.method_139());
				return true;
			}
			if (genum104_0 == GEnum104.B)
			{
				if (GClass1595.bool_0)
				{
					if (GClass568.list_7 == null && this.gclass1095_0.list_1 != null)
					{
						GClass568.list_7 = this.gclass1095_0.list_1;
					}
					else if (GClass568.list_7 == null)
					{
						GClass568.list_7 = new List<int>();
					}
					GClass568.list_7.Add(GClass1519.int_4);
					GClass1233.smethod_1("Added new bookmark!", 1000, (GEnum197)0);
					return true;
				}
				return false;
			}
		}
		else if (genum104_0 != GEnum104.P)
		{
			switch (genum104_0)
			{
			case GEnum104.F1:
				GClass1187.smethod_71(GEnum113.Edit, false, 0);
				return true;
			case GEnum104.F2:
				GClass1187.int_7 = GClass1519.int_4;
				GClass1187.smethod_71(GEnum113.Edit, false, 0);
				return true;
			case GEnum104.F3:
			{
				if (!GClass1328.smethod_0())
				{
					GClass1233.smethod_1("Press [Tab] to active autoplay before changing speed.", 1500, (GEnum197)0);
					return true;
				}
				double num = GClass1519.smethod_37();
				num = ((num != 150.0) ? 150.0 : 100.0);
				GClass1519.smethod_38(num);
				GClass1233.smethod_1(string.Format("Speed set to {0:0.0}x", num / 100.0), 1000, (GEnum197)0);
				return true;
			}
			}
		}
		else
		{
			if (GClass1595.bool_0)
			{
				GClass1519.smethod_106();
				GClass567.bool_6 = !GClass567.bool_6;
				return true;
			}
			return false;
		}
		return false;
	}

	// Token: 0x0600250F RID: 9487 RVA: 0x0001D437 File Offset: 0x0001B637
	public override void Initialize()
	{
		base.Initialize();
	}

	// Token: 0x06002510 RID: 9488 RVA: 0x000CD6C8 File Offset: 0x000CB8C8
	protected override bool HandleBeatmapLoadCompleted(bool bool_70)
	{
		this.gclass934_3 = GClass1328.gclass934_0;
		this.gclass1367_2 = new GClass1367("\n", 10f, new GStruct84(1f, 44f), GStruct84.Zero, 1f, true, GStruct88.White, true);
		this.gclass1367_2.bool_17 = false;
		this.gclass1367_2.bool_20 = false;
		this.gclass1367_2.nullable_2 = new bool?(true);
		this.gclass1405_2.method_11(this.gclass1367_2);
		int num = (int)(this.gclass1367_2.GetTextSize().Y / GClass1187.gclass1433_0.method_2());
		this.gclass1367_3 = new GClass1367(string.Empty, 10f, new GStruct84(1f, (float)(50 + num)), GStruct84.Zero, 1f, true, GStruct88.White, true);
		this.gclass1367_3.bool_17 = false;
		this.gclass1367_3.bool_20 = false;
		this.gclass1367_3.nullable_2 = new bool?(true);
		this.gclass1405_2.method_11(this.gclass1367_3);
		this.gclass1367_4 = new GClass1367(string.Empty, 10f, new GStruct84(1f, this.gclass1367_3.gstruct84_1.Y + (float)(num * 9) + 6f), GStruct84.Zero, 1f, true, new GStruct88(231, byte.MaxValue, 208), true);
		this.gclass1367_4.bool_17 = false;
		this.gclass1367_4.bool_20 = false;
		this.gclass1367_4.nullable_2 = new bool?(true);
		this.gclass1405_2.method_11(this.gclass1367_4);
		int num2 = this.int_43;
		if (GClass567.smethod_0() == GEnum149.OsuMania)
		{
			num2 = 1000000;
		}
		this.gclass1367_4.SetText(string.Format("Star Rating: {3:0.00}\nTotal Play Length: {0}s\nMaximum Score: {1:0,0}\nMaximum Combo: {2:0,0}\n\nTab: autoplay\nCtrl-B: bookmark\nCtrl-P: Toggle pause\nF1: quick exit\nF2: exit at current pos\nF3: change autoplay speed", new object[]
		{
			GClass1507.smethod_4().int_10,
			num2,
			this.int_42,
			GClass1507.smethod_4().method_30()
		}));
		GClass1539 gclass = GClass1519.smethod_72();
		if (gclass != null)
		{
			GClass567.bool_33 = gclass.method_2();
		}
		if (GClass567.bool_33 && !GClass1486.gclass1491_40.method_0())
		{
			this.gclass722_0.OnKiaiStateChanged(GClass567.bool_33);
		}
		if (this.gclass635_0 != null)
		{
			this.gclass635_0.gclass1405_1.bool_2 = true;
			this.gclass635_0.gclass1405_0.bool_2 = true;
			this.gclass635_0.gclass1405_2.bool_2 = true;
			this.gclass635_0.gclass1405_3.bool_2 = true;
		}
		return base.HandleBeatmapLoadCompleted(bool_70);
	}

	// Token: 0x06002511 RID: 9489 RVA: 0x000CD968 File Offset: 0x000CBB68
	internal override void OnObjectHit(GClass1056 gclass1056_2)
	{
		if (GClass567.smethod_0() != GEnum149.OsuMania || gclass1056_2.int_1 <= gclass1056_2.int_0)
		{
			if (Math.Abs(GClass1519.int_4 - gclass1056_2.int_0) > 20)
			{
				this.int_41++;
			}
			this.double_2 = 0.95 * this.double_2 + 0.05 * (double)(GClass1519.int_4 - gclass1056_2.int_0);
			this.double_3 = 1.0 - (1.0 - this.double_3) * 0.95;
			if (this.double_3 > 0.99)
			{
				this.double_3 = 1.0;
			}
			this.int_44++;
			base.OnObjectHit(gclass1056_2);
		}
	}

	// Token: 0x06002512 RID: 9490 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void LoadScoreboard()
	{
	}

	// Token: 0x06002513 RID: 9491 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void CreateSpectatorList()
	{
	}

	// Token: 0x040019FE RID: 6654
	private int int_40 = -1;

	// Token: 0x040019FF RID: 6655
	private int int_41;

	// Token: 0x04001A00 RID: 6656
	private double double_2;

	// Token: 0x04001A01 RID: 6657
	private double double_3;

	// Token: 0x04001A02 RID: 6658
	private GClass1367 gclass1367_2;

	// Token: 0x04001A03 RID: 6659
	private GClass1367 gclass1367_3;

	// Token: 0x04001A04 RID: 6660
	private GClass1367 gclass1367_4;

	// Token: 0x04001A05 RID: 6661
	internal int int_42;

	// Token: 0x04001A06 RID: 6662
	internal int int_43;

	// Token: 0x04001A07 RID: 6663
	internal int int_44;

	// Token: 0x04001A08 RID: 6664
	private static bool bool_69;

	// Token: 0x04001A09 RID: 6665
	internal static List<int> list_7;

	// Token: 0x04001A0A RID: 6666
	private GClass934 gclass934_3;
}
