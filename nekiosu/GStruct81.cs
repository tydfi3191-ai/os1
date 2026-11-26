using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000384 RID: 900
[ComVisible(false)]
[Serializable]
public struct GStruct81 : IEquatable<GStruct81>
{
	// Token: 0x06001B0D RID: 6925 RVA: 0x0001726A File Offset: 0x0001546A
	public GStruct81(float float_0, float float_1, float float_2, float float_3)
	{
		this.Normal.X = float_0;
		this.Normal.Y = float_1;
		this.Normal.Z = float_2;
		this.D = float_3;
	}

	// Token: 0x06001B0E RID: 6926 RVA: 0x00017298 File Offset: 0x00015498
	public GStruct81(GStruct85 gstruct85_0, float float_0)
	{
		this.Normal = gstruct85_0;
		this.D = float_0;
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x000937A8 File Offset: 0x000919A8
	public GStruct81(GStruct86 gstruct86_0)
	{
		this.Normal.X = gstruct86_0.X;
		this.Normal.Y = gstruct86_0.Y;
		this.Normal.Z = gstruct86_0.Z;
		this.D = gstruct86_0.W;
	}

	// Token: 0x06001B10 RID: 6928 RVA: 0x000937F4 File Offset: 0x000919F4
	public GStruct81(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2)
	{
		float num = gstruct85_1.X - gstruct85_0.X;
		float num2 = gstruct85_1.Y - gstruct85_0.Y;
		float num3 = gstruct85_1.Z - gstruct85_0.Z;
		float num4 = gstruct85_2.X - gstruct85_0.X;
		float num5 = gstruct85_2.Y - gstruct85_0.Y;
		float num6 = gstruct85_2.Z - gstruct85_0.Z;
		float num7 = num2 * num6 - num3 * num5;
		float num8 = num3 * num4 - num * num6;
		float num9 = num * num5 - num2 * num4;
		float num10 = num7 * num7 + num8 * num8 + num9 * num9;
		float num11 = 1f / (float)Math.Sqrt((double)num10);
		this.Normal.X = num7 * num11;
		this.Normal.Y = num8 * num11;
		this.Normal.Z = num9 * num11;
		this.D = 0f - (this.Normal.X * gstruct85_0.X + this.Normal.Y * gstruct85_0.Y + this.Normal.Z * gstruct85_0.Z);
	}

	// Token: 0x06001B11 RID: 6929 RVA: 0x00093910 File Offset: 0x00091B10
	public bool Equals(GStruct81 other)
	{
		return this.Normal.X == other.Normal.X && this.Normal.Y == other.Normal.Y && this.Normal.Z == other.Normal.Z && this.D == other.D;
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x00093978 File Offset: 0x00091B78
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct81)
		{
			result = this.Equals((GStruct81)obj);
		}
		return result;
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000172A8 File Offset: 0x000154A8
	public override int GetHashCode()
	{
		return this.Normal.GetHashCode() + this.D.GetHashCode();
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x000939A0 File Offset: 0x00091BA0
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Format(currentCulture, "{{Normal:{0} D:{1}}}", new object[]
		{
			this.Normal.ToString(),
			this.D.ToString(currentCulture)
		});
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x000939E8 File Offset: 0x00091BE8
	public void Normalize()
	{
		float num = this.Normal.X * this.Normal.X + this.Normal.Y * this.Normal.Y + this.Normal.Z * this.Normal.Z;
		if (Math.Abs(num - 1f) >= 1.1920929E-07f)
		{
			float num2 = 1f / (float)Math.Sqrt((double)num);
			this.Normal.X = this.Normal.X * num2;
			this.Normal.Y = this.Normal.Y * num2;
			this.Normal.Z = this.Normal.Z * num2;
			this.D *= num2;
		}
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x00093AA0 File Offset: 0x00091CA0
	public static GStruct81 Normalize(GStruct81 gstruct81_0)
	{
		float num = gstruct81_0.Normal.X * gstruct81_0.Normal.X + gstruct81_0.Normal.Y * gstruct81_0.Normal.Y + gstruct81_0.Normal.Z * gstruct81_0.Normal.Z;
		GStruct81 result = default(GStruct81);
		if (Math.Abs(num - 1f) < 1.1920929E-07f)
		{
			result.Normal = gstruct81_0.Normal;
			result.D = gstruct81_0.D;
			return result;
		}
		float num2 = 1f / (float)Math.Sqrt((double)num);
		result.Normal.X = gstruct81_0.Normal.X * num2;
		result.Normal.Y = gstruct81_0.Normal.Y * num2;
		result.Normal.Z = gstruct81_0.Normal.Z * num2;
		result.D = gstruct81_0.D * num2;
		return result;
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x00093B98 File Offset: 0x00091D98
	public static void Normalize(ref GStruct81 gstruct81_0, out GStruct81 gstruct81_1)
	{
		float num = gstruct81_0.Normal.X * gstruct81_0.Normal.X + gstruct81_0.Normal.Y * gstruct81_0.Normal.Y + gstruct81_0.Normal.Z * gstruct81_0.Normal.Z;
		if (Math.Abs(num - 1f) < 1.1920929E-07f)
		{
			gstruct81_1.Normal = gstruct81_0.Normal;
			gstruct81_1.D = gstruct81_0.D;
			return;
		}
		float num2 = 1f / (float)Math.Sqrt((double)num);
		gstruct81_1.Normal.X = gstruct81_0.Normal.X * num2;
		gstruct81_1.Normal.Y = gstruct81_0.Normal.Y * num2;
		gstruct81_1.Normal.Z = gstruct81_0.Normal.Z * num2;
		gstruct81_1.D = gstruct81_0.D * num2;
	}

	// Token: 0x06001B18 RID: 6936 RVA: 0x00093C80 File Offset: 0x00091E80
	public static GStruct81 Transform(GStruct81 gstruct81_0, GStruct78 gstruct78_0)
	{
		GStruct78 gstruct;
		GStruct78.Invert(ref gstruct78_0, out gstruct);
		float x = gstruct81_0.Normal.X;
		float y = gstruct81_0.Normal.Y;
		float z = gstruct81_0.Normal.Z;
		float d = gstruct81_0.D;
		GStruct81 result = default(GStruct81);
		result.Normal.X = x * gstruct.M11 + y * gstruct.M12 + z * gstruct.M13 + d * gstruct.M14;
		result.Normal.Y = x * gstruct.M21 + y * gstruct.M22 + z * gstruct.M23 + d * gstruct.M24;
		result.Normal.Z = x * gstruct.M31 + y * gstruct.M32 + z * gstruct.M33 + d * gstruct.M34;
		result.D = x * gstruct.M41 + y * gstruct.M42 + z * gstruct.M43 + d * gstruct.M44;
		return result;
	}

	// Token: 0x06001B19 RID: 6937 RVA: 0x00093D88 File Offset: 0x00091F88
	public static void Transform(ref GStruct81 gstruct81_0, ref GStruct78 gstruct78_0, out GStruct81 gstruct81_1)
	{
		GStruct78 gstruct;
		GStruct78.Invert(ref gstruct78_0, out gstruct);
		float x = gstruct81_0.Normal.X;
		float y = gstruct81_0.Normal.Y;
		float z = gstruct81_0.Normal.Z;
		float d = gstruct81_0.D;
		gstruct81_1.Normal.X = x * gstruct.M11 + y * gstruct.M12 + z * gstruct.M13 + d * gstruct.M14;
		gstruct81_1.Normal.Y = x * gstruct.M21 + y * gstruct.M22 + z * gstruct.M23 + d * gstruct.M24;
		gstruct81_1.Normal.Z = x * gstruct.M31 + y * gstruct.M32 + z * gstruct.M33 + d * gstruct.M34;
		gstruct81_1.D = x * gstruct.M41 + y * gstruct.M42 + z * gstruct.M43 + d * gstruct.M44;
	}

	// Token: 0x06001B1A RID: 6938 RVA: 0x00093E80 File Offset: 0x00092080
	public float Dot(GStruct86 gstruct86_0)
	{
		return this.Normal.X * gstruct86_0.X + this.Normal.Y * gstruct86_0.Y + this.Normal.Z * gstruct86_0.Z + this.D * gstruct86_0.W;
	}

	// Token: 0x06001B1B RID: 6939 RVA: 0x00093ED4 File Offset: 0x000920D4
	public void Dot(ref GStruct86 gstruct86_0, out float float_0)
	{
		float_0 = this.Normal.X * gstruct86_0.X + this.Normal.Y * gstruct86_0.Y + this.Normal.Z * gstruct86_0.Z + this.D * gstruct86_0.W;
	}

	// Token: 0x06001B1C RID: 6940 RVA: 0x00093F2C File Offset: 0x0009212C
	public float DotCoordinate(GStruct85 gstruct85_0)
	{
		return this.Normal.X * gstruct85_0.X + this.Normal.Y * gstruct85_0.Y + this.Normal.Z * gstruct85_0.Z + this.D;
	}

	// Token: 0x06001B1D RID: 6941 RVA: 0x00093F78 File Offset: 0x00092178
	public void DotCoordinate(ref GStruct85 gstruct85_0, out float float_0)
	{
		float_0 = this.Normal.X * gstruct85_0.X + this.Normal.Y * gstruct85_0.Y + this.Normal.Z * gstruct85_0.Z + this.D;
	}

	// Token: 0x06001B1E RID: 6942 RVA: 0x000172C7 File Offset: 0x000154C7
	public float DotNormal(GStruct85 gstruct85_0)
	{
		return this.Normal.X * gstruct85_0.X + this.Normal.Y * gstruct85_0.Y + this.Normal.Z * gstruct85_0.Z;
	}

	// Token: 0x06001B1F RID: 6943 RVA: 0x00017301 File Offset: 0x00015501
	public void DotNormal(ref GStruct85 gstruct85_0, out float float_0)
	{
		float_0 = this.Normal.X * gstruct85_0.X + this.Normal.Y * gstruct85_0.Y + this.Normal.Z * gstruct85_0.Z;
	}

	// Token: 0x06001B20 RID: 6944 RVA: 0x00093FC8 File Offset: 0x000921C8
	public GEnum62 Intersects(GStruct77 gstruct77_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = ((this.Normal.X >= 0f) ? gstruct77_0.Min.X : gstruct77_0.Max.X);
		gstruct.Y = ((this.Normal.Y >= 0f) ? gstruct77_0.Min.Y : gstruct77_0.Max.Y);
		gstruct.Z = ((this.Normal.Z >= 0f) ? gstruct77_0.Min.Z : gstruct77_0.Max.Z);
		GStruct85 gstruct2 = default(GStruct85);
		gstruct2.X = ((this.Normal.X >= 0f) ? gstruct77_0.Max.X : gstruct77_0.Min.X);
		gstruct2.Y = ((this.Normal.Y >= 0f) ? gstruct77_0.Max.Y : gstruct77_0.Min.Y);
		gstruct2.Z = ((this.Normal.Z >= 0f) ? gstruct77_0.Max.Z : gstruct77_0.Min.Z);
		if (this.Normal.X * gstruct.X + this.Normal.Y * gstruct.Y + this.Normal.Z * gstruct.Z + this.D > 0f)
		{
			return (GEnum62)0;
		}
		if (this.Normal.X * gstruct2.X + this.Normal.Y * gstruct2.Y + this.Normal.Z * gstruct2.Z + this.D < 0f)
		{
			return (GEnum62)1;
		}
		return (GEnum62)2;
	}

	// Token: 0x06001B21 RID: 6945 RVA: 0x0009419C File Offset: 0x0009239C
	public void Intersects(ref GStruct77 gstruct77_0, out GEnum62 genum62_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = ((this.Normal.X >= 0f) ? gstruct77_0.Min.X : gstruct77_0.Max.X);
		gstruct.Y = ((this.Normal.Y >= 0f) ? gstruct77_0.Min.Y : gstruct77_0.Max.Y);
		gstruct.Z = ((this.Normal.Z >= 0f) ? gstruct77_0.Min.Z : gstruct77_0.Max.Z);
		GStruct85 gstruct2 = default(GStruct85);
		gstruct2.X = ((this.Normal.X >= 0f) ? gstruct77_0.Max.X : gstruct77_0.Min.X);
		gstruct2.Y = ((this.Normal.Y >= 0f) ? gstruct77_0.Max.Y : gstruct77_0.Min.Y);
		gstruct2.Z = ((this.Normal.Z >= 0f) ? gstruct77_0.Max.Z : gstruct77_0.Min.Z);
		if (this.Normal.X * gstruct.X + this.Normal.Y * gstruct.Y + this.Normal.Z * gstruct.Z + this.D > 0f)
		{
			genum62_0 = (GEnum62)0;
			return;
		}
		if (this.Normal.X * gstruct2.X + this.Normal.Y * gstruct2.Y + this.Normal.Z * gstruct2.Z + this.D < 0f)
		{
			genum62_0 = (GEnum62)1;
			return;
		}
		genum62_0 = (GEnum62)2;
	}

	// Token: 0x06001B22 RID: 6946 RVA: 0x0001733D File Offset: 0x0001553D
	public static bool operator ==(GStruct81 gstruct81_0, GStruct81 gstruct81_1)
	{
		return gstruct81_0.Equals(gstruct81_1);
	}

	// Token: 0x06001B23 RID: 6947 RVA: 0x00094378 File Offset: 0x00092578
	public static bool operator !=(GStruct81 gstruct81_0, GStruct81 gstruct81_1)
	{
		return gstruct81_0.Normal.X != gstruct81_1.Normal.X || gstruct81_0.Normal.Y != gstruct81_1.Normal.Y || gstruct81_0.Normal.Z != gstruct81_1.Normal.Z || gstruct81_0.D != gstruct81_1.D;
	}

	// Token: 0x04000CEE RID: 3310
	public GStruct85 Normal;

	// Token: 0x04000CEF RID: 3311
	public float D;
}
