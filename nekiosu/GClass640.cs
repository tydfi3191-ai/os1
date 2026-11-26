using System;

// Token: 0x02000465 RID: 1125
public abstract class GClass640
{
	// Token: 0x06002277 RID: 8823 RVA: 0x0001B6B8 File Offset: 0x000198B8
	internal bool method_0()
	{
		return this.genum121_0 > GEnum121.None;
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x0001B6C3 File Offset: 0x000198C3
	internal GEnum121 method_1()
	{
		if (this.method_0())
		{
			return this.genum121_0;
		}
		return this.GetDefaultGroup();
	}

	// Token: 0x06002279 RID: 8825
	internal abstract GEnum121 GetDefaultGroup();

	// Token: 0x0600227A RID: 8826
	internal abstract void Attach(GClass629 gclass629_0, GClass1424 gclass1424_0, GClass1360 gclass1360_0);

	// Token: 0x0600227B RID: 8827 RVA: 0x000B8D90 File Offset: 0x000B6F90
	protected void method_2(GClass629 gclass629_0, GClass1424 gclass1424_0, GClass1360 gclass1360_0, bool bool_0)
	{
		if (bool_0)
		{
			gclass629_0.method_1(this.method_1());
		}
		if (gclass1424_0.int_2 != 0 && (GClass1519.int_4 < gclass1424_0.int_3 || GClass1519.int_4 > gclass1424_0.int_2))
		{
			return;
		}
		if (!bool_0)
		{
			if (this.method_0())
			{
				gclass629_0.method_1(this.method_1());
			}
			else
			{
				gclass629_0.method_2(gclass1424_0);
			}
		}
		gclass1424_0.int_1 = GClass1519.int_4;
		gclass1360_0.method_11(gclass1424_0);
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x0001B6DA File Offset: 0x000198DA
	internal void method_3(GEnum121 genum121_1)
	{
		if (genum121_1 > GEnum121.None)
		{
			throw new InvalidOperationException("Invalid trigger group");
		}
		if (this.genum121_0 != GEnum121.None)
		{
			throw new InvalidOperationException("A trigger's group can't be changed once set");
		}
		this.genum121_0 = genum121_1;
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x000B8E04 File Offset: 0x000B7004
	public override string ToString()
	{
		return this.GetDefaultGroup().ToString();
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x000B8E28 File Offset: 0x000B7028
	internal static GClass640 smethod_0(string string_0)
	{
		GEnum121 genum;
		if (GClass1542.smethod_0<GEnum121>(string_0, out genum))
		{
			int length = genum.ToString().Length;
			string string_ = string_0.Substring(length, string_0.Length - length);
			switch (genum)
			{
			case GEnum121.HitSound:
				return new GClass643(string_);
			case GEnum121.Passing:
				return new GClass644(string_);
			case GEnum121.Failing:
				return new GClass641(string_);
			case GEnum121.HitObjectHit:
				return new GClass642(string_);
			}
		}
		throw new Exception(string_0 + " isn't a valid trigger name");
	}

	// Token: 0x040017E2 RID: 6114
	private GEnum121 genum121_0;
}
