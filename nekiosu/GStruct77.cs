using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000380 RID: 896
[ComVisible(false)]
[Serializable]
public struct GStruct77 : IEquatable<GStruct77>
{
	// Token: 0x06001AA5 RID: 6821 RVA: 0x00017087 File Offset: 0x00015287
	public GStruct77(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		this.Min = gstruct85_0;
		this.Max = gstruct85_1;
	}

	// Token: 0x06001AA6 RID: 6822 RVA: 0x0008D5F0 File Offset: 0x0008B7F0
	public GStruct85[] GetCorners()
	{
		return new GStruct85[]
		{
			new GStruct85(this.Min.X, this.Max.Y, this.Max.Z),
			new GStruct85(this.Max.X, this.Max.Y, this.Max.Z),
			new GStruct85(this.Max.X, this.Min.Y, this.Max.Z),
			new GStruct85(this.Min.X, this.Min.Y, this.Max.Z),
			new GStruct85(this.Min.X, this.Max.Y, this.Min.Z),
			new GStruct85(this.Max.X, this.Max.Y, this.Min.Z),
			new GStruct85(this.Max.X, this.Min.Y, this.Min.Z),
			new GStruct85(this.Min.X, this.Min.Y, this.Min.Z)
		};
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x0008D76C File Offset: 0x0008B96C
	public void GetCorners(GStruct85[] gstruct85_0)
	{
		if (gstruct85_0 == null)
		{
			throw new ArgumentNullException("#=zKAkMhT2laYCY");
		}
		if (gstruct85_0.Length < 8)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetNotEnoughCornersMessage());
		}
		gstruct85_0[0].X = this.Min.X;
		gstruct85_0[0].Y = this.Max.Y;
		gstruct85_0[0].Z = this.Max.Z;
		gstruct85_0[1].X = this.Max.X;
		gstruct85_0[1].Y = this.Max.Y;
		gstruct85_0[1].Z = this.Max.Z;
		gstruct85_0[2].X = this.Max.X;
		gstruct85_0[2].Y = this.Min.Y;
		gstruct85_0[2].Z = this.Max.Z;
		gstruct85_0[3].X = this.Min.X;
		gstruct85_0[3].Y = this.Min.Y;
		gstruct85_0[3].Z = this.Max.Z;
		gstruct85_0[4].X = this.Min.X;
		gstruct85_0[4].Y = this.Max.Y;
		gstruct85_0[4].Z = this.Min.Z;
		gstruct85_0[5].X = this.Max.X;
		gstruct85_0[5].Y = this.Max.Y;
		gstruct85_0[5].Z = this.Min.Z;
		gstruct85_0[6].X = this.Max.X;
		gstruct85_0[6].Y = this.Min.Y;
		gstruct85_0[6].Z = this.Min.Z;
		gstruct85_0[7].X = this.Min.X;
		gstruct85_0[7].Y = this.Min.Y;
		gstruct85_0[7].Z = this.Min.Z;
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x00017097 File Offset: 0x00015297
	public bool Equals(GStruct77 other)
	{
		return this.Min == other.Min && this.Max == other.Max;
	}

	// Token: 0x06001AA9 RID: 6825 RVA: 0x0008D9C0 File Offset: 0x0008BBC0
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct77)
		{
			result = this.Equals((GStruct77)obj);
		}
		return result;
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x000170BF File Offset: 0x000152BF
	public override int GetHashCode()
	{
		return this.Min.GetHashCode() + this.Max.GetHashCode();
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x000170E4 File Offset: 0x000152E4
	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{{Min:{0} Max:{1}}}", new object[]
		{
			this.Min.ToString(),
			this.Max.ToString()
		});
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x0008D9E8 File Offset: 0x0008BBE8
	public static GStruct77 CreateMerged(GStruct77 gstruct77_0, GStruct77 gstruct77_1)
	{
		GStruct77 result = default(GStruct77);
		GStruct85.Min(ref gstruct77_0.Min, ref gstruct77_1.Min, out result.Min);
		GStruct85.Max(ref gstruct77_0.Max, ref gstruct77_1.Max, out result.Max);
		return result;
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x0008DA34 File Offset: 0x0008BC34
	public static void CreateMerged(ref GStruct77 gstruct77_0, ref GStruct77 gstruct77_1, out GStruct77 gstruct77_2)
	{
		GStruct85 min;
		GStruct85.Min(ref gstruct77_0.Min, ref gstruct77_1.Min, out min);
		GStruct85 max;
		GStruct85.Max(ref gstruct77_0.Max, ref gstruct77_1.Max, out max);
		gstruct77_2.Min = min;
		gstruct77_2.Max = max;
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x0008DA78 File Offset: 0x0008BC78
	public static GStruct77 CreateFromPoints(IEnumerable<GStruct85> ienumerable_0)
	{
		if (ienumerable_0 == null)
		{
			throw new ArgumentNullException();
		}
		bool flag = false;
		GStruct85 gstruct85_ = new GStruct85(float.MaxValue);
		GStruct85 gstruct85_2 = new GStruct85(float.MinValue);
		foreach (GStruct85 gstruct in ienumerable_0)
		{
			GStruct85.Min(ref gstruct85_, ref gstruct, out gstruct85_);
			GStruct85.Max(ref gstruct85_2, ref gstruct, out gstruct85_2);
			flag = true;
		}
		if (!flag)
		{
			throw new ArgumentException(GClass390.GetBoundingBoxZeroPointsMessage());
		}
		return new GStruct77(gstruct85_, gstruct85_2);
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x0008DB0C File Offset: 0x0008BD0C
	public bool Intersects(GStruct77 gstruct77_0)
	{
		return this.Max.X >= gstruct77_0.Min.X && this.Min.X <= gstruct77_0.Max.X && this.Max.Y >= gstruct77_0.Min.Y && this.Min.Y <= gstruct77_0.Max.Y && this.Max.Z >= gstruct77_0.Min.Z && this.Min.Z <= gstruct77_0.Max.Z;
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x0008DBB0 File Offset: 0x0008BDB0
	public void Intersects(ref GStruct77 gstruct77_0, out bool bool_0)
	{
		bool_0 = false;
		if (this.Max.X >= gstruct77_0.Min.X && this.Min.X <= gstruct77_0.Max.X && this.Max.Y >= gstruct77_0.Min.Y && this.Min.Y <= gstruct77_0.Max.Y && this.Max.Z >= gstruct77_0.Min.Z && this.Min.Z <= gstruct77_0.Max.Z)
		{
			bool_0 = true;
		}
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x0008DC54 File Offset: 0x0008BE54
	public GEnum62 Intersects(GStruct81 gstruct81_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = ((gstruct81_0.Normal.X >= 0f) ? this.Min.X : this.Max.X);
		gstruct.Y = ((gstruct81_0.Normal.Y >= 0f) ? this.Min.Y : this.Max.Y);
		gstruct.Z = ((gstruct81_0.Normal.Z >= 0f) ? this.Min.Z : this.Max.Z);
		GStruct85 gstruct2 = default(GStruct85);
		gstruct2.X = ((gstruct81_0.Normal.X >= 0f) ? this.Max.X : this.Min.X);
		gstruct2.Y = ((gstruct81_0.Normal.Y >= 0f) ? this.Max.Y : this.Min.Y);
		gstruct2.Z = ((gstruct81_0.Normal.Z >= 0f) ? this.Max.Z : this.Min.Z);
		if (gstruct81_0.Normal.X * gstruct.X + gstruct81_0.Normal.Y * gstruct.Y + gstruct81_0.Normal.Z * gstruct.Z + gstruct81_0.D > 0f)
		{
			return (GEnum62)0;
		}
		if (gstruct81_0.Normal.X * gstruct2.X + gstruct81_0.Normal.Y * gstruct2.Y + gstruct81_0.Normal.Z * gstruct2.Z + gstruct81_0.D < 0f)
		{
			return (GEnum62)1;
		}
		return (GEnum62)2;
	}

	// Token: 0x06001AB2 RID: 6834 RVA: 0x0008DE28 File Offset: 0x0008C028
	public void Intersects(ref GStruct81 gstruct81_0, out GEnum62 genum62_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = ((gstruct81_0.Normal.X >= 0f) ? this.Min.X : this.Max.X);
		gstruct.Y = ((gstruct81_0.Normal.Y >= 0f) ? this.Min.Y : this.Max.Y);
		gstruct.Z = ((gstruct81_0.Normal.Z >= 0f) ? this.Min.Z : this.Max.Z);
		GStruct85 gstruct2 = default(GStruct85);
		gstruct2.X = ((gstruct81_0.Normal.X >= 0f) ? this.Max.X : this.Min.X);
		gstruct2.Y = ((gstruct81_0.Normal.Y >= 0f) ? this.Max.Y : this.Min.Y);
		gstruct2.Z = ((gstruct81_0.Normal.Z >= 0f) ? this.Max.Z : this.Min.Z);
		if (gstruct81_0.Normal.X * gstruct.X + gstruct81_0.Normal.Y * gstruct.Y + gstruct81_0.Normal.Z * gstruct.Z + gstruct81_0.D > 0f)
		{
			genum62_0 = (GEnum62)0;
			return;
		}
		if (gstruct81_0.Normal.X * gstruct2.X + gstruct81_0.Normal.Y * gstruct2.Y + gstruct81_0.Normal.Z * gstruct2.Z + gstruct81_0.D < 0f)
		{
			genum62_0 = (GEnum62)1;
			return;
		}
		genum62_0 = (GEnum62)2;
	}

	// Token: 0x04000CD5 RID: 3285
	public GStruct85 Min;

	// Token: 0x04000CD6 RID: 3286
	public GStruct85 Max;
}
