using System;

// Token: 0x0200078C RID: 1932
public class GClass1070 : GClass1069
{
	// Token: 0x060038C5 RID: 14533 RVA: 0x0017A7E0 File Offset: 0x001789E0
	public GClass1070(GClass1095 gclass1095_1, int int_23, int int_24, int int_25, GEnum223 genum223_3) : base(gclass1095_1, int_23, int_24, genum223_3)
	{
		int_23 = this.gclass996_0;
		this.genum223_0 = genum223_3;
		this.genum223_2 = genum223_3;
		this.genum223_1 = genum223_3;
		this.genum160_0 = (GEnum160)1;
		this.int_1 = int_25;
		this.float_0 = (float)(this.int_1 - this.int_0);
		this.bool_13 = true;
		if (!gclass1095_1.gclass1005_0.method_10())
		{
			this.gclass1362_0.method_54(base.method_8(string.Format("NoteImage{0}H", int_23), this.gclass996_0.method_11() + "H"));
			this.gclass1362_0.method_42(gclass1095_1.gclass1005_0.gclass647_0.method_19(int_23, "H", this.gclass1362_0.method_41()));
			base.method_9(this.gclass1362_0);
			GClass1362 gclass = new GClass1362(base.method_8(string.Format("NoteImage{0}T", int_23), this.gclass996_0.method_11() + "T") ?? this.gclass1362_0.method_53(), (GEnum196)6, this.gclass1362_0.genum275_0, (GEnum263)1, this.gstruct84_0, 0.7975f, false, GStruct88.White);
			gclass.float_3 = this.gclass1362_0.float_3;
			gclass.method_42(!gclass1095_1.gclass1005_0.gclass647_0.method_19(int_23, "T", true));
			this.gclass1362_2 = gclass;
			base.method_9(this.gclass1362_2);
			this.list_1.Add(this.gclass1362_2);
			GClass1362 gclass2 = new GClass1362(base.method_8(string.Format("NoteImage{0}L", int_23), this.gclass996_0.method_11() + "L"), (GEnum196)6, this.gclass1362_0.genum275_0, (GEnum263)1, this.gstruct84_0, 0.795f, false, GStruct88.White);
			gclass2.float_3 = this.gclass1362_0.float_3;
			gclass2.method_52(30.0);
			gclass2.bool_18 = false;
			gclass2.method_42(gclass1095_1.gclass1005_0.gclass647_0.method_19(int_23, "L", true));
			this.gclass1362_1 = gclass2;
			base.method_9(this.gclass1362_1);
			this.list_1.Add(this.gclass1362_1);
		}
	}

	// Token: 0x060038C6 RID: 14534 RVA: 0x0017AA38 File Offset: 0x00178C38
	internal override void OnHoldStarted()
	{
		GEnum225 genum = GEnum225.None;
		GEnum225 genum2 = GEnum225.None;
		if (this.gclass1095_0.gclass1051_0.int_6 >= 14)
		{
			genum = this.genum225_4;
			genum2 = this.genum225_5;
		}
		GClass1519.smethod_30(this.genum223_0, genum, genum2, false, null);
		this.method_10(true);
	}

	// Token: 0x060038C7 RID: 14535 RVA: 0x00027A30 File Offset: 0x00025C30
	internal override void StopHitSounds()
	{
		GClass1519.smethod_33();
	}

	// Token: 0x060038C8 RID: 14536 RVA: 0x00029611 File Offset: 0x00027811
	internal override void PlayHitSound()
	{
		if (this.bool_13)
		{
			this.method_10(false);
		}
	}

	// Token: 0x060038C9 RID: 14537 RVA: 0x0017AA8C File Offset: 0x00178C8C
	internal void method_10(bool bool_18)
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_91((double)((bool_18 ? this.int_0 : this.int_1) + 2));
		if (gclass != null)
		{
			if (bool_18)
			{
				base.method_6(gclass, this.genum223_2, this.genum225_0, this.genum225_1);
				return;
			}
			base.method_6(gclass, this.genum223_1, this.genum225_2, this.genum225_3);
		}
	}

	// Token: 0x060038CA RID: 14538 RVA: 0x0017AAF8 File Offset: 0x00178CF8
	internal GEnum162 method_11()
	{
		GEnum162 result = (GEnum162)0;
		if (this.int_19 != -1 && GClass1519.int_4 <= this.int_1 && GClass1519.int_4 >= this.int_0 && GClass1519.int_4 - this.int_19 >= GClass1039.int_2)
		{
			this.int_19 += GClass1039.int_2;
			result = (GEnum162)7;
		}
		return result;
	}

	// Token: 0x060038CB RID: 14539 RVA: 0x0017AB54 File Offset: 0x00178D54
	internal GEnum162 method_12()
	{
		if (this.bool_9)
		{
			this.gclass1362_1.bool_18 = true;
			this.int_19 = GClass1519.int_4;
			this.OnHoldStarted();
			if (!this.bool_17)
			{
				((GClass1099)this.gclass1095_0).method_69(this);
			}
		}
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null && !this.bool_17 && !this.bool_16)
		{
			this.genum162_0 = (GEnum162)(-65536);
			if (this.bool_9)
			{
				int num = Math.Abs(this.int_16 - this.int_0);
				GClass1099 gclass = this.gclass1095_0 as GClass1099;
				if (num <= gclass.int_21)
				{
					this.genum162_0 = (GEnum162)268435456;
				}
				else if (num <= gclass.int_3)
				{
					this.genum162_0 = (GEnum162)134217728;
				}
				else if (num <= gclass.int_22)
				{
					this.genum162_0 = (GEnum162)67108864;
				}
				else if (num <= gclass.int_2)
				{
					this.genum162_0 = (GEnum162)33554432;
				}
				else if (num <= gclass.int_1)
				{
					this.genum162_0 = (GEnum162)16777216;
				}
				this.PlayHitSound();
			}
		}
		else
		{
			this.genum162_0 = (GEnum162)0;
		}
		this.bool_16 = true;
		return this.genum162_0;
	}

	// Token: 0x060038CC RID: 14540 RVA: 0x0017AC88 File Offset: 0x00178E88
	internal void method_13()
	{
		bool grayedOut = this.genum162_0 == (GEnum162)(-65536) || (!this.bool_9 && GClass1519.int_4 > this.int_0 + this.gclass1095_0.int_1 && !this.bool_1);
		this.SetGrayedOut(grayedOut);
	}

	// Token: 0x060038CD RID: 14541 RVA: 0x00029622 File Offset: 0x00027822
	internal override void SetGrayedOut(bool bool_18 = true)
	{
		if (bool_18)
		{
			((GClass1099)this.gclass1095_0).method_70(this);
		}
		base.SetGrayedOut(bool_18);
	}

	// Token: 0x060038CE RID: 14542 RVA: 0x0017ACDC File Offset: 0x00178EDC
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.gclass1362_1.bool_18 = false;
		this.int_19 = -1;
		this.method_13();
		if (this.bool_1)
		{
			return this.genum162_0;
		}
		if (GClass1519.int_4 < this.int_0 + this.gclass1095_0.int_1 && this.int_16 == 0)
		{
			return (GEnum162)0;
		}
		if (GClass1519.int_4 < this.int_1 - this.gclass1095_0.int_1)
		{
			if (this.bool_9)
			{
				return (GEnum162)0;
			}
			this.StopHitSounds();
			((GClass1099)this.gclass1095_0).method_70(this);
			this.bool_17 = true;
			return (GEnum162)(-1048576);
		}
		else
		{
			if (GClass1519.int_4 < this.int_1 + this.gclass1095_0.int_1 && this.bool_9)
			{
				return (GEnum162)0;
			}
			this.StopHitSounds();
			this.bool_1 = true;
			this.genum162_0 = (GEnum162)(-65536);
			GClass934 gclass934_ = GClass567.gclass934_0;
			if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null)
			{
				float num = (float)Math.Abs(this.int_17 - this.int_1) / 1.5f;
				GClass1099 gclass = this.gclass1095_0 as GClass1099;
				if (num <= (float)gclass.int_21)
				{
					this.genum162_0 = (GEnum162)268435456;
				}
				else if (num <= (float)gclass.int_3)
				{
					this.genum162_0 = (GEnum162)134217728;
				}
				else if (num <= (float)gclass.int_22)
				{
					this.genum162_0 = (GEnum162)67108864;
				}
				else if (num <= (float)gclass.int_2)
				{
					this.genum162_0 = (GEnum162)33554432;
				}
				else if (num <= (float)gclass.int_1)
				{
					this.genum162_0 = (GEnum162)16777216;
				}
				if (this.genum162_0 > (GEnum162)16777216 && (this.bool_17 || !this.bool_16))
				{
					this.genum162_0 = (GEnum162)16777216;
				}
			}
			else
			{
				int num2 = (this.int_16 < this.int_0 - this.gclass1095_0.int_1) ? (this.int_1 - 1) : ((this.int_16 >= this.int_0) ? this.int_16 : (this.int_0 + (this.int_0 - this.int_16)));
				int num3 = this.bool_9 ? GClass1519.int_4 : ((this.int_17 <= this.int_1) ? this.int_17 : (this.int_1 - (this.int_17 - this.int_1)));
				Math.Abs(num3 - num2);
				int num4 = Math.Abs(num2 - this.int_0);
				int num5 = Math.Abs(num3 - this.int_1);
				int num6 = num4 + num5;
				GClass1099 gclass2 = this.gclass1095_0 as GClass1099;
				if (num3 < this.int_1 - gclass2.int_1)
				{
					this.genum162_0 = (GEnum162)(-65536);
				}
				else if ((double)num4 <= (double)gclass2.int_21 * 1.2 && (double)num6 <= (double)gclass2.int_21 * 2.4)
				{
					this.genum162_0 = (GEnum162)268435456;
				}
				else if ((double)num4 <= (double)gclass2.int_3 * 1.1 && (double)num6 <= (double)gclass2.int_3 * 2.2)
				{
					this.genum162_0 = (GEnum162)134217728;
				}
				else if (num4 <= gclass2.int_22 && num6 <= gclass2.int_22 * 2)
				{
					this.genum162_0 = (GEnum162)67108864;
				}
				else if (num4 <= gclass2.int_2 && num6 <= gclass2.int_2 * 2)
				{
					this.genum162_0 = (GEnum162)33554432;
				}
				else
				{
					this.genum162_0 = (GEnum162)16777216;
				}
				if (this.genum162_0 > (GEnum162)67108864 && this.bool_17)
				{
					this.genum162_0 = (GEnum162)67108864;
				}
			}
			if (this.genum162_0 > (GEnum162)0)
			{
				this.PlayHitSound();
			}
			if (this.genum162_0 >= (GEnum162)0 && !this.bool_17 && GClass1519.int_4 >= this.int_1 - this.gclass1095_0.int_1)
			{
				this.HideSprites();
			}
			else
			{
				this.SetGrayedOut(true);
			}
			return this.genum162_0;
		}
	}

	// Token: 0x040029EA RID: 10730
	internal GEnum223 genum223_1;

	// Token: 0x040029EB RID: 10731
	internal GEnum223 genum223_2;

	// Token: 0x040029EC RID: 10732
	internal GEnum225 genum225_2;

	// Token: 0x040029ED RID: 10733
	internal GEnum225 genum225_3;

	// Token: 0x040029EE RID: 10734
	internal GEnum225 genum225_4;

	// Token: 0x040029EF RID: 10735
	internal GEnum225 genum225_5;

	// Token: 0x040029F0 RID: 10736
	internal bool bool_13;

	// Token: 0x040029F1 RID: 10737
	internal GClass1362 gclass1362_1;

	// Token: 0x040029F2 RID: 10738
	internal GClass1362 gclass1362_2;

	// Token: 0x040029F3 RID: 10739
	internal int int_19 = -1;

	// Token: 0x040029F4 RID: 10740
	internal bool bool_14;

	// Token: 0x040029F5 RID: 10741
	internal bool bool_15;

	// Token: 0x040029F6 RID: 10742
	internal int int_20;

	// Token: 0x040029F7 RID: 10743
	internal int int_21;

	// Token: 0x040029F8 RID: 10744
	internal int int_22;

	// Token: 0x040029F9 RID: 10745
	internal bool bool_16;

	// Token: 0x040029FA RID: 10746
	private bool bool_17;
}
