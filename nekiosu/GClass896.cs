using System;
using System.Collections.Generic;

// Token: 0x020005D2 RID: 1490
public sealed class GClass896 : GClass894
{
	// Token: 0x06002E08 RID: 11784 RVA: 0x00022DC8 File Offset: 0x00020FC8
	public GClass896(GClass902 gclass902_1)
	{
		base.method_6((GEnum142)0, gclass902_1);
	}

	// Token: 0x06002E09 RID: 11785 RVA: 0x00121A90 File Offset: 0x0011FC90
	internal override GClass833 CreateAction(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		switch (genum141_0)
		{
		case (GEnum141)0:
			return new GClass850(this, genum140_0);
		case (GEnum141)1:
			return new GClass844(this, genum140_0);
		case (GEnum141)2:
			return new GClass848(this, genum140_0);
		case (GEnum141)3:
			return new GClass849(this, genum140_0);
		case (GEnum141)4:
			return new GClass847(this, genum140_0);
		case (GEnum141)5:
			return new GClass843(this, genum140_0);
		case (GEnum141)6:
			return new GClass841(this, genum140_0);
		case (GEnum141)7:
			return new GClass842(this, genum140_0);
		case (GEnum141)8:
			return new GClass840(this, genum140_0);
		case (GEnum141)9:
			return new GClass845(this, genum140_0);
		case (GEnum141)10:
			return new GClass852(this, genum140_0);
		case (GEnum141)11:
			return new GClass854(this, genum140_0);
		case (GEnum141)12:
			return new GClass853(this, genum140_0);
		case (GEnum141)13:
			return new GClass856(this, genum140_0);
		case (GEnum141)14:
			return new GClass855(this, genum140_0);
		case (GEnum141)24:
			return new GClass839(this, genum140_0);
		case (GEnum141)25:
			return new GClass858(this, genum140_0);
		case (GEnum141)26:
			return new GClass851(this, genum140_0);
		case (GEnum141)28:
			return new GClass857(this, genum140_0);
		}
		return null;
	}

	// Token: 0x06002E0A RID: 11786 RVA: 0x00121BF0 File Offset: 0x0011FDF0
	internal void method_22(GClass896.GClass829 gclass829_0, bool bool_3)
	{
		if (this.currentAction != null)
		{
			if (bool_3)
			{
				this.currentAction.ReplaceObjects(gclass829_0, (GEnum140)0);
			}
			else
			{
				this.currentAction.RecordObjects(gclass829_0, (GEnum140)0);
			}
			if (this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x020005D3 RID: 1491
	public sealed class GClass829 : IEquatable<GClass896.GClass829>
	{
		// Token: 0x06002E0B RID: 11787 RVA: 0x00121C48 File Offset: 0x0011FE48
		internal GClass829(GClass1058 gclass1058_1, int int_2)
		{
			this.gclass1058_0 = gclass1058_1;
			this.method_3(int_2);
			if (this.method_6(false))
			{
				List<GStruct84> list_ = gclass1058_1.list_5;
				this.method_1(list_.Count);
				this.gstruct84_0 = list_[int_2];
				this.method_5((int_2 > 0 && list_[int_2 - 1] == this.gstruct84_0) || (int_2 + 1 < list_.Count && list_[int_2 + 1] == this.gstruct84_0));
			}
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x00022DD8 File Offset: 0x00020FD8
		internal GClass829(GClass1058 gclass1058_1, int int_2, GStruct84 gstruct84_1)
		{
			this.gclass1058_0 = gclass1058_1;
			this.method_3(int_2);
			this.method_1(gclass1058_1.list_5.Count);
			this.gstruct84_0 = gstruct84_1;
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x00022E06 File Offset: 0x00021006
		internal GClass1058 method_0()
		{
			return this.gclass1058_0;
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x00022E0E File Offset: 0x0002100E
		private void method_1(int int_2)
		{
			this.int_0 = int_2;
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x00022E17 File Offset: 0x00021017
		internal int method_2()
		{
			return this.int_1;
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x00022E1F File Offset: 0x0002101F
		internal void method_3(int int_2)
		{
			this.int_1 = int_2;
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x00022E28 File Offset: 0x00021028
		internal bool method_4()
		{
			return this.bool_0;
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x00022E30 File Offset: 0x00021030
		private void method_5(bool bool_1)
		{
			this.bool_0 = bool_1;
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x00121CD8 File Offset: 0x0011FED8
		internal bool method_6(bool bool_1)
		{
			if (this.method_0() == null || this.method_2() < 0)
			{
				return false;
			}
			if (bool_1)
			{
				return this.method_2() <= this.method_0().list_5.Count;
			}
			return this.method_2() < this.method_0().list_5.Count;
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x00022E39 File Offset: 0x00021039
		public bool Equals(GClass896.GClass829 other)
		{
			return other != null && this.method_0() == other.method_0() && this.method_2() == other.method_2();
		}

		// Token: 0x040021C6 RID: 8646
		private readonly GClass1058 gclass1058_0;

		// Token: 0x040021C7 RID: 8647
		private int int_0;

		// Token: 0x040021C8 RID: 8648
		private int int_1;

		// Token: 0x040021C9 RID: 8649
		internal GStruct84 gstruct84_0;

		// Token: 0x040021CA RID: 8650
		private bool bool_0;
	}

	// Token: 0x020005D4 RID: 1492
	public sealed class GClass830
	{
		// Token: 0x06002E15 RID: 11797 RVA: 0x00022E5E File Offset: 0x0002105E
		internal GClass830(GEnum225 genum225_0)
		{
			this.list_0.Add(genum225_0);
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x00022E7D File Offset: 0x0002107D
		internal GClass830(List<GEnum225> list_1)
		{
			this.list_0.AddRange(list_1);
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x00022E9C File Offset: 0x0002109C
		internal GEnum225 Get(int int_0)
		{
			return this.list_0[int_0];
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x00022EAA File Offset: 0x000210AA
		internal void Set(GEnum225 genum225_0)
		{
			this.list_0.Clear();
			this.list_0.Add(genum225_0);
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x00022EC3 File Offset: 0x000210C3
		internal void Set(List<GEnum225> list_1)
		{
			this.list_0.Clear();
			this.list_0.AddRange(list_1);
		}

		// Token: 0x040021CB RID: 8651
		internal List<GEnum225> list_0 = new List<GEnum225>();
	}

	// Token: 0x020005D5 RID: 1493
	public sealed class GClass831
	{
		// Token: 0x06002E1A RID: 11802 RVA: 0x00022EDC File Offset: 0x000210DC
		internal GClass831(GEnum223 genum223_0)
		{
			this.list_0.Add(genum223_0);
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x00022EFB File Offset: 0x000210FB
		internal GClass831(List<GEnum223> list_1)
		{
			this.list_0.AddRange(list_1);
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x00022F1A File Offset: 0x0002111A
		internal GEnum223 Get(int int_0)
		{
			return this.list_0[int_0];
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x00022F28 File Offset: 0x00021128
		internal void Set(GEnum223 genum223_0)
		{
			this.list_0.Clear();
			this.list_0.Add(genum223_0);
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x00022F41 File Offset: 0x00021141
		internal void Set(List<GEnum223> list_1)
		{
			this.list_0.Clear();
			this.list_0.AddRange(list_1);
		}

		// Token: 0x040021CC RID: 8652
		internal List<GEnum223> list_0 = new List<GEnum223>();
	}
}
