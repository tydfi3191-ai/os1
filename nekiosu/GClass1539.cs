using System;

// Token: 0x02000BC1 RID: 3009
public sealed class GClass1539 : ICloneable, IComparable<GClass1539>, GInterface53
{
	// Token: 0x060052C8 RID: 21192 RVA: 0x0020D9E0 File Offset: 0x0020BBE0
	internal GClass1539(double double_2, double double_3) : this(double_2, double_3, (GEnum226)4, (GClass1519.genum225_0 != GEnum225.None) ? GClass1519.genum225_0 : GClass1507.smethod_4().genum225_0, GClass1519.smethod_60(), (GClass1507.smethod_4() != null) ? GClass1507.smethod_4().int_16 : 100, true, (GEnum227)0)
	{
	}

	// Token: 0x060052C9 RID: 21193 RVA: 0x000395C6 File Offset: 0x000377C6
	public GClass1539()
	{
		this.bool_0 = true;
		base..ctor();
	}

	// Token: 0x060052CA RID: 21194 RVA: 0x0020DA2C File Offset: 0x0020BC2C
	internal GClass1539(double double_2, double double_3, GEnum226 genum226_1, GEnum225 genum225_1, GEnum224 genum224_1, int int_1, bool bool_1, GEnum227 genum227_1)
	{
		this.bool_0 = true;
		base..ctor();
		this.double_1 = double_2;
		this.double_0 = double_3;
		this.genum226_0 = genum226_1;
		this.genum225_0 = ((genum225_1 == GEnum225.None) ? GEnum225.Soft : genum225_1);
		this.genum224_0 = genum224_1;
		this.int_0 = GClass1614.smethod_17(int_1, 0, 100);
		this.method_1(bool_1);
		this.genum227_0 = genum227_1;
	}

	// Token: 0x060052CB RID: 21195 RVA: 0x000395D5 File Offset: 0x000377D5
	internal bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x060052CC RID: 21196 RVA: 0x000395DD File Offset: 0x000377DD
	internal void method_1(bool bool_1)
	{
		if (!bool_1 && this.double_0 >= 0.0)
		{
			this.double_0 = -100.0;
		}
		this.bool_0 = bool_1;
	}

	// Token: 0x060052CD RID: 21197 RVA: 0x00039609 File Offset: 0x00037809
	internal bool method_2()
	{
		return (this.genum227_0 & (GEnum227)1) > (GEnum227)0;
	}

	// Token: 0x060052CE RID: 21198 RVA: 0x00039616 File Offset: 0x00037816
	internal void method_3(bool bool_1)
	{
		if (bool_1)
		{
			this.genum227_0 |= (GEnum227)1;
			return;
		}
		this.genum227_0 &= (GEnum227)(-2);
	}

	// Token: 0x060052CF RID: 21199 RVA: 0x00039639 File Offset: 0x00037839
	internal float method_4()
	{
		if (this.double_0 >= 0.0)
		{
			return 1f;
		}
		return GClass1614.smethod_18((float)(0.0 - this.double_0), 10f, 1000f) / 100f;
	}

	// Token: 0x060052D0 RID: 21200 RVA: 0x00039678 File Offset: 0x00037878
	internal float method_5()
	{
		if (this.double_0 >= 0.0)
		{
			return 1f;
		}
		return GClass1614.smethod_18((float)(0.0 - this.double_0), 10f, 10000f) / 100f;
	}

	// Token: 0x060052D1 RID: 21201 RVA: 0x000396B7 File Offset: 0x000378B7
	internal double method_6()
	{
		if (this.double_0 >= 0.0)
		{
			return 1.0;
		}
		return 100.0 / (0.0 - this.double_0);
	}

	// Token: 0x060052D2 RID: 21202 RVA: 0x000396EE File Offset: 0x000378EE
	internal double method_7()
	{
		if (this.double_0 != 0.0)
		{
			return 60000.0 / this.double_0;
		}
		return 0.0;
	}

	// Token: 0x060052D3 RID: 21203 RVA: 0x0020DA94 File Offset: 0x0020BC94
	public override bool Equals(object obj)
	{
		GClass1539 gclass = (GClass1539)obj;
		return Math.Abs(gclass.double_1 - this.double_1) <= double.Epsilon && gclass.method_0() == this.method_0() && Math.Abs(gclass.double_0 - this.double_0) <= double.Epsilon && gclass.method_2() == this.method_2() && gclass.genum225_0 == this.genum225_0 && gclass.genum226_0 == this.genum226_0 && gclass.int_0 == this.int_0 && gclass.genum224_0 == this.genum224_0;
	}

	// Token: 0x060052D4 RID: 21204 RVA: 0x0003971B File Offset: 0x0003791B
	public object Clone()
	{
		return new GClass1539(this.double_1, this.double_0, this.genum226_0, this.genum225_0, this.genum224_0, this.int_0, this.method_0(), this.genum227_0);
	}

	// Token: 0x060052D5 RID: 21205 RVA: 0x0020DB48 File Offset: 0x0020BD48
	public int CompareTo(GClass1539 other)
	{
		if (this.double_1 == other.double_1)
		{
			return other.method_0().CompareTo(this.method_0());
		}
		return this.double_1.CompareTo(other.double_1);
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x0020DB8C File Offset: 0x0020BD8C
	public override string ToString()
	{
		return string.Format("{5}{0:00}:{1:00}:{2:00} {3}/4 {4} {6}{7}{8}", new object[]
		{
			(int)this.double_1 / 60000,
			(int)this.double_1 % 60000 / 1000,
			(int)this.double_1 % 1000 / 10,
			(int)this.genum226_0,
			(this.double_0 < 0.0) ? (Math.Round(-100.0 / this.double_0, 2).ToString() + "x sm") : ((60000.0 / this.double_0).ToString("N") + "bpm"),
			(!this.method_0()) ? "^ " : string.Empty,
			(this.genum225_0 == GEnum225.Soft) ? "S" : "N",
			(this.genum224_0 == GEnum224.Custom1) ? ":C1" : ((this.genum224_0 == GEnum224.Custom2) ? ":C2" : string.Empty),
			this.method_2() ? " Ki" : string.Empty
		});
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x00039752 File Offset: 0x00037952
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		this.double_0 = gclass1288_0.ReadDouble();
		this.double_1 = gclass1288_0.ReadDouble();
		this.method_1(gclass1288_0.ReadBoolean());
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x00039778 File Offset: 0x00037978
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write(this.double_0);
		gclass1289_0.Write(this.double_1);
		gclass1289_0.Write(this.method_0());
	}

	// Token: 0x04003F0B RID: 16139
	internal double double_0;

	// Token: 0x04003F0C RID: 16140
	internal GEnum224 genum224_0;

	// Token: 0x04003F0D RID: 16141
	internal double double_1;

	// Token: 0x04003F0E RID: 16142
	internal GEnum225 genum225_0;

	// Token: 0x04003F0F RID: 16143
	internal GEnum226 genum226_0;

	// Token: 0x04003F10 RID: 16144
	internal int int_0;

	// Token: 0x04003F11 RID: 16145
	private bool bool_0;

	// Token: 0x04003F12 RID: 16146
	internal GEnum227 genum227_0;
}
