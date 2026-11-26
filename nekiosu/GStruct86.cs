using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000389 RID: 905
[ComVisible(false)]
[Serializable]
public struct GStruct86 : IEquatable<GStruct86>
{
	// Token: 0x06001BDA RID: 7130 RVA: 0x00017AD6 File Offset: 0x00015CD6
	public GStruct86(float float_0, float float_1, float float_2, float float_3)
	{
		this.X = float_0;
		this.Y = float_1;
		this.Z = float_2;
		this.W = float_3;
	}

	// Token: 0x06001BDB RID: 7131 RVA: 0x00017AF5 File Offset: 0x00015CF5
	public GStruct86(GStruct84 gstruct84_0, float float_0, float float_1)
	{
		this.X = gstruct84_0.X;
		this.Y = gstruct84_0.Y;
		this.Z = float_0;
		this.W = float_1;
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x00017B1D File Offset: 0x00015D1D
	public GStruct86(GStruct85 gstruct85_0, float float_0)
	{
		this.X = gstruct85_0.X;
		this.Y = gstruct85_0.Y;
		this.Z = gstruct85_0.Z;
		this.W = float_0;
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x00017B4A File Offset: 0x00015D4A
	public GStruct86(float float_0)
	{
		this.W = float_0;
		this.Z = float_0;
		this.Y = float_0;
		this.X = float_0;
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x00017B68 File Offset: 0x00015D68
	public static GStruct86 GetZero()
	{
		return GStruct86.Zero;
	}

	// Token: 0x06001BDF RID: 7135 RVA: 0x00017B6F File Offset: 0x00015D6F
	public static GStruct86 GetOne()
	{
		return GStruct86.One;
	}

	// Token: 0x06001BE0 RID: 7136 RVA: 0x00017B76 File Offset: 0x00015D76
	public static GStruct86 GetUnitX()
	{
		return GStruct86.UnitX;
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x00017B7D File Offset: 0x00015D7D
	public static GStruct86 GetUnitY()
	{
		return GStruct86.UnitY;
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x00017B84 File Offset: 0x00015D84
	public static GStruct86 GetUnitZ()
	{
		return GStruct86.UnitZ;
	}

	// Token: 0x06001BE3 RID: 7139 RVA: 0x00017B8B File Offset: 0x00015D8B
	public static GStruct86 GetUnitW()
	{
		return GStruct86.UnitW;
	}

	// Token: 0x06001BE4 RID: 7140 RVA: 0x00097418 File Offset: 0x00095618
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Format(currentCulture, "{{X:{0} Y:{1} Z:{2} W:{3}}}", new object[]
		{
			this.X.ToString(currentCulture),
			this.Y.ToString(currentCulture),
			this.Z.ToString(currentCulture),
			this.W.ToString(currentCulture)
		});
	}

	// Token: 0x06001BE5 RID: 7141 RVA: 0x00017B92 File Offset: 0x00015D92
	public bool Equals(GStruct86 other)
	{
		return this.X == other.X && this.Y == other.Y && this.Z == other.Z && this.W == other.W;
	}

	// Token: 0x06001BE6 RID: 7142 RVA: 0x00097478 File Offset: 0x00095678
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct86)
		{
			result = this.Equals((GStruct86)obj);
		}
		return result;
	}

	// Token: 0x06001BE7 RID: 7143 RVA: 0x00017BCE File Offset: 0x00015DCE
	public override int GetHashCode()
	{
		return this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode() + this.W.GetHashCode();
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x00017BFF File Offset: 0x00015DFF
	public float Length()
	{
		return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W));
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x00017C3F File Offset: 0x00015E3F
	public float LengthSquared()
	{
		return this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x000974A0 File Offset: 0x000956A0
	public static float Distance(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		float num = gstruct86_0.X - gstruct86_1.X;
		float num2 = gstruct86_0.Y - gstruct86_1.Y;
		float num3 = gstruct86_0.Z - gstruct86_1.Z;
		float num4 = gstruct86_0.W - gstruct86_1.W;
		return (float)Math.Sqrt((double)(num * num + num2 * num2 + num3 * num3 + num4 * num4));
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x000974FC File Offset: 0x000956FC
	public static void Distance(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out float float_0)
	{
		float num = gstruct86_0.X - gstruct86_1.X;
		float num2 = gstruct86_0.Y - gstruct86_1.Y;
		float num3 = gstruct86_0.Z - gstruct86_1.Z;
		float num4 = gstruct86_0.W - gstruct86_1.W;
		float num5 = num * num + num2 * num2 + num3 * num3 + num4 * num4;
		float_0 = (float)Math.Sqrt((double)num5);
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x0009755C File Offset: 0x0009575C
	public static float DistanceSquared(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		float num = gstruct86_0.X - gstruct86_1.X;
		float num2 = gstruct86_0.Y - gstruct86_1.Y;
		float num3 = gstruct86_0.Z - gstruct86_1.Z;
		float num4 = gstruct86_0.W - gstruct86_1.W;
		return num * num + num2 * num2 + num3 * num3 + num4 * num4;
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000975B0 File Offset: 0x000957B0
	public static void DistanceSquared(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out float float_0)
	{
		float num = gstruct86_0.X - gstruct86_1.X;
		float num2 = gstruct86_0.Y - gstruct86_1.Y;
		float num3 = gstruct86_0.Z - gstruct86_1.Z;
		float num4 = gstruct86_0.W - gstruct86_1.W;
		float_0 = num * num + num2 * num2 + num3 * num3 + num4 * num4;
	}

	// Token: 0x06001BEE RID: 7150 RVA: 0x00017C78 File Offset: 0x00015E78
	public static float Dot(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return gstruct86_0.X * gstruct86_1.X + gstruct86_0.Y * gstruct86_1.Y + gstruct86_0.Z * gstruct86_1.Z + gstruct86_0.W * gstruct86_1.W;
	}

	// Token: 0x06001BEF RID: 7151 RVA: 0x00017CB1 File Offset: 0x00015EB1
	public static void Dot(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out float float_0)
	{
		float_0 = gstruct86_0.X * gstruct86_1.X + gstruct86_0.Y * gstruct86_1.Y + gstruct86_0.Z * gstruct86_1.Z + gstruct86_0.W * gstruct86_1.W;
	}

	// Token: 0x06001BF0 RID: 7152 RVA: 0x00097608 File Offset: 0x00095808
	public void Normalize()
	{
		float num = this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		this.X *= num2;
		this.Y *= num2;
		this.Z *= num2;
		this.W *= num2;
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x00097694 File Offset: 0x00095894
	public static GStruct86 Normalize(GStruct86 gstruct86_0)
	{
		float num = gstruct86_0.X * gstruct86_0.X + gstruct86_0.Y * gstruct86_0.Y + gstruct86_0.Z * gstruct86_0.Z + gstruct86_0.W * gstruct86_0.W;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		return new GStruct86
		{
			X = gstruct86_0.X * num2,
			Y = gstruct86_0.Y * num2,
			Z = gstruct86_0.Z * num2,
			W = gstruct86_0.W * num2
		};
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x00097730 File Offset: 0x00095930
	public static void Normalize(ref GStruct86 gstruct86_0, out GStruct86 gstruct86_1)
	{
		float num = gstruct86_0.X * gstruct86_0.X + gstruct86_0.Y * gstruct86_0.Y + gstruct86_0.Z * gstruct86_0.Z + gstruct86_0.W * gstruct86_0.W;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		gstruct86_1.X = gstruct86_0.X * num2;
		gstruct86_1.Y = gstruct86_0.Y * num2;
		gstruct86_1.Z = gstruct86_0.Z * num2;
		gstruct86_1.W = gstruct86_0.W * num2;
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x000977BC File Offset: 0x000959BC
	public static GStruct86 Min(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = ((gstruct86_0.X < gstruct86_1.X) ? gstruct86_0.X : gstruct86_1.X),
			Y = ((gstruct86_0.Y < gstruct86_1.Y) ? gstruct86_0.Y : gstruct86_1.Y),
			Z = ((gstruct86_0.Z < gstruct86_1.Z) ? gstruct86_0.Z : gstruct86_1.Z),
			W = ((gstruct86_0.W < gstruct86_1.W) ? gstruct86_0.W : gstruct86_1.W)
		};
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x00097860 File Offset: 0x00095A60
	public static void Min(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = ((gstruct86_0.X < gstruct86_1.X) ? gstruct86_0.X : gstruct86_1.X);
		gstruct86_2.Y = ((gstruct86_0.Y < gstruct86_1.Y) ? gstruct86_0.Y : gstruct86_1.Y);
		gstruct86_2.Z = ((gstruct86_0.Z < gstruct86_1.Z) ? gstruct86_0.Z : gstruct86_1.Z);
		gstruct86_2.W = ((gstruct86_0.W < gstruct86_1.W) ? gstruct86_0.W : gstruct86_1.W);
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x000978F8 File Offset: 0x00095AF8
	public static GStruct86 Max(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = ((gstruct86_0.X > gstruct86_1.X) ? gstruct86_0.X : gstruct86_1.X),
			Y = ((gstruct86_0.Y > gstruct86_1.Y) ? gstruct86_0.Y : gstruct86_1.Y),
			Z = ((gstruct86_0.Z > gstruct86_1.Z) ? gstruct86_0.Z : gstruct86_1.Z),
			W = ((gstruct86_0.W > gstruct86_1.W) ? gstruct86_0.W : gstruct86_1.W)
		};
	}

	// Token: 0x06001BF6 RID: 7158 RVA: 0x0009799C File Offset: 0x00095B9C
	public static void Max(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = ((gstruct86_0.X > gstruct86_1.X) ? gstruct86_0.X : gstruct86_1.X);
		gstruct86_2.Y = ((gstruct86_0.Y > gstruct86_1.Y) ? gstruct86_0.Y : gstruct86_1.Y);
		gstruct86_2.Z = ((gstruct86_0.Z > gstruct86_1.Z) ? gstruct86_0.Z : gstruct86_1.Z);
		gstruct86_2.W = ((gstruct86_0.W > gstruct86_1.W) ? gstruct86_0.W : gstruct86_1.W);
	}

	// Token: 0x06001BF7 RID: 7159 RVA: 0x00097A34 File Offset: 0x00095C34
	public static GStruct86 Clamp(GStruct86 gstruct86_0, GStruct86 gstruct86_1, GStruct86 gstruct86_2)
	{
		float num = gstruct86_0.X;
		num = ((num > gstruct86_2.X) ? gstruct86_2.X : num);
		num = ((num < gstruct86_1.X) ? gstruct86_1.X : num);
		float num2 = gstruct86_0.Y;
		num2 = ((num2 > gstruct86_2.Y) ? gstruct86_2.Y : num2);
		num2 = ((num2 < gstruct86_1.Y) ? gstruct86_1.Y : num2);
		float num3 = gstruct86_0.Z;
		num3 = ((num3 > gstruct86_2.Z) ? gstruct86_2.Z : num3);
		num3 = ((num3 < gstruct86_1.Z) ? gstruct86_1.Z : num3);
		float num4 = gstruct86_0.W;
		num4 = ((num4 > gstruct86_2.W) ? gstruct86_2.W : num4);
		num4 = ((num4 < gstruct86_1.W) ? gstruct86_1.W : num4);
		return new GStruct86
		{
			X = num,
			Y = num2,
			Z = num3,
			W = num4
		};
	}

	// Token: 0x06001BF8 RID: 7160 RVA: 0x00097B20 File Offset: 0x00095D20
	public static void Clamp(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, ref GStruct86 gstruct86_2, out GStruct86 gstruct86_3)
	{
		float num = gstruct86_0.X;
		num = ((num > gstruct86_2.X) ? gstruct86_2.X : num);
		num = ((num < gstruct86_1.X) ? gstruct86_1.X : num);
		float num2 = gstruct86_0.Y;
		num2 = ((num2 > gstruct86_2.Y) ? gstruct86_2.Y : num2);
		num2 = ((num2 < gstruct86_1.Y) ? gstruct86_1.Y : num2);
		float num3 = gstruct86_0.Z;
		num3 = ((num3 > gstruct86_2.Z) ? gstruct86_2.Z : num3);
		num3 = ((num3 < gstruct86_1.Z) ? gstruct86_1.Z : num3);
		float num4 = gstruct86_0.W;
		num4 = ((num4 > gstruct86_2.W) ? gstruct86_2.W : num4);
		num4 = ((num4 < gstruct86_1.W) ? gstruct86_1.W : num4);
		gstruct86_3.X = num;
		gstruct86_3.Y = num2;
		gstruct86_3.Z = num3;
		gstruct86_3.W = num4;
	}

	// Token: 0x06001BF9 RID: 7161 RVA: 0x00097C00 File Offset: 0x00095E00
	public static GStruct86 Lerp(GStruct86 gstruct86_0, GStruct86 gstruct86_1, float float_0)
	{
		return new GStruct86
		{
			X = gstruct86_0.X + (gstruct86_1.X - gstruct86_0.X) * float_0,
			Y = gstruct86_0.Y + (gstruct86_1.Y - gstruct86_0.Y) * float_0,
			Z = gstruct86_0.Z + (gstruct86_1.Z - gstruct86_0.Z) * float_0,
			W = gstruct86_0.W + (gstruct86_1.W - gstruct86_0.W) * float_0
		};
	}

	// Token: 0x06001BFA RID: 7162 RVA: 0x00097C8C File Offset: 0x00095E8C
	public static void Lerp(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, float float_0, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = gstruct86_0.X + (gstruct86_1.X - gstruct86_0.X) * float_0;
		gstruct86_2.Y = gstruct86_0.Y + (gstruct86_1.Y - gstruct86_0.Y) * float_0;
		gstruct86_2.Z = gstruct86_0.Z + (gstruct86_1.Z - gstruct86_0.Z) * float_0;
		gstruct86_2.W = gstruct86_0.W + (gstruct86_1.W - gstruct86_0.W) * float_0;
	}

	// Token: 0x06001BFB RID: 7163 RVA: 0x00097D0C File Offset: 0x00095F0C
	public static GStruct86 Barycentric(GStruct86 gstruct86_0, GStruct86 gstruct86_1, GStruct86 gstruct86_2, float float_0, float float_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X + float_0 * (gstruct86_1.X - gstruct86_0.X) + float_1 * (gstruct86_2.X - gstruct86_0.X),
			Y = gstruct86_0.Y + float_0 * (gstruct86_1.Y - gstruct86_0.Y) + float_1 * (gstruct86_2.Y - gstruct86_0.Y),
			Z = gstruct86_0.Z + float_0 * (gstruct86_1.Z - gstruct86_0.Z) + float_1 * (gstruct86_2.Z - gstruct86_0.Z),
			W = gstruct86_0.W + float_0 * (gstruct86_1.W - gstruct86_0.W) + float_1 * (gstruct86_2.W - gstruct86_0.W)
		};
	}

	// Token: 0x06001BFC RID: 7164 RVA: 0x00097DDC File Offset: 0x00095FDC
	public static void Barycentric(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, ref GStruct86 gstruct86_2, float float_0, float float_1, out GStruct86 gstruct86_3)
	{
		gstruct86_3.X = gstruct86_0.X + float_0 * (gstruct86_1.X - gstruct86_0.X) + float_1 * (gstruct86_2.X - gstruct86_0.X);
		gstruct86_3.Y = gstruct86_0.Y + float_0 * (gstruct86_1.Y - gstruct86_0.Y) + float_1 * (gstruct86_2.Y - gstruct86_0.Y);
		gstruct86_3.Z = gstruct86_0.Z + float_0 * (gstruct86_1.Z - gstruct86_0.Z) + float_1 * (gstruct86_2.Z - gstruct86_0.Z);
		gstruct86_3.W = gstruct86_0.W + float_0 * (gstruct86_1.W - gstruct86_0.W) + float_1 * (gstruct86_2.W - gstruct86_0.W);
	}

	// Token: 0x06001BFD RID: 7165 RVA: 0x00097EA4 File Offset: 0x000960A4
	public static GStruct86 SmoothStep(GStruct86 gstruct86_0, GStruct86 gstruct86_1, float float_0)
	{
		float_0 = ((float_0 > 1f) ? 1f : ((float_0 < 0f) ? 0f : float_0));
		float_0 = float_0 * float_0 * (3f - 2f * float_0);
		return new GStruct86
		{
			X = gstruct86_0.X + (gstruct86_1.X - gstruct86_0.X) * float_0,
			Y = gstruct86_0.Y + (gstruct86_1.Y - gstruct86_0.Y) * float_0,
			Z = gstruct86_0.Z + (gstruct86_1.Z - gstruct86_0.Z) * float_0,
			W = gstruct86_0.W + (gstruct86_1.W - gstruct86_0.W) * float_0
		};
	}

	// Token: 0x06001BFE RID: 7166 RVA: 0x00097F64 File Offset: 0x00096164
	public static void SmoothStep(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, float float_0, out GStruct86 gstruct86_2)
	{
		float_0 = ((float_0 > 1f) ? 1f : ((float_0 < 0f) ? 0f : float_0));
		float_0 = float_0 * float_0 * (3f - 2f * float_0);
		gstruct86_2.X = gstruct86_0.X + (gstruct86_1.X - gstruct86_0.X) * float_0;
		gstruct86_2.Y = gstruct86_0.Y + (gstruct86_1.Y - gstruct86_0.Y) * float_0;
		gstruct86_2.Z = gstruct86_0.Z + (gstruct86_1.Z - gstruct86_0.Z) * float_0;
		gstruct86_2.W = gstruct86_0.W + (gstruct86_1.W - gstruct86_0.W) * float_0;
	}

	// Token: 0x06001BFF RID: 7167 RVA: 0x00098018 File Offset: 0x00096218
	public static GStruct86 CatmullRom(GStruct86 gstruct86_0, GStruct86 gstruct86_1, GStruct86 gstruct86_2, GStruct86 gstruct86_3, float float_0)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		return new GStruct86
		{
			X = 0.5f * (2f * gstruct86_1.X + (0f - gstruct86_0.X + gstruct86_2.X) * float_0 + (2f * gstruct86_0.X - 5f * gstruct86_1.X + 4f * gstruct86_2.X - gstruct86_3.X) * num + (0f - gstruct86_0.X + 3f * gstruct86_1.X - 3f * gstruct86_2.X + gstruct86_3.X) * num2),
			Y = 0.5f * (2f * gstruct86_1.Y + (0f - gstruct86_0.Y + gstruct86_2.Y) * float_0 + (2f * gstruct86_0.Y - 5f * gstruct86_1.Y + 4f * gstruct86_2.Y - gstruct86_3.Y) * num + (0f - gstruct86_0.Y + 3f * gstruct86_1.Y - 3f * gstruct86_2.Y + gstruct86_3.Y) * num2),
			Z = 0.5f * (2f * gstruct86_1.Z + (0f - gstruct86_0.Z + gstruct86_2.Z) * float_0 + (2f * gstruct86_0.Z - 5f * gstruct86_1.Z + 4f * gstruct86_2.Z - gstruct86_3.Z) * num + (0f - gstruct86_0.Z + 3f * gstruct86_1.Z - 3f * gstruct86_2.Z + gstruct86_3.Z) * num2),
			W = 0.5f * (2f * gstruct86_1.W + (0f - gstruct86_0.W + gstruct86_2.W) * float_0 + (2f * gstruct86_0.W - 5f * gstruct86_1.W + 4f * gstruct86_2.W - gstruct86_3.W) * num + (0f - gstruct86_0.W + 3f * gstruct86_1.W - 3f * gstruct86_2.W + gstruct86_3.W) * num2)
		};
	}

	// Token: 0x06001C00 RID: 7168 RVA: 0x0009827C File Offset: 0x0009647C
	public static void CatmullRom(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, ref GStruct86 gstruct86_2, ref GStruct86 gstruct86_3, float float_0, out GStruct86 gstruct86_4)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		gstruct86_4.X = 0.5f * (2f * gstruct86_1.X + (0f - gstruct86_0.X + gstruct86_2.X) * float_0 + (2f * gstruct86_0.X - 5f * gstruct86_1.X + 4f * gstruct86_2.X - gstruct86_3.X) * num + (0f - gstruct86_0.X + 3f * gstruct86_1.X - 3f * gstruct86_2.X + gstruct86_3.X) * num2);
		gstruct86_4.Y = 0.5f * (2f * gstruct86_1.Y + (0f - gstruct86_0.Y + gstruct86_2.Y) * float_0 + (2f * gstruct86_0.Y - 5f * gstruct86_1.Y + 4f * gstruct86_2.Y - gstruct86_3.Y) * num + (0f - gstruct86_0.Y + 3f * gstruct86_1.Y - 3f * gstruct86_2.Y + gstruct86_3.Y) * num2);
		gstruct86_4.Z = 0.5f * (2f * gstruct86_1.Z + (0f - gstruct86_0.Z + gstruct86_2.Z) * float_0 + (2f * gstruct86_0.Z - 5f * gstruct86_1.Z + 4f * gstruct86_2.Z - gstruct86_3.Z) * num + (0f - gstruct86_0.Z + 3f * gstruct86_1.Z - 3f * gstruct86_2.Z + gstruct86_3.Z) * num2);
		gstruct86_4.W = 0.5f * (2f * gstruct86_1.W + (0f - gstruct86_0.W + gstruct86_2.W) * float_0 + (2f * gstruct86_0.W - 5f * gstruct86_1.W + 4f * gstruct86_2.W - gstruct86_3.W) * num + (0f - gstruct86_0.W + 3f * gstruct86_1.W - 3f * gstruct86_2.W + gstruct86_3.W) * num2);
	}

	// Token: 0x06001C01 RID: 7169 RVA: 0x000984D4 File Offset: 0x000966D4
	public static GStruct86 Hermite(GStruct86 gstruct86_0, GStruct86 gstruct86_1, GStruct86 gstruct86_2, GStruct86 gstruct86_3, float float_0)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + float_0;
		float num6 = num2 - num;
		return new GStruct86
		{
			X = gstruct86_0.X * num3 + gstruct86_2.X * num4 + gstruct86_1.X * num5 + gstruct86_3.X * num6,
			Y = gstruct86_0.Y * num3 + gstruct86_2.Y * num4 + gstruct86_1.Y * num5 + gstruct86_3.Y * num6,
			Z = gstruct86_0.Z * num3 + gstruct86_2.Z * num4 + gstruct86_1.Z * num5 + gstruct86_3.Z * num6,
			W = gstruct86_0.W * num3 + gstruct86_2.W * num4 + gstruct86_1.W * num5 + gstruct86_3.W * num6
		};
	}

	// Token: 0x06001C02 RID: 7170 RVA: 0x000985E0 File Offset: 0x000967E0
	public static void Hermite(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, ref GStruct86 gstruct86_2, ref GStruct86 gstruct86_3, float float_0, out GStruct86 gstruct86_4)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + float_0;
		float num6 = num2 - num;
		gstruct86_4.X = gstruct86_0.X * num3 + gstruct86_2.X * num4 + gstruct86_1.X * num5 + gstruct86_3.X * num6;
		gstruct86_4.Y = gstruct86_0.Y * num3 + gstruct86_2.Y * num4 + gstruct86_1.Y * num5 + gstruct86_3.Y * num6;
		gstruct86_4.Z = gstruct86_0.Z * num3 + gstruct86_2.Z * num4 + gstruct86_1.Z * num5 + gstruct86_3.Z * num6;
		gstruct86_4.W = gstruct86_0.W * num3 + gstruct86_2.W * num4 + gstruct86_1.W * num5 + gstruct86_3.W * num6;
	}

	// Token: 0x06001C03 RID: 7171 RVA: 0x000986E4 File Offset: 0x000968E4
	public static GStruct86 Transform(GStruct84 gstruct84_0, GStruct78 gstruct78_0)
	{
		float x = gstruct84_0.X * gstruct78_0.M11 + gstruct84_0.Y * gstruct78_0.M21 + gstruct78_0.M41;
		float y = gstruct84_0.X * gstruct78_0.M12 + gstruct84_0.Y * gstruct78_0.M22 + gstruct78_0.M42;
		float z = gstruct84_0.X * gstruct78_0.M13 + gstruct84_0.Y * gstruct78_0.M23 + gstruct78_0.M43;
		float w = gstruct84_0.X * gstruct78_0.M14 + gstruct84_0.Y * gstruct78_0.M24 + gstruct78_0.M44;
		return new GStruct86
		{
			X = x,
			Y = y,
			Z = z,
			W = w
		};
	}

	// Token: 0x06001C04 RID: 7172 RVA: 0x000987A8 File Offset: 0x000969A8
	public static void Transform(ref GStruct84 gstruct84_0, ref GStruct78 gstruct78_0, out GStruct86 gstruct86_0)
	{
		float x = gstruct84_0.X * gstruct78_0.M11 + gstruct84_0.Y * gstruct78_0.M21 + gstruct78_0.M41;
		float y = gstruct84_0.X * gstruct78_0.M12 + gstruct84_0.Y * gstruct78_0.M22 + gstruct78_0.M42;
		float z = gstruct84_0.X * gstruct78_0.M13 + gstruct84_0.Y * gstruct78_0.M23 + gstruct78_0.M43;
		float w = gstruct84_0.X * gstruct78_0.M14 + gstruct84_0.Y * gstruct78_0.M24 + gstruct78_0.M44;
		gstruct86_0.X = x;
		gstruct86_0.Y = y;
		gstruct86_0.Z = z;
		gstruct86_0.W = w;
	}

	// Token: 0x06001C05 RID: 7173 RVA: 0x00098860 File Offset: 0x00096A60
	public static GStruct86 Transform(GStruct85 gstruct85_0, GStruct78 gstruct78_0)
	{
		float x = gstruct85_0.X * gstruct78_0.M11 + gstruct85_0.Y * gstruct78_0.M21 + gstruct85_0.Z * gstruct78_0.M31 + gstruct78_0.M41;
		float y = gstruct85_0.X * gstruct78_0.M12 + gstruct85_0.Y * gstruct78_0.M22 + gstruct85_0.Z * gstruct78_0.M32 + gstruct78_0.M42;
		float z = gstruct85_0.X * gstruct78_0.M13 + gstruct85_0.Y * gstruct78_0.M23 + gstruct85_0.Z * gstruct78_0.M33 + gstruct78_0.M43;
		float w = gstruct85_0.X * gstruct78_0.M14 + gstruct85_0.Y * gstruct78_0.M24 + gstruct85_0.Z * gstruct78_0.M34 + gstruct78_0.M44;
		return new GStruct86
		{
			X = x,
			Y = y,
			Z = z,
			W = w
		};
	}

	// Token: 0x06001C06 RID: 7174 RVA: 0x0009895C File Offset: 0x00096B5C
	public static void Transform(ref GStruct85 gstruct85_0, ref GStruct78 gstruct78_0, out GStruct86 gstruct86_0)
	{
		float x = gstruct85_0.X * gstruct78_0.M11 + gstruct85_0.Y * gstruct78_0.M21 + gstruct85_0.Z * gstruct78_0.M31 + gstruct78_0.M41;
		float y = gstruct85_0.X * gstruct78_0.M12 + gstruct85_0.Y * gstruct78_0.M22 + gstruct85_0.Z * gstruct78_0.M32 + gstruct78_0.M42;
		float z = gstruct85_0.X * gstruct78_0.M13 + gstruct85_0.Y * gstruct78_0.M23 + gstruct85_0.Z * gstruct78_0.M33 + gstruct78_0.M43;
		float w = gstruct85_0.X * gstruct78_0.M14 + gstruct85_0.Y * gstruct78_0.M24 + gstruct85_0.Z * gstruct78_0.M34 + gstruct78_0.M44;
		gstruct86_0.X = x;
		gstruct86_0.Y = y;
		gstruct86_0.Z = z;
		gstruct86_0.W = w;
	}

	// Token: 0x06001C07 RID: 7175 RVA: 0x00098A4C File Offset: 0x00096C4C
	public static GStruct86 Transform(GStruct86 gstruct86_0, GStruct78 gstruct78_0)
	{
		float x = gstruct86_0.X * gstruct78_0.M11 + gstruct86_0.Y * gstruct78_0.M21 + gstruct86_0.Z * gstruct78_0.M31 + gstruct86_0.W * gstruct78_0.M41;
		float y = gstruct86_0.X * gstruct78_0.M12 + gstruct86_0.Y * gstruct78_0.M22 + gstruct86_0.Z * gstruct78_0.M32 + gstruct86_0.W * gstruct78_0.M42;
		float z = gstruct86_0.X * gstruct78_0.M13 + gstruct86_0.Y * gstruct78_0.M23 + gstruct86_0.Z * gstruct78_0.M33 + gstruct86_0.W * gstruct78_0.M43;
		float w = gstruct86_0.X * gstruct78_0.M14 + gstruct86_0.Y * gstruct78_0.M24 + gstruct86_0.Z * gstruct78_0.M34 + gstruct86_0.W * gstruct78_0.M44;
		return new GStruct86
		{
			X = x,
			Y = y,
			Z = z,
			W = w
		};
	}

	// Token: 0x06001C08 RID: 7176 RVA: 0x00098B64 File Offset: 0x00096D64
	public static void Transform(ref GStruct86 gstruct86_0, ref GStruct78 gstruct78_0, out GStruct86 gstruct86_1)
	{
		float x = gstruct86_0.X * gstruct78_0.M11 + gstruct86_0.Y * gstruct78_0.M21 + gstruct86_0.Z * gstruct78_0.M31 + gstruct86_0.W * gstruct78_0.M41;
		float y = gstruct86_0.X * gstruct78_0.M12 + gstruct86_0.Y * gstruct78_0.M22 + gstruct86_0.Z * gstruct78_0.M32 + gstruct86_0.W * gstruct78_0.M42;
		float z = gstruct86_0.X * gstruct78_0.M13 + gstruct86_0.Y * gstruct78_0.M23 + gstruct86_0.Z * gstruct78_0.M33 + gstruct86_0.W * gstruct78_0.M43;
		float w = gstruct86_0.X * gstruct78_0.M14 + gstruct86_0.Y * gstruct78_0.M24 + gstruct86_0.Z * gstruct78_0.M34 + gstruct86_0.W * gstruct78_0.M44;
		gstruct86_1.X = x;
		gstruct86_1.Y = y;
		gstruct86_1.Z = z;
		gstruct86_1.W = w;
	}

	// Token: 0x06001C09 RID: 7177 RVA: 0x00098C70 File Offset: 0x00096E70
	public static void Transform(GStruct86[] gstruct86_0, ref GStruct78 gstruct78_0, GStruct86[] gstruct86_1)
	{
		if (gstruct86_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct86_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if (gstruct86_1.Length < gstruct86_0.Length)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		for (int i = 0; i < gstruct86_0.Length; i++)
		{
			float x = gstruct86_0[i].X;
			float y = gstruct86_0[i].Y;
			float z = gstruct86_0[i].Z;
			float w = gstruct86_0[i].W;
			gstruct86_1[i].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + z * gstruct78_0.M31 + w * gstruct78_0.M41;
			gstruct86_1[i].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + z * gstruct78_0.M32 + w * gstruct78_0.M42;
			gstruct86_1[i].Z = x * gstruct78_0.M13 + y * gstruct78_0.M23 + z * gstruct78_0.M33 + w * gstruct78_0.M43;
			gstruct86_1[i].W = x * gstruct78_0.M14 + y * gstruct78_0.M24 + z * gstruct78_0.M34 + w * gstruct78_0.M44;
		}
	}

	// Token: 0x06001C0A RID: 7178 RVA: 0x00098DB8 File Offset: 0x00096FB8
	public static void Transform(GStruct86[] gstruct86_0, int int_0, ref GStruct78 gstruct78_0, GStruct86[] gstruct86_1, int int_1, int int_2)
	{
		if (gstruct86_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct86_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if ((long)gstruct86_0.Length < (long)int_0 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughSourceSizeMessage());
		}
		if ((long)gstruct86_1.Length < (long)int_1 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		while (int_2 > 0)
		{
			float x = gstruct86_0[int_0].X;
			float y = gstruct86_0[int_0].Y;
			float z = gstruct86_0[int_0].Z;
			float w = gstruct86_0[int_0].W;
			gstruct86_1[int_1].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + z * gstruct78_0.M31 + w * gstruct78_0.M41;
			gstruct86_1[int_1].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + z * gstruct78_0.M32 + w * gstruct78_0.M42;
			gstruct86_1[int_1].Z = x * gstruct78_0.M13 + y * gstruct78_0.M23 + z * gstruct78_0.M33 + w * gstruct78_0.M43;
			gstruct86_1[int_1].W = x * gstruct78_0.M14 + y * gstruct78_0.M24 + z * gstruct78_0.M34 + w * gstruct78_0.M44;
			int_0++;
			int_1++;
			int_2--;
		}
	}

	// Token: 0x06001C0B RID: 7179 RVA: 0x00098F20 File Offset: 0x00097120
	public static GStruct86 Negate(GStruct86 gstruct86_0)
	{
		return new GStruct86
		{
			X = 0f - gstruct86_0.X,
			Y = 0f - gstruct86_0.Y,
			Z = 0f - gstruct86_0.Z,
			W = 0f - gstruct86_0.W
		};
	}

	// Token: 0x06001C0C RID: 7180 RVA: 0x00098F84 File Offset: 0x00097184
	public static void Negate(ref GStruct86 gstruct86_0, out GStruct86 gstruct86_1)
	{
		gstruct86_1.X = 0f - gstruct86_0.X;
		gstruct86_1.Y = 0f - gstruct86_0.Y;
		gstruct86_1.Z = 0f - gstruct86_0.Z;
		gstruct86_1.W = 0f - gstruct86_0.W;
	}

	// Token: 0x06001C0D RID: 7181 RVA: 0x00098FDC File Offset: 0x000971DC
	public static GStruct86 Add(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X + gstruct86_1.X,
			Y = gstruct86_0.Y + gstruct86_1.Y,
			Z = gstruct86_0.Z + gstruct86_1.Z,
			W = gstruct86_0.W + gstruct86_1.W
		};
	}

	// Token: 0x06001C0E RID: 7182 RVA: 0x00099044 File Offset: 0x00097244
	public static void Add(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = gstruct86_0.X + gstruct86_1.X;
		gstruct86_2.Y = gstruct86_0.Y + gstruct86_1.Y;
		gstruct86_2.Z = gstruct86_0.Z + gstruct86_1.Z;
		gstruct86_2.W = gstruct86_0.W + gstruct86_1.W;
	}

	// Token: 0x06001C0F RID: 7183 RVA: 0x000990A0 File Offset: 0x000972A0
	public static GStruct86 Subtract(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X - gstruct86_1.X,
			Y = gstruct86_0.Y - gstruct86_1.Y,
			Z = gstruct86_0.Z - gstruct86_1.Z,
			W = gstruct86_0.W - gstruct86_1.W
		};
	}

	// Token: 0x06001C10 RID: 7184 RVA: 0x00099108 File Offset: 0x00097308
	public static void Subtract(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = gstruct86_0.X - gstruct86_1.X;
		gstruct86_2.Y = gstruct86_0.Y - gstruct86_1.Y;
		gstruct86_2.Z = gstruct86_0.Z - gstruct86_1.Z;
		gstruct86_2.W = gstruct86_0.W - gstruct86_1.W;
	}

	// Token: 0x06001C11 RID: 7185 RVA: 0x00099164 File Offset: 0x00097364
	public static GStruct86 Multiply(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X * gstruct86_1.X,
			Y = gstruct86_0.Y * gstruct86_1.Y,
			Z = gstruct86_0.Z * gstruct86_1.Z,
			W = gstruct86_0.W * gstruct86_1.W
		};
	}

	// Token: 0x06001C12 RID: 7186 RVA: 0x000991CC File Offset: 0x000973CC
	public static void Multiply(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = gstruct86_0.X * gstruct86_1.X;
		gstruct86_2.Y = gstruct86_0.Y * gstruct86_1.Y;
		gstruct86_2.Z = gstruct86_0.Z * gstruct86_1.Z;
		gstruct86_2.W = gstruct86_0.W * gstruct86_1.W;
	}

	// Token: 0x06001C13 RID: 7187 RVA: 0x00099228 File Offset: 0x00097428
	public static GStruct86 Multiply(GStruct86 gstruct86_0, float float_0)
	{
		return new GStruct86
		{
			X = gstruct86_0.X * float_0,
			Y = gstruct86_0.Y * float_0,
			Z = gstruct86_0.Z * float_0,
			W = gstruct86_0.W * float_0
		};
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x00017CEC File Offset: 0x00015EEC
	public static void Multiply(ref GStruct86 gstruct86_0, float float_0, out GStruct86 gstruct86_1)
	{
		gstruct86_1.X = gstruct86_0.X * float_0;
		gstruct86_1.Y = gstruct86_0.Y * float_0;
		gstruct86_1.Z = gstruct86_0.Z * float_0;
		gstruct86_1.W = gstruct86_0.W * float_0;
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x0009927C File Offset: 0x0009747C
	public static GStruct86 Divide(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X / gstruct86_1.X,
			Y = gstruct86_0.Y / gstruct86_1.Y,
			Z = gstruct86_0.Z / gstruct86_1.Z,
			W = gstruct86_0.W / gstruct86_1.W
		};
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x000992E4 File Offset: 0x000974E4
	public static void Divide(ref GStruct86 gstruct86_0, ref GStruct86 gstruct86_1, out GStruct86 gstruct86_2)
	{
		gstruct86_2.X = gstruct86_0.X / gstruct86_1.X;
		gstruct86_2.Y = gstruct86_0.Y / gstruct86_1.Y;
		gstruct86_2.Z = gstruct86_0.Z / gstruct86_1.Z;
		gstruct86_2.W = gstruct86_0.W / gstruct86_1.W;
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x00099340 File Offset: 0x00097540
	public static GStruct86 Divide(GStruct86 gstruct86_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct86
		{
			X = gstruct86_0.X * num,
			Y = gstruct86_0.Y * num,
			Z = gstruct86_0.Z * num,
			W = gstruct86_0.W * num
		};
	}

	// Token: 0x06001C18 RID: 7192 RVA: 0x0009939C File Offset: 0x0009759C
	public static void Divide(ref GStruct86 gstruct86_0, float float_0, out GStruct86 gstruct86_1)
	{
		float num = 1f / float_0;
		gstruct86_1.X = gstruct86_0.X * num;
		gstruct86_1.Y = gstruct86_0.Y * num;
		gstruct86_1.Z = gstruct86_0.Z * num;
		gstruct86_1.W = gstruct86_0.W * num;
	}

	// Token: 0x06001C19 RID: 7193 RVA: 0x00098F20 File Offset: 0x00097120
	public static GStruct86 operator -(GStruct86 gstruct86_0)
	{
		return new GStruct86
		{
			X = 0f - gstruct86_0.X,
			Y = 0f - gstruct86_0.Y,
			Z = 0f - gstruct86_0.Z,
			W = 0f - gstruct86_0.W
		};
	}

	// Token: 0x06001C1A RID: 7194 RVA: 0x00017B92 File Offset: 0x00015D92
	public static bool operator ==(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return gstruct86_0.X == gstruct86_1.X && gstruct86_0.Y == gstruct86_1.Y && gstruct86_0.Z == gstruct86_1.Z && gstruct86_0.W == gstruct86_1.W;
	}

	// Token: 0x06001C1B RID: 7195 RVA: 0x00017D26 File Offset: 0x00015F26
	public static bool operator !=(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return gstruct86_0.X != gstruct86_1.X || gstruct86_0.Y != gstruct86_1.Y || gstruct86_0.Z != gstruct86_1.Z || gstruct86_0.W != gstruct86_1.W;
	}

	// Token: 0x06001C1C RID: 7196 RVA: 0x00098FDC File Offset: 0x000971DC
	public static GStruct86 operator +(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X + gstruct86_1.X,
			Y = gstruct86_0.Y + gstruct86_1.Y,
			Z = gstruct86_0.Z + gstruct86_1.Z,
			W = gstruct86_0.W + gstruct86_1.W
		};
	}

	// Token: 0x06001C1D RID: 7197 RVA: 0x000990A0 File Offset: 0x000972A0
	public static GStruct86 operator -(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X - gstruct86_1.X,
			Y = gstruct86_0.Y - gstruct86_1.Y,
			Z = gstruct86_0.Z - gstruct86_1.Z,
			W = gstruct86_0.W - gstruct86_1.W
		};
	}

	// Token: 0x06001C1E RID: 7198 RVA: 0x00099164 File Offset: 0x00097364
	public static GStruct86 operator *(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X * gstruct86_1.X,
			Y = gstruct86_0.Y * gstruct86_1.Y,
			Z = gstruct86_0.Z * gstruct86_1.Z,
			W = gstruct86_0.W * gstruct86_1.W
		};
	}

	// Token: 0x06001C1F RID: 7199 RVA: 0x00099228 File Offset: 0x00097428
	public static GStruct86 operator *(GStruct86 gstruct86_0, float float_0)
	{
		return new GStruct86
		{
			X = gstruct86_0.X * float_0,
			Y = gstruct86_0.Y * float_0,
			Z = gstruct86_0.Z * float_0,
			W = gstruct86_0.W * float_0
		};
	}

	// Token: 0x06001C20 RID: 7200 RVA: 0x000993EC File Offset: 0x000975EC
	public static GStruct86 operator *(float float_0, GStruct86 gstruct86_0)
	{
		return new GStruct86
		{
			X = gstruct86_0.X * float_0,
			Y = gstruct86_0.Y * float_0,
			Z = gstruct86_0.Z * float_0,
			W = gstruct86_0.W * float_0
		};
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x0009927C File Offset: 0x0009747C
	public static GStruct86 operator /(GStruct86 gstruct86_0, GStruct86 gstruct86_1)
	{
		return new GStruct86
		{
			X = gstruct86_0.X / gstruct86_1.X,
			Y = gstruct86_0.Y / gstruct86_1.Y,
			Z = gstruct86_0.Z / gstruct86_1.Z,
			W = gstruct86_0.W / gstruct86_1.W
		};
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x00099340 File Offset: 0x00097540
	public static GStruct86 operator /(GStruct86 gstruct86_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct86
		{
			X = gstruct86_0.X * num,
			Y = gstruct86_0.Y * num,
			Z = gstruct86_0.Z * num,
			W = gstruct86_0.W * num
		};
	}

	// Token: 0x04000D0C RID: 3340
	public float X;

	// Token: 0x04000D0D RID: 3341
	public float Y;

	// Token: 0x04000D0E RID: 3342
	public float Z;

	// Token: 0x04000D0F RID: 3343
	public float W;

	// Token: 0x04000D10 RID: 3344
	private static GStruct86 Zero = default(GStruct86);

	// Token: 0x04000D11 RID: 3345
	private static GStruct86 One = new GStruct86(1f, 1f, 1f, 1f);

	// Token: 0x04000D12 RID: 3346
	private static GStruct86 UnitX = new GStruct86(1f, 0f, 0f, 0f);

	// Token: 0x04000D13 RID: 3347
	private static GStruct86 UnitY = new GStruct86(0f, 1f, 0f, 0f);

	// Token: 0x04000D14 RID: 3348
	private static GStruct86 UnitZ = new GStruct86(0f, 0f, 1f, 0f);

	// Token: 0x04000D15 RID: 3349
	private static GStruct86 UnitW = new GStruct86(0f, 0f, 0f, 1f);
}
