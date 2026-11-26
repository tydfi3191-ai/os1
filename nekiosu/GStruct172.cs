using System;
using System.Runtime.InteropServices;

// Token: 0x02000C3A RID: 3130
[ComVisible(false)]
public struct GStruct172
{
	// Token: 0x1700032D RID: 813
	public GEnum252 this[GEnum104 genum104_0]
	{
		get
		{
			uint num;
			switch (genum104_0 >> 5)
			{
			case GEnum104.None:
				num = this.uint_8;
				break;
			case (GEnum104)1:
				num = this.uint_9;
				break;
			case (GEnum104)2:
				num = this.uint_10;
				break;
			case (GEnum104)3:
				num = this.uint_11;
				break;
			case (GEnum104)4:
				num = this.uint_12;
				break;
			case (GEnum104)5:
				num = this.uint_13;
				break;
			case (GEnum104)6:
				num = this.uint_14;
				break;
			case (GEnum104)7:
				num = this.uint_15;
				break;
			default:
				return (GEnum252)0;
			}
			uint num2 = 1U << (int)genum104_0;
			if ((num & num2) == 0U)
			{
				return (GEnum252)0;
			}
			return (GEnum252)1;
		}
	}

	// Token: 0x0600546A RID: 21610 RVA: 0x00210074 File Offset: 0x0020E274
	static GStruct172()
	{
		GStruct172 gstruct = default(GStruct172);
		foreach (object obj in Enum.GetValues(typeof(GEnum104)))
		{
			int int_ = (int)obj;
			gstruct.method_0(int_);
		}
		GStruct172.uint_0 = gstruct.uint_8;
		GStruct172.uint_1 = gstruct.uint_9;
		GStruct172.uint_2 = gstruct.uint_10;
		GStruct172.uint_3 = gstruct.uint_11;
		GStruct172.uint_4 = gstruct.uint_12;
		GStruct172.uint_5 = gstruct.uint_13;
		GStruct172.uint_6 = gstruct.uint_14;
		GStruct172.uint_7 = gstruct.uint_15;
	}

	// Token: 0x0600546B RID: 21611 RVA: 0x00210168 File Offset: 0x0020E368
	public void method_0(int int_0)
	{
		uint num = 1U << int_0;
		switch (int_0 >> 5)
		{
		case 0:
			this.uint_8 |= (num & GStruct172.uint_0);
			return;
		case 1:
			this.uint_9 |= (num & GStruct172.uint_1);
			return;
		case 2:
			this.uint_10 |= (num & GStruct172.uint_2);
			return;
		case 3:
			this.uint_11 |= (num & GStruct172.uint_3);
			return;
		case 4:
			this.uint_12 |= (num & GStruct172.uint_4);
			return;
		case 5:
			this.uint_13 |= (num & GStruct172.uint_5);
			return;
		case 6:
			this.uint_14 |= (num & GStruct172.uint_6);
			return;
		case 7:
			this.uint_15 |= (num & GStruct172.uint_7);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600546C RID: 21612 RVA: 0x0003A049 File Offset: 0x00038249
	public bool method_1(GEnum104 genum104_0)
	{
		return this[genum104_0] == (GEnum252)1;
	}

	// Token: 0x0600546D RID: 21613 RVA: 0x00210250 File Offset: 0x0020E450
	public GEnum104[] method_2()
	{
		int num = 0;
		GStruct172.smethod_0(this.uint_8, 0, null, ref num);
		GStruct172.smethod_0(this.uint_9, 0, null, ref num);
		GStruct172.smethod_0(this.uint_10, 0, null, ref num);
		GStruct172.smethod_0(this.uint_11, 0, null, ref num);
		GStruct172.smethod_0(this.uint_12, 0, null, ref num);
		GStruct172.smethod_0(this.uint_13, 0, null, ref num);
		GStruct172.smethod_0(this.uint_14, 0, null, ref num);
		GStruct172.smethod_0(this.uint_15, 0, null, ref num);
		GEnum104[] array = new GEnum104[num];
		if (num > 0)
		{
			int num2 = 0;
			GStruct172.smethod_0(this.uint_8, 0, array, ref num2);
			GStruct172.smethod_0(this.uint_9, 1, array, ref num2);
			GStruct172.smethod_0(this.uint_10, 2, array, ref num2);
			GStruct172.smethod_0(this.uint_11, 3, array, ref num2);
			GStruct172.smethod_0(this.uint_12, 4, array, ref num2);
			GStruct172.smethod_0(this.uint_13, 5, array, ref num2);
			GStruct172.smethod_0(this.uint_14, 6, array, ref num2);
			GStruct172.smethod_0(this.uint_15, 7, array, ref num2);
		}
		return array;
	}

	// Token: 0x0600546E RID: 21614 RVA: 0x00210360 File Offset: 0x0020E560
	private static void smethod_0(uint uint_16, int int_0, GEnum104[] genum104_0, ref int int_1)
	{
		if (uint_16 == 0U)
		{
			return;
		}
		for (int i = 0; i < 32; i++)
		{
			if (((ulong)uint_16 & 1UL << (i & 31)) != 0UL)
			{
				if (genum104_0 != null)
				{
					genum104_0[int_1] = (GEnum104)(int_0 * 32 + i);
				}
				int_1++;
			}
		}
	}

	// Token: 0x0600546F RID: 21615 RVA: 0x002103A8 File Offset: 0x0020E5A8
	public override int GetHashCode()
	{
		return this.uint_8.GetHashCode() ^ this.uint_9.GetHashCode() ^ this.uint_10.GetHashCode() ^ this.uint_11.GetHashCode() ^ this.uint_12.GetHashCode() ^ this.uint_13.GetHashCode() ^ this.uint_14.GetHashCode() ^ this.uint_15.GetHashCode();
	}

	// Token: 0x06005470 RID: 21616 RVA: 0x0003A055 File Offset: 0x00038255
	public override bool Equals(object obj)
	{
		return obj is GStruct172 && this == (GStruct172)obj;
	}

	// Token: 0x06005471 RID: 21617 RVA: 0x00210414 File Offset: 0x0020E614
	public static bool operator ==(GStruct172 gstruct172_0, GStruct172 gstruct172_1)
	{
		return gstruct172_0.uint_8 == gstruct172_1.uint_8 && gstruct172_0.uint_9 == gstruct172_1.uint_9 && gstruct172_0.uint_10 == gstruct172_1.uint_10 && gstruct172_0.uint_11 == gstruct172_1.uint_11 && gstruct172_0.uint_12 == gstruct172_1.uint_12 && gstruct172_0.uint_13 == gstruct172_1.uint_13 && gstruct172_0.uint_14 == gstruct172_1.uint_14 && gstruct172_0.uint_15 == gstruct172_1.uint_15;
	}

	// Token: 0x06005472 RID: 21618 RVA: 0x0003A072 File Offset: 0x00038272
	public static bool operator !=(GStruct172 gstruct172_0, GStruct172 gstruct172_1)
	{
		return !(gstruct172_0 == gstruct172_1);
	}

	// Token: 0x040040B7 RID: 16567
	private static uint uint_0 = uint.MaxValue;

	// Token: 0x040040B8 RID: 16568
	private static uint uint_1 = uint.MaxValue;

	// Token: 0x040040B9 RID: 16569
	private static uint uint_2 = uint.MaxValue;

	// Token: 0x040040BA RID: 16570
	private static uint uint_3 = uint.MaxValue;

	// Token: 0x040040BB RID: 16571
	private static uint uint_4 = uint.MaxValue;

	// Token: 0x040040BC RID: 16572
	private static uint uint_5 = uint.MaxValue;

	// Token: 0x040040BD RID: 16573
	private static uint uint_6 = uint.MaxValue;

	// Token: 0x040040BE RID: 16574
	private static uint uint_7 = uint.MaxValue;

	// Token: 0x040040BF RID: 16575
	private uint uint_8;

	// Token: 0x040040C0 RID: 16576
	private uint uint_9;

	// Token: 0x040040C1 RID: 16577
	private uint uint_10;

	// Token: 0x040040C2 RID: 16578
	private uint uint_11;

	// Token: 0x040040C3 RID: 16579
	private uint uint_12;

	// Token: 0x040040C4 RID: 16580
	private uint uint_13;

	// Token: 0x040040C5 RID: 16581
	private uint uint_14;

	// Token: 0x040040C6 RID: 16582
	private uint uint_15;
}
