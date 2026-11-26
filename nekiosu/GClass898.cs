using System;

// Token: 0x020005D7 RID: 1495
public sealed class GClass898 : GClass894
{
	// Token: 0x06002E21 RID: 11809 RVA: 0x00022F7C File Offset: 0x0002117C
	public GClass898(GClass902 gclass902_1)
	{
		base.method_6((GEnum142)2, gclass902_1);
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x00121D30 File Offset: 0x0011FF30
	internal override GClass833 CreateAction(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		if (genum141_0 <= (GEnum141)1)
		{
			if (genum141_0 == (GEnum141)0)
			{
				return new GClass868(this, genum140_0);
			}
			if (genum141_0 == (GEnum141)1)
			{
				if (genum141_0 == (GEnum141)1)
				{
					return new GClass879(this, genum140_0);
				}
			}
		}
		else
		{
			switch (genum141_0)
			{
			case (GEnum141)7:
				return new GClass866(this, genum140_0);
			case (GEnum141)8:
				return new GClass865(this, genum140_0);
			case (GEnum141)9:
				return new GClass867(this, genum140_0);
			default:
				switch (genum141_0)
				{
				case (GEnum141)24:
					return new GClass869(this, genum140_0);
				case (GEnum141)25:
					return new GClass876(this, genum140_0);
				case (GEnum141)27:
					return new GClass875(this, genum140_0);
				case (GEnum141)28:
					return new GClass877(this, genum140_0);
				case (GEnum141)29:
					return new GClass863(this, genum140_0);
				case (GEnum141)30:
					return new GClass872(this, genum140_0);
				case (GEnum141)31:
					return new GClass873(this, genum140_0);
				case (GEnum141)32:
					return new GClass880(this, genum140_0);
				case (GEnum141)33:
					return new GClass871(this, genum140_0);
				case (GEnum141)34:
					return new GClass864(this, genum140_0);
				case (GEnum141)35:
					return new GClass870(this, genum140_0);
				}
				break;
			}
		}
		throw new NotImplementedException();
	}

	// Token: 0x020005D8 RID: 1496
	public sealed class GClass832
	{
		// Token: 0x06002E23 RID: 11811 RVA: 0x00022F8C File Offset: 0x0002118C
		internal GClass832(GClass629 gclass629_1, GClass1413 gclass1413_1, int int_1)
		{
			this.gclass629_0 = gclass629_1;
			this.gclass1413_0 = gclass1413_1;
			this.int_0 = int_1;
		}

		// Token: 0x040021CD RID: 8653
		internal GClass629 gclass629_0;

		// Token: 0x040021CE RID: 8654
		internal GClass1413 gclass1413_0;

		// Token: 0x040021CF RID: 8655
		internal int int_0;
	}
}
