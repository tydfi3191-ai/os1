using System;
using System.Collections.Generic;

// Token: 0x0200058A RID: 1418
public class GClass764 : GClass759
{
	// Token: 0x06002BD1 RID: 11217 RVA: 0x00009E06 File Offset: 0x00008006
	public override GEnum131 _0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000()
	{
		return GEnum131.Compose;
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x0002153A File Offset: 0x0001F73A
	protected override void _000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(GClass1094 gclass1094_1)
	{
		this.gclass1094_0 = gclass1094_1;
		this.genum132_0 = GClass1507.smethod_4().method_12();
		this._0005_2008_2008_2007_2006_2004_2004_2003_2001_200A_2009_2007_2005_2004_2009_2009_200A();
		this._000E_2006_2002_2007_2005_2007_2005_2002_2006_2005_2006();
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x0010D2FC File Offset: 0x0010B4FC
	protected virtual void _0005_2008_2008_2007_2006_2004_2004_2003_2001_200A_2009_2007_2005_2004_2009_2009_200A()
	{
		switch (this.genum132_0)
		{
		case GEnum132.Easy:
			this.float_0 = 0.5f;
			return;
		case GEnum132.Normal:
			this.float_0 = 1f;
			return;
		case GEnum132.Hard:
			this.float_0 = 1.5f;
			return;
		default:
			this.float_0 = 2.5f;
			return;
		}
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x0010D354 File Offset: 0x0010B554
	protected virtual void _000E_2006_2002_2007_2005_2007_2005_2002_2006_2005_2006()
	{
		this.float_1 = (float)(64.0 * (1.0 - 0.699999988079071 * this.gclass1094_0.GetNormalizedDifficulty((double)GClass1507.smethod_4().float_1)) / 2.0) - 1f;
		this._000F_2001_2002_2005_2004_2000_2002_2002_2007_2008_2005_2003_2000_2007();
		List<GClass1055> list = this.gclass1094_0.CloneHitObjectData();
		bool flag = false;
		double val = 0.0;
		bool flag2 = false;
		for (int i = 0; i < list.Count; i++)
		{
			GClass764.GClass793 objectChecks = new GClass764.GClass793();
			objectChecks.gclass764_0 = this;
			bool flag3 = i == list.Count - 1;
			objectChecks.gclass1055_0 = list[i];
			GClass1055 gclass1055_ = flag3 ? null : list[i + 1];
			if (this.method_0(objectChecks.gclass1055_0.gstruct84_0))
			{
				this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_0, new GDelegate79(objectChecks.method_0), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_ObjectOffscreen), 0));
			}
			if (objectChecks.gclass1055_0.GetEndPosition() != objectChecks.gclass1055_0.gstruct84_0 && this.method_0(objectChecks.gclass1055_0.GetEndPosition()))
			{
				this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_1, new GDelegate79(objectChecks.method_1), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_ObjectEndOffscreen), 0));
			}
			if (objectChecks.gclass1055_0.int_2 > 1 && objectChecks.gclass1055_0 is GClass1058 && this.method_0(((GClass1058)objectChecks.gclass1055_0).GetCurrentPosition()))
			{
				this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_1, () => objectChecks.gclass764_0.method_0(((GClass1058)objectChecks.gclass1055_0).GetCurrentPosition()), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_ObjectEndOffscreen), 0));
			}
			if (objectChecks.gclass1055_0.GetComboNumber() > 24)
			{
				this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_1, new GDelegate79(objectChecks.method_2), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_LongCombo), -1));
			}
			if (i > 0 && !flag3 && list[i].int_0 == list[i + 1].int_0)
			{
				GClass764.GClass798 gclass = new GClass764.GClass798();
				gclass.gclass793_0 = objectChecks;
				gclass.gclass1055_0 = list[i - 1];
				this.list_0.Add(new GClass791(gclass.gclass1055_0, gclass.gclass793_0.gclass1055_0, new GDelegate79(gclass.method_0), (GEnum137)2, GClass1311.smethod_0(GEnum116.AICompose_SimultaneousObjects), -1));
			}
			if (flag && !(objectChecks.gclass1055_0 is GClass1062))
			{
				GClass764.GClass792 gclass2 = new GClass764.GClass792();
				gclass2.gclass793_0 = objectChecks;
				gclass2.gclass1062_0 = (GClass1062)list[i - 1];
				if (gclass2.gclass1062_0.int_0 > gclass2.gclass793_0.gclass1055_0.int_0 - this.gclass1094_0.int_0 + GClass1095.int_6)
				{
					this.list_0.Add(new GClass791(gclass2.gclass1062_0, gclass2.gclass793_0.gclass1055_0, new GDelegate79(gclass2.method_0), (GEnum137)2, GClass1311.smethod_0(GEnum116.AICompose_NinjaSpinner), -1));
				}
			}
			flag = (objectChecks.gclass1055_0 is GClass1062);
			if (objectChecks.gclass1055_0 is GClass1058)
			{
				GClass1058 gclass3 = objectChecks.gclass1055_0 as GClass1058;
				if (gclass3.method_29())
				{
					this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_0, null, (GEnum137)2, GClass1311.smethod_0(GEnum116.AICompose_AbnormalSlider), -1));
				}
				if (gclass3.int_1 - 1000 > gclass3.int_0)
				{
					val = Math.Max(val, GClass1519.smethod_87((double)gclass3.int_0, true));
				}
				if (gclass3.list_5.Count > 40)
				{
					this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_0, null, (GEnum137)1, "Slider has an absurdly large amount of points!", -1));
				}
			}
			if (objectChecks.gclass1055_0.HasObjectType(GEnum165.Spinner))
			{
				if (!objectChecks.gclass1055_0.HasObjectType(GEnum165.NewCombo))
				{
					this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_0, null, (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_SpinnerNoNewCombo), -1));
				}
				double num = 0.05 * (double)(objectChecks.gclass1055_0.int_1 - objectChecks.gclass1055_0.int_0) / 3.141592653589793;
				double num2 = (double)(objectChecks.gclass1055_0.int_1 - objectChecks.gclass1055_0.int_0) / 1000.0 * this.gclass1094_0.double_1;
				if (num - num2 < 5.0)
				{
					this.list_0.Add(new GClass790(objectChecks.gclass1055_0, objectChecks.gclass1055_0.int_0, null, (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_ShortSpinner), -1));
				}
			}
			this._0008_200A_2000_2001_2003_2001_2005_2006_2006_2006_200B_2005_2009_2006(objectChecks.gclass1055_0, gclass1055_, this.gclass1094_0);
			if (objectChecks.gclass1055_0.HasClap() || objectChecks.gclass1055_0.HasFinish() || objectChecks.gclass1055_0.HasWhistle())
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			this.list_0.Add(new GClass789((GEnum137)2, "There are no hitsounds on any objects. Hitsounds are required for rankable beatmaps."));
		}
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x0010D9DC File Offset: 0x0010BBDC
	protected virtual void _000F_2001_2002_2005_2004_2000_2002_2002_2007_2008_2005_2003_2000_2007()
	{
		List<GClass1055> list = this.gclass1094_0.CloneHitObjectData();
		int i = 0;
		while (i < list.Count)
		{
			GClass764.GClass797 snapCheck = new GClass764.GClass797();
			bool flag = i == list.Count - 1;
			snapCheck.gclass1055_0 = list[i];
			if (!flag)
			{
				GClass1055 gclass = list[i + 1];
			}
			if (i > 0 && !flag && list[i].int_0 != list[i + 1].int_0 && list[i].int_0 < list[i - 1].int_1 + 10)
			{
				GClass764.GClass795 gclass2 = new GClass764.GClass795();
				gclass2.gclass797_0 = snapCheck;
				gclass2.gclass1055_0 = list[i - 1];
				this.list_0.Add(new GClass791(gclass2.gclass1055_0, gclass2.gclass797_0.gclass1055_0, new GDelegate79(gclass2.method_0), (GEnum137)2, GClass1311.smethod_0(GEnum116.AICompose_ObjectsTooClose), -1));
			}
			if (snapCheck.gclass1055_0.int_2 > 1)
			{
				GClass764.GClass796 spanSnapCheck = new GClass764.GClass796();
				spanSnapCheck.gclass797_0 = snapCheck;
				spanSnapCheck.int_0 = 1;
				while (spanSnapCheck.int_0 <= spanSnapCheck.gclass797_0.gclass1055_0.int_2)
				{
					if (GClass920.smethod_0(((GClass1058)spanSnapCheck.gclass797_0.gclass1055_0).method_25(spanSnapCheck.int_0), true, 2.0))
					{
						int num;
						if (GClass920.smethod_1(spanSnapCheck.gclass797_0.gclass1055_0.int_1, out num, true))
						{
							int recheckedRepeatDivisor;
							GClass789 item = new GClass790(spanSnapCheck.gclass797_0.gclass1055_0, spanSnapCheck.gclass797_0.gclass1055_0.int_1, () => !GClass920.smethod_1(((GClass1058)spanSnapCheck.gclass797_0.gclass1055_0).method_25(spanSnapCheck.int_0), out recheckedRepeatDivisor, true), (GEnum137)0, string.Format("Rare snap divisor used on slider repeat (1/{0})", num), 0);
							this.list_0.Add(item);
						}
						else
						{
							GClass789 item2 = new GClass790(spanSnapCheck.gclass797_0.gclass1055_0, ((GClass1058)spanSnapCheck.gclass797_0.gclass1055_0).method_25(spanSnapCheck.int_0), new GDelegate79(spanSnapCheck.method_0), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_UnsnappedObject), 0);
							this.list_0.Add(item2);
						}
					}
					spanSnapCheck.int_0++;
				}
				goto IL_3DB;
			}
			if (!GClass920.smethod_0(snapCheck.gclass1055_0.int_0, true, 1.0))
			{
				goto IL_3DB;
			}
			if (!(snapCheck.gclass1055_0 is GClass1063) || i <= 0 || snapCheck.gclass1055_0.int_0 - list[i - 1].int_1 >= 50)
			{
				int num2;
				if (GClass920.smethod_1(snapCheck.gclass1055_0.int_0, out num2, true))
				{
					GClass789 item3 = new GClass790(snapCheck.gclass1055_0, snapCheck.gclass1055_0.int_0, new GDelegate79(snapCheck.method_0), (GEnum137)0, string.Format("Rare snap divisor used (1/{0})", num2), 0);
					this.list_0.Add(item3);
					goto IL_3DB;
				}
				GClass789 item4 = new GClass790(snapCheck.gclass1055_0, snapCheck.gclass1055_0.int_0, new GDelegate79(snapCheck.method_1), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_UnsnappedObject), 0);
				this.list_0.Add(item4);
				goto IL_3DB;
			}
			IL_4DA:
			i++;
			continue;
			IL_3DB:
			if (snapCheck.gclass1055_0.int_1 == snapCheck.gclass1055_0.int_0 || !GClass920.smethod_0(snapCheck.gclass1055_0.int_1, true, 2.0))
			{
				goto IL_4DA;
			}
			int num3;
			if (GClass920.smethod_1(snapCheck.gclass1055_0.int_1, out num3, true))
			{
				int recheckedEndDivisor;
				GClass789 item5 = new GClass790(snapCheck.gclass1055_0, snapCheck.gclass1055_0.int_1, () => !GClass920.smethod_1(snapCheck.gclass1055_0.int_1, out recheckedEndDivisor, true), (GEnum137)0, string.Format("Rare snap divisor used on slider end (1/{0})", num3), 0);
				this.list_0.Add(item5);
				goto IL_4DA;
			}
			GClass789 item6 = new GClass790(snapCheck.gclass1055_0, snapCheck.gclass1055_0.int_1, new GDelegate79(snapCheck.method_2), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_UnsnappedObjectEnd), 0);
			this.list_0.Add(item6);
			goto IL_4DA;
		}
	}

	// Token: 0x06002BD6 RID: 11222 RVA: 0x0010DED4 File Offset: 0x0010C0D4
	protected virtual void _0008_200A_2000_2001_2003_2001_2005_2006_2006_2006_200B_2005_2009_2006(GClass1055 gclass1055_2, GClass1055 gclass1055_3, GClass1094 gclass1094_1)
	{
		GClass764.GClass794 gclass = new GClass764.GClass794();
		gclass.gclass1055_0 = gclass1055_2;
		gclass.gclass1055_1 = gclass1055_3;
		gclass.gclass1094_0 = gclass1094_1;
		if (this.bool_0 && gclass.gclass1055_1 != null && !gclass.gclass1055_1.IsNewCombo() && !(gclass.gclass1055_1 is GClass1062))
		{
			float num = GClass764.smethod_0(gclass.gclass1055_0, gclass.gclass1055_1, gclass.gclass1094_0);
			if (gclass.gclass1055_0.IsNewCombo() || this.float_2 < 0.01f)
			{
				this.float_2 = num;
				this.gclass1055_0 = gclass.gclass1055_0;
				this.gclass1055_1 = gclass.gclass1055_1;
				return;
			}
			if (this.float_2 > 0.01f && num > 0.01f && ((double)(num - this.float_2) > (double)this.float_2 * 0.1 * (double)this.float_0 || (double)(this.float_2 - num) > (double)this.float_2 * 0.2 * (double)this.float_0))
			{
				gclass.gclass1055_2 = this.gclass1055_0;
				gclass.gclass1055_3 = this.gclass1055_1;
				GClass791 item = new GClass791(gclass.gclass1055_0, gclass.gclass1055_1, new GDelegate79(gclass.method_0), (GEnum137)1, (num < this.float_2) ? GClass1311.smethod_0(GEnum116.AICompose_ObjectTooClose) : GClass1311.smethod_0(GEnum116.AICompose_ObjectTooFar), 82809);
				this.list_0.Add(item);
			}
		}
	}

	// Token: 0x06002BD7 RID: 11223 RVA: 0x0010E05C File Offset: 0x0010C25C
	private bool method_0(GStruct84 gstruct84_0)
	{
		return gstruct84_0.X - this.float_1 < -64f || gstruct84_0.X + this.float_1 > 576f || gstruct84_0.Y - this.float_1 < -48f || gstruct84_0.Y + this.float_1 > 432f;
	}

	// Token: 0x06002BD8 RID: 11224 RVA: 0x0010E0BC File Offset: 0x0010C2BC
	private static float smethod_0(GClass1055 gclass1055_2, GClass1055 gclass1055_3, GClass1094 gclass1094_1)
	{
		int int_ = gclass1055_2.int_1;
		int int_2 = gclass1055_3.int_0;
		int num = int_2 - int_;
		float num2 = (float)gclass1094_1.GetSliderVelocityAt(int_2);
		return 1000f * (gclass1055_3.gstruct84_0 - gclass1055_2.GetEndPosition()).Length() / (num2 * (float)num);
	}

	// Token: 0x04002015 RID: 8213
	private float float_0 = 1f;

	// Token: 0x04002016 RID: 8214
	private float float_1 = 40f;

	// Token: 0x04002017 RID: 8215
	public bool bool_0;

	// Token: 0x04002018 RID: 8216
	public GEnum132 genum132_0;

	// Token: 0x04002019 RID: 8217
	protected GClass1094 gclass1094_0;

	// Token: 0x0400201A RID: 8218
	protected GClass1055 gclass1055_0;

	// Token: 0x0400201B RID: 8219
	protected GClass1055 gclass1055_1;

	// Token: 0x0400201C RID: 8220
	protected float float_2;

	// Token: 0x0200058B RID: 1419
	public sealed class GClass792
	{
		// Token: 0x06002BDA RID: 11226 RVA: 0x0002157D File Offset: 0x0001F77D
		internal bool method_0()
		{
			return this.gclass1062_0.int_0 <= this.gclass793_0.gclass1055_0.int_0 - this.gclass793_0.gclass764_0.gclass1094_0.int_0 + GClass1095.int_6;
		}

		// Token: 0x0400201D RID: 8221
		public GClass1062 gclass1062_0;

		// Token: 0x0400201E RID: 8222
		public GClass764.GClass793 gclass793_0;
	}

	// Token: 0x0200058C RID: 1420
	public sealed class GClass793
	{
		// Token: 0x06002BDC RID: 11228 RVA: 0x000215BB File Offset: 0x0001F7BB
		internal bool method_0()
		{
			return this.gclass764_0.method_0(this.gclass1055_0.gstruct84_0);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000215D3 File Offset: 0x0001F7D3
		internal bool method_1()
		{
			return this.gclass764_0.method_0(this.gclass1055_0.GetEndPosition());
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000215EB File Offset: 0x0001F7EB
		internal bool method_2()
		{
			return this.gclass1055_0.GetComboNumber() <= 24;
		}

		// Token: 0x0400201F RID: 8223
		public GClass1055 gclass1055_0;

		// Token: 0x04002020 RID: 8224
		public GClass764 gclass764_0;
	}

	// Token: 0x0200058D RID: 1421
	public sealed class GClass794
	{
		// Token: 0x06002BE0 RID: 11232 RVA: 0x000215FF File Offset: 0x0001F7FF
		internal bool method_0()
		{
			return Math.Abs(GClass764.smethod_0(this.gclass1055_0, this.gclass1055_1, this.gclass1094_0) - GClass764.smethod_0(this.gclass1055_2, this.gclass1055_3, this.gclass1094_0)) < 0.05f;
		}

		// Token: 0x04002021 RID: 8225
		public GClass1055 gclass1055_0;

		// Token: 0x04002022 RID: 8226
		public GClass1055 gclass1055_1;

		// Token: 0x04002023 RID: 8227
		public GClass1094 gclass1094_0;

		// Token: 0x04002024 RID: 8228
		public GClass1055 gclass1055_2;

		// Token: 0x04002025 RID: 8229
		public GClass1055 gclass1055_3;
	}

	// Token: 0x0200058E RID: 1422
	public sealed class GClass795
	{
		// Token: 0x06002BE2 RID: 11234 RVA: 0x0002163C File Offset: 0x0001F83C
		internal bool method_0()
		{
			return Math.Abs(this.gclass1055_0.int_0 - this.gclass797_0.gclass1055_0.int_0) > 10;
		}

		// Token: 0x04002026 RID: 8230
		public GClass1055 gclass1055_0;

		// Token: 0x04002027 RID: 8231
		public GClass764.GClass797 gclass797_0;
	}

	// Token: 0x0200058F RID: 1423
	public sealed class GClass796
	{
		// Token: 0x06002BE4 RID: 11236 RVA: 0x00021663 File Offset: 0x0001F863
		internal bool method_0()
		{
			return GClass920.smethod_0(((GClass1058)this.gclass797_0.gclass1055_0).method_25(this.int_0), true, 2.0);
		}

		// Token: 0x04002028 RID: 8232
		public int int_0;

		// Token: 0x04002029 RID: 8233
		public GClass764.GClass797 gclass797_0;
	}

	// Token: 0x02000590 RID: 1424
	public sealed class GClass797
	{
		// Token: 0x06002BE6 RID: 11238 RVA: 0x0010E10C File Offset: 0x0010C30C
		internal bool method_0()
		{
			int num;
			return !GClass920.smethod_1(this.gclass1055_0.int_0, out num, true);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x0002168F File Offset: 0x0001F88F
		internal bool method_1()
		{
			return GClass920.smethod_0(this.gclass1055_0.int_0, true, 1.0);
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000216AB File Offset: 0x0001F8AB
		internal bool method_2()
		{
			return GClass920.smethod_0(this.gclass1055_0.int_1, true, 2.0);
		}

		// Token: 0x0400202A RID: 8234
		public GClass1055 gclass1055_0;
	}

	// Token: 0x02000591 RID: 1425
	public sealed class GClass798
	{
		// Token: 0x06002BEA RID: 11242 RVA: 0x000216C7 File Offset: 0x0001F8C7
		internal bool method_0()
		{
			return this.gclass1055_0.int_0 != this.gclass793_0.gclass1055_0.int_0;
		}

		// Token: 0x0400202B RID: 8235
		public GClass1055 gclass1055_0;

		// Token: 0x0400202C RID: 8236
		public GClass764.GClass793 gclass793_0;
	}
}
