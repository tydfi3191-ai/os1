using System;
using System.Collections.Generic;

// Token: 0x02000459 RID: 1113
public abstract class GClass629 : IComparable<GClass629>
{
	// Token: 0x0600221B RID: 8731 RVA: 0x0001B381 File Offset: 0x00019581
	internal virtual int GetDuration()
	{
		return this.int_0 - this.int_2;
	}

	// Token: 0x0600221C RID: 8732
	internal abstract void SetStartTime(int int_3);

	// Token: 0x0600221D RID: 8733
	internal abstract void SetEndTime(int int_3);

	// Token: 0x0600221E RID: 8734
	internal abstract bool LoadTextures();

	// Token: 0x0600221F RID: 8735
	internal abstract GClass629 Clone();

	// Token: 0x06002220 RID: 8736 RVA: 0x000B6B18 File Offset: 0x000B4D18
	internal void method_0(GClass1424 gclass1424_0)
	{
		GClass640 gclass640_ = gclass1424_0.gclass640_0;
		List<GClass1424> list;
		if (!this.dictionary_0.TryGetValue(gclass640_.method_1(), out list))
		{
			list = new List<GClass1424>();
			this.dictionary_0.Add(gclass640_.method_1(), list);
		}
		list.Add(gclass1424_0);
		this.gclass1360_0.bool_0 = true;
		this.gclass1360_0.float_3 = 0f;
		gclass640_.Attach(this, gclass1424_0, this.gclass1360_0);
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x000B6B8C File Offset: 0x000B4D8C
	internal void method_1(GEnum121 genum121_0)
	{
		List<GClass1424> list;
		if (!this.dictionary_0.TryGetValue(genum121_0, out list))
		{
			return;
		}
		foreach (GClass1424 gclass1424_ in list)
		{
			this.method_2(gclass1424_);
		}
	}

	// Token: 0x06002222 RID: 8738 RVA: 0x000B6BEC File Offset: 0x000B4DEC
	internal void method_2(GClass1424 gclass1424_0)
	{
		List<GClass1413> list = gclass1424_0.method_0();
		if (list == null)
		{
			return;
		}
		foreach (GClass1413 item in list)
		{
			this.gclass1360_0.list_0.Remove(item);
		}
	}

	// Token: 0x06002223 RID: 8739 RVA: 0x000B6C54 File Offset: 0x000B4E54
	public int CompareTo(GClass629 other)
	{
		int num = this.int_2.CompareTo(other.int_2);
		if (num != 0)
		{
			return num;
		}
		return this.genum119_0.CompareTo(other.genum119_0);
	}

	// Token: 0x04001786 RID: 6022
	internal int int_0;

	// Token: 0x04001787 RID: 6023
	internal Dictionary<GEnum121, List<GClass1424>> dictionary_0 = new Dictionary<GEnum121, List<GClass1424>>();

	// Token: 0x04001788 RID: 6024
	internal string string_0;

	// Token: 0x04001789 RID: 6025
	internal int int_1;

	// Token: 0x0400178A RID: 6026
	internal GEnum120 genum120_0;

	// Token: 0x0400178B RID: 6027
	internal bool bool_0;

	// Token: 0x0400178C RID: 6028
	internal GClass1360 gclass1360_0;

	// Token: 0x0400178D RID: 6029
	internal int int_2;

	// Token: 0x0400178E RID: 6030
	public bool bool_1;

	// Token: 0x0400178F RID: 6031
	internal GEnum119 genum119_0;

	// Token: 0x04001790 RID: 6032
	internal bool bool_2;
}
