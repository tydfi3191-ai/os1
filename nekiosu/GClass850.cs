using System;
using System.Collections.Generic;

// Token: 0x020005FA RID: 1530
public sealed class GClass850 : GClass838
{
	// Token: 0x06002EFA RID: 12026 RVA: 0x00023A0F File Offset: 0x00021C0F
	internal GClass850(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)0);
	}

	// Token: 0x06002EFB RID: 12027 RVA: 0x00125720 File Offset: 0x00123920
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
				this.list_7.Clear();
				this.list_8.Clear();
			}
			if (base.method_12((GEnum140)2048))
			{
				base.method_14(new GClass838.GDelegate81(this.method_18));
			}
			else
			{
				base.method_14(delegate(GClass1056 gclass1056_0)
				{
					this.list_7.Add(gclass1056_0.int_0);
				});
			}
		}
		else
		{
			GClass1056 gclass = (GClass1056)this.list_2[0];
			this.int_1 = gclass.int_0;
		}
		return true;
	}

	// Token: 0x06002EFC RID: 12028 RVA: 0x001257C0 File Offset: 0x001239C0
	internal override bool HasChanged()
	{
		if (base.method_12((GEnum140)256))
		{
			int num = 0;
			bool flag = base.method_12((GEnum140)2048);
			foreach (object obj in this.list_2)
			{
				GClass1056 gclass = (GClass1056)obj;
				if (gclass.int_0 == this.list_7[num])
				{
					if (!flag || gclass.int_1 == this.list_8[num])
					{
						num++;
						continue;
					}
				}
				return true;
			}
			return false;
		}
		return ((GClass1056)this.list_2[0]).int_0 != this.int_1;
	}

	// Token: 0x06002EFD RID: 12029 RVA: 0x0012588C File Offset: 0x00123A8C
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		if (base.method_12((GEnum140)256))
		{
			bool flag = base.method_12((GEnum140)2048);
			using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass1056 gclass = (GClass1056)obj;
					int int_ = gclass.int_0;
					int value = gclass.int_1;
					gclass.SetStartTime(this.list_7[num]);
					this.list_7[num] = int_;
					if (flag && (gclass.HasObjectType(GEnum165.Spinner) || gclass.HasObjectType(GEnum165.Hold)))
					{
						gclass.SetEndTime(this.list_8[num]);
						this.list_8[num] = value;
					}
					num++;
				}
				goto IL_130;
			}
		}
		int int_2 = ((GClass1056)this.list_2[0]).int_0;
		int num2 = int_2 - this.int_1;
		this.int_1 = int_2;
		foreach (object obj2 in this.list_2)
		{
			GClass1056 gclass2 = (GClass1056)obj2;
			gclass2.SetStartTime(gclass2.int_0 - num2);
		}
		IL_130:
		this.gclass902_0.gclass572_0.gclass808_0.method_15();
		this.gclass902_0.gclass1095_0.method_0(true);
		this.gclass902_0.gclass1095_0.method_57();
	}

	// Token: 0x06002EFE RID: 12030 RVA: 0x00023A36 File Offset: 0x00021C36
	private void method_18(GClass1056 gclass1056_0)
	{
		this.list_7.Add(gclass1056_0.int_0);
		this.list_8.Add(gclass1056_0.int_1);
	}

	// Token: 0x04002225 RID: 8741
	private int int_1;

	// Token: 0x04002226 RID: 8742
	private List<int> list_7 = new List<int>();

	// Token: 0x04002227 RID: 8743
	private List<int> list_8 = new List<int>();
}
