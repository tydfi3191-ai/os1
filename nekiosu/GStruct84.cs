using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000387 RID: 903
[ComVisible(false)]
[Serializable]
public struct GStruct84 : IEquatable<GStruct84>
{
	// Token: 0x1700013B RID: 315
	// (get) Token: 0x06001B42 RID: 6978 RVA: 0x0001757E File Offset: 0x0001577E
	public static GStruct84 Zero
	{
		get
		{
			return GStruct84.zeroValue;
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x06001B43 RID: 6979 RVA: 0x00017585 File Offset: 0x00015785
	public static GStruct84 One
	{
		get
		{
			return GStruct84.oneValue;
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x06001B44 RID: 6980 RVA: 0x0001758C File Offset: 0x0001578C
	public static GStruct84 UnitX
	{
		get
		{
			return GStruct84.unitXValue;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x06001B45 RID: 6981 RVA: 0x00017593 File Offset: 0x00015793
	public static GStruct84 UnitY
	{
		get
		{
			return GStruct84.unitYValue;
		}
	}

	// Token: 0x06001B46 RID: 6982 RVA: 0x0001759A File Offset: 0x0001579A
	public GStruct84(float float_0, float float_1)
	{
		this.X = float_0;
		this.Y = float_1;
	}

	// Token: 0x06001B47 RID: 6983 RVA: 0x000175AA File Offset: 0x000157AA
	public GStruct84(float float_0)
	{
		this.Y = float_0;
		this.X = float_0;
	}

	// Token: 0x06001B48 RID: 6984 RVA: 0x00094724 File Offset: 0x00092924
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Format(currentCulture, "{{X:{0} Y:{1}}}", new object[]
		{
			this.X.ToString(currentCulture),
			this.Y.ToString(currentCulture)
		});
	}

	// Token: 0x06001B49 RID: 6985 RVA: 0x000175BA File Offset: 0x000157BA
	public bool Equals(GStruct84 other)
	{
		return this.X == other.X && this.Y == other.Y;
	}

	// Token: 0x06001B4A RID: 6986 RVA: 0x00094768 File Offset: 0x00092968
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct84)
		{
			result = this.Equals((GStruct84)obj);
		}
		return result;
	}

	// Token: 0x06001B4B RID: 6987 RVA: 0x000175DA File Offset: 0x000157DA
	public override int GetHashCode()
	{
		return this.X.GetHashCode() + this.Y.GetHashCode();
	}

	// Token: 0x06001B4C RID: 6988 RVA: 0x000175F3 File Offset: 0x000157F3
	public float Length()
	{
		return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y));
	}

	// Token: 0x06001B4D RID: 6989 RVA: 0x00017617 File Offset: 0x00015817
	public float LengthSquared()
	{
		return this.X * this.X + this.Y * this.Y;
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x00094790 File Offset: 0x00092990
	public static float Distance(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		float num = gstruct84_0.X - gstruct84_1.X;
		float num2 = gstruct84_0.Y - gstruct84_1.Y;
		return (float)Math.Sqrt((double)(num * num + num2 * num2));
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x000947C8 File Offset: 0x000929C8
	public static void Distance(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out float float_0)
	{
		float num = gstruct84_0.X - gstruct84_1.X;
		float num2 = gstruct84_0.Y - gstruct84_1.Y;
		float num3 = num * num + num2 * num2;
		float_0 = (float)Math.Sqrt((double)num3);
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x00094804 File Offset: 0x00092A04
	public static float DistanceSquared(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		float num = gstruct84_0.X - gstruct84_1.X;
		float num2 = gstruct84_0.Y - gstruct84_1.Y;
		return num * num + num2 * num2;
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x00094834 File Offset: 0x00092A34
	public static void DistanceSquared(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out float float_0)
	{
		float num = gstruct84_0.X - gstruct84_1.X;
		float num2 = gstruct84_0.Y - gstruct84_1.Y;
		float_0 = num * num + num2 * num2;
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x00017634 File Offset: 0x00015834
	public static float Dot(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return gstruct84_0.X * gstruct84_1.X + gstruct84_0.Y * gstruct84_1.Y;
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x00017651 File Offset: 0x00015851
	public static void Dot(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out float float_0)
	{
		float_0 = gstruct84_0.X * gstruct84_1.X + gstruct84_0.Y * gstruct84_1.Y;
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x00094868 File Offset: 0x00092A68
	public void Normalize()
	{
		float num = this.X * this.X + this.Y * this.Y;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		this.X *= num2;
		this.Y *= num2;
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x000948BC File Offset: 0x00092ABC
	public static GStruct84 Normalize(GStruct84 gstruct84_0)
	{
		float num = gstruct84_0.X * gstruct84_0.X + gstruct84_0.Y * gstruct84_0.Y;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		return new GStruct84
		{
			X = gstruct84_0.X * num2,
			Y = gstruct84_0.Y * num2
		};
	}

	// Token: 0x06001B56 RID: 6998 RVA: 0x0009491C File Offset: 0x00092B1C
	public static void Normalize(ref GStruct84 gstruct84_0, out GStruct84 gstruct84_1)
	{
		float num = gstruct84_0.X * gstruct84_0.X + gstruct84_0.Y * gstruct84_0.Y;
		float num2 = 1f / (float)Math.Sqrt((double)num);
		gstruct84_1.X = gstruct84_0.X * num2;
		gstruct84_1.Y = gstruct84_0.Y * num2;
	}

	// Token: 0x06001B57 RID: 6999 RVA: 0x00094970 File Offset: 0x00092B70
	public static GStruct84 Min(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = ((gstruct84_0.X < gstruct84_1.X) ? gstruct84_0.X : gstruct84_1.X),
			Y = ((gstruct84_0.Y < gstruct84_1.Y) ? gstruct84_0.Y : gstruct84_1.Y)
		};
	}

	// Token: 0x06001B58 RID: 7000 RVA: 0x000949CC File Offset: 0x00092BCC
	public static void Min(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = ((gstruct84_0.X < gstruct84_1.X) ? gstruct84_0.X : gstruct84_1.X);
		gstruct84_2.Y = ((gstruct84_0.Y < gstruct84_1.Y) ? gstruct84_0.Y : gstruct84_1.Y);
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x00094A20 File Offset: 0x00092C20
	public static GStruct84 Max(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = ((gstruct84_0.X > gstruct84_1.X) ? gstruct84_0.X : gstruct84_1.X),
			Y = ((gstruct84_0.Y > gstruct84_1.Y) ? gstruct84_0.Y : gstruct84_1.Y)
		};
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x00094A7C File Offset: 0x00092C7C
	public static void Max(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = ((gstruct84_0.X > gstruct84_1.X) ? gstruct84_0.X : gstruct84_1.X);
		gstruct84_2.Y = ((gstruct84_0.Y > gstruct84_1.Y) ? gstruct84_0.Y : gstruct84_1.Y);
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x00094AD0 File Offset: 0x00092CD0
	public static GStruct84 Clamp(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		float num = gstruct84_0.X;
		num = ((num > gstruct84_2.X) ? gstruct84_2.X : num);
		num = ((num < gstruct84_1.X) ? gstruct84_1.X : num);
		float num2 = gstruct84_0.Y;
		num2 = ((num2 > gstruct84_2.Y) ? gstruct84_2.Y : num2);
		num2 = ((num2 < gstruct84_1.Y) ? gstruct84_1.Y : num2);
		return new GStruct84
		{
			X = num,
			Y = num2
		};
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x00094B50 File Offset: 0x00092D50
	public static void Clamp(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, ref GStruct84 gstruct84_2, out GStruct84 gstruct84_3)
	{
		float num = gstruct84_0.X;
		num = ((num > gstruct84_2.X) ? gstruct84_2.X : num);
		num = ((num < gstruct84_1.X) ? gstruct84_1.X : num);
		float num2 = gstruct84_0.Y;
		num2 = ((num2 > gstruct84_2.Y) ? gstruct84_2.Y : num2);
		num2 = ((num2 < gstruct84_1.Y) ? gstruct84_1.Y : num2);
		gstruct84_3.X = num;
		gstruct84_3.Y = num2;
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x00094BC8 File Offset: 0x00092DC8
	public static GStruct84 Lerp(GStruct84 gstruct84_0, GStruct84 gstruct84_1, float float_0)
	{
		return new GStruct84
		{
			X = gstruct84_0.X + (gstruct84_1.X - gstruct84_0.X) * float_0,
			Y = gstruct84_0.Y + (gstruct84_1.Y - gstruct84_0.Y) * float_0
		};
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x00017670 File Offset: 0x00015870
	public static void Lerp(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, float float_0, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = gstruct84_0.X + (gstruct84_1.X - gstruct84_0.X) * float_0;
		gstruct84_2.Y = gstruct84_0.Y + (gstruct84_1.Y - gstruct84_0.Y) * float_0;
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x00094C18 File Offset: 0x00092E18
	public static GStruct84 Barycentric(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2, float float_0, float float_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X + float_0 * (gstruct84_1.X - gstruct84_0.X) + float_1 * (gstruct84_2.X - gstruct84_0.X),
			Y = gstruct84_0.Y + float_0 * (gstruct84_1.Y - gstruct84_0.Y) + float_1 * (gstruct84_2.Y - gstruct84_0.Y)
		};
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x00094C8C File Offset: 0x00092E8C
	public static void Barycentric(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, ref GStruct84 gstruct84_2, float float_0, float float_1, out GStruct84 gstruct84_3)
	{
		gstruct84_3.X = gstruct84_0.X + float_0 * (gstruct84_1.X - gstruct84_0.X) + float_1 * (gstruct84_2.X - gstruct84_0.X);
		gstruct84_3.Y = gstruct84_0.Y + float_0 * (gstruct84_1.Y - gstruct84_0.Y) + float_1 * (gstruct84_2.Y - gstruct84_0.Y);
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x00094CF8 File Offset: 0x00092EF8
	public static GStruct84 SmoothStep(GStruct84 gstruct84_0, GStruct84 gstruct84_1, float float_0)
	{
		float_0 = ((float_0 > 1f) ? 1f : ((float_0 < 0f) ? 0f : float_0));
		float_0 = float_0 * float_0 * (3f - 2f * float_0);
		return new GStruct84
		{
			X = gstruct84_0.X + (gstruct84_1.X - gstruct84_0.X) * float_0,
			Y = gstruct84_0.Y + (gstruct84_1.Y - gstruct84_0.Y) * float_0
		};
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x00094D7C File Offset: 0x00092F7C
	public static void SmoothStep(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, float float_0, out GStruct84 gstruct84_2)
	{
		float_0 = ((float_0 > 1f) ? 1f : ((float_0 < 0f) ? 0f : float_0));
		float_0 = float_0 * float_0 * (3f - 2f * float_0);
		gstruct84_2.X = gstruct84_0.X + (gstruct84_1.X - gstruct84_0.X) * float_0;
		gstruct84_2.Y = gstruct84_0.Y + (gstruct84_1.Y - gstruct84_0.Y) * float_0;
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x00094DF8 File Offset: 0x00092FF8
	public static GStruct84 CatmullRom(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_0)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		return new GStruct84
		{
			X = 0.5f * (2f * gstruct84_1.X + (0f - gstruct84_0.X + gstruct84_2.X) * float_0 + (2f * gstruct84_0.X - 5f * gstruct84_1.X + 4f * gstruct84_2.X - gstruct84_3.X) * num + (0f - gstruct84_0.X + 3f * gstruct84_1.X - 3f * gstruct84_2.X + gstruct84_3.X) * num2),
			Y = 0.5f * (2f * gstruct84_1.Y + (0f - gstruct84_0.Y + gstruct84_2.Y) * float_0 + (2f * gstruct84_0.Y - 5f * gstruct84_1.Y + 4f * gstruct84_2.Y - gstruct84_3.Y) * num + (0f - gstruct84_0.Y + 3f * gstruct84_1.Y - 3f * gstruct84_2.Y + gstruct84_3.Y) * num2)
		};
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x00094F3C File Offset: 0x0009313C
	public static void CatmullRom(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, ref GStruct84 gstruct84_2, ref GStruct84 gstruct84_3, float float_0, out GStruct84 gstruct84_4)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		gstruct84_4.X = 0.5f * (2f * gstruct84_1.X + (0f - gstruct84_0.X + gstruct84_2.X) * float_0 + (2f * gstruct84_0.X - 5f * gstruct84_1.X + 4f * gstruct84_2.X - gstruct84_3.X) * num + (0f - gstruct84_0.X + 3f * gstruct84_1.X - 3f * gstruct84_2.X + gstruct84_3.X) * num2);
		gstruct84_4.Y = 0.5f * (2f * gstruct84_1.Y + (0f - gstruct84_0.Y + gstruct84_2.Y) * float_0 + (2f * gstruct84_0.Y - 5f * gstruct84_1.Y + 4f * gstruct84_2.Y - gstruct84_3.Y) * num + (0f - gstruct84_0.Y + 3f * gstruct84_1.Y - 3f * gstruct84_2.Y + gstruct84_3.Y) * num2);
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x00095074 File Offset: 0x00093274
	public static GStruct84 Hermite(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_0)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + float_0;
		float num6 = num2 - num;
		return new GStruct84
		{
			X = gstruct84_0.X * num3 + gstruct84_2.X * num4 + gstruct84_1.X * num5 + gstruct84_3.X * num6,
			Y = gstruct84_0.Y * num3 + gstruct84_2.Y * num4 + gstruct84_1.Y * num5 + gstruct84_3.Y * num6
		};
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x00095128 File Offset: 0x00093328
	public static void Hermite(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, ref GStruct84 gstruct84_2, ref GStruct84 gstruct84_3, float float_0, out GStruct84 gstruct84_4)
	{
		float num = float_0 * float_0;
		float num2 = float_0 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + float_0;
		float num6 = num2 - num;
		gstruct84_4.X = gstruct84_0.X * num3 + gstruct84_2.X * num4 + gstruct84_1.X * num5 + gstruct84_3.X * num6;
		gstruct84_4.Y = gstruct84_0.Y * num3 + gstruct84_2.Y * num4 + gstruct84_1.Y * num5 + gstruct84_3.Y * num6;
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x000951D4 File Offset: 0x000933D4
	public static GStruct84 Transform(GStruct84 gstruct84_0, GStruct78 gstruct78_0)
	{
		float x = gstruct84_0.X * gstruct78_0.M11 + gstruct84_0.Y * gstruct78_0.M21 + gstruct78_0.M41;
		float y = gstruct84_0.X * gstruct78_0.M12 + gstruct84_0.Y * gstruct78_0.M22 + gstruct78_0.M42;
		return new GStruct84
		{
			X = x,
			Y = y
		};
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x00095240 File Offset: 0x00093440
	public static void Transform(ref GStruct84 gstruct84_0, ref GStruct78 gstruct78_0, out GStruct84 gstruct84_1)
	{
		float x = gstruct84_0.X * gstruct78_0.M11 + gstruct84_0.Y * gstruct78_0.M21 + gstruct78_0.M41;
		float y = gstruct84_0.X * gstruct78_0.M12 + gstruct84_0.Y * gstruct78_0.M22 + gstruct78_0.M42;
		gstruct84_1.X = x;
		gstruct84_1.Y = y;
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x000952A4 File Offset: 0x000934A4
	public static GStruct84 TransformNormal(GStruct84 gstruct84_0, GStruct78 gstruct78_0)
	{
		float x = gstruct84_0.X * gstruct78_0.M11 + gstruct84_0.Y * gstruct78_0.M21;
		float y = gstruct84_0.X * gstruct78_0.M12 + gstruct84_0.Y * gstruct78_0.M22;
		return new GStruct84
		{
			X = x,
			Y = y
		};
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x00095304 File Offset: 0x00093504
	public static void TransformNormal(ref GStruct84 gstruct84_0, ref GStruct78 gstruct78_0, out GStruct84 gstruct84_1)
	{
		float x = gstruct84_0.X * gstruct78_0.M11 + gstruct84_0.Y * gstruct78_0.M21;
		float y = gstruct84_0.X * gstruct78_0.M12 + gstruct84_0.Y * gstruct78_0.M22;
		gstruct84_1.X = x;
		gstruct84_1.Y = y;
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x00095358 File Offset: 0x00093558
	public static void Transform(GStruct84[] gstruct84_0, ref GStruct78 gstruct78_0, GStruct84[] gstruct84_1)
	{
		if (gstruct84_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct84_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if (gstruct84_1.Length < gstruct84_0.Length)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		for (int i = 0; i < gstruct84_0.Length; i++)
		{
			float x = gstruct84_0[i].X;
			float y = gstruct84_0[i].Y;
			gstruct84_1[i].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + gstruct78_0.M41;
			gstruct84_1[i].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + gstruct78_0.M42;
		}
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x00095404 File Offset: 0x00093604
	public static void Transform(GStruct84[] gstruct84_0, int int_0, ref GStruct78 gstruct78_0, GStruct84[] gstruct84_1, int int_1, int int_2)
	{
		if (gstruct84_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct84_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if ((long)gstruct84_1.Length < (long)int_1 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		while (int_2 > 0)
		{
			float x = gstruct84_0[int_0].X;
			float y = gstruct84_0[int_0].Y;
			gstruct84_1[int_1].X = x * gstruct78_0.M11 + y * gstruct78_0.M21 + gstruct78_0.M41;
			gstruct84_1[int_1].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22 + gstruct78_0.M42;
			int_0++;
			int_1++;
			int_2--;
		}
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x000954C4 File Offset: 0x000936C4
	public static void TransformNormal(GStruct84[] gstruct84_0, ref GStruct78 gstruct78_0, GStruct84[] gstruct84_1)
	{
		if (gstruct84_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct84_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if (gstruct84_1.Length < gstruct84_0.Length)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		for (int i = 0; i < gstruct84_0.Length; i++)
		{
			float x = gstruct84_0[i].X;
			float y = gstruct84_0[i].Y;
			gstruct84_1[i].X = x * gstruct78_0.M11 + y * gstruct78_0.M21;
			gstruct84_1[i].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22;
		}
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x00095564 File Offset: 0x00093764
	public static void TransformNormal(GStruct84[] gstruct84_0, int int_0, ref GStruct78 gstruct78_0, GStruct84[] gstruct84_1, int int_1, int int_2)
	{
		if (gstruct84_0 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (gstruct84_1 == null)
		{
			throw new ArgumentNullException("results");
		}
		if ((long)gstruct84_1.Length < (long)int_1 + (long)int_2)
		{
			throw new IndexOutOfRangeException(GClass390.GetNotEnoughTargetSizeMessage());
		}
		while (int_2 > 0)
		{
			float x = gstruct84_0[int_0].X;
			float y = gstruct84_0[int_0].Y;
			gstruct84_1[int_1].X = x * gstruct78_0.M11 + y * gstruct78_0.M21;
			gstruct84_1[int_1].Y = x * gstruct78_0.M12 + y * gstruct78_0.M22;
			int_0++;
			int_1++;
			int_2--;
		}
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x00095614 File Offset: 0x00093814
	public static GStruct84 Negate(GStruct84 gstruct84_0)
	{
		return new GStruct84
		{
			X = 0f - gstruct84_0.X,
			Y = 0f - gstruct84_0.Y
		};
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x000176AA File Offset: 0x000158AA
	public static void Negate(ref GStruct84 gstruct84_0, out GStruct84 gstruct84_1)
	{
		gstruct84_1.X = 0f - gstruct84_0.X;
		gstruct84_1.Y = 0f - gstruct84_0.Y;
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x00095650 File Offset: 0x00093850
	public static GStruct84 Add(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X + gstruct84_1.X,
			Y = gstruct84_0.Y + gstruct84_1.Y
		};
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x000176D0 File Offset: 0x000158D0
	public static void Add(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = gstruct84_0.X + gstruct84_1.X;
		gstruct84_2.Y = gstruct84_0.Y + gstruct84_1.Y;
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x00095690 File Offset: 0x00093890
	public static GStruct84 Subtract(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X - gstruct84_1.X,
			Y = gstruct84_0.Y - gstruct84_1.Y
		};
	}

	// Token: 0x06001B74 RID: 7028 RVA: 0x000176F8 File Offset: 0x000158F8
	public static void Subtract(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = gstruct84_0.X - gstruct84_1.X;
		gstruct84_2.Y = gstruct84_0.Y - gstruct84_1.Y;
	}

	// Token: 0x06001B75 RID: 7029 RVA: 0x000956D0 File Offset: 0x000938D0
	public static GStruct84 Multiply(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X * gstruct84_1.X,
			Y = gstruct84_0.Y * gstruct84_1.Y
		};
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x00017720 File Offset: 0x00015920
	public static void Multiply(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = gstruct84_0.X * gstruct84_1.X;
		gstruct84_2.Y = gstruct84_0.Y * gstruct84_1.Y;
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x00095710 File Offset: 0x00093910
	public static GStruct84 Multiply(GStruct84 gstruct84_0, float float_0)
	{
		return new GStruct84
		{
			X = gstruct84_0.X * float_0,
			Y = gstruct84_0.Y * float_0
		};
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x00017748 File Offset: 0x00015948
	public static void Multiply(ref GStruct84 gstruct84_0, float float_0, out GStruct84 gstruct84_1)
	{
		gstruct84_1.X = gstruct84_0.X * float_0;
		gstruct84_1.Y = gstruct84_0.Y * float_0;
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x00095744 File Offset: 0x00093944
	public static GStruct84 Divide(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X / gstruct84_1.X,
			Y = gstruct84_0.Y / gstruct84_1.Y
		};
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x00017766 File Offset: 0x00015966
	public static void Divide(ref GStruct84 gstruct84_0, ref GStruct84 gstruct84_1, out GStruct84 gstruct84_2)
	{
		gstruct84_2.X = gstruct84_0.X / gstruct84_1.X;
		gstruct84_2.Y = gstruct84_0.Y / gstruct84_1.Y;
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x00095784 File Offset: 0x00093984
	public static GStruct84 Divide(GStruct84 gstruct84_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct84
		{
			X = gstruct84_0.X * num,
			Y = gstruct84_0.Y * num
		};
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x000957C0 File Offset: 0x000939C0
	public static void Divide(ref GStruct84 gstruct84_0, float float_0, out GStruct84 gstruct84_1)
	{
		float num = 1f / float_0;
		gstruct84_1.X = gstruct84_0.X * num;
		gstruct84_1.Y = gstruct84_0.Y * num;
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x00095614 File Offset: 0x00093814
	public static GStruct84 operator -(GStruct84 gstruct84_0)
	{
		return new GStruct84
		{
			X = 0f - gstruct84_0.X,
			Y = 0f - gstruct84_0.Y
		};
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x000175BA File Offset: 0x000157BA
	public static bool operator ==(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return gstruct84_0.X == gstruct84_1.X && gstruct84_0.Y == gstruct84_1.Y;
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x0001778E File Offset: 0x0001598E
	public static bool operator !=(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return gstruct84_0.X != gstruct84_1.X || gstruct84_0.Y != gstruct84_1.Y;
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x00095650 File Offset: 0x00093850
	public static GStruct84 operator +(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X + gstruct84_1.X,
			Y = gstruct84_0.Y + gstruct84_1.Y
		};
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x00095690 File Offset: 0x00093890
	public static GStruct84 operator -(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X - gstruct84_1.X,
			Y = gstruct84_0.Y - gstruct84_1.Y
		};
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x000956D0 File Offset: 0x000938D0
	public static GStruct84 operator *(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X * gstruct84_1.X,
			Y = gstruct84_0.Y * gstruct84_1.Y
		};
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x00095710 File Offset: 0x00093910
	public static GStruct84 operator *(GStruct84 gstruct84_0, float float_0)
	{
		return new GStruct84
		{
			X = gstruct84_0.X * float_0,
			Y = gstruct84_0.Y * float_0
		};
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x000957F4 File Offset: 0x000939F4
	public static GStruct84 operator *(float float_0, GStruct84 gstruct84_0)
	{
		return new GStruct84
		{
			X = gstruct84_0.X * float_0,
			Y = gstruct84_0.Y * float_0
		};
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x00095744 File Offset: 0x00093944
	public static GStruct84 operator /(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84
		{
			X = gstruct84_0.X / gstruct84_1.X,
			Y = gstruct84_0.Y / gstruct84_1.Y
		};
	}

	// Token: 0x06001B86 RID: 7046 RVA: 0x00095784 File Offset: 0x00093984
	public static GStruct84 operator /(GStruct84 gstruct84_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct84
		{
			X = gstruct84_0.X * num,
			Y = gstruct84_0.Y * num
		};
	}

	// Token: 0x04000CF8 RID: 3320
	public float X;

	// Token: 0x04000CF9 RID: 3321
	public float Y;

	// Token: 0x04000CFA RID: 3322
	private static GStruct84 zeroValue = default(GStruct84);

	// Token: 0x04000CFB RID: 3323
	private static GStruct84 oneValue = new GStruct84(1f, 1f);

	// Token: 0x04000CFC RID: 3324
	private static GStruct84 unitXValue = new GStruct84(1f, 0f);

	// Token: 0x04000CFD RID: 3325
	private static GStruct84 unitYValue = new GStruct84(0f, 1f);
}
