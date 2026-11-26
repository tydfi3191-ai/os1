using System;
using System.Collections.Generic;

// Token: 0x0200060F RID: 1551
public sealed class GClass868 : GClass861
{
	// Token: 0x06002F5F RID: 12127 RVA: 0x00023E65 File Offset: 0x00022065
	internal GClass868(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)0);
	}

	// Token: 0x06002F60 RID: 12128 RVA: 0x00126BCC File Offset: 0x00124DCC
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		int i = base.method_7();
		GClass629 gclass = (GClass629)this.list_2[i];
		bool flag = gclass.genum119_0 == GEnum119.Break;
		if (base.method_12((GEnum140)256))
		{
			if (base.method_12((GEnum140)2048))
			{
				if (base.method_6())
				{
					base.method_16();
				}
				if (flag && base.method_6())
				{
					this.list_11 = new List<bool>();
					this.list_12 = new List<bool>();
				}
				while (i < this.list_2.Count)
				{
					gclass = (GClass629)this.list_2[i];
					this.list_9.Add(gclass.int_2);
					this.list_10.Add(gclass.int_0);
					if (flag)
					{
						GClass634 gclass2 = (GClass634)gclass;
						this.list_11.Add(gclass2.bool_3);
						this.list_12.Add(gclass2.bool_4);
					}
					i++;
				}
			}
			else if (base.method_12((GEnum140)512))
			{
				if (base.method_6())
				{
					this.list_9 = new List<int>();
					this.list_11 = new List<bool>();
				}
				while (i < this.list_2.Count)
				{
					GClass634 gclass3 = (GClass634)this.list_2[i];
					this.list_9.Add(gclass3.int_2);
					this.list_11.Add(gclass3.bool_3);
					i++;
				}
			}
			else
			{
				if (base.method_6())
				{
					this.list_10 = new List<int>();
					this.list_12 = new List<bool>();
				}
				while (i < this.list_2.Count)
				{
					GClass634 gclass4 = (GClass634)this.list_2[i];
					this.list_10.Add(gclass4.int_0);
					this.list_12.Add(gclass4.bool_4);
					i++;
				}
			}
		}
		else
		{
			gclass = (GClass629)this.list_2[0];
			this.int_1 = gclass.int_2;
			this.int_2 = gclass.int_0;
		}
		return true;
	}

	// Token: 0x06002F61 RID: 12129 RVA: 0x00126DEC File Offset: 0x00124FEC
	internal override bool HasChanged()
	{
		if (base.method_12((GEnum140)256))
		{
			int num = 0;
			if (base.method_12((GEnum140)2048))
			{
				foreach (object obj in this.list_2)
				{
					GClass629 gclass = (GClass629)obj;
					if (this.list_9[num] == gclass.int_2)
					{
						if (this.list_10[num] == gclass.int_0)
						{
							num++;
							continue;
						}
					}
					return true;
				}
				return false;
			}
			if (base.method_12((GEnum140)512))
			{
				foreach (object obj2 in this.list_2)
				{
					GClass629 gclass2 = (GClass629)obj2;
					if (this.list_9[num] != gclass2.int_2)
					{
						return true;
					}
					num++;
				}
				return false;
			}
			foreach (object obj3 in this.list_2)
			{
				GClass629 gclass3 = (GClass629)obj3;
				if (this.list_10[num] != gclass3.int_0)
				{
					return true;
				}
				num++;
			}
			return false;
		}
		if (!base.method_12((GEnum140)0) && !base.method_12((GEnum140)512) && !base.method_12((GEnum140)2048))
		{
			return !base.method_12((GEnum140)1024) || ((GClass629)this.list_2[0]).int_0 != this.int_2;
		}
		return ((GClass629)this.list_2[0]).int_2 != this.int_1;
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x00126FE0 File Offset: 0x001251E0
	internal override void Apply(GEnum143 genum143_0)
	{
		if (base.method_12((GEnum140)256))
		{
			if (base.method_12((GEnum140)2048))
			{
				bool flag = ((GClass629)this.list_2[0]).genum119_0 == GEnum119.Break;
				int num = 0;
				foreach (object obj in this.list_2)
				{
					GClass629 gclass = (GClass629)obj;
					GClass15.Method12592<int>(this.list_9, num, ref gclass.int_2);
					GClass15.Method12592<int>(this.list_10, num, ref gclass.int_0);
					if (flag)
					{
						GClass634 gclass2 = (GClass634)gclass;
						GClass15.Method12592<bool>(this.list_11, num, ref gclass2.bool_3);
						GClass15.Method12592<bool>(this.list_12, num, ref gclass2.bool_4);
					}
					num++;
				}
				return;
			}
			if (base.method_12((GEnum140)512))
			{
				bool flag2 = ((GClass629)this.list_2[0]).genum119_0 == GEnum119.Break;
				int num2 = 0;
				foreach (object obj2 in this.list_2)
				{
					GClass629 gclass3 = (GClass629)obj2;
					GClass15.Method12592<int>(this.list_9, num2, ref gclass3.int_2);
					if (flag2)
					{
						GClass634 gclass4 = (GClass634)gclass3;
						GClass15.Method12592<bool>(this.list_11, num2, ref gclass4.bool_3);
					}
					num2++;
				}
				return;
			}
			bool flag3 = ((GClass629)this.list_2[0]).genum119_0 == GEnum119.Break;
			int num3 = 0;
			foreach (object obj3 in this.list_2)
			{
				GClass629 gclass5 = (GClass629)obj3;
				GClass15.Method12592<int>(this.list_10, num3, ref gclass5.int_0);
				if (flag3)
				{
					GClass634 gclass6 = (GClass634)gclass5;
					GClass15.Method12592<bool>(this.list_12, num3, ref gclass6.bool_4);
				}
				num3++;
			}
			return;
		}
		else
		{
			if (base.method_12((GEnum140)0) || base.method_12((GEnum140)512))
			{
				GClass629 gclass7 = (GClass629)this.list_2[0];
				int num4 = gclass7.int_2 - this.int_1;
				this.int_1 = gclass7.int_2;
				foreach (object obj4 in this.list_2)
				{
					((GClass629)obj4).int_2 -= num4;
				}
				return;
			}
			if (!base.method_12((GEnum140)2048))
			{
				return;
			}
			GClass629 gclass8 = (GClass629)this.list_2[0];
			int num5 = gclass8.int_2 - this.int_1;
			this.int_1 = gclass8.int_2;
			this.int_2 = gclass8.int_0;
			foreach (object obj5 in this.list_2)
			{
				GClass629 gclass9 = (GClass629)obj5;
				if (gclass9 is GClass631 || gclass9 is GClass632 || gclass9 is GClass630 || gclass9 is GClass633)
				{
					gclass9.int_2 -= num5;
					gclass9.int_0 -= num5;
					if (gclass9.gclass1360_0 != null)
					{
						foreach (GClass1413 gclass10 in gclass9.gclass1360_0.list_0)
						{
							gclass10.int_0 -= num5;
							gclass10.int_1 -= num5;
						}
						if (gclass9.gclass1360_0.list_1 != null)
						{
							foreach (GClass1423 gclass11 in gclass9.gclass1360_0.list_1)
							{
								gclass11.int_1 -= num5;
							}
						}
					}
					foreach (List<GClass1424> list in gclass9.dictionary_0.Values)
					{
						foreach (GClass1424 gclass12 in list)
						{
							gclass12.int_1 -= num5;
							gclass12.int_3 -= num5;
							gclass12.int_2 -= num5;
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x0400223E RID: 8766
	private int int_1;

	// Token: 0x0400223F RID: 8767
	private int int_2;

	// Token: 0x04002240 RID: 8768
	private List<bool> list_11;

	// Token: 0x04002241 RID: 8769
	private List<bool> list_12;
}
