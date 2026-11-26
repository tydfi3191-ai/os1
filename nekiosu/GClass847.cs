using System;
using System.Collections.Generic;

// Token: 0x020005F1 RID: 1521
public sealed class GClass847 : GClass846
{
	// Token: 0x06002EC5 RID: 11973 RVA: 0x0002381C File Offset: 0x00021A1C
	internal GClass847(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)4);
	}

	// Token: 0x06002EC6 RID: 11974 RVA: 0x001239FC File Offset: 0x00121BFC
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_13 = new List<int>();
		}
		if (base.method_12((GEnum140)16384))
		{
			if (base.method_6())
			{
				this.list_14 = new List<string>();
				this.list_15 = new List<int>();
				this.list_16 = new List<GEnum224>();
			}
			base.method_14(new GClass838.GDelegate81(this.method_19));
		}
		else if (base.method_12((GEnum140)4096))
		{
			if (base.method_6())
			{
				this.list_14 = new List<string>();
				this.list_15 = new List<int>();
			}
			base.method_14(new GClass838.GDelegate81(this.method_20));
		}
		else
		{
			if (base.method_6())
			{
				this.list_16 = new List<GEnum224>();
			}
			base.method_14(new GClass838.GDelegate81(this.method_21));
		}
		return true;
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x00123AE0 File Offset: 0x00121CE0
	internal override bool HasChanged()
	{
		int num = 0;
		if (base.method_12((GEnum140)16384))
		{
			foreach (object obj in this.list_2)
			{
				GClass1056 gclass = (GClass1056)obj;
				if (!(gclass.string_1 != this.list_14[num]) && gclass.int_11 == this.list_15[num] && gclass.int_12 == this.list_13[num])
				{
					if (gclass.genum224_0 == this.list_16[num])
					{
						num++;
						continue;
					}
				}
				return true;
			}
			return false;
		}
		if (base.method_12((GEnum140)4096))
		{
			foreach (object obj2 in this.list_2)
			{
				GClass1056 gclass2 = (GClass1056)obj2;
				if (!(gclass2.string_1 != this.list_14[num]) && gclass2.int_11 == this.list_15[num])
				{
					if (gclass2.int_12 == this.list_13[num])
					{
						num++;
						continue;
					}
				}
				return true;
			}
			return false;
		}
		foreach (object obj3 in this.list_2)
		{
			GClass1056 gclass3 = (GClass1056)obj3;
			if (gclass3.genum224_0 == this.list_16[num])
			{
				if (gclass3.int_12 == this.list_13[num])
				{
					num++;
					continue;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06002EC8 RID: 11976 RVA: 0x00123CC4 File Offset: 0x00121EC4
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		if (base.method_12((GEnum140)16384))
		{
			foreach (object obj in this.list_2)
			{
				GClass1056 gclass = (GClass1056)obj;
				GClass15.Method12592<int>(this.list_13, num, ref gclass.int_12);
				GClass15.Method12592<string>(this.list_14, num, ref gclass.string_1);
				GClass15.Method12592<int>(this.list_15, num, ref gclass.int_11);
				GClass15.Method12592<GEnum224>(this.list_16, num, ref gclass.genum224_0);
				num++;
			}
			return;
		}
		if (base.method_12((GEnum140)4096))
		{
			foreach (object obj2 in this.list_2)
			{
				GClass1056 gclass2 = (GClass1056)obj2;
				GClass15.Method12592<int>(this.list_13, num, ref gclass2.int_12);
				GClass15.Method12592<string>(this.list_14, num, ref gclass2.string_1);
				GClass15.Method12592<int>(this.list_15, num, ref gclass2.int_11);
				num++;
			}
			return;
		}
		foreach (object obj3 in this.list_2)
		{
			GClass1056 gclass3 = (GClass1056)obj3;
			GClass15.Method12592<int>(this.list_13, num, ref gclass3.int_12);
			GClass15.Method12592<GEnum224>(this.list_16, num, ref gclass3.genum224_0);
			num++;
		}
	}

	// Token: 0x06002EC9 RID: 11977 RVA: 0x00123E6C File Offset: 0x0012206C
	private void method_19(GClass1056 gclass1056_0)
	{
		this.list_14.Add(gclass1056_0.string_1);
		this.list_15.Add(gclass1056_0.int_11);
		this.list_13.Add(gclass1056_0.int_12);
		this.list_16.Add(gclass1056_0.genum224_0);
	}

	// Token: 0x06002ECA RID: 11978 RVA: 0x0002382D File Offset: 0x00021A2D
	private void method_20(GClass1056 gclass1056_0)
	{
		this.list_14.Add(gclass1056_0.string_1);
		this.list_15.Add(gclass1056_0.int_11);
		this.list_13.Add(gclass1056_0.int_12);
	}

	// Token: 0x06002ECB RID: 11979 RVA: 0x00023862 File Offset: 0x00021A62
	private void method_21(GClass1056 gclass1056_0)
	{
		this.list_13.Add(gclass1056_0.int_12);
		this.list_16.Add(gclass1056_0.genum224_0);
	}

	// Token: 0x0400220F RID: 8719
	private List<int> list_13;

	// Token: 0x04002210 RID: 8720
	private List<string> list_14;

	// Token: 0x04002211 RID: 8721
	private List<int> list_15;

	// Token: 0x04002212 RID: 8722
	private List<GEnum224> list_16;
}
