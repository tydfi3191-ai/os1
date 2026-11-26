using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000388 RID: 904
[ComVisible(false)]
[Serializable]
public struct GStruct85 : IEquatable<GStruct85>
{
	// Token: 0x1700013F RID: 319
	// (get) Token: 0x06001B88 RID: 7048 RVA: 0x000177B1 File Offset: 0x000159B1
	public static GStruct85 Zero
	{
		get
		{
			return GStruct85.zeroValue;
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000177B8 File Offset: 0x000159B8
	public static GStruct85 One
	{
		get
		{
			return GStruct85.oneValue;
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06001B8A RID: 7050 RVA: 0x000177BF File Offset: 0x000159BF
	public static GStruct85 UnitX
	{
		get
		{
			return GStruct85.unitXValue;
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06001B8B RID: 7051 RVA: 0x000177C6 File Offset: 0x000159C6
	public static GStruct85 UnitY
	{
		get
		{
			return GStruct85.unitYValue;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06001B8C RID: 7052 RVA: 0x000177CD File Offset: 0x000159CD
	public static GStruct85 UnitZ
	{
		get
		{
			return GStruct85.unitZValue;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06001B8D RID: 7053 RVA: 0x000177D4 File Offset: 0x000159D4
	public static GStruct85 Up
	{
		get
		{
			return GStruct85.upValue;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06001B8E RID: 7054 RVA: 0x000177DB File Offset: 0x000159DB
	public static GStruct85 Down
	{
		get
		{
			return GStruct85.downValue;
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06001B8F RID: 7055 RVA: 0x000177E2 File Offset: 0x000159E2
	public static GStruct85 Right
	{
		get
		{
			return GStruct85.rightValue;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06001B90 RID: 7056 RVA: 0x000177E9 File Offset: 0x000159E9
	public static GStruct85 Left
	{
		get
		{
			return GStruct85.leftValue;
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06001B91 RID: 7057 RVA: 0x000177F0 File Offset: 0x000159F0
	public static GStruct85 Forward
	{
		get
		{
			return GStruct85.forwardValue;
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06001B92 RID: 7058 RVA: 0x000177F7 File Offset: 0x000159F7
	public static GStruct85 Backward
	{
		get
		{
			return GStruct85.backwardValue;
		}
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x000177FE File Offset: 0x000159FE
	public GStruct85(float float_0, float float_1, float float_2)
	{
		this.X = float_0;
		this.Y = float_1;
		this.Z = float_2;
	}

	// Token: 0x06001B94 RID: 7060 RVA: 0x00017815 File Offset: 0x00015A15
	public GStruct85(float float_0)
	{
		this.Z = float_0;
		this.Y = float_0;
		this.X = float_0;
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x0001782C File Offset: 0x00015A2C
	public GStruct85(GStruct84 gstruct84_0, float float_0)
	{
		this.X = gstruct84_0.X;
		this.Y = gstruct84_0.Y;
		this.Z = float_0;
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x0009587C File Offset: 0x00093A7C
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Format(currentCulture, "{{X:{0} Y:{1} Z:{2}}}", new object[]
		{
			this.X.ToString(currentCulture),
			this.Y.ToString(currentCulture),
			this.Z.ToString(currentCulture)
		});
	}

	// Token: 0x06001B97 RID: 7063 RVA: 0x0001784D File Offset: 0x00015A4D
	public bool Equals(GStruct85 other)
	{
		return this.X == other.X && this.Y == other.Y && this.Z == other.Z;
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x000958D0 File Offset: 0x00093AD0
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct85)
		{
			result = this.Equals((GStruct85)obj);
		}
		return result;
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x0001787B File Offset: 0x00015A7B
	public override int GetHashCode()
	{
		return this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode();
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x000178A0 File Offset: 0x00015AA0
	public float Length()
	{
		return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z));
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x000178D2 File Offset: 0x00015AD2
	public float LengthSquared()
	{
		return this.X * this.X + this.Y * this.Y + this.Z * this.Z;
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x000958F8 File Offset: 0x00093AF8
	public static float Distance(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		float num = gstruct85_0.X - gstruct85_1.X;
		float num2 = gstruct85_0.Y - gstruct85_1.Y;
		float num3 = gstruct85_0.Z - gstruct85_1.Z;
		return (float)Math.Sqrt((double)(num * num + num2 * num2 + num3 * num3));
	}

	// Token: 0x06001B9D RID: 7069 RVA: 0x00095940 File Offset: 0x00093B40
	public static void Distance(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out float float_0)
	{
		float num = gstruct85_0.X - gstruct85_1.X;
		float num2 = gstruct85_0.Y - gstruct85_1.Y;
		float num3 = gstruct85_0.Z - gstruct85_1.Z;
		float num4 = num * num + num2 * num2 + num3 * num3;
		float_0 = (float)Math.Sqrt((double)num4);
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x0009598C File Offset: 0x00093B8C
	public static float DistanceSquared(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		float num = gstruct85_0.X - gstruct85_1.X;
		float num2 = gstruct85_0.Y - gstruct85_1.Y;
		float num3 = gstruct85_0.Z - gstruct85_1.Z;
		return num * num + num2 * num2 + num3 * num3;
	}

	// Token: 0x06001B9F RID: 7071 RVA: 0x000959CC File Offset: 0x00093BCC
	public static void DistanceSquared(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out float float_0)
	{
		float num = gstruct85_0.X - gstruct85_1.X;
		float num2 = gstruct85_0.Y - gstruct85_1.Y;
		float num3 = gstruct85_0.Z - gstruct85_1.Z;
		float_0 = num * num + num2 * num2 + num3 * num3;
	}

	// Token: 0x06001BA0 RID: 7072 RVA: 0x000178FD File Offset: 0x00015AFD
	public static float Dot(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return gstruct85_0.X * gstruct85_1.X + gstruct85_0.Y * gstruct85_1.Y + gstruct85_0.Z * gstruct85_1.Z;
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x00017928 File Offset: 0x00015B28
	public static void Dot(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out float float_0)
	{
		float_0 = gstruct85_0.X * gstruct85_1.X + gstruct85_0.Y * gstruct85_1.Y + gstruct85_0.Z * gstruct85_1.Z;
	}

	// Token: 0x06001BA2 RID: 7074 RVA: 0x00095A10 File Offset: 0x00093C10
	public void Normalize()
	{
		float num = this.X * this.X + this.Y * this.Y + this.Z * this.Z;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		this.X *= num2;
		this.Y *= num2;
		this.Z *= num2;
	}

	// Token: 0x06001BA3 RID: 7075 RVA: 0x00095A80 File Offset: 0x00093C80
	public static GStruct85 Normalize(GStruct85 gstruct85_0)
	{
		float num = gstruct85_0.X * gstruct85_0.X + gstruct85_0.Y * gstruct85_0.Y + gstruct85_0.Z * gstruct85_0.Z;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		return new GStruct85
		{
			X = gstruct85_0.X * num2,
			Y = gstruct85_0.Y * num2,
			Z = gstruct85_0.Z * num2
		};
	}

	// Token: 0x06001BA4 RID: 7076 RVA: 0x00095AFC File Offset: 0x00093CFC
	public static void Normalize(ref GStruct85 gstruct85_0, out GStruct85 gstruct85_1)
	{
		float num = gstruct85_0.X * gstruct85_0.X + gstruct85_0.Y * gstruct85_0.Y + gstruct85_0.Z * gstruct85_0.Z;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		gstruct85_1.X = gstruct85_0.X * num2;
		gstruct85_1.Y = gstruct85_0.Y * num2;
		gstruct85_1.Z = gstruct85_0.Z * num2;
	}

	// Token: 0x06001BA5 RID: 7077 RVA: 0x00095B6C File Offset: 0x00093D6C
	public static GStruct85 Cross(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.Y * gstruct85_1.Z - gstruct85_0.Z * gstruct85_1.Y,
			Y = gstruct85_0.Z * gstruct85_1.X - gstruct85_0.X * gstruct85_1.Z,
			Z = gstruct85_0.X * gstruct85_1.Y - gstruct85_0.Y * gstruct85_1.X
		};
	}

	// Token: 0x06001BA6 RID: 7078 RVA: 0x00095BE8 File Offset: 0x00093DE8
	public static void Cross(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		float x = gstruct85_0.Y * gstruct85_1.Z - gstruct85_0.Z * gstruct85_1.Y;
		float y = gstruct85_0.Z * gstruct85_1.X - gstruct85_0.X * gstruct85_1.Z;
		float z = gstruct85_0.X * gstruct85_1.Y - gstruct85_0.Y * gstruct85_1.X;
		gstruct85_2.X = x;
		gstruct85_2.Y = y;
		gstruct85_2.Z = z;
	}

	// Token: 0x06001BA7 RID: 7079 RVA: 0x00095C60 File Offset: 0x00093E60
	public static GStruct85 Reflect(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		float num = gstruct85_0.X * gstruct85_1.X + gstruct85_0.Y * gstruct85_1.Y + gstruct85_0.Z * gstruct85_1.Z;
		return new GStruct85
		{
			X = gstruct85_0.X - 2f * num * gstruct85_1.X,
			Y = gstruct85_0.Y - 2f * num * gstruct85_1.Y,
			Z = gstruct85_0.Z - 2f * num * gstruct85_1.Z
		};
	}

	// Token: 0x06001BA8 RID: 7080 RVA: 0x00095CF4 File Offset: 0x00093EF4
	public static void Reflect(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		float num = gstruct85_0.X * gstruct85_1.X + gstruct85_0.Y * gstruct85_1.Y + gstruct85_0.Z * gstruct85_1.Z;
		gstruct85_2.X = gstruct85_0.X - 2f * num * gstruct85_1.X;
		gstruct85_2.Y = gstruct85_0.Y - 2f * num * gstruct85_1.Y;
		gstruct85_2.Z = gstruct85_0.Z - 2f * num * gstruct85_1.Z;
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x00095D7C File Offset: 0x00093F7C
	public static GStruct85 Min(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = ((gstruct85_0.X < gstruct85_1.X) ? gstruct85_0.X : gstruct85_1.X),
			Y = ((gstruct85_0.Y < gstruct85_1.Y) ? gstruct85_0.Y : gstruct85_1.Y),
			Z = ((gstruct85_0.Z < gstruct85_1.Z) ? gstruct85_0.Z : gstruct85_1.Z)
		};
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x00095DFC File Offset: 0x00093FFC
	public static void Min(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = ((gstruct85_0.X < gstruct85_1.X) ? gstruct85_0.X : gstruct85_1.X);
		gstruct85_2.Y = ((gstruct85_0.Y < gstruct85_1.Y) ? gstruct85_0.Y : gstruct85_1.Y);
		gstruct85_2.Z = ((gstruct85_0.Z < gstruct85_1.Z) ? gstruct85_0.Z : gstruct85_1.Z);
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x00095E70 File Offset: 0x00094070
	public static GStruct85 Max(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = ((gstruct85_0.X > gstruct85_1.X) ? gstruct85_0.X : gstruct85_1.X),
			Y = ((gstruct85_0.Y > gstruct85_1.Y) ? gstruct85_0.Y : gstruct85_1.Y),
			Z = ((gstruct85_0.Z > gstruct85_1.Z) ? gstruct85_0.Z : gstruct85_1.Z)
		};
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x00095EF0 File Offset: 0x000940F0
	public static void Max(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = ((gstruct85_0.X > gstruct85_1.X) ? gstruct85_0.X : gstruct85_1.X);
		gstruct85_2.Y = ((gstruct85_0.Y > gstruct85_1.Y) ? gstruct85_0.Y : gstruct85_1.Y);
		gstruct85_2.Z = ((gstruct85_0.Z > gstruct85_1.Z) ? gstruct85_0.Z : gstruct85_1.Z);
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x00095F64 File Offset: 0x00094164
	public static GStruct85 Clamp(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2)
	{
		float num = gstruct85_0.X;
		num = ((num > gstruct85_2.X) ? gstruct85_2.X : num);
		num = ((num < gstruct85_1.X) ? gstruct85_1.X : num);
		float num2 = gstruct85_0.Y;
		num2 = ((num2 > gstruct85_2.Y) ? gstruct85_2.Y : num2);
		num2 = ((num2 < gstruct85_1.Y) ? gstruct85_1.Y : num2);
		float num3 = gstruct85_0.Z;
		num3 = ((num3 > gstruct85_2.Z) ? gstruct85_2.Z : num3);
		num3 = ((num3 < gstruct85_1.Z) ? gstruct85_1.Z : num3);
		return new GStruct85
		{
			X = num,
			Y = num2,
			Z = num3
		};
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x0009601C File Offset: 0x0009421C
	public static void Clamp(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, out GStruct85 gstruct85_3)
	{
		float num = gstruct85_0.X;
		num = ((num > gstruct85_2.X) ? gstruct85_2.X : num);
		num = ((num < gstruct85_1.X) ? gstruct85_1.X : num);
		float num2 = gstruct85_0.Y;
		num2 = ((num2 > gstruct85_2.Y) ? gstruct85_2.Y : num2);
		num2 = ((num2 < gstruct85_1.Y) ? gstruct85_1.Y : num2);
		float num3 = gstruct85_0.Z;
		num3 = ((num3 > gstruct85_2.Z) ? gstruct85_2.Z : num3);
		num3 = ((num3 < gstruct85_1.Z) ? gstruct85_1.Z : num3);
		gstruct85_3.X = num;
		gstruct85_3.Y = num2;
		gstruct85_3.Z = num3;
	}

	// Token: 0x06001BAF RID: 7087 RVA: 0x000960C8 File Offset: 0x000942C8
	public static GStruct85 Lerp(GStruct85 gstruct85_0, GStruct85 gstruct85_1, float float_0)
	{
		return new GStruct85
		{
			X = gstruct85_0.X + (gstruct85_1.X - gstruct85_0.X) * float_0,
			Y = gstruct85_0.Y + (gstruct85_1.Y - gstruct85_0.Y) * float_0,
			Z = gstruct85_0.Z + (gstruct85_1.Z - gstruct85_0.Z) * float_0
		};
	}

	// Token: 0x06001BB0 RID: 7088 RVA: 0x00096138 File Offset: 0x00094338
	public static void Lerp(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, float float_0, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = gstruct85_0.X + (gstruct85_1.X - gstruct85_0.X) * float_0;
		gstruct85_2.Y = gstruct85_0.Y + (gstruct85_1.Y - gstruct85_0.Y) * float_0;
		gstruct85_2.Z = gstruct85_0.Z + (gstruct85_1.Z - gstruct85_0.Z) * float_0;
	}

	// Token: 0x06001BB1 RID: 7089 RVA: 0x0009619C File Offset: 0x0009439C
	public static GStruct85 Barycentric(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2, float float_0, float float_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X + float_0 * (gstruct85_1.X - gstruct85_0.X) + float_1 * (gstruct85_2.X - gstruct85_0.X),
			Y = gstruct85_0.Y + float_0 * (gstruct85_1.Y - gstruct85_0.Y) + float_1 * (gstruct85_2.Y - gstruct85_0.Y),
			Z = gstruct85_0.Z + float_0 * (gstruct85_1.Z - gstruct85_0.Z) + float_1 * (gstruct85_2.Z - gstruct85_0.Z)
		};
	}

	// Token: 0x06001BB2 RID: 7090 RVA: 0x0009623C File Offset: 0x0009443C
	public static void Barycentric(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, float float_0, float float_1, out GStruct85 gstruct85_3)
	{
		gstruct85_3.X = gstruct85_0.X + float_0 * (gstruct85_1.X - gstruct85_0.X) + float_1 * (gstruct85_2.X - gstruct85_0.X);
		gstruct85_3.Y = gstruct85_0.Y + float_0 * (gstruct85_1.Y - gstruct85_0.Y) + float_1 * (gstruct85_2.Y - gstruct85_0.Y);
		gstruct85_3.Z = gstruct85_0.Z + float_0 * (gstruct85_1.Z - gstruct85_0.Z) + float_1 * (gstruct85_2.Z - gstruct85_0.Z);
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x000962D4 File Offset: 0x000944D4
	public static GStruct85 SmoothStep(GStruct85 gstruct85_0, GStruct85 gstruct85_1, float float_0)
	{
		float_0 = ((float_0 > 1f) ? 1f : ((float_0 < 0f) ? 0f : float_0));
		float_0 = float_0 * float_0 * (3f - 2f * float_0);
		return new GStruct85
		{
			X = gstruct85_0.X + (gstruct85_1.X - gstruct85_0.X) * float_0,
			Y = gstruct85_0.Y + (gstruct85_1.Y - gstruct85_0.Y) * float_0,
			Z = gstruct85_0.Z + (gstruct85_1.Z - gstruct85_0.Z) * float_0
		};
	}

	// Token: 0x06001BB4 RID: 7092 RVA: 0x00096378 File Offset: 0x00094578
	public static void SmoothStep(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, float float_0, out GStruct85 gstruct85_2)
	{
		float_0 = ((float_0 > 1f) ? 1f : ((float_0 < 0f) ? 0f : float_0));
		float_0 = float_0 * float_0 * (3f - 2f * float_0);
		gstruct85_2.X = gstruct85_0.X + (gstruct85_1.X - gstruct85_0.X) * float_0;
		gstruct85_2.Y = gstruct85_0.Y + (gstruct85_1.Y - gstruct85_0.Y) * float_0;
		gstruct85_2.Z = gstruct85_0.Z + (gstruct85_1.Z - gstruct85_0.Z) * float_0;
	}

	// Token: 0x06001BB5 RID: 7093 RVA: 0x00096410 File Offset: 0x00094610
	public static GStruct85 CatmullRom(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2, GStruct85 gstruct85_3, float float_0)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		return new GStruct85
		{
			X = 0.5f * (2f * gstruct85_1.X + (0f - gstruct85_0.X + gstruct85_2.X) * float_0 + (2f * gstruct85_0.X - 5f * gstruct85_1.X + 4f * gstruct85_2.X - gstruct85_3.X) * num + (0f - gstruct85_0.X + 3f * gstruct85_1.X - 3f * gstruct85_2.X + gstruct85_3.X) * num2),
			Y = 0.5f * (2f * gstruct85_1.Y + (0f - gstruct85_0.Y + gstruct85_2.Y) * float_0 + (2f * gstruct85_0.Y - 5f * gstruct85_1.Y + 4f * gstruct85_2.Y - gstruct85_3.Y) * num + (0f - gstruct85_0.Y + 3f * gstruct85_1.Y - 3f * gstruct85_2.Y + gstruct85_3.Y) * num2),
			Z = 0.5f * (2f * gstruct85_1.Z + (0f - gstruct85_0.Z + gstruct85_2.Z) * float_0 + (2f * gstruct85_0.Z - 5f * gstruct85_1.Z + 4f * gstruct85_2.Z - gstruct85_3.Z) * num + (0f - gstruct85_0.Z + 3f * gstruct85_1.Z - 3f * gstruct85_2.Z + gstruct85_3.Z) * num2)
		};
	}

	// Token: 0x06001BB6 RID: 7094 RVA: 0x000965E4 File Offset: 0x000947E4
	public static void CatmullRom(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, ref GStruct85 gstruct85_3, float float_0, out GStruct85 gstruct85_4)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		gstruct85_4.X = 0.5f * (2f * gstruct85_1.X + (0f - gstruct85_0.X + gstruct85_2.X) * float_0 + (2f * gstruct85_0.X - 5f * gstruct85_1.X + 4f * gstruct85_2.X - gstruct85_3.X) * num + (0f - gstruct85_0.X + 3f * gstruct85_1.X - 3f * gstruct85_2.X + gstruct85_3.X) * num2);
		gstruct85_4.Y = 0.5f * (2f * gstruct85_1.Y + (0f - gstruct85_0.Y + gstruct85_2.Y) * float_0 + (2f * gstruct85_0.Y - 5f * gstruct85_1.Y + 4f * gstruct85_2.Y - gstruct85_3.Y) * num + (0f - gstruct85_0.Y + 3f * gstruct85_1.Y - 3f * gstruct85_2.Y + gstruct85_3.Y) * num2);
		gstruct85_4.Z = 0.5f * (2f * gstruct85_1.Z + (0f - gstruct85_0.Z + gstruct85_2.Z) * float_0 + (2f * gstruct85_0.Z - 5f * gstruct85_1.Z + 4f * gstruct85_2.Z - gstruct85_3.Z) * num + (0f - gstruct85_0.Z + 3f * gstruct85_1.Z - 3f * gstruct85_2.Z + gstruct85_3.Z) * num2);
	}

	// Token: 0x06001BB7 RID: 7095 RVA: 0x000967AC File Offset: 0x000949AC
	public static GStruct85 Hermite(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2, GStruct85 gstruct85_3, float float_0)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + float_0;
		float num6 = num2 - num;
		return new GStruct85
		{
			X = gstruct85_0.X * num3 + gstruct85_2.X * num4 + gstruct85_1.X * num5 + gstruct85_3.X * num6,
			Y = gstruct85_0.Y * num3 + gstruct85_2.Y * num4 + gstruct85_1.Y * num5 + gstruct85_3.Y * num6,
			Z = gstruct85_0.Z * num3 + gstruct85_2.Z * num4 + gstruct85_1.Z * num5 + gstruct85_3.Z * num6
		};
	}

	// Token: 0x06001BB8 RID: 7096 RVA: 0x0009688C File Offset: 0x00094A8C
	public static void Hermite(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, ref GStruct85 gstruct85_3, float float_0, out GStruct85 gstruct85_4)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + float_0;
		float num6 = num2 - num;
		gstruct85_4.X = gstruct85_0.X * num3 + gstruct85_2.X * num4 + gstruct85_1.X * num5 + gstruct85_3.X * num6;
		gstruct85_4.Y = gstruct85_0.Y * num3 + gstruct85_2.Y * num4 + gstruct85_1.Y * num5 + gstruct85_3.Y * num6;
		gstruct85_4.Z = gstruct85_0.Z * num3 + gstruct85_2.Z * num4 + gstruct85_1.Z * num5 + gstruct85_3.Z * num6;
	}

	// Token: 0x06001BB9 RID: 7097 RVA: 0x00096964 File Offset: 0x00094B64
	public static GStruct85 Transform(GStruct85 gstruct85_0, GStruct78 gstruct78_0)
	{
		float x = gstruct85_0.X * gstruct78_0.M11 + gstruct85_0.Y * gstruct78_0.M21 + gstruct85_0.Z * gstruct78_0.M31 + gstruct78_0.M41;
		float y = gstruct85_0.X * gstruct78_0.M12 + gstruct85_0.Y * gstruct78_0.M22 + gstruct85_0.Z * gstruct78_0.M32 + gstruct78_0.M42;
		float z = gstruct85_0.X * gstruct78_0.M13 + gstruct85_0.Y * gstruct78_0.M23 + gstruct85_0.Z * gstruct78_0.M33 + gstruct78_0.M43;
		return new GStruct85
		{
			X = x,
			Y = y,
			Z = z
		};
	}

	// Token: 0x06001BBA RID: 7098 RVA: 0x00096A28 File Offset: 0x00094C28
	public static void Transform(ref GStruct85 gstruct85_0, ref GStruct78 gstruct78_0, out GStruct85 gstruct85_1)
	{
		float x = gstruct85_0.X * gstruct78_0.M11 + gstruct85_0.Y * gstruct78_0.M21 + gstruct85_0.Z * gstruct78_0.M31 + gstruct78_0.M41;
		float y = gstruct85_0.X * gstruct78_0.M12 + gstruct85_0.Y * gstruct78_0.M22 + gstruct85_0.Z * gstruct78_0.M32 + gstruct78_0.M42;
		float z = gstruct85_0.X * gstruct78_0.M13 + gstruct85_0.Y * gstruct78_0.M23 + gstruct85_0.Z * gstruct78_0.M33 + gstruct78_0.M43;
		gstruct85_1.X = x;
		gstruct85_1.Y = y;
		gstruct85_1.Z = z;
	}

	// Token: 0x06001BBB RID: 7099 RVA: 0x00096AE0 File Offset: 0x00094CE0
	public static GStruct85 TransformNormal(GStruct85 gstruct85_0, GStruct78 gstruct78_0)
	{
		float x = gstruct85_0.X * gstruct78_0.M11 + gstruct85_0.Y * gstruct78_0.M21 + gstruct85_0.Z * gstruct78_0.M31;
		float y = gstruct85_0.X * gstruct78_0.M12 + gstruct85_0.Y * gstruct78_0.M22 + gstruct85_0.Z * gstruct78_0.M32;
		float z = gstruct85_0.X * gstruct78_0.M13 + gstruct85_0.Y * gstruct78_0.M23 + gstruct85_0.Z * gstruct78_0.M33;
		return new GStruct85
		{
			X = x,
			Y = y,
			Z = z
		};
	}

	// Token: 0x06001BBC RID: 7100 RVA: 0x00096B8C File Offset: 0x00094D8C
	public static void TransformNormal(ref GStruct85 gstruct85_0, ref GStruct78 gstruct78_0, out GStruct85 gstruct85_1)
	{
		float x = gstruct85_0.X * gstruct78_0.M11 + gstruct85_0.Y * gstruct78_0.M21 + gstruct85_0.Z * gstruct78_0.M31;
		float y = gstruct85_0.X * gstruct78_0.M12 + gstruct85_0.Y * gstruct78_0.M22 + gstruct85_0.Z * gstruct78_0.M32;
		float z = gstruct85_0.X * gstruct78_0.M13 + gstruct85_0.Y * gstruct78_0.M23 + gstruct85_0.Z * gstruct78_0.M33;
		gstruct85_1.X = x;
		gstruct85_1.Y = y;
		gstruct85_1.Z = z;
	}

	// Token: 0x06001BBD RID: 7101 RVA: 0x00096C2C File Offset: 0x00094E2C
	public static void Transform(GStruct85[] gstruct85_0, ref GStruct78 gstruct78_0, GStruct85[] gstruct85_1)
	{
		if (gstruct85_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct85_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if (gstruct85_1.Length < gstruct85_0.Length)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		for (int i = 0; i < gstruct85_0.Length; i++)
		{
			float x = gstruct85_0[i].X;
			float y = gstruct85_0[i].Y;
			float z = gstruct85_0[i].Z;
			gstruct85_1[i].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + z * gstruct78_0.M31 + gstruct78_0.M41;
			gstruct85_1[i].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + z * gstruct78_0.M32 + gstruct78_0.M42;
			gstruct85_1[i].Z = x * gstruct78_0.M13 + y * gstruct78_0.M23 + z * gstruct78_0.M33 + gstruct78_0.M43;
		}
	}

	// Token: 0x06001BBE RID: 7102 RVA: 0x00096D2C File Offset: 0x00094F2C
	public static void Transform(GStruct85[] gstruct85_0, int int_0, ref GStruct78 gstruct78_0, GStruct85[] gstruct85_1, int int_1, int int_2)
	{
		if (gstruct85_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct85_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if ((long)gstruct85_0.Length < (long)int_0 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughSourceSizeMessage());
		}
		if ((long)gstruct85_1.Length < (long)int_1 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		while (int_2 > 0)
		{
			float x = gstruct85_0[int_0].X;
			float y = gstruct85_0[int_0].Y;
			float z = gstruct85_0[int_0].Z;
			gstruct85_1[int_1].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + z * gstruct78_0.M31 + gstruct78_0.M41;
			gstruct85_1[int_1].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + z * gstruct78_0.M32 + gstruct78_0.M42;
			gstruct85_1[int_1].Z = x * gstruct78_0.M13 + y * gstruct78_0.M23 + z * gstruct78_0.M33 + gstruct78_0.M43;
			int_0++;
			int_1++;
			int_2--;
		}
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x00096E54 File Offset: 0x00095054
	public static void TransformNormal(GStruct85[] gstruct85_0, ref GStruct78 gstruct78_0, GStruct85[] gstruct85_1)
	{
		if (gstruct85_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct85_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if (gstruct85_1.Length < gstruct85_0.Length)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		for (int i = 0; i < gstruct85_0.Length; i++)
		{
			float x = gstruct85_0[i].X;
			float y = gstruct85_0[i].Y;
			float z = gstruct85_0[i].Z;
			gstruct85_1[i].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + z * gstruct78_0.M31;
			gstruct85_1[i].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + z * gstruct78_0.M32;
			gstruct85_1[i].Z = x * gstruct78_0.M13 + y * gstruct78_0.M23 + z * gstruct78_0.M33;
		}
	}

	// Token: 0x06001BC0 RID: 7104 RVA: 0x00096F40 File Offset: 0x00095140
	public static void TransformNormal(GStruct85[] gstruct85_0, int int_0, ref GStruct78 gstruct78_0, GStruct85[] gstruct85_1, int int_1, int int_2)
	{
		if (gstruct85_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct85_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if ((long)gstruct85_0.Length < (long)int_0 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughSourceSizeMessage());
		}
		if ((long)gstruct85_1.Length < (long)int_1 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		while (int_2 > 0)
		{
			float x = gstruct85_0[int_0].X;
			float y = gstruct85_0[int_0].Y;
			float z = gstruct85_0[int_0].Z;
			gstruct85_1[int_1].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + z * gstruct78_0.M31;
			gstruct85_1[int_1].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + z * gstruct78_0.M32;
			gstruct85_1[int_1].Z = x * gstruct78_0.M13 + y * gstruct78_0.M23 + z * gstruct78_0.M33;
			int_0++;
			int_1++;
			int_2--;
		}
	}

	// Token: 0x06001BC1 RID: 7105 RVA: 0x00097050 File Offset: 0x00095250
	public static GStruct85 Negate(GStruct85 gstruct85_0)
	{
		return new GStruct85
		{
			X = 0f - gstruct85_0.X,
			Y = 0f - gstruct85_0.Y,
			Z = 0f - gstruct85_0.Z
		};
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x00017955 File Offset: 0x00015B55
	public static void Negate(ref GStruct85 gstruct85_0, out GStruct85 gstruct85_1)
	{
		gstruct85_1.X = 0f - gstruct85_0.X;
		gstruct85_1.Y = 0f - gstruct85_0.Y;
		gstruct85_1.Z = 0f - gstruct85_0.Z;
	}

	// Token: 0x06001BC3 RID: 7107 RVA: 0x000970A0 File Offset: 0x000952A0
	public static GStruct85 Add(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X + gstruct85_1.X,
			Y = gstruct85_0.Y + gstruct85_1.Y,
			Z = gstruct85_0.Z + gstruct85_1.Z
		};
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x0001798D File Offset: 0x00015B8D
	public static void Add(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = gstruct85_0.X + gstruct85_1.X;
		gstruct85_2.Y = gstruct85_0.Y + gstruct85_1.Y;
		gstruct85_2.Z = gstruct85_0.Z + gstruct85_1.Z;
	}

	// Token: 0x06001BC5 RID: 7109 RVA: 0x000970F4 File Offset: 0x000952F4
	public static GStruct85 Subtract(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X - gstruct85_1.X,
			Y = gstruct85_0.Y - gstruct85_1.Y,
			Z = gstruct85_0.Z - gstruct85_1.Z
		};
	}

	// Token: 0x06001BC6 RID: 7110 RVA: 0x000179C8 File Offset: 0x00015BC8
	public static void Subtract(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = gstruct85_0.X - gstruct85_1.X;
		gstruct85_2.Y = gstruct85_0.Y - gstruct85_1.Y;
		gstruct85_2.Z = gstruct85_0.Z - gstruct85_1.Z;
	}

	// Token: 0x06001BC7 RID: 7111 RVA: 0x00097148 File Offset: 0x00095348
	public static GStruct85 Multiply(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X * gstruct85_1.X,
			Y = gstruct85_0.Y * gstruct85_1.Y,
			Z = gstruct85_0.Z * gstruct85_1.Z
		};
	}

	// Token: 0x06001BC8 RID: 7112 RVA: 0x00017A03 File Offset: 0x00015C03
	public static void Multiply(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = gstruct85_0.X * gstruct85_1.X;
		gstruct85_2.Y = gstruct85_0.Y * gstruct85_1.Y;
		gstruct85_2.Z = gstruct85_0.Z * gstruct85_1.Z;
	}

	// Token: 0x06001BC9 RID: 7113 RVA: 0x0009719C File Offset: 0x0009539C
	public static GStruct85 Multiply(GStruct85 gstruct85_0, float float_0)
	{
		return new GStruct85
		{
			X = gstruct85_0.X * float_0,
			Y = gstruct85_0.Y * float_0,
			Z = gstruct85_0.Z * float_0
		};
	}

	// Token: 0x06001BCA RID: 7114 RVA: 0x00017A3E File Offset: 0x00015C3E
	public static void Multiply(ref GStruct85 gstruct85_0, float float_0, out GStruct85 gstruct85_1)
	{
		gstruct85_1.X = gstruct85_0.X * float_0;
		gstruct85_1.Y = gstruct85_0.Y * float_0;
		gstruct85_1.Z = gstruct85_0.Z * float_0;
	}

	// Token: 0x06001BCB RID: 7115 RVA: 0x000971E0 File Offset: 0x000953E0
	public static GStruct85 Divide(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X / gstruct85_1.X,
			Y = gstruct85_0.Y / gstruct85_1.Y,
			Z = gstruct85_0.Z / gstruct85_1.Z
		};
	}

	// Token: 0x06001BCC RID: 7116 RVA: 0x00017A6A File Offset: 0x00015C6A
	public static void Divide(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, out GStruct85 gstruct85_2)
	{
		gstruct85_2.X = gstruct85_0.X / gstruct85_1.X;
		gstruct85_2.Y = gstruct85_0.Y / gstruct85_1.Y;
		gstruct85_2.Z = gstruct85_0.Z / gstruct85_1.Z;
	}

	// Token: 0x06001BCD RID: 7117 RVA: 0x00097234 File Offset: 0x00095434
	public static GStruct85 Divide(GStruct85 gstruct85_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct85
		{
			X = gstruct85_0.X * num,
			Y = gstruct85_0.Y * num,
			Z = gstruct85_0.Z * num
		};
	}

	// Token: 0x06001BCE RID: 7118 RVA: 0x00097280 File Offset: 0x00095480
	public static void Divide(ref GStruct85 gstruct85_0, float float_0, out GStruct85 gstruct85_1)
	{
		float num = 1f / float_0;
		gstruct85_1.X = gstruct85_0.X * num;
		gstruct85_1.Y = gstruct85_0.Y * num;
		gstruct85_1.Z = gstruct85_0.Z * num;
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x00097050 File Offset: 0x00095250
	public static GStruct85 operator -(GStruct85 gstruct85_0)
	{
		return new GStruct85
		{
			X = 0f - gstruct85_0.X,
			Y = 0f - gstruct85_0.Y,
			Z = 0f - gstruct85_0.Z
		};
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x0001784D File Offset: 0x00015A4D
	public static bool operator ==(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return gstruct85_0.X == gstruct85_1.X && gstruct85_0.Y == gstruct85_1.Y && gstruct85_0.Z == gstruct85_1.Z;
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x00017AA5 File Offset: 0x00015CA5
	public static bool operator !=(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return gstruct85_0.X != gstruct85_1.X || gstruct85_0.Y != gstruct85_1.Y || gstruct85_0.Z != gstruct85_1.Z;
	}

	// Token: 0x06001BD2 RID: 7122 RVA: 0x000970A0 File Offset: 0x000952A0
	public static GStruct85 operator +(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X + gstruct85_1.X,
			Y = gstruct85_0.Y + gstruct85_1.Y,
			Z = gstruct85_0.Z + gstruct85_1.Z
		};
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x000970F4 File Offset: 0x000952F4
	public static GStruct85 operator -(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X - gstruct85_1.X,
			Y = gstruct85_0.Y - gstruct85_1.Y,
			Z = gstruct85_0.Z - gstruct85_1.Z
		};
	}

	// Token: 0x06001BD4 RID: 7124 RVA: 0x00097148 File Offset: 0x00095348
	public static GStruct85 operator *(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X * gstruct85_1.X,
			Y = gstruct85_0.Y * gstruct85_1.Y,
			Z = gstruct85_0.Z * gstruct85_1.Z
		};
	}

	// Token: 0x06001BD5 RID: 7125 RVA: 0x0009719C File Offset: 0x0009539C
	public static GStruct85 operator *(GStruct85 gstruct85_0, float float_0)
	{
		return new GStruct85
		{
			X = gstruct85_0.X * float_0,
			Y = gstruct85_0.Y * float_0,
			Z = gstruct85_0.Z * float_0
		};
	}

	// Token: 0x06001BD6 RID: 7126 RVA: 0x000972C0 File Offset: 0x000954C0
	public static GStruct85 operator *(float float_0, GStruct85 gstruct85_0)
	{
		return new GStruct85
		{
			X = gstruct85_0.X * float_0,
			Y = gstruct85_0.Y * float_0,
			Z = gstruct85_0.Z * float_0
		};
	}

	// Token: 0x06001BD7 RID: 7127 RVA: 0x000971E0 File Offset: 0x000953E0
	public static GStruct85 operator /(GStruct85 gstruct85_0, GStruct85 gstruct85_1)
	{
		return new GStruct85
		{
			X = gstruct85_0.X / gstruct85_1.X,
			Y = gstruct85_0.Y / gstruct85_1.Y,
			Z = gstruct85_0.Z / gstruct85_1.Z
		};
	}

	// Token: 0x06001BD8 RID: 7128 RVA: 0x00097234 File Offset: 0x00095434
	public static GStruct85 operator /(GStruct85 gstruct85_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct85
		{
			X = gstruct85_0.X * num,
			Y = gstruct85_0.Y * num,
			Z = gstruct85_0.Z * num
		};
	}

	// Token: 0x04000CFE RID: 3326
	public float X;

	// Token: 0x04000CFF RID: 3327
	public float Y;

	// Token: 0x04000D00 RID: 3328
	public float Z;

	// Token: 0x04000D01 RID: 3329
	private static GStruct85 zeroValue = default(GStruct85);

	// Token: 0x04000D02 RID: 3330
	private static GStruct85 oneValue = new GStruct85(1f, 1f, 1f);

	// Token: 0x04000D03 RID: 3331
	private static GStruct85 unitXValue = new GStruct85(1f, 0f, 0f);

	// Token: 0x04000D04 RID: 3332
	private static GStruct85 unitYValue = new GStruct85(0f, 1f, 0f);

	// Token: 0x04000D05 RID: 3333
	private static GStruct85 unitZValue = new GStruct85(0f, 0f, 1f);

	// Token: 0x04000D06 RID: 3334
	private static GStruct85 upValue = new GStruct85(0f, 1f, 0f);

	// Token: 0x04000D07 RID: 3335
	private static GStruct85 downValue = new GStruct85(0f, -1f, 0f);

	// Token: 0x04000D08 RID: 3336
	private static GStruct85 rightValue = new GStruct85(1f, 0f, 0f);

	// Token: 0x04000D09 RID: 3337
	private static GStruct85 leftValue = new GStruct85(-1f, 0f, 0f);

	// Token: 0x04000D0A RID: 3338
	private static GStruct85 forwardValue = new GStruct85(0f, 0f, -1f);

	// Token: 0x04000D0B RID: 3339
	private static GStruct85 backwardValue = new GStruct85(0f, 0f, 1f);
}
