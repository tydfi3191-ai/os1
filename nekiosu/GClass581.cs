using System;
using System.Collections.Generic;

// Token: 0x020008AA RID: 2218
public sealed class GClass581 : GClass562
{
	// Token: 0x06003F79 RID: 16249 RVA: 0x0019B16C File Offset: 0x0019936C
	public GClass581() : base(GClass1187.gclass1187_0)
	{
		float num = GClass1187.bool_7 ? 0.7f : 1f;
		GStruct84 gstruct84_ = new GStruct84(57f, 57f) * num;
		GStruct84 gstruct84_2 = new GStruct84(5f, 20f) * num;
		GStruct84 gstruct84_3 = new GStruct84(115f, 75f) * num;
		GStruct84 gstruct84_4 = new GStruct84(87.5f, 110f) * num;
		this.list_0.Add(this.gclass580_1 = new GClass580(GClass1519.gclass1493_0, "effect", gstruct84_3, GStruct84.Zero, 0.5f * num, false, new EventHandler(this.method_0), new EventHandler(this.method_1)));
		this.list_0.Add(this.gclass580_0 = new GClass580(GClass1519.gclass1493_3, "master", gstruct84_, gstruct84_2, num, true, new EventHandler(this.method_0), new EventHandler(this.method_1)));
		this.list_0.Add(this.gclass580_3 = new GClass580(GClass1519.gclass1493_2, "music", gstruct84_4, GStruct84.Zero, 0.5f * num, false, new EventHandler(this.method_0), new EventHandler(this.method_1)));
		GStruct84 gstruct84_5 = new GStruct84(43.3f, 116.4f) * num;
		GStruct84 gstruct84_6 = new GStruct84(22f, -25f) * num;
		this.list_0.Add(this.gclass580_2 = new GClass580(GClass1519.gclass1493_1, "hitsound", gstruct84_5, gstruct84_6, 0.5f * num, false, new EventHandler(this.method_0), new EventHandler(this.method_1)));
		GClass1405 gclass = this.gclass1405_0;
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("volume-background-gradient", (GEnum199)1, null), (GEnum196)14, GEnum275.BottomRight, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.TransparentWhite, null);
		gclass2.float_2 = num;
		GClass1360 gclass1357_ = gclass2;
		this.gclass1360_0 = gclass2;
		gclass.method_11(gclass1357_);
		this.gclass580_4 = this.gclass580_0;
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_4), GEnum192.Volume, (GEnum193)1);
		GClass1328.smethod_39((GEnum249)0, (object object_0, EventArgs eventArgs_0) => this.method_10(-5), GEnum192.Volume, (GEnum193)1);
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_6), GEnum192.AltOverrides, (GEnum193)1);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.method_7), GEnum192.AltOverrides, (GEnum193)1);
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_8), GEnum192.Highest, (GEnum193)1);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.method_9), GEnum192.Highest, (GEnum193)1);
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x0002D3DD File Offset: 0x0002B5DD
	private void method_0(object sender, EventArgs e)
	{
		this.method_3(sender as GClass580);
	}

	// Token: 0x06003F7B RID: 16251 RVA: 0x0002D3EB File Offset: 0x0002B5EB
	private void method_1(object sender, EventArgs e)
	{
		this.method_2();
	}

	// Token: 0x06003F7C RID: 16252 RVA: 0x0002D3F4 File Offset: 0x0002B5F4
	public override void Draw()
	{
		this.gclass1405_0.method_21();
		this.gclass580_0.Draw();
		this.gclass580_1.Draw();
		this.gclass580_2.Draw();
		this.gclass580_3.Draw();
		base.Draw();
	}

	// Token: 0x06003F7D RID: 16253 RVA: 0x0019B420 File Offset: 0x00199620
	public override void Update()
	{
		this.gclass1360_0.float_3 = this.gclass580_0.method_9();
		this.gclass580_0.Update();
		this.gclass580_1.Update();
		this.gclass580_2.Update();
		this.gclass580_3.Update();
		base.Update();
	}

	// Token: 0x06003F7E RID: 16254 RVA: 0x0002D434 File Offset: 0x0002B634
	protected override void Dispose(bool bool_0)
	{
		base.Dispose(bool_0);
		this.gclass1405_0.Dispose();
		this.gclass580_0.method_10();
		this.gclass580_1.method_10();
		this.gclass580_2.method_10();
		this.gclass580_3.method_10();
	}

	// Token: 0x06003F7F RID: 16255 RVA: 0x0019B478 File Offset: 0x00199678
	private bool method_2()
	{
		bool flag = this.gclass580_0.method_7();
		if (!flag)
		{
			this.method_3(this.gclass580_0);
		}
		this.gclass580_0.method_8(true);
		this.gclass580_1.method_8(true);
		this.gclass580_2.method_8(true);
		this.gclass580_3.method_8(true);
		return flag;
	}

	// Token: 0x06003F80 RID: 16256 RVA: 0x0002D474 File Offset: 0x0002B674
	private void method_3(GClass580 gclass580_5)
	{
		if (this.gclass580_4 != gclass580_5)
		{
			this.gclass580_4.method_0(false);
			this.gclass580_4 = gclass580_5;
			this.gclass580_4.method_0(true);
			this.method_2();
		}
	}

	// Token: 0x06003F81 RID: 16257 RVA: 0x0002D4A5 File Offset: 0x0002B6A5
	private bool method_4(object object_0, EventArgs eventArgs_0)
	{
		return this.method_10(5);
	}

	// Token: 0x06003F82 RID: 16258 RVA: 0x0002D4AE File Offset: 0x0002B6AE
	private bool method_5(object object_0, EventArgs eventArgs_0)
	{
		return this.method_10(-5);
	}

	// Token: 0x06003F83 RID: 16259 RVA: 0x0002D4B8 File Offset: 0x0002B6B8
	private bool method_6(object object_0, EventArgs eventArgs_0)
	{
		return GClass1595.bool_1 && this.method_4(object_0, eventArgs_0);
	}

	// Token: 0x06003F84 RID: 16260 RVA: 0x0002D4CB File Offset: 0x0002B6CB
	private bool method_7(object object_0, EventArgs eventArgs_0)
	{
		return GClass1595.bool_1 && this.method_5(object_0, eventArgs_0);
	}

	// Token: 0x06003F85 RID: 16261 RVA: 0x0002D4DE File Offset: 0x0002B6DE
	private bool method_8(object object_0, EventArgs eventArgs_0)
	{
		return this.method_13() && this.method_4(object_0, eventArgs_0);
	}

	// Token: 0x06003F86 RID: 16262 RVA: 0x0002D4F2 File Offset: 0x0002B6F2
	private bool method_9(object object_0, EventArgs eventArgs_0)
	{
		return this.method_13() && this.method_5(object_0, eventArgs_0);
	}

	// Token: 0x06003F87 RID: 16263 RVA: 0x0002D506 File Offset: 0x0002B706
	private bool method_10(int int_1)
	{
		if (!this.method_12())
		{
			return false;
		}
		if (this.method_2())
		{
			this.gclass580_4.method_11(int_1);
		}
		return true;
	}

	// Token: 0x06003F88 RID: 16264 RVA: 0x0019B4D0 File Offset: 0x001996D0
	internal bool method_11(object object_0, GEnum104 genum104_0, bool bool_0)
	{
		if (!this.method_12() || (!GClass1595.bool_1 && GClass1187.genum113_1 == GEnum113.Play && GClass567.bool_6))
		{
			return false;
		}
		if (!GClass1595.bool_1 && Class37.IsOpen)
		{
			return false;
		}
		if (bool_0)
		{
			this.int_0 = 0;
		}
		else
		{
			int num = this.int_0 + 1;
			this.int_0 = num;
			if (num < 4)
			{
				return true;
			}
		}
		GEnum189 genum = GClass1338.smethod_15(genum104_0);
		if (genum == GEnum189.VolumeIncrease)
		{
			this.method_10(5);
			return true;
		}
		if (genum == GEnum189.VolumeDecrease)
		{
			this.method_10(-5);
			return true;
		}
		if (GClass567.bool_7 && (GClass1338.smethod_17(GEnum104.Left, GClass567.smethod_0()) || GClass1338.smethod_17(GEnum104.Right, GClass567.smethod_0())))
		{
			return false;
		}
		if (this.gclass580_0.method_7())
		{
			if (genum104_0 == GEnum104.Left)
			{
				this.method_3(this.list_0[(this.list_0.Count + this.list_0.FindIndex(new Predicate<GClass580>(this.method_14)) - 1) % this.list_0.Count]);
				return true;
			}
			if (genum104_0 == GEnum104.Right)
			{
				this.method_3(this.list_0[(this.list_0.Count + this.list_0.FindIndex(new Predicate<GClass580>(this.method_15)) + 1) % this.list_0.Count]);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003F89 RID: 16265 RVA: 0x0019B62C File Offset: 0x0019982C
	internal bool method_12()
	{
		bool result;
		if (!(result = (GClass1595.bool_1 || this.method_13())) && GClass1187.gclass539_0 != null)
		{
			return false;
		}
		GEnum113 genum113_ = GClass1187.genum113_1;
		if (genum113_ != GEnum113.Menu)
		{
			if (genum113_ != GEnum113.Play)
			{
				if (genum113_ == GEnum113.MatchSetup)
				{
					return true;
				}
			}
			else if (!GClass1486.gclass1491_89)
			{
				return true;
			}
			return result;
		}
		return true;
	}

	// Token: 0x06003F8A RID: 16266 RVA: 0x0002D527 File Offset: 0x0002B727
	internal bool method_13()
	{
		return this.list_0.Find((GClass580 gclass580_0) => gclass580_0.method_6()) != null;
	}

	// Token: 0x06003F8B RID: 16267 RVA: 0x0002D556 File Offset: 0x0002B756
	private bool method_14(GClass580 gclass580_5)
	{
		return gclass580_5 == this.gclass580_4;
	}

	// Token: 0x06003F8C RID: 16268 RVA: 0x0002D556 File Offset: 0x0002B756
	private bool method_15(GClass580 gclass580_5)
	{
		return gclass580_5 == this.gclass580_4;
	}

	// Token: 0x04002E77 RID: 11895
	private GClass580 gclass580_0;

	// Token: 0x04002E78 RID: 11896
	private GClass580 gclass580_1;

	// Token: 0x04002E79 RID: 11897
	private GClass580 gclass580_2;

	// Token: 0x04002E7A RID: 11898
	private GClass580 gclass580_3;

	// Token: 0x04002E7B RID: 11899
	private List<GClass580> list_0 = new List<GClass580>();

	// Token: 0x04002E7C RID: 11900
	private GClass580 gclass580_4;

	// Token: 0x04002E7D RID: 11901
	private GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04002E7E RID: 11902
	private int int_0;

	// Token: 0x04002E7F RID: 11903
	private GClass1360 gclass1360_0;

	// Token: 0x020008AB RID: 2219
	[Serializable]
	public sealed class GClass1204
	{
		// Token: 0x04002E80 RID: 11904
		public static readonly GClass581.GClass1204 volumeOverlayCallbacks = new GClass581.GClass1204();

		// Token: 0x04002E81 RID: 11905
		public static Predicate<GClass580> predicate;
	}
}
