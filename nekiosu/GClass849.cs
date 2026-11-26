using System;
using System.Collections.Generic;

// Token: 0x020005F8 RID: 1528
public sealed class GClass849 : GClass846
{
	// Token: 0x06002EEC RID: 12012 RVA: 0x000239F4 File Offset: 0x00021BF4
	internal GClass849(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)3);
	}

	// Token: 0x06002EED RID: 12013 RVA: 0x00124CAC File Offset: 0x00122EAC
	internal override bool CaptureBackup()
	{
		if (base.method_12((GEnum140)0))
		{
			throw new Exception("An action modifier must be specified");
		}
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		base.method_15(false);
		if (base.method_12((GEnum140)16384))
		{
			if (base.method_6())
			{
				this.list_7 = new List<GClass896.GClass830>();
				this.list_8 = new List<GClass896.GClass830>();
				this.list_9 = new List<GClass896.GClass830>();
				this.list_10 = new List<GClass896.GClass830>();
			}
			base.method_14(new GClass838.GDelegate81(this.method_20));
		}
		else if (base.method_12((GEnum140)64))
		{
			if (base.method_6())
			{
				this.list_7 = new List<GClass896.GClass830>();
				this.list_9 = new List<GClass896.GClass830>();
			}
			base.method_14(new GClass838.GDelegate81(this.method_21));
		}
		else if (base.method_12((GEnum140)128))
		{
			if (base.method_6())
			{
				this.list_8 = new List<GClass896.GClass830>();
				this.list_10 = new List<GClass896.GClass830>();
			}
			base.method_14(delegate(GClass1056 gclass1056_0)
			{
				this.list_8.Add(new GClass896.GClass830(gclass1056_0.genum225_1));
				GClass1058 gclass = gclass1056_0 as GClass1058;
				if (gclass != null)
				{
					this.list_10.Add(new GClass896.GClass830(gclass.list_12));
				}
			});
		}
		return true;
	}

	// Token: 0x06002EEE RID: 12014 RVA: 0x00124DB8 File Offset: 0x00122FB8
	internal override void Release()
	{
		if (base.method_12((GEnum140)16384))
		{
			this.list_5.Add(this.list_7);
			this.list_5.Add(this.list_8);
			this.list_5.Add(this.list_9);
			this.list_5.Add(this.list_10);
		}
		else if (base.method_12((GEnum140)64))
		{
			this.list_5.Add(this.list_7);
			this.list_5.Add(this.list_9);
		}
		else if (base.method_12((GEnum140)128))
		{
			this.list_5.Add(this.list_8);
			this.list_5.Add(this.list_10);
		}
		this.list_6 = null;
		base.Release();
	}

	// Token: 0x06002EEF RID: 12015 RVA: 0x00124E84 File Offset: 0x00123084
	internal override bool HasChanged()
	{
		int num = 0;
		int num2 = 0;
		if (base.method_12((GEnum140)16384))
		{
			foreach (object obj in this.list_2)
			{
				GClass1056 gclass = (GClass1056)obj;
				GClass896.GClass830 gclass2 = this.list_7[num];
				GClass896.GClass830 gclass3 = this.list_8[num];
				if (gclass.genum225_0 == gclass2.Get(0))
				{
					if (gclass.genum225_1 == gclass3.Get(0))
					{
						GClass1058 gclass4 = gclass as GClass1058;
						if (gclass4 != null)
						{
							gclass2 = this.list_9[num2];
							gclass3 = this.list_10[num2];
							if (gclass4.list_11.Count == gclass2.list_0.Count)
							{
								if (gclass4.list_12.Count == gclass3.list_0.Count)
								{
									if (!this.method_19(gclass4.list_11, gclass2) && !this.method_19(gclass4.list_12, gclass3))
									{
										num2++;
										goto IL_FB;
									}
									return true;
								}
							}
							return true;
						}
						IL_FB:
						num++;
						continue;
					}
				}
				return true;
			}
			return false;
		}
		if (base.method_12((GEnum140)64))
		{
			foreach (object obj2 in this.list_2)
			{
				GClass1056 gclass5 = (GClass1056)obj2;
				GClass896.GClass830 gclass6 = this.list_7[num];
				if (gclass5.genum225_0 != gclass6.Get(0))
				{
					return true;
				}
				GClass1058 gclass7 = gclass5 as GClass1058;
				if (gclass7 != null)
				{
					gclass6 = this.list_9[num2];
					if (gclass7.list_11.Count != gclass6.list_0.Count)
					{
						return true;
					}
					if (this.method_19(gclass7.list_11, gclass6))
					{
						return true;
					}
					num2++;
				}
				num++;
			}
			return false;
		}
		if (base.method_12((GEnum140)128))
		{
			foreach (object obj3 in this.list_2)
			{
				GClass1056 gclass8 = (GClass1056)obj3;
				GClass896.GClass830 gclass9 = this.list_8[num];
				if (gclass8.genum225_1 != gclass9.Get(0))
				{
					return true;
				}
				GClass1058 gclass10 = gclass8 as GClass1058;
				if (gclass10 != null)
				{
					gclass9 = this.list_10[num2];
					if (gclass10.list_12.Count != gclass9.list_0.Count)
					{
						return true;
					}
					if (this.method_19(gclass10.list_12, gclass9))
					{
						return true;
					}
					num2++;
				}
				num++;
			}
			return false;
		}
		return true;
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x001251B4 File Offset: 0x001233B4
	private bool method_19(List<GEnum225> list_13, GClass896.GClass830 gclass830_0)
	{
		if (this.list_6 != null && this.list_6.Count > 0)
		{
			foreach (int num in this.list_6)
			{
				if (list_13[num] != gclass830_0.Get(num))
				{
					return true;
				}
			}
			return false;
		}
		for (int i = 0; i < gclass830_0.list_0.Count; i++)
		{
			if (list_13[i] != gclass830_0.Get(i))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x0012525C File Offset: 0x0012345C
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		int num2 = 0;
		if (base.method_12((GEnum140)16384))
		{
			using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass1056 gclass = (GClass1056)obj;
					GClass15.Method12592<GEnum225>(this.list_7[num].list_0, 0, ref gclass.genum225_0);
					GClass15.Method12592<GEnum225>(this.list_8[num].list_0, 0, ref gclass.genum225_1);
					GClass1058 gclass2 = gclass as GClass1058;
					if (gclass2 != null)
					{
						GClass15.Method12592<GEnum225>(this.list_9[num2].list_0, gclass2.list_11);
						GClass15.Method12592<GEnum225>(this.list_10[num2].list_0, gclass2.list_12);
						gclass2.method_42();
						num2++;
					}
					num++;
				}
				goto IL_22B;
			}
		}
		if (base.method_12((GEnum140)64))
		{
			using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj2 = enumerator.Current;
					GClass1056 gclass3 = (GClass1056)obj2;
					GClass15.Method12592<GEnum225>(this.list_7[num].list_0, 0, ref gclass3.genum225_0);
					GClass1058 gclass4 = gclass3 as GClass1058;
					if (gclass4 != null)
					{
						GClass15.Method12592<GEnum225>(this.list_9[num2].list_0, gclass4.list_11);
						base.method_18<GEnum225>(gclass4, gclass4.list_11);
						num2++;
					}
					num++;
				}
				goto IL_22B;
			}
		}
		if (base.method_12((GEnum140)128))
		{
			foreach (object obj3 in this.list_2)
			{
				GClass1056 gclass5 = (GClass1056)obj3;
				GClass15.Method12592<GEnum225>(this.list_8[num].list_0, 0, ref gclass5.genum225_1);
				GClass1058 gclass6 = gclass5 as GClass1058;
				if (gclass6 != null)
				{
					GClass15.Method12592<GEnum225>(this.list_10[num2].list_0, gclass6.list_12);
					base.method_18<GEnum225>(gclass6, gclass6.list_12);
					num2++;
				}
				num++;
			}
		}
		IL_22B:
		this.gclass902_0.gclass572_0.gclass808_0.method_14(this.list_2);
		if (this.list_6 != null && this.list_6.Count > 0)
		{
			this.gclass902_0.gclass572_0.gclass808_0.method_16((GClass1058)this.list_2[0], this.list_6, 0);
		}
		this.gclass902_0.gclass572_0.gclass808_0.method_52();
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x00125530 File Offset: 0x00123730
	private void method_20(GClass1056 gclass1056_0)
	{
		this.list_7.Add(new GClass896.GClass830(gclass1056_0.genum225_0));
		this.list_8.Add(new GClass896.GClass830(gclass1056_0.genum225_1));
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass != null)
		{
			this.list_9.Add(new GClass896.GClass830(gclass.list_11));
			this.list_10.Add(new GClass896.GClass830(gclass.list_12));
		}
	}

	// Token: 0x06002EF3 RID: 12019 RVA: 0x001255A0 File Offset: 0x001237A0
	private void method_21(GClass1056 gclass1056_0)
	{
		this.list_7.Add(new GClass896.GClass830(gclass1056_0.genum225_0));
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass != null)
		{
			this.list_9.Add(new GClass896.GClass830(gclass.list_11));
		}
	}
}
