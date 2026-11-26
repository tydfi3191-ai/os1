using System;
using System.Collections.Generic;

// Token: 0x020005F5 RID: 1525
public sealed class GClass844 : GClass838
{
	// Token: 0x06002EDF RID: 11999 RVA: 0x0002397D File Offset: 0x00021B7D
	internal GClass844(GClass896 gclass896_0, GEnum140 genum140_1) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)1);
	}

	// Token: 0x06002EE0 RID: 12000 RVA: 0x001248AC File Offset: 0x00122AAC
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
			}
			base.method_14(new GClass838.GDelegate81(this.method_18));
			return true;
		}
		GClass1056 gclass = this.list_2.Find(new Predicate<object>(GClass844.GClass906.instance.method_0)) as GClass1056;
		if (gclass == null)
		{
			return false;
		}
		this.gstruct84_0 = gclass.gstruct84_1;
		return true;
	}

	// Token: 0x06002EE1 RID: 12001 RVA: 0x00124934 File Offset: 0x00122B34
	internal override bool HasChanged()
	{
		if (base.method_12((GEnum140)256))
		{
			int num = 0;
			using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass1056 gclass = (GClass1056)obj;
					if (!(gclass is GClass1063))
					{
						if (gclass.gstruct84_1 != this.list_7[num])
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
			GClass1056 gclass2 = (GClass1056)obj2;
			if (!(gclass2 is GClass1063) && gclass2.gstruct84_1 != this.gstruct84_0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002EE2 RID: 12002 RVA: 0x00124A24 File Offset: 0x00122C24
	internal override void Apply(GEnum143 genum143_0)
	{
		GStruct84 gstruct84_;
		if (base.method_12((GEnum140)256))
		{
			int num = 0;
			foreach (object obj in this.list_2)
			{
				GClass1056 gclass = (GClass1056)obj;
				if (!(gclass is GClass1063))
				{
					gstruct84_ = gclass.gstruct84_1;
					gclass.SetPosition(this.list_7[num], false);
					this.list_7[num] = gstruct84_;
					num++;
				}
			}
			if (num > 0)
			{
				this.gclass902_0.gclass1095_0.method_57();
			}
			return;
		}
		GClass1056 gclass2 = this.list_2.Find(new Predicate<object>(GClass844.GClass906.instance.method_1)) as GClass1056;
		if (gclass2 == null)
		{
			throw new Exception();
		}
		gstruct84_ = gclass2.gstruct84_1;
		float num2 = gstruct84_.X - this.gstruct84_0.X;
		float num3 = gstruct84_.Y - this.gstruct84_0.Y;
		this.gstruct84_0 = gstruct84_;
		foreach (object obj2 in this.list_2)
		{
			GClass1056 gclass3 = (GClass1056)obj2;
			gclass3.SetPosition(new GStruct84(gclass3.gstruct84_1.X - num2, gclass3.gstruct84_1.Y - num3), false);
		}
		this.gclass902_0.gclass1095_0.method_57();
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x00023999 File Offset: 0x00021B99
	private void method_18(GClass1056 gclass1056_0)
	{
		if (!(gclass1056_0 is GClass1063))
		{
			this.list_7.Add(gclass1056_0.gstruct84_1);
		}
	}

	// Token: 0x0400221A RID: 8730
	private GStruct84 gstruct84_0;

	// Token: 0x0400221B RID: 8731
	private List<GStruct84> list_7 = new List<GStruct84>();

	// Token: 0x020005F6 RID: 1526
	[Serializable]
	public sealed class GClass906
	{
		// Token: 0x06002EE4 RID: 12004 RVA: 0x000239B4 File Offset: 0x00021BB4
		internal bool method_0(object object_0)
		{
			return !(object_0 is GClass1063);
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000239B4 File Offset: 0x00021BB4
		internal bool method_1(object object_0)
		{
			return !(object_0 is GClass1063);
		}

		// Token: 0x0400221C RID: 8732
		public static readonly GClass844.GClass906 instance = new GClass844.GClass906();

		// Token: 0x0400221D RID: 8733
		public static Predicate<object> cachedIsNotSpinner;

		// Token: 0x0400221E RID: 8734
		public static Predicate<object> cachedIsNotSpinnerForApply;
	}
}
