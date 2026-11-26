using System;
using System.Collections.Generic;

// Token: 0x020005F2 RID: 1522
public sealed class GClass842 : GClass838
{
	// Token: 0x06002ECC RID: 11980 RVA: 0x00023886 File Offset: 0x00021A86
	internal GClass842(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)7);
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x00123EC0 File Offset: 0x001220C0
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_12((GEnum140)256))
		{
			if (base.method_6())
			{
				this.list_7 = new List<int>();
				this.list_8 = new List<double>();
				this.list_9 = new List<double>();
			}
			base.method_14(new GClass838.GDelegate81(this.method_18));
			return true;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			GClass1058 gclass2 = gclass as GClass1058;
			if (gclass2 != null)
			{
				if (!flag)
				{
					this.double_0 = gclass2.double_0;
					this.double_1 = gclass2.double_4;
					flag = true;
				}
			}
			else if ((gclass.HasObjectType(GEnum165.Spinner) || gclass.HasObjectType(GEnum165.Hold)) && !flag2)
			{
				this.int_1 = gclass.GetDuration();
				flag2 = true;
			}
			if (flag2 && flag)
			{
				break;
			}
		}
		if (!flag2 && !flag)
		{
			throw new InvalidOperationException("Not enough data to perform this action");
		}
		return true;
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x00123FE0 File Offset: 0x001221E0
	internal override void Release()
	{
		this.int_1 = -1;
		this.double_0 = -1.0;
		this.list_5.Add(this.list_9);
		this.list_5.Add(this.list_8);
		this.list_5.Add(this.list_7);
		base.Release();
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x0012403C File Offset: 0x0012223C
	internal override bool HasChanged()
	{
		if (base.method_12((GEnum140)256))
		{
			int num = 0;
			int num2 = 0;
			using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass1056 gclass = (GClass1056)obj;
					GClass1058 gclass2 = gclass as GClass1058;
					if (gclass2 != null)
					{
						if (gclass2.double_0 == this.list_8[num2])
						{
							if (gclass2.double_4 == this.list_9[num2])
							{
								num2++;
								continue;
							}
						}
						return true;
					}
					if (gclass.HasObjectType(GEnum165.Spinner) || gclass.HasObjectType(GEnum165.Hold))
					{
						if (gclass.GetDuration() != this.list_7[num])
						{
							return true;
						}
						num++;
					}
				}
				return false;
			}
		}
		foreach (object obj2 in this.list_2)
		{
			GClass1056 gclass3 = (GClass1056)obj2;
			GClass1058 gclass4 = gclass3 as GClass1058;
			if (gclass4 != null)
			{
				if (gclass4.double_0 == this.double_0)
				{
					if (gclass4.double_4 == this.double_1)
					{
						continue;
					}
				}
				return true;
			}
			if ((gclass3.HasObjectType(GEnum165.Spinner) || gclass3.HasObjectType(GEnum165.Hold)) && gclass3.GetDuration() != this.int_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002ED0 RID: 11984 RVA: 0x001241CC File Offset: 0x001223CC
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		if (base.method_12((GEnum140)256))
		{
			int num2 = 0;
			int num3 = 0;
			foreach (object obj in this.list_2)
			{
				GClass1056 gclass = (GClass1056)obj;
				GClass1058 gclass2 = gclass as GClass1058;
				if (gclass2 != null)
				{
					GClass15.Method12592<double>(this.list_8, num3, ref gclass2.double_0);
					GClass15.Method12592<double>(this.list_9, num3, ref gclass2.double_4);
					gclass2.bool_9 = true;
					gclass2.RebuildPathAndTiming(true);
					gclass2.bool_9 = false;
					num3++;
				}
				else if (gclass.HasObjectType(GEnum165.Spinner) || gclass.HasObjectType(GEnum165.Hold))
				{
					num = gclass.GetDuration() - this.list_7[num2];
					this.list_7[num2] = gclass.GetDuration();
					gclass.SetEndTime(gclass.int_1 - num);
					num2++;
				}
			}
			this.gclass902_0.gclass1095_0.method_57();
			return;
		}
		double num4 = -1.0;
		double num5 = -1.0;
		bool flag = false;
		bool flag2 = false;
		foreach (object obj2 in this.list_2)
		{
			GClass1056 gclass3 = (GClass1056)obj2;
			GClass1058 gclass4 = gclass3 as GClass1058;
			if (gclass4 != null)
			{
				if (!flag)
				{
					num4 = gclass4.double_0;
					num5 = gclass4.double_4;
					flag = true;
				}
				gclass4.double_0 = this.double_0;
				gclass4.double_4 = this.double_1;
				this.double_0 = num4;
				this.double_1 = num5;
			}
			else if (gclass3.HasObjectType(GEnum165.Spinner) || gclass3.HasObjectType(GEnum165.Hold))
			{
				if (!flag2)
				{
					num = gclass3.GetDuration() - this.int_1;
					this.int_1 = gclass3.GetDuration();
					flag2 = true;
				}
				gclass3.SetEndTime(gclass3.int_1 - num);
			}
		}
		this.gclass902_0.gclass1095_0.method_57();
	}

	// Token: 0x06002ED1 RID: 11985 RVA: 0x00124408 File Offset: 0x00122608
	private void method_18(GClass1056 gclass1056_0)
	{
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass != null)
		{
			this.list_8.Add(gclass.double_0);
			this.list_9.Add(gclass.double_4);
			return;
		}
		if (gclass1056_0.HasObjectType(GEnum165.Spinner) || gclass1056_0.HasObjectType(GEnum165.Hold))
		{
			this.list_7.Add(gclass1056_0.GetDuration());
		}
	}

	// Token: 0x04002213 RID: 8723
	private int int_1;

	// Token: 0x04002214 RID: 8724
	private double double_0;

	// Token: 0x04002215 RID: 8725
	private double double_1;

	// Token: 0x04002216 RID: 8726
	private List<int> list_7 = new List<int>();

	// Token: 0x04002217 RID: 8727
	private List<double> list_8 = new List<double>();

	// Token: 0x04002218 RID: 8728
	private List<double> list_9 = new List<double>();
}
