using System;
using System.Runtime.InteropServices;

// Token: 0x02000AD6 RID: 2774
[StructLayout(LayoutKind.Explicit)]
public sealed class GClass1413 : IComparable<GClass1413>
{
	// Token: 0x06004D0F RID: 19727 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass1413()
	{
	}

	// Token: 0x06004D10 RID: 19728 RVA: 0x00035BC1 File Offset: 0x00033DC1
	internal GClass1413(GEnum201 genum201_1, float float_2, float float_3, int int_5, int int_6, GEnum264 genum264_1 = (GEnum264)0)
	{
		this.genum201_0 = genum201_1;
		this.float_0 = float_2;
		this.float_1 = float_3;
		this.int_0 = int_5;
		this.int_1 = int_6;
		this.genum264_0 = genum264_1;
	}

	// Token: 0x06004D11 RID: 19729 RVA: 0x00035BF6 File Offset: 0x00033DF6
	internal GClass1413(GStruct84 gstruct84_2, GStruct84 gstruct84_3, int int_5, int int_6, GEnum264 genum264_1 = (GEnum264)0)
	{
		this.genum201_0 = GEnum201.Movement;
		this.gstruct84_0 = gstruct84_2;
		this.gstruct84_1 = gstruct84_3;
		this.genum264_0 = genum264_1;
		this.int_0 = int_5;
		this.int_1 = int_6;
	}

	// Token: 0x06004D12 RID: 19730 RVA: 0x00035C2A File Offset: 0x00033E2A
	internal GClass1413(GEnum201 genum201_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, int int_5, int int_6, GEnum264 genum264_1 = (GEnum264)0)
	{
		this.genum201_0 = genum201_1;
		this.gstruct84_0 = gstruct84_2;
		this.gstruct84_1 = gstruct84_3;
		this.int_0 = int_5;
		this.int_1 = int_6;
		this.genum264_0 = genum264_1;
	}

	// Token: 0x06004D13 RID: 19731 RVA: 0x00035C5F File Offset: 0x00033E5F
	internal GClass1413(GStruct88 gstruct88_2, GStruct88 gstruct88_3, int int_5, int int_6)
	{
		this.genum201_0 = GEnum201.Colour;
		this.gstruct88_0 = gstruct88_2;
		this.gstruct88_1 = gstruct88_3;
		this.int_0 = int_5;
		this.int_1 = int_6;
	}

	// Token: 0x06004D14 RID: 19732 RVA: 0x00035C8C File Offset: 0x00033E8C
	internal GClass1413(GStruct182 gstruct182_2, GStruct182 gstruct182_3, int int_5, int int_6, GEnum264 genum264_1 = (GEnum264)0)
	{
		this.genum201_0 = GEnum201.ClipRectangle;
		this.gstruct182_0 = gstruct182_2;
		this.gstruct182_1 = gstruct182_3;
		this.int_0 = int_5;
		this.int_1 = int_6;
		this.genum264_0 = genum264_1;
	}

	// Token: 0x06004D15 RID: 19733 RVA: 0x00035CC4 File Offset: 0x00033EC4
	internal int method_0()
	{
		return this.int_1 - this.int_0;
	}

	// Token: 0x06004D16 RID: 19734 RVA: 0x001F0AB0 File Offset: 0x001EECB0
	public int CompareTo(GClass1413 other)
	{
		int num = this.int_0.CompareTo(other.int_0);
		if (num != 0)
		{
			return num;
		}
		num = this.int_1.CompareTo(other.int_1);
		if (num != 0)
		{
			return num;
		}
		return this.genum201_0.CompareTo(other.genum201_0);
	}

	// Token: 0x06004D17 RID: 19735 RVA: 0x00035CD3 File Offset: 0x00033ED3
	internal GClass1413 Clone()
	{
		return (GClass1413)base.MemberwiseClone();
	}

	// Token: 0x06004D18 RID: 19736 RVA: 0x001F0B08 File Offset: 0x001EED08
	internal GClass1413 method_1()
	{
		GClass1413 gclass = this.Clone();
		gclass.float_0 = this.float_1;
		gclass.gstruct88_0 = this.gstruct88_1;
		gclass.gstruct84_0 = this.gstruct84_1;
		gclass.gstruct182_0 = gclass.gstruct182_1;
		gclass.float_1 = this.float_0;
		gclass.gstruct88_1 = this.gstruct88_0;
		gclass.gstruct84_1 = this.gstruct84_0;
		gclass.gstruct182_1 = this.gstruct182_0;
		GEnum264 genum = this.genum264_0;
		if (genum != (GEnum264)1)
		{
			if (genum != (GEnum264)2)
			{
				gclass.genum264_0 = (GEnum264)0;
			}
			else
			{
				gclass.genum264_0 = (GEnum264)1;
			}
		}
		else
		{
			gclass.genum264_0 = (GEnum264)2;
		}
		return gclass;
	}

	// Token: 0x06004D19 RID: 19737 RVA: 0x001F0BA8 File Offset: 0x001EEDA8
	public override string ToString()
	{
		GEnum201 genum = this.genum201_0;
		string result;
		if (genum != GEnum201.Movement)
		{
			if (genum != GEnum201.Colour)
			{
				if (genum != GEnum201.ClipRectangle)
				{
					result = string.Format("{2} {0}-{1} {3}->{4}", new object[]
					{
						this.int_0,
						this.int_1,
						this.genum201_0,
						this.float_0,
						this.float_1
					});
				}
				else
				{
					result = string.Format("{2} {0}-{1} {3}->{4}", new object[]
					{
						this.int_0,
						this.int_1,
						this.genum201_0,
						this.gstruct182_0,
						this.gstruct182_1
					});
				}
			}
			else
			{
				result = string.Format("{2} {0}-{1} {3}->{4}", new object[]
				{
					this.int_0,
					this.int_1,
					this.genum201_0,
					this.gstruct88_0,
					this.gstruct88_1
				});
			}
		}
		else
		{
			result = string.Format("{2} {0}-{1} {3}->{4}", new object[]
			{
				this.int_0,
				this.int_1,
				this.genum201_0,
				this.gstruct84_0,
				this.gstruct84_1
			});
		}
		return result;
	}

	// Token: 0x04003970 RID: 14704
	[FieldOffset(0)]
	internal float float_0;

	// Token: 0x04003971 RID: 14705
	[FieldOffset(4)]
	internal GStruct84 gstruct84_0;

	// Token: 0x04003972 RID: 14706
	[FieldOffset(12)]
	internal GStruct88 gstruct88_0;

	// Token: 0x04003973 RID: 14707
	[FieldOffset(0)]
	internal GStruct182 gstruct182_0;

	// Token: 0x04003974 RID: 14708
	[FieldOffset(16)]
	internal float float_1;

	// Token: 0x04003975 RID: 14709
	[FieldOffset(20)]
	internal GStruct84 gstruct84_1;

	// Token: 0x04003976 RID: 14710
	[FieldOffset(28)]
	internal GStruct88 gstruct88_1;

	// Token: 0x04003977 RID: 14711
	[FieldOffset(16)]
	internal GStruct182 gstruct182_1;

	// Token: 0x04003978 RID: 14712
	[FieldOffset(32)]
	internal int int_0;

	// Token: 0x04003979 RID: 14713
	[FieldOffset(36)]
	internal int int_1;

	// Token: 0x0400397A RID: 14714
	[FieldOffset(40)]
	internal int int_2;

	// Token: 0x0400397B RID: 14715
	[FieldOffset(44)]
	internal int int_3;

	// Token: 0x0400397C RID: 14716
	[FieldOffset(48)]
	internal int int_4;

	// Token: 0x0400397D RID: 14717
	[FieldOffset(52)]
	internal GEnum201 genum201_0;

	// Token: 0x0400397E RID: 14718
	[FieldOffset(56)]
	internal GEnum264 genum264_0;

	// Token: 0x0400397F RID: 14719
	[FieldOffset(60)]
	internal byte byte_0;

	// Token: 0x04003980 RID: 14720
	[FieldOffset(61)]
	internal bool bool_0;

	// Token: 0x04003981 RID: 14721
	[FieldOffset(62)]
	internal bool bool_1;
}
