using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000381 RID: 897
[ComVisible(false)]
[Serializable]
public struct GStruct78 : IEquatable<GStruct78>
{
	// Token: 0x06001AB3 RID: 6835 RVA: 0x0008E004 File Offset: 0x0008C204
	public GStruct78(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5, float float_6, float float_7, float float_8, float float_9, float float_10, float float_11, float float_12, float float_13, float float_14, float float_15)
	{
		this.M11 = float_0;
		this.M12 = float_1;
		this.M13 = float_2;
		this.M14 = float_3;
		this.M21 = float_4;
		this.M22 = float_5;
		this.M23 = float_6;
		this.M24 = float_7;
		this.M31 = float_8;
		this.M32 = float_9;
		this.M33 = float_10;
		this.M34 = float_11;
		this.M41 = float_12;
		this.M42 = float_13;
		this.M43 = float_14;
		this.M44 = float_15;
	}

	// Token: 0x06001AB4 RID: 6836 RVA: 0x00017123 File Offset: 0x00015323
	public static GStruct78 GetIdentity()
	{
		return GStruct78.identity;
	}

	// Token: 0x06001AB5 RID: 6837 RVA: 0x0008E090 File Offset: 0x0008C290
	public GStruct85 GetUp()
	{
		return new GStruct85
		{
			X = this.M21,
			Y = this.M22,
			Z = this.M23
		};
	}

	// Token: 0x06001AB6 RID: 6838 RVA: 0x0001712A File Offset: 0x0001532A
	public void SetUp(GStruct85 gstruct85_0)
	{
		this.M21 = gstruct85_0.X;
		this.M22 = gstruct85_0.Y;
		this.M23 = gstruct85_0.Z;
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x0008E0D0 File Offset: 0x0008C2D0
	public GStruct85 GetDown()
	{
		return new GStruct85
		{
			X = 0f - this.M21,
			Y = 0f - this.M22,
			Z = 0f - this.M23
		};
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x00017150 File Offset: 0x00015350
	public void SetDown(GStruct85 gstruct85_0)
	{
		this.M21 = 0f - gstruct85_0.X;
		this.M22 = 0f - gstruct85_0.Y;
		this.M23 = 0f - gstruct85_0.Z;
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x0008E120 File Offset: 0x0008C320
	public GStruct85 GetRight()
	{
		return new GStruct85
		{
			X = this.M11,
			Y = this.M12,
			Z = this.M13
		};
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x00017188 File Offset: 0x00015388
	public void SetRight(GStruct85 gstruct85_0)
	{
		this.M11 = gstruct85_0.X;
		this.M12 = gstruct85_0.Y;
		this.M13 = gstruct85_0.Z;
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x0008E160 File Offset: 0x0008C360
	public GStruct85 GetLeft()
	{
		return new GStruct85
		{
			X = 0f - this.M11,
			Y = 0f - this.M12,
			Z = 0f - this.M13
		};
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x000171AE File Offset: 0x000153AE
	public void SetLeft(GStruct85 gstruct85_0)
	{
		this.M11 = 0f - gstruct85_0.X;
		this.M12 = 0f - gstruct85_0.Y;
		this.M13 = 0f - gstruct85_0.Z;
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x0008E1B0 File Offset: 0x0008C3B0
	public GStruct85 GetForward()
	{
		return new GStruct85
		{
			X = 0f - this.M31,
			Y = 0f - this.M32,
			Z = 0f - this.M33
		};
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x000171E6 File Offset: 0x000153E6
	public void SetForward(GStruct85 gstruct85_0)
	{
		this.M31 = 0f - gstruct85_0.X;
		this.M32 = 0f - gstruct85_0.Y;
		this.M33 = 0f - gstruct85_0.Z;
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x0008E200 File Offset: 0x0008C400
	public GStruct85 GetBackward()
	{
		return new GStruct85
		{
			X = this.M31,
			Y = this.M32,
			Z = this.M33
		};
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x0001721E File Offset: 0x0001541E
	public void SetBackward(GStruct85 gstruct85_0)
	{
		this.M31 = gstruct85_0.X;
		this.M32 = gstruct85_0.Y;
		this.M33 = gstruct85_0.Z;
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x0008E240 File Offset: 0x0008C440
	public GStruct85 GetTranslation()
	{
		return new GStruct85
		{
			X = this.M41,
			Y = this.M42,
			Z = this.M43
		};
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x00017244 File Offset: 0x00015444
	public void SetTranslation(GStruct85 gstruct85_0)
	{
		this.M41 = gstruct85_0.X;
		this.M42 = gstruct85_0.Y;
		this.M43 = gstruct85_0.Z;
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x0008E280 File Offset: 0x0008C480
	public static GStruct78 CreateBillboard(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2, GStruct85? nullable_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = gstruct85_0.X - gstruct85_1.X;
		gstruct.Y = gstruct85_0.Y - gstruct85_1.Y;
		gstruct.Z = gstruct85_0.Z - gstruct85_1.Z;
		float num = gstruct.LengthSquared();
		if (num < 0.0001f)
		{
			gstruct = ((nullable_0 != null) ? (-nullable_0.Value) : GStruct85.Forward);
		}
		else
		{
			GStruct85.Multiply(ref gstruct, 1f / (float)Math.Sqrt((double)num), out gstruct);
		}
		GStruct85 gstruct2;
		GStruct85.Cross(ref gstruct85_2, ref gstruct, out gstruct2);
		gstruct2.Normalize();
		GStruct85 gstruct3;
		GStruct85.Cross(ref gstruct, ref gstruct2, out gstruct3);
		return new GStruct78
		{
			M11 = gstruct2.X,
			M12 = gstruct2.Y,
			M13 = gstruct2.Z,
			M14 = 0f,
			M21 = gstruct3.X,
			M22 = gstruct3.Y,
			M23 = gstruct3.Z,
			M24 = 0f,
			M31 = gstruct.X,
			M32 = gstruct.Y,
			M33 = gstruct.Z,
			M34 = 0f,
			M41 = gstruct85_0.X,
			M42 = gstruct85_0.Y,
			M43 = gstruct85_0.Z,
			M44 = 1f
		};
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x0008E40C File Offset: 0x0008C60C
	public static void CreateBillboard(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, GStruct85? nullable_0, out GStruct78 gstruct78_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = gstruct85_0.X - gstruct85_1.X;
		gstruct.Y = gstruct85_0.Y - gstruct85_1.Y;
		gstruct.Z = gstruct85_0.Z - gstruct85_1.Z;
		float num = gstruct.LengthSquared();
		if (num < 0.0001f)
		{
			gstruct = ((nullable_0 != null) ? (-nullable_0.Value) : GStruct85.Forward);
		}
		else
		{
			GStruct85.Multiply(ref gstruct, 1f / (float)Math.Sqrt((double)num), out gstruct);
		}
		GStruct85 gstruct2;
		GStruct85.Cross(ref gstruct85_2, ref gstruct, out gstruct2);
		gstruct2.Normalize();
		GStruct85 gstruct3;
		GStruct85.Cross(ref gstruct, ref gstruct2, out gstruct3);
		gstruct78_0.M11 = gstruct2.X;
		gstruct78_0.M12 = gstruct2.Y;
		gstruct78_0.M13 = gstruct2.Z;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = gstruct3.X;
		gstruct78_0.M22 = gstruct3.Y;
		gstruct78_0.M23 = gstruct3.Z;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = gstruct.X;
		gstruct78_0.M32 = gstruct.Y;
		gstruct78_0.M33 = gstruct.Z;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = gstruct85_0.X;
		gstruct78_0.M42 = gstruct85_0.Y;
		gstruct78_0.M43 = gstruct85_0.Z;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x0008E58C File Offset: 0x0008C78C
	public static GStruct78 CreateConstrainedBillboard(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2, GStruct85? nullable_0, GStruct85? nullable_1)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = gstruct85_0.X - gstruct85_1.X;
		gstruct.Y = gstruct85_0.Y - gstruct85_1.Y;
		gstruct.Z = gstruct85_0.Z - gstruct85_1.Z;
		float num = gstruct.LengthSquared();
		if (num < 0.0001f)
		{
			gstruct = ((nullable_0 != null) ? (-nullable_0.Value) : GStruct85.Forward);
		}
		else
		{
			GStruct85.Multiply(ref gstruct, 1f / (float)Math.Sqrt((double)num), out gstruct);
		}
		GStruct85 gstruct2 = gstruct85_2;
		float value;
		GStruct85.Dot(ref gstruct85_2, ref gstruct, out value);
		GStruct85 gstruct3;
		GStruct85 gstruct4;
		if (Math.Abs(value) > 0.99825466f)
		{
			if (nullable_1 != null)
			{
				gstruct3 = nullable_1.Value;
				GStruct85.Dot(ref gstruct85_2, ref gstruct3, out value);
				if (Math.Abs(value) > 0.99825466f)
				{
					value = gstruct85_2.X * GStruct85.Forward.X + gstruct85_2.Y * GStruct85.Forward.Y + gstruct85_2.Z * GStruct85.Forward.Z;
					gstruct3 = ((Math.Abs(value) > 0.99825466f) ? GStruct85.Right : GStruct85.Forward);
				}
			}
			else
			{
				value = gstruct85_2.X * GStruct85.Forward.X + gstruct85_2.Y * GStruct85.Forward.Y + gstruct85_2.Z * GStruct85.Forward.Z;
				gstruct3 = ((Math.Abs(value) > 0.99825466f) ? GStruct85.Right : GStruct85.Forward);
			}
			GStruct85.Cross(ref gstruct85_2, ref gstruct3, out gstruct4);
			gstruct4.Normalize();
			GStruct85.Cross(ref gstruct4, ref gstruct85_2, out gstruct3);
			gstruct3.Normalize();
		}
		else
		{
			GStruct85.Cross(ref gstruct85_2, ref gstruct, out gstruct4);
			gstruct4.Normalize();
			GStruct85.Cross(ref gstruct4, ref gstruct2, out gstruct3);
			gstruct3.Normalize();
		}
		return new GStruct78
		{
			M11 = gstruct4.X,
			M12 = gstruct4.Y,
			M13 = gstruct4.Z,
			M14 = 0f,
			M21 = gstruct2.X,
			M22 = gstruct2.Y,
			M23 = gstruct2.Z,
			M24 = 0f,
			M31 = gstruct3.X,
			M32 = gstruct3.Y,
			M33 = gstruct3.Z,
			M34 = 0f,
			M41 = gstruct85_0.X,
			M42 = gstruct85_0.Y,
			M43 = gstruct85_0.Z,
			M44 = 1f
		};
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x0008E838 File Offset: 0x0008CA38
	public static void CreateConstrainedBillboard(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, GStruct85? nullable_0, GStruct85? nullable_1, out GStruct78 gstruct78_0)
	{
		GStruct85 gstruct = default(GStruct85);
		gstruct.X = gstruct85_0.X - gstruct85_1.X;
		gstruct.Y = gstruct85_0.Y - gstruct85_1.Y;
		gstruct.Z = gstruct85_0.Z - gstruct85_1.Z;
		float num = gstruct.LengthSquared();
		if (num < 0.0001f)
		{
			gstruct = ((nullable_0 != null) ? (-nullable_0.Value) : GStruct85.Forward);
		}
		else
		{
			GStruct85.Multiply(ref gstruct, 1f / (float)Math.Sqrt((double)num), out gstruct);
		}
		GStruct85 gstruct2 = gstruct85_2;
		float value;
		GStruct85.Dot(ref gstruct85_2, ref gstruct, out value);
		GStruct85 gstruct3;
		GStruct85 gstruct4;
		if (Math.Abs(value) > 0.99825466f)
		{
			if (nullable_1 != null)
			{
				gstruct3 = nullable_1.Value;
				GStruct85.Dot(ref gstruct85_2, ref gstruct3, out value);
				if (Math.Abs(value) > 0.99825466f)
				{
					value = gstruct85_2.X * GStruct85.Forward.X + gstruct85_2.Y * GStruct85.Forward.Y + gstruct85_2.Z * GStruct85.Forward.Z;
					gstruct3 = ((Math.Abs(value) > 0.99825466f) ? GStruct85.Right : GStruct85.Forward);
				}
			}
			else
			{
				value = gstruct85_2.X * GStruct85.Forward.X + gstruct85_2.Y * GStruct85.Forward.Y + gstruct85_2.Z * GStruct85.Forward.Z;
				gstruct3 = ((Math.Abs(value) > 0.99825466f) ? GStruct85.Right : GStruct85.Forward);
			}
			GStruct85.Cross(ref gstruct85_2, ref gstruct3, out gstruct4);
			gstruct4.Normalize();
			GStruct85.Cross(ref gstruct4, ref gstruct85_2, out gstruct3);
			gstruct3.Normalize();
		}
		else
		{
			GStruct85.Cross(ref gstruct85_2, ref gstruct, out gstruct4);
			gstruct4.Normalize();
			GStruct85.Cross(ref gstruct4, ref gstruct2, out gstruct3);
			gstruct3.Normalize();
		}
		gstruct78_0.M11 = gstruct4.X;
		gstruct78_0.M12 = gstruct4.Y;
		gstruct78_0.M13 = gstruct4.Z;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = gstruct2.X;
		gstruct78_0.M22 = gstruct2.Y;
		gstruct78_0.M23 = gstruct2.Z;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = gstruct3.X;
		gstruct78_0.M32 = gstruct3.Y;
		gstruct78_0.M33 = gstruct3.Z;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = gstruct85_0.X;
		gstruct78_0.M42 = gstruct85_0.Y;
		gstruct78_0.M43 = gstruct85_0.Z;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x0008EADC File Offset: 0x0008CCDC
	public static GStruct78 CreateTranslation(GStruct85 gstruct85_0)
	{
		return new GStruct78
		{
			M11 = 1f,
			M12 = 0f,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f,
			M22 = 1f,
			M23 = 0f,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f,
			M33 = 1f,
			M34 = 0f,
			M41 = gstruct85_0.X,
			M42 = gstruct85_0.Y,
			M43 = gstruct85_0.Z,
			M44 = 1f
		};
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x0008EBB8 File Offset: 0x0008CDB8
	public static void CreateTranslation(ref GStruct85 gstruct85_0, out GStruct78 gstruct78_0)
	{
		gstruct78_0.M11 = 1f;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = 1f;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = 1f;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = gstruct85_0.X;
		gstruct78_0.M42 = gstruct85_0.Y;
		gstruct78_0.M43 = gstruct85_0.Z;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x0008EC78 File Offset: 0x0008CE78
	public static GStruct78 CreateTranslation(float float_0, float float_1, float float_2)
	{
		return new GStruct78
		{
			M11 = 1f,
			M12 = 0f,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f,
			M22 = 1f,
			M23 = 0f,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f,
			M33 = 1f,
			M34 = 0f,
			M41 = float_0,
			M42 = float_1,
			M43 = float_2,
			M44 = 1f
		};
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x0008ED44 File Offset: 0x0008CF44
	public static void CreateTranslation(float float_0, float float_1, float float_2, out GStruct78 gstruct78_0)
	{
		gstruct78_0.M11 = 1f;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = 1f;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = 1f;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = float_0;
		gstruct78_0.M42 = float_1;
		gstruct78_0.M43 = float_2;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x0008EDF8 File Offset: 0x0008CFF8
	public static GStruct78 CreateScale(float float_0, float float_1, float float_2)
	{
		return new GStruct78
		{
			M11 = float_0,
			M12 = 0f,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f,
			M22 = float_1,
			M23 = 0f,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f,
			M33 = float_2,
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x0008EEC4 File Offset: 0x0008D0C4
	public static void CreateScale(float float_0, float float_1, float float_2, out GStruct78 gstruct78_0)
	{
		gstruct78_0.M11 = float_0;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = float_1;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = float_2;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x0008EF78 File Offset: 0x0008D178
	public static GStruct78 CreateScale(GStruct85 gstruct85_0)
	{
		float x = gstruct85_0.X;
		float y = gstruct85_0.Y;
		float z = gstruct85_0.Z;
		return new GStruct78
		{
			M11 = x,
			M12 = 0f,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f,
			M22 = y,
			M23 = 0f,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f,
			M33 = z,
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x0008F058 File Offset: 0x0008D258
	public static void CreateScale(ref GStruct85 gstruct85_0, out GStruct78 gstruct78_0)
	{
		float x = gstruct85_0.X;
		float y = gstruct85_0.Y;
		float z = gstruct85_0.Z;
		gstruct78_0.M11 = x;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = y;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = z;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x0008F120 File Offset: 0x0008D320
	public static GStruct78 CreateScale(float float_0)
	{
		return new GStruct78
		{
			M11 = float_0,
			M12 = 0f,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f,
			M22 = float_0,
			M23 = 0f,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f,
			M33 = float_0,
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x0008F1EC File Offset: 0x0008D3EC
	public static void CreateScale(float float_0, out GStruct78 gstruct78_0)
	{
		gstruct78_0.M11 = float_0;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = float_0;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = float_0;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x0008F2A0 File Offset: 0x0008D4A0
	public static GStruct78 CreateRotationX(float float_0)
	{
		float num = (float)Math.Cos((double)float_0);
		float num2 = (float)Math.Sin((double)float_0);
		return new GStruct78
		{
			M11 = 1f,
			M12 = 0f,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f,
			M22 = num,
			M23 = num2,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f - num2,
			M33 = num,
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x0008F380 File Offset: 0x0008D580
	public static void CreateRotationX(float float_0, out GStruct78 gstruct78_0)
	{
		float num = (float)Math.Cos((double)float_0);
		float num2 = (float)Math.Sin((double)float_0);
		gstruct78_0.M11 = 1f;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = num;
		gstruct78_0.M23 = num2;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f - num2;
		gstruct78_0.M33 = num;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x0008F448 File Offset: 0x0008D648
	public static GStruct78 CreateRotationY(float float_0)
	{
		float num = (float)Math.Cos((double)float_0);
		float num2 = (float)Math.Sin((double)float_0);
		return new GStruct78
		{
			M11 = num,
			M12 = 0f,
			M13 = 0f - num2,
			M14 = 0f,
			M21 = 0f,
			M22 = 1f,
			M23 = 0f,
			M24 = 0f,
			M31 = num2,
			M32 = 0f,
			M33 = num,
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x0008F528 File Offset: 0x0008D728
	public static void CreateRotationY(float float_0, out GStruct78 gstruct78_0)
	{
		float num = (float)Math.Cos((double)float_0);
		float num2 = (float)Math.Sin((double)float_0);
		gstruct78_0.M11 = num;
		gstruct78_0.M12 = 0f;
		gstruct78_0.M13 = 0f - num2;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f;
		gstruct78_0.M22 = 1f;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = num2;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = num;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x0008F5F0 File Offset: 0x0008D7F0
	public static GStruct78 CreateRotationZ(float float_0)
	{
		float num = (float)Math.Cos((double)float_0);
		float num2 = (float)Math.Sin((double)float_0);
		return new GStruct78
		{
			M11 = num,
			M12 = num2,
			M13 = 0f,
			M14 = 0f,
			M21 = 0f - num2,
			M22 = num,
			M23 = 0f,
			M24 = 0f,
			M31 = 0f,
			M32 = 0f,
			M33 = 1f,
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x0008F6D0 File Offset: 0x0008D8D0
	public static void CreateRotationZ(float float_0, out GStruct78 gstruct78_0)
	{
		float num = (float)Math.Cos((double)float_0);
		float num2 = (float)Math.Sin((double)float_0);
		gstruct78_0.M11 = num;
		gstruct78_0.M12 = num2;
		gstruct78_0.M13 = 0f;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = 0f - num2;
		gstruct78_0.M22 = num;
		gstruct78_0.M23 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = 0f;
		gstruct78_0.M32 = 0f;
		gstruct78_0.M33 = 1f;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x0008F798 File Offset: 0x0008D998
	public static GStruct78 CreateFromAxisAngle(GStruct85 gstruct85_0, float float_0)
	{
		float x = gstruct85_0.X;
		float y = gstruct85_0.Y;
		float z = gstruct85_0.Z;
		float num = (float)Math.Sin((double)float_0);
		float num2 = (float)Math.Cos((double)float_0);
		float num3 = x * x;
		float num4 = y * y;
		float num5 = z * z;
		float num6 = x * y;
		float num7 = x * z;
		float num8 = y * z;
		return new GStruct78
		{
			M11 = num3 + num2 * (1f - num3),
			M12 = num6 - num2 * num6 + num * z,
			M13 = num7 - num2 * num7 - num * y,
			M14 = 0f,
			M21 = num6 - num2 * num6 - num * z,
			M22 = num4 + num2 * (1f - num4),
			M23 = num8 - num2 * num8 + num * x,
			M24 = 0f,
			M31 = num7 - num2 * num7 + num * y,
			M32 = num8 - num2 * num8 - num * x,
			M33 = num5 + num2 * (1f - num5),
			M34 = 0f,
			M41 = 0f,
			M42 = 0f,
			M43 = 0f,
			M44 = 1f
		};
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x0008F8FC File Offset: 0x0008DAFC
	public static void CreateFromAxisAngle(ref GStruct85 gstruct85_0, float float_0, out GStruct78 gstruct78_0)
	{
		float x = gstruct85_0.X;
		float y = gstruct85_0.Y;
		float z = gstruct85_0.Z;
		float num = (float)Math.Sin((double)float_0);
		float num2 = (float)Math.Cos((double)float_0);
		float num3 = x * x;
		float num4 = y * y;
		float num5 = z * z;
		float num6 = x * y;
		float num7 = x * z;
		float num8 = y * z;
		gstruct78_0.M11 = num3 + num2 * (1f - num3);
		gstruct78_0.M12 = num6 - num2 * num6 + num * z;
		gstruct78_0.M13 = num7 - num2 * num7 - num * y;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = num6 - num2 * num6 - num * z;
		gstruct78_0.M22 = num4 + num2 * (1f - num4);
		gstruct78_0.M23 = num8 - num2 * num8 + num * x;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = num7 - num2 * num7 + num * y;
		gstruct78_0.M32 = num8 - num2 * num8 - num * x;
		gstruct78_0.M33 = num5 + num2 * (1f - num5);
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f;
		gstruct78_0.M42 = 0f;
		gstruct78_0.M43 = 0f;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x0008FA44 File Offset: 0x0008DC44
	public static GStruct78 CreatePerspectiveFieldOfView(float float_0, float float_1, float float_2, float float_3)
	{
		if (float_0 <= 0f || float_0 >= 3.1415927f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetOutRangeFieldOfViewMessage(), new object[]
			{
				"fieldOfView"
			}));
		}
		if (float_2 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"nearPlaneDistance"
			}));
		}
		if (float_3 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"farPlaneDistance"
			}));
		}
		if (float_2 >= float_3)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetOppositePlanesMessage());
		}
		float num = 1f / (float)Math.Tan((double)(float_0 * 0.5f));
		float m = num / float_1;
		GStruct78 result = default(GStruct78);
		result.M11 = m;
		float m2 = 0f;
		float num2 = 0f;
		result.M14 = m2;
		float m3 = num2;
		num2 = 0f;
		result.M13 = m3;
		result.M12 = num2;
		result.M22 = num;
		float m4 = 0f;
		num2 = 0f;
		result.M24 = m4;
		float m5 = num2;
		num2 = 0f;
		result.M23 = m5;
		result.M21 = num2;
		float m6 = 0f;
		num2 = 0f;
		result.M32 = m6;
		result.M31 = num2;
		result.M33 = float_3 / (float_2 - float_3);
		result.M34 = -1f;
		float m7 = 0f;
		num2 = 0f;
		result.M44 = m7;
		float m8 = num2;
		num2 = 0f;
		result.M42 = m8;
		result.M41 = num2;
		result.M43 = float_2 * float_3 / (float_2 - float_3);
		return result;
	}

	// Token: 0x06001ADA RID: 6874 RVA: 0x0008FBD4 File Offset: 0x0008DDD4
	public static void CreatePerspectiveFieldOfView(float float_0, float float_1, float float_2, float float_3, out GStruct78 gstruct78_0)
	{
		if (float_0 <= 0f || float_0 >= 3.1415927f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetOutRangeFieldOfViewMessage(), new object[]
			{
				"fieldOfView"
			}));
		}
		if (float_2 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"nearPlaneDistance"
			}));
		}
		if (float_3 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"farPlaneDistance"
			}));
		}
		if (float_2 >= float_3)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetOppositePlanesMessage());
		}
		float num = 1f / (float)Math.Tan((double)(float_0 * 0.5f));
		float m = num / float_1;
		gstruct78_0.M11 = m;
		float m2 = 0f;
		float num2 = 0f;
		gstruct78_0.M14 = m2;
		float m3 = num2;
		num2 = 0f;
		gstruct78_0.M13 = m3;
		gstruct78_0.M12 = num2;
		gstruct78_0.M22 = num;
		float m4 = 0f;
		num2 = 0f;
		gstruct78_0.M24 = m4;
		float m5 = num2;
		num2 = 0f;
		gstruct78_0.M23 = m5;
		gstruct78_0.M21 = num2;
		float m6 = 0f;
		num2 = 0f;
		gstruct78_0.M32 = m6;
		gstruct78_0.M31 = num2;
		gstruct78_0.M33 = float_3 / (float_2 - float_3);
		gstruct78_0.M34 = -1f;
		float m7 = 0f;
		num2 = 0f;
		gstruct78_0.M44 = m7;
		float m8 = num2;
		num2 = 0f;
		gstruct78_0.M42 = m8;
		gstruct78_0.M41 = num2;
		gstruct78_0.M43 = float_2 * float_3 / (float_2 - float_3);
	}

	// Token: 0x06001ADB RID: 6875 RVA: 0x0008FD5C File Offset: 0x0008DF5C
	public static GStruct78 CreatePerspective(float float_0, float float_1, float float_2, float float_3)
	{
		if (float_2 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"nearPlaneDistance"
			}));
		}
		if (float_3 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"farPlaneDistance"
			}));
		}
		if (float_2 >= float_3)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetOppositePlanesMessage());
		}
		GStruct78 result = default(GStruct78);
		result.M11 = 2f * float_2 / float_0;
		float m = 0f;
		float num = 0f;
		result.M14 = m;
		float m2 = num;
		num = 0f;
		result.M13 = m2;
		result.M12 = num;
		result.M22 = 2f * float_2 / float_1;
		float m3 = 0f;
		num = 0f;
		result.M24 = m3;
		float m4 = num;
		num = 0f;
		result.M23 = m4;
		result.M21 = num;
		result.M33 = float_3 / (float_2 - float_3);
		float m5 = 0f;
		num = 0f;
		result.M32 = m5;
		result.M31 = num;
		result.M34 = -1f;
		float m6 = 0f;
		num = 0f;
		result.M44 = m6;
		float m7 = num;
		num = 0f;
		result.M42 = m7;
		result.M41 = num;
		result.M43 = float_2 * float_3 / (float_2 - float_3);
		return result;
	}

	// Token: 0x06001ADC RID: 6876 RVA: 0x0008FEB0 File Offset: 0x0008E0B0
	public static void CreatePerspective(float float_0, float float_1, float float_2, float float_3, out GStruct78 gstruct78_0)
	{
		if (float_2 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"nearPlaneDistance"
			}));
		}
		if (float_3 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"farPlaneDistance"
			}));
		}
		if (float_2 >= float_3)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetOppositePlanesMessage());
		}
		gstruct78_0.M11 = 2f * float_2 / float_0;
		float m = 0f;
		float num = 0f;
		gstruct78_0.M14 = m;
		float m2 = num;
		num = 0f;
		gstruct78_0.M13 = m2;
		gstruct78_0.M12 = num;
		gstruct78_0.M22 = 2f * float_2 / float_1;
		float m3 = 0f;
		num = 0f;
		gstruct78_0.M24 = m3;
		float m4 = num;
		num = 0f;
		gstruct78_0.M23 = m4;
		gstruct78_0.M21 = num;
		gstruct78_0.M33 = float_3 / (float_2 - float_3);
		float m5 = 0f;
		num = 0f;
		gstruct78_0.M32 = m5;
		gstruct78_0.M31 = num;
		gstruct78_0.M34 = -1f;
		float m6 = 0f;
		num = 0f;
		gstruct78_0.M44 = m6;
		float m7 = num;
		num = 0f;
		gstruct78_0.M42 = m7;
		gstruct78_0.M41 = num;
		gstruct78_0.M43 = float_2 * float_3 / (float_2 - float_3);
	}

	// Token: 0x06001ADD RID: 6877 RVA: 0x0008FFFC File Offset: 0x0008E1FC
	public static GStruct78 CreatePerspectiveOffCenter(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5)
	{
		if (float_4 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"nearPlaneDistance"
			}));
		}
		if (float_5 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"farPlaneDistance"
			}));
		}
		if (float_4 >= float_5)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetOppositePlanesMessage());
		}
		GStruct78 result = default(GStruct78);
		result.M11 = 2f * float_4 / (float_1 - float_0);
		float m = 0f;
		float num = 0f;
		result.M14 = m;
		float m2 = num;
		num = 0f;
		result.M13 = m2;
		result.M12 = num;
		result.M22 = 2f * float_4 / (float_3 - float_2);
		float m3 = 0f;
		num = 0f;
		result.M24 = m3;
		float m4 = num;
		num = 0f;
		result.M23 = m4;
		result.M21 = num;
		result.M31 = (float_0 + float_1) / (float_1 - float_0);
		result.M32 = (float_3 + float_2) / (float_3 - float_2);
		result.M33 = float_5 / (float_4 - float_5);
		result.M34 = -1f;
		result.M43 = float_4 * float_5 / (float_4 - float_5);
		float m5 = 0f;
		num = 0f;
		result.M44 = m5;
		float m6 = num;
		num = 0f;
		result.M42 = m6;
		result.M41 = num;
		return result;
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x00090164 File Offset: 0x0008E364
	public static void CreatePerspectiveOffCenter(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5, out GStruct78 gstruct78_0)
	{
		if (float_4 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"nearPlaneDistance"
			}));
		}
		if (float_5 <= 0f)
		{
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, GClass390.GetNegativePlaneDistanceMessage(), new object[]
			{
				"farPlaneDistance"
			}));
		}
		if (float_4 >= float_5)
		{
			throw new ArgumentOutOfRangeException(GClass390.GetOppositePlanesMessage());
		}
		gstruct78_0.M11 = 2f * float_4 / (float_1 - float_0);
		float m = 0f;
		float num = 0f;
		gstruct78_0.M14 = m;
		float m2 = num;
		num = 0f;
		gstruct78_0.M13 = m2;
		gstruct78_0.M12 = num;
		gstruct78_0.M22 = 2f * float_4 / (float_3 - float_2);
		float m3 = 0f;
		num = 0f;
		gstruct78_0.M24 = m3;
		float m4 = num;
		num = 0f;
		gstruct78_0.M23 = m4;
		gstruct78_0.M21 = num;
		gstruct78_0.M31 = (float_0 + float_1) / (float_1 - float_0);
		gstruct78_0.M32 = (float_3 + float_2) / (float_3 - float_2);
		gstruct78_0.M33 = float_5 / (float_4 - float_5);
		gstruct78_0.M34 = -1f;
		gstruct78_0.M43 = float_4 * float_5 / (float_4 - float_5);
		float m5 = 0f;
		num = 0f;
		gstruct78_0.M44 = m5;
		float m6 = num;
		num = 0f;
		gstruct78_0.M42 = m6;
		gstruct78_0.M41 = num;
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x000902C4 File Offset: 0x0008E4C4
	public static GStruct78 CreateOrthographic(float float_0, float float_1, float float_2, float float_3)
	{
		GStruct78 result = default(GStruct78);
		result.M11 = 2f / float_0;
		float m = 0f;
		float num = 0f;
		result.M14 = m;
		float m2 = num;
		num = 0f;
		result.M13 = m2;
		result.M12 = num;
		result.M22 = 2f / float_1;
		float m3 = 0f;
		num = 0f;
		result.M24 = m3;
		float m4 = num;
		num = 0f;
		result.M23 = m4;
		result.M21 = num;
		result.M33 = 1f / (float_2 - float_3);
		float m5 = 0f;
		num = 0f;
		result.M34 = m5;
		float m6 = num;
		num = 0f;
		result.M32 = m6;
		result.M31 = num;
		float m7 = 0f;
		num = 0f;
		result.M42 = m7;
		result.M41 = num;
		result.M43 = float_2 / (float_2 - float_3);
		result.M44 = 1f;
		return result;
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x000903B0 File Offset: 0x0008E5B0
	public static void CreateOrthographic(float float_0, float float_1, float float_2, float float_3, out GStruct78 gstruct78_0)
	{
		gstruct78_0.M11 = 2f / float_0;
		float m = 0f;
		float num = 0f;
		gstruct78_0.M14 = m;
		float m2 = num;
		num = 0f;
		gstruct78_0.M13 = m2;
		gstruct78_0.M12 = num;
		gstruct78_0.M22 = 2f / float_1;
		float m3 = 0f;
		num = 0f;
		gstruct78_0.M24 = m3;
		float m4 = num;
		num = 0f;
		gstruct78_0.M23 = m4;
		gstruct78_0.M21 = num;
		gstruct78_0.M33 = 1f / (float_2 - float_3);
		float m5 = 0f;
		num = 0f;
		gstruct78_0.M34 = m5;
		float m6 = num;
		num = 0f;
		gstruct78_0.M32 = m6;
		gstruct78_0.M31 = num;
		float m7 = 0f;
		num = 0f;
		gstruct78_0.M42 = m7;
		gstruct78_0.M41 = num;
		gstruct78_0.M43 = float_2 / (float_2 - float_3);
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x00090494 File Offset: 0x0008E694
	public static GStruct78 CreateOrthographicOffCenter(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5)
	{
		GStruct78 result = default(GStruct78);
		result.M11 = 2f / (float_1 - float_0);
		float m = 0f;
		float num = 0f;
		result.M14 = m;
		float m2 = num;
		num = 0f;
		result.M13 = m2;
		result.M12 = num;
		result.M22 = 2f / (float_3 - float_2);
		float m3 = 0f;
		num = 0f;
		result.M24 = m3;
		float m4 = num;
		num = 0f;
		result.M23 = m4;
		result.M21 = num;
		result.M33 = 1f / (float_4 - float_5);
		float m5 = 0f;
		num = 0f;
		result.M34 = m5;
		float m6 = num;
		num = 0f;
		result.M32 = m6;
		result.M31 = num;
		result.M41 = (float_0 + float_1) / (float_0 - float_1);
		result.M42 = (float_3 + float_2) / (float_2 - float_3);
		result.M43 = float_4 / (float_4 - float_5);
		result.M44 = 1f;
		return result;
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x0009058C File Offset: 0x0008E78C
	public static void CreateOrthographicOffCenter(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5, out GStruct78 gstruct78_0)
	{
		gstruct78_0.M11 = 2f / (float_1 - float_0);
		float m = 0f;
		float num = 0f;
		gstruct78_0.M14 = m;
		float m2 = num;
		num = 0f;
		gstruct78_0.M13 = m2;
		gstruct78_0.M12 = num;
		gstruct78_0.M22 = 2f / (float_3 - float_2);
		float m3 = 0f;
		num = 0f;
		gstruct78_0.M24 = m3;
		float m4 = num;
		num = 0f;
		gstruct78_0.M23 = m4;
		gstruct78_0.M21 = num;
		gstruct78_0.M33 = 1f / (float_4 - float_5);
		float m5 = 0f;
		num = 0f;
		gstruct78_0.M34 = m5;
		float m6 = num;
		num = 0f;
		gstruct78_0.M32 = m6;
		gstruct78_0.M31 = num;
		gstruct78_0.M41 = (float_0 + float_1) / (float_0 - float_1);
		gstruct78_0.M42 = (float_3 + float_2) / (float_2 - float_3);
		gstruct78_0.M43 = float_4 / (float_4 - float_5);
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x0009067C File Offset: 0x0008E87C
	public static GStruct78 CreateLookAt(GStruct85 gstruct85_0, GStruct85 gstruct85_1, GStruct85 gstruct85_2)
	{
		GStruct85 gstruct = GStruct85.Normalize(gstruct85_0 - gstruct85_1);
		GStruct85 gstruct2 = GStruct85.Normalize(GStruct85.Cross(gstruct85_2, gstruct));
		GStruct85 gstruct3 = GStruct85.Cross(gstruct, gstruct2);
		return new GStruct78
		{
			M11 = gstruct2.X,
			M12 = gstruct3.X,
			M13 = gstruct.X,
			M14 = 0f,
			M21 = gstruct2.Y,
			M22 = gstruct3.Y,
			M23 = gstruct.Y,
			M24 = 0f,
			M31 = gstruct2.Z,
			M32 = gstruct3.Z,
			M33 = gstruct.Z,
			M34 = 0f,
			M41 = 0f - GStruct85.Dot(gstruct2, gstruct85_0),
			M42 = 0f - GStruct85.Dot(gstruct3, gstruct85_0),
			M43 = 0f - GStruct85.Dot(gstruct, gstruct85_0),
			M44 = 1f
		};
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x00090798 File Offset: 0x0008E998
	public static void CreateLookAt(ref GStruct85 gstruct85_0, ref GStruct85 gstruct85_1, ref GStruct85 gstruct85_2, out GStruct78 gstruct78_0)
	{
		GStruct85 gstruct = GStruct85.Normalize(gstruct85_0 - gstruct85_1);
		GStruct85 gstruct2 = GStruct85.Normalize(GStruct85.Cross(gstruct85_2, gstruct));
		GStruct85 gstruct3 = GStruct85.Cross(gstruct, gstruct2);
		gstruct78_0.M11 = gstruct2.X;
		gstruct78_0.M12 = gstruct3.X;
		gstruct78_0.M13 = gstruct.X;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = gstruct2.Y;
		gstruct78_0.M22 = gstruct3.Y;
		gstruct78_0.M23 = gstruct.Y;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = gstruct2.Z;
		gstruct78_0.M32 = gstruct3.Z;
		gstruct78_0.M33 = gstruct.Z;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = 0f - GStruct85.Dot(gstruct2, gstruct85_0);
		gstruct78_0.M42 = 0f - GStruct85.Dot(gstruct3, gstruct85_0);
		gstruct78_0.M43 = 0f - GStruct85.Dot(gstruct, gstruct85_0);
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000908B8 File Offset: 0x0008EAB8
	public static GStruct78 CreateShadow(GStruct85 gstruct85_0, GStruct81 gstruct81_0)
	{
		GStruct81 gstruct;
		GStruct81.Normalize(ref gstruct81_0, out gstruct);
		float num = gstruct.Normal.X * gstruct85_0.X + gstruct.Normal.Y * gstruct85_0.Y + gstruct.Normal.Z * gstruct85_0.Z;
		float num2 = 0f - gstruct.Normal.X;
		float num3 = 0f - gstruct.Normal.Y;
		float num4 = 0f - gstruct.Normal.Z;
		float num5 = 0f - gstruct.D;
		return new GStruct78
		{
			M11 = num2 * gstruct85_0.X + num,
			M21 = num3 * gstruct85_0.X,
			M31 = num4 * gstruct85_0.X,
			M41 = num5 * gstruct85_0.X,
			M12 = num2 * gstruct85_0.Y,
			M22 = num3 * gstruct85_0.Y + num,
			M32 = num4 * gstruct85_0.Y,
			M42 = num5 * gstruct85_0.Y,
			M13 = num2 * gstruct85_0.Z,
			M23 = num3 * gstruct85_0.Z,
			M33 = num4 * gstruct85_0.Z + num,
			M43 = num5 * gstruct85_0.Z,
			M14 = 0f,
			M24 = 0f,
			M34 = 0f,
			M44 = num
		};
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x00090A44 File Offset: 0x0008EC44
	public static void CreateShadow(ref GStruct85 gstruct85_0, ref GStruct81 gstruct81_0, out GStruct78 gstruct78_0)
	{
		GStruct81 gstruct;
		GStruct81.Normalize(ref gstruct81_0, out gstruct);
		float num = gstruct.Normal.X * gstruct85_0.X + gstruct.Normal.Y * gstruct85_0.Y + gstruct.Normal.Z * gstruct85_0.Z;
		float num2 = 0f - gstruct.Normal.X;
		float num3 = 0f - gstruct.Normal.Y;
		float num4 = 0f - gstruct.Normal.Z;
		float num5 = 0f - gstruct.D;
		gstruct78_0.M11 = num2 * gstruct85_0.X + num;
		gstruct78_0.M21 = num3 * gstruct85_0.X;
		gstruct78_0.M31 = num4 * gstruct85_0.X;
		gstruct78_0.M41 = num5 * gstruct85_0.X;
		gstruct78_0.M12 = num2 * gstruct85_0.Y;
		gstruct78_0.M22 = num3 * gstruct85_0.Y + num;
		gstruct78_0.M32 = num4 * gstruct85_0.Y;
		gstruct78_0.M42 = num5 * gstruct85_0.Y;
		gstruct78_0.M13 = num2 * gstruct85_0.Z;
		gstruct78_0.M23 = num3 * gstruct85_0.Z;
		gstruct78_0.M33 = num4 * gstruct85_0.Z + num;
		gstruct78_0.M43 = num5 * gstruct85_0.Z;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M44 = num;
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x00090BB4 File Offset: 0x0008EDB4
	public static GStruct78 CreateReflection(GStruct81 gstruct81_0)
	{
		gstruct81_0.Normalize();
		float x = gstruct81_0.Normal.X;
		float y = gstruct81_0.Normal.Y;
		float z = gstruct81_0.Normal.Z;
		float num = -2f * x;
		float num2 = -2f * y;
		float num3 = -2f * z;
		return new GStruct78
		{
			M11 = num * x + 1f,
			M12 = num2 * x,
			M13 = num3 * x,
			M14 = 0f,
			M21 = num * y,
			M22 = num2 * y + 1f,
			M23 = num3 * y,
			M24 = 0f,
			M31 = num * z,
			M32 = num2 * z,
			M33 = num3 * z + 1f,
			M34 = 0f,
			M41 = num * gstruct81_0.D,
			M42 = num2 * gstruct81_0.D,
			M43 = num3 * gstruct81_0.D,
			M44 = 1f
		};
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x00090CE4 File Offset: 0x0008EEE4
	public static void CreateReflection(ref GStruct81 gstruct81_0, out GStruct78 gstruct78_0)
	{
		GStruct81 gstruct;
		GStruct81.Normalize(ref gstruct81_0, out gstruct);
		gstruct81_0.Normalize();
		float x = gstruct.Normal.X;
		float y = gstruct.Normal.Y;
		float z = gstruct.Normal.Z;
		float num = -2f * x;
		float num2 = -2f * y;
		float num3 = -2f * z;
		gstruct78_0.M11 = num * x + 1f;
		gstruct78_0.M12 = num2 * x;
		gstruct78_0.M13 = num3 * x;
		gstruct78_0.M14 = 0f;
		gstruct78_0.M21 = num * y;
		gstruct78_0.M22 = num2 * y + 1f;
		gstruct78_0.M23 = num3 * y;
		gstruct78_0.M24 = 0f;
		gstruct78_0.M31 = num * z;
		gstruct78_0.M32 = num2 * z;
		gstruct78_0.M33 = num3 * z + 1f;
		gstruct78_0.M34 = 0f;
		gstruct78_0.M41 = num * gstruct.D;
		gstruct78_0.M42 = num2 * gstruct.D;
		gstruct78_0.M43 = num3 * gstruct.D;
		gstruct78_0.M44 = 1f;
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x00090E04 File Offset: 0x0008F004
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Concat(new string[]
		{
			"{ ",
			string.Format(currentCulture, "{{M11:{0} M12:{1} M13:{2} M14:{3}}} ", new object[]
			{
				this.M11.ToString(currentCulture),
				this.M12.ToString(currentCulture),
				this.M13.ToString(currentCulture),
				this.M14.ToString(currentCulture)
			}),
			string.Format(currentCulture, "{{M21:{0} M22:{1} M23:{2} M24:{3}}} ", new object[]
			{
				this.M21.ToString(currentCulture),
				this.M22.ToString(currentCulture),
				this.M23.ToString(currentCulture),
				this.M24.ToString(currentCulture)
			}),
			string.Format(currentCulture, "{{M31:{0} M32:{1} M33:{2} M34:{3}}} ", new object[]
			{
				this.M31.ToString(currentCulture),
				this.M32.ToString(currentCulture),
				this.M33.ToString(currentCulture),
				this.M34.ToString(currentCulture)
			}),
			string.Format(currentCulture, "{{M41:{0} M42:{1} M43:{2} M44:{3}}} ", new object[]
			{
				this.M41.ToString(currentCulture),
				this.M42.ToString(currentCulture),
				this.M43.ToString(currentCulture),
				this.M44.ToString(currentCulture)
			}),
			"}"
		});
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x00090F74 File Offset: 0x0008F174
	public bool Equals(GStruct78 other)
	{
		return this.M11 == other.M11 && this.M22 == other.M22 && this.M33 == other.M33 && this.M44 == other.M44 && this.M12 == other.M12 && this.M13 == other.M13 && this.M14 == other.M14 && this.M21 == other.M21 && this.M23 == other.M23 && this.M24 == other.M24 && this.M31 == other.M31 && this.M32 == other.M32 && this.M34 == other.M34 && this.M41 == other.M41 && this.M42 == other.M42 && this.M43 == other.M43;
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x00091078 File Offset: 0x0008F278
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct78)
		{
			result = this.Equals((GStruct78)obj);
		}
		return result;
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000910A0 File Offset: 0x0008F2A0
	public override int GetHashCode()
	{
		return this.M11.GetHashCode() + this.M12.GetHashCode() + this.M13.GetHashCode() + this.M14.GetHashCode() + this.M21.GetHashCode() + this.M22.GetHashCode() + this.M23.GetHashCode() + this.M24.GetHashCode() + this.M31.GetHashCode() + this.M32.GetHashCode() + this.M33.GetHashCode() + this.M34.GetHashCode() + this.M41.GetHashCode() + this.M42.GetHashCode() + this.M43.GetHashCode() + this.M44.GetHashCode();
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x0009116C File Offset: 0x0008F36C
	public static GStruct78 Transpose(GStruct78 gstruct78_0)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11,
			M12 = gstruct78_0.M21,
			M13 = gstruct78_0.M31,
			M14 = gstruct78_0.M41,
			M21 = gstruct78_0.M12,
			M22 = gstruct78_0.M22,
			M23 = gstruct78_0.M32,
			M24 = gstruct78_0.M42,
			M31 = gstruct78_0.M13,
			M32 = gstruct78_0.M23,
			M33 = gstruct78_0.M33,
			M34 = gstruct78_0.M43,
			M41 = gstruct78_0.M14,
			M42 = gstruct78_0.M24,
			M43 = gstruct78_0.M34,
			M44 = gstruct78_0.M44
		};
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x00091254 File Offset: 0x0008F454
	public static void Transpose(ref GStruct78 gstruct78_0, out GStruct78 gstruct78_1)
	{
		float m = gstruct78_0.M11;
		float m2 = gstruct78_0.M12;
		float m3 = gstruct78_0.M13;
		float m4 = gstruct78_0.M14;
		float m5 = gstruct78_0.M21;
		float m6 = gstruct78_0.M22;
		float m7 = gstruct78_0.M23;
		float m8 = gstruct78_0.M24;
		float m9 = gstruct78_0.M31;
		float m10 = gstruct78_0.M32;
		float m11 = gstruct78_0.M33;
		float m12 = gstruct78_0.M34;
		float m13 = gstruct78_0.M41;
		float m14 = gstruct78_0.M42;
		float m15 = gstruct78_0.M43;
		float m16 = gstruct78_0.M44;
		gstruct78_1.M11 = m;
		gstruct78_1.M12 = m5;
		gstruct78_1.M13 = m9;
		gstruct78_1.M14 = m13;
		gstruct78_1.M21 = m2;
		gstruct78_1.M22 = m6;
		gstruct78_1.M23 = m10;
		gstruct78_1.M24 = m14;
		gstruct78_1.M31 = m3;
		gstruct78_1.M32 = m7;
		gstruct78_1.M33 = m11;
		gstruct78_1.M34 = m15;
		gstruct78_1.M41 = m4;
		gstruct78_1.M42 = m8;
		gstruct78_1.M43 = m12;
		gstruct78_1.M44 = m16;
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x0009135C File Offset: 0x0008F55C
	public float Determinant()
	{
		float m = this.M11;
		float m2 = this.M12;
		float m3 = this.M13;
		float m4 = this.M14;
		float m5 = this.M21;
		float m6 = this.M22;
		float m7 = this.M23;
		float m8 = this.M24;
		float m9 = this.M31;
		float m10 = this.M32;
		float m11 = this.M33;
		float m12 = this.M34;
		float m13 = this.M41;
		float m14 = this.M42;
		float m15 = this.M43;
		float m16 = this.M44;
		float num = m11 * m16 - m12 * m15;
		float num2 = m10 * m16 - m12 * m14;
		float num3 = m10 * m15 - m11 * m14;
		float num4 = m9 * m16 - m12 * m13;
		float num5 = m9 * m15 - m11 * m13;
		float num6 = m9 * m14 - m10 * m13;
		return m * (m6 * num - m7 * num2 + m8 * num3) - m2 * (m5 * num - m7 * num4 + m8 * num5) + m3 * (m5 * num2 - m6 * num4 + m8 * num6) - m4 * (m5 * num3 - m6 * num5 + m7 * num6);
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x00091478 File Offset: 0x0008F678
	public static GStruct78 Invert(GStruct78 gstruct78_0)
	{
		float m = gstruct78_0.M11;
		float m2 = gstruct78_0.M12;
		float m3 = gstruct78_0.M13;
		float m4 = gstruct78_0.M14;
		float m5 = gstruct78_0.M21;
		float m6 = gstruct78_0.M22;
		float m7 = gstruct78_0.M23;
		float m8 = gstruct78_0.M24;
		float m9 = gstruct78_0.M31;
		float m10 = gstruct78_0.M32;
		float m11 = gstruct78_0.M33;
		float m12 = gstruct78_0.M34;
		float m13 = gstruct78_0.M41;
		float m14 = gstruct78_0.M42;
		float m15 = gstruct78_0.M43;
		float m16 = gstruct78_0.M44;
		float num = m11 * m16 - m12 * m15;
		float num2 = m10 * m16 - m12 * m14;
		float num3 = m10 * m15 - m11 * m14;
		float num4 = m9 * m16 - m12 * m13;
		float num5 = m9 * m15 - m11 * m13;
		float num6 = m9 * m14 - m10 * m13;
		float num7 = m6 * num - m7 * num2 + m8 * num3;
		float num8 = 0f - (m5 * num - m7 * num4 + m8 * num5);
		float num9 = m5 * num2 - m6 * num4 + m8 * num6;
		float num10 = 0f - (m5 * num3 - m6 * num5 + m7 * num6);
		float num11 = 1f / (m * num7 + m2 * num8 + m3 * num9 + m4 * num10);
		GStruct78 result = default(GStruct78);
		result.M11 = num7 * num11;
		result.M21 = num8 * num11;
		result.M31 = num9 * num11;
		result.M41 = num10 * num11;
		result.M12 = (0f - (m2 * num - m3 * num2 + m4 * num3)) * num11;
		result.M22 = (m * num - m3 * num4 + m4 * num5) * num11;
		result.M32 = (0f - (m * num2 - m2 * num4 + m4 * num6)) * num11;
		result.M42 = (m * num3 - m2 * num5 + m3 * num6) * num11;
		float num12 = m7 * m16 - m8 * m15;
		float num13 = m6 * m16 - m8 * m14;
		float num14 = m6 * m15 - m7 * m14;
		float num15 = m5 * m16 - m8 * m13;
		float num16 = m5 * m15 - m7 * m13;
		float num17 = m5 * m14 - m6 * m13;
		result.M13 = (m2 * num12 - m3 * num13 + m4 * num14) * num11;
		result.M23 = (0f - (m * num12 - m3 * num15 + m4 * num16)) * num11;
		result.M33 = (m * num13 - m2 * num15 + m4 * num17) * num11;
		result.M43 = (0f - (m * num14 - m2 * num16 + m3 * num17)) * num11;
		float num18 = m7 * m12 - m8 * m11;
		float num19 = m6 * m12 - m8 * m10;
		float num20 = m6 * m11 - m7 * m10;
		float num21 = m5 * m12 - m8 * m9;
		float num22 = m5 * m11 - m7 * m9;
		float num23 = m5 * m10 - m6 * m9;
		result.M14 = (0f - (m2 * num18 - m3 * num19 + m4 * num20)) * num11;
		result.M24 = (m * num18 - m3 * num21 + m4 * num22) * num11;
		result.M34 = (0f - (m * num19 - m2 * num21 + m4 * num23)) * num11;
		result.M44 = (m * num20 - m2 * num22 + m3 * num23) * num11;
		return result;
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000917DC File Offset: 0x0008F9DC
	public static void Invert(ref GStruct78 gstruct78_0, out GStruct78 gstruct78_1)
	{
		float m = gstruct78_0.M11;
		float m2 = gstruct78_0.M12;
		float m3 = gstruct78_0.M13;
		float m4 = gstruct78_0.M14;
		float m5 = gstruct78_0.M21;
		float m6 = gstruct78_0.M22;
		float m7 = gstruct78_0.M23;
		float m8 = gstruct78_0.M24;
		float m9 = gstruct78_0.M31;
		float m10 = gstruct78_0.M32;
		float m11 = gstruct78_0.M33;
		float m12 = gstruct78_0.M34;
		float m13 = gstruct78_0.M41;
		float m14 = gstruct78_0.M42;
		float m15 = gstruct78_0.M43;
		float m16 = gstruct78_0.M44;
		float num = m11 * m16 - m12 * m15;
		float num2 = m10 * m16 - m12 * m14;
		float num3 = m10 * m15 - m11 * m14;
		float num4 = m9 * m16 - m12 * m13;
		float num5 = m9 * m15 - m11 * m13;
		float num6 = m9 * m14 - m10 * m13;
		float num7 = m6 * num - m7 * num2 + m8 * num3;
		float num8 = 0f - (m5 * num - m7 * num4 + m8 * num5);
		float num9 = m5 * num2 - m6 * num4 + m8 * num6;
		float num10 = 0f - (m5 * num3 - m6 * num5 + m7 * num6);
		float num11 = 1f / (m * num7 + m2 * num8 + m3 * num9 + m4 * num10);
		gstruct78_1.M11 = num7 * num11;
		gstruct78_1.M21 = num8 * num11;
		gstruct78_1.M31 = num9 * num11;
		gstruct78_1.M41 = num10 * num11;
		gstruct78_1.M12 = (0f - (m2 * num - m3 * num2 + m4 * num3)) * num11;
		gstruct78_1.M22 = (m * num - m3 * num4 + m4 * num5) * num11;
		gstruct78_1.M32 = (0f - (m * num2 - m2 * num4 + m4 * num6)) * num11;
		gstruct78_1.M42 = (m * num3 - m2 * num5 + m3 * num6) * num11;
		float num12 = m7 * m16 - m8 * m15;
		float num13 = m6 * m16 - m8 * m14;
		float num14 = m6 * m15 - m7 * m14;
		float num15 = m5 * m16 - m8 * m13;
		float num16 = m5 * m15 - m7 * m13;
		float num17 = m5 * m14 - m6 * m13;
		gstruct78_1.M13 = (m2 * num12 - m3 * num13 + m4 * num14) * num11;
		gstruct78_1.M23 = (0f - (m * num12 - m3 * num15 + m4 * num16)) * num11;
		gstruct78_1.M33 = (m * num13 - m2 * num15 + m4 * num17) * num11;
		gstruct78_1.M43 = (0f - (m * num14 - m2 * num16 + m3 * num17)) * num11;
		float num18 = m7 * m12 - m8 * m11;
		float num19 = m6 * m12 - m8 * m10;
		float num20 = m6 * m11 - m7 * m10;
		float num21 = m5 * m12 - m8 * m9;
		float num22 = m5 * m11 - m7 * m9;
		float num23 = m5 * m10 - m6 * m9;
		gstruct78_1.M14 = (0f - (m2 * num18 - m3 * num19 + m4 * num20)) * num11;
		gstruct78_1.M24 = (m * num18 - m3 * num21 + m4 * num22) * num11;
		gstruct78_1.M34 = (0f - (m * num19 - m2 * num21 + m4 * num23)) * num11;
		gstruct78_1.M44 = (m * num20 - m2 * num22 + m3 * num23) * num11;
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x00091B28 File Offset: 0x0008FD28
	public static GStruct78 Lerp(GStruct78 gstruct78_0, GStruct78 gstruct78_1, float float_0)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 + (gstruct78_1.M11 - gstruct78_0.M11) * float_0,
			M12 = gstruct78_0.M12 + (gstruct78_1.M12 - gstruct78_0.M12) * float_0,
			M13 = gstruct78_0.M13 + (gstruct78_1.M13 - gstruct78_0.M13) * float_0,
			M14 = gstruct78_0.M14 + (gstruct78_1.M14 - gstruct78_0.M14) * float_0,
			M21 = gstruct78_0.M21 + (gstruct78_1.M21 - gstruct78_0.M21) * float_0,
			M22 = gstruct78_0.M22 + (gstruct78_1.M22 - gstruct78_0.M22) * float_0,
			M23 = gstruct78_0.M23 + (gstruct78_1.M23 - gstruct78_0.M23) * float_0,
			M24 = gstruct78_0.M24 + (gstruct78_1.M24 - gstruct78_0.M24) * float_0,
			M31 = gstruct78_0.M31 + (gstruct78_1.M31 - gstruct78_0.M31) * float_0,
			M32 = gstruct78_0.M32 + (gstruct78_1.M32 - gstruct78_0.M32) * float_0,
			M33 = gstruct78_0.M33 + (gstruct78_1.M33 - gstruct78_0.M33) * float_0,
			M34 = gstruct78_0.M34 + (gstruct78_1.M34 - gstruct78_0.M34) * float_0,
			M41 = gstruct78_0.M41 + (gstruct78_1.M41 - gstruct78_0.M41) * float_0,
			M42 = gstruct78_0.M42 + (gstruct78_1.M42 - gstruct78_0.M42) * float_0,
			M43 = gstruct78_0.M43 + (gstruct78_1.M43 - gstruct78_0.M43) * float_0,
			M44 = gstruct78_0.M44 + (gstruct78_1.M44 - gstruct78_0.M44) * float_0
		};
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x00091D10 File Offset: 0x0008FF10
	public static void Lerp(ref GStruct78 gstruct78_0, ref GStruct78 gstruct78_1, float float_0, out GStruct78 gstruct78_2)
	{
		gstruct78_2.M11 = gstruct78_0.M11 + (gstruct78_1.M11 - gstruct78_0.M11) * float_0;
		gstruct78_2.M12 = gstruct78_0.M12 + (gstruct78_1.M12 - gstruct78_0.M12) * float_0;
		gstruct78_2.M13 = gstruct78_0.M13 + (gstruct78_1.M13 - gstruct78_0.M13) * float_0;
		gstruct78_2.M14 = gstruct78_0.M14 + (gstruct78_1.M14 - gstruct78_0.M14) * float_0;
		gstruct78_2.M21 = gstruct78_0.M21 + (gstruct78_1.M21 - gstruct78_0.M21) * float_0;
		gstruct78_2.M22 = gstruct78_0.M22 + (gstruct78_1.M22 - gstruct78_0.M22) * float_0;
		gstruct78_2.M23 = gstruct78_0.M23 + (gstruct78_1.M23 - gstruct78_0.M23) * float_0;
		gstruct78_2.M24 = gstruct78_0.M24 + (gstruct78_1.M24 - gstruct78_0.M24) * float_0;
		gstruct78_2.M31 = gstruct78_0.M31 + (gstruct78_1.M31 - gstruct78_0.M31) * float_0;
		gstruct78_2.M32 = gstruct78_0.M32 + (gstruct78_1.M32 - gstruct78_0.M32) * float_0;
		gstruct78_2.M33 = gstruct78_0.M33 + (gstruct78_1.M33 - gstruct78_0.M33) * float_0;
		gstruct78_2.M34 = gstruct78_0.M34 + (gstruct78_1.M34 - gstruct78_0.M34) * float_0;
		gstruct78_2.M41 = gstruct78_0.M41 + (gstruct78_1.M41 - gstruct78_0.M41) * float_0;
		gstruct78_2.M42 = gstruct78_0.M42 + (gstruct78_1.M42 - gstruct78_0.M42) * float_0;
		gstruct78_2.M43 = gstruct78_0.M43 + (gstruct78_1.M43 - gstruct78_0.M43) * float_0;
		gstruct78_2.M44 = gstruct78_0.M44 + (gstruct78_1.M44 - gstruct78_0.M44) * float_0;
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x00091EE0 File Offset: 0x000900E0
	public static GStruct78 Negate(GStruct78 gstruct78_0)
	{
		return new GStruct78
		{
			M11 = 0f - gstruct78_0.M11,
			M12 = 0f - gstruct78_0.M12,
			M13 = 0f - gstruct78_0.M13,
			M14 = 0f - gstruct78_0.M14,
			M21 = 0f - gstruct78_0.M21,
			M22 = 0f - gstruct78_0.M22,
			M23 = 0f - gstruct78_0.M23,
			M24 = 0f - gstruct78_0.M24,
			M31 = 0f - gstruct78_0.M31,
			M32 = 0f - gstruct78_0.M32,
			M33 = 0f - gstruct78_0.M33,
			M34 = 0f - gstruct78_0.M34,
			M41 = 0f - gstruct78_0.M41,
			M42 = 0f - gstruct78_0.M42,
			M43 = 0f - gstruct78_0.M43,
			M44 = 0f - gstruct78_0.M44
		};
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x00092028 File Offset: 0x00090228
	public static void Negate(ref GStruct78 gstruct78_0, out GStruct78 gstruct78_1)
	{
		gstruct78_1.M11 = 0f - gstruct78_0.M11;
		gstruct78_1.M12 = 0f - gstruct78_0.M12;
		gstruct78_1.M13 = 0f - gstruct78_0.M13;
		gstruct78_1.M14 = 0f - gstruct78_0.M14;
		gstruct78_1.M21 = 0f - gstruct78_0.M21;
		gstruct78_1.M22 = 0f - gstruct78_0.M22;
		gstruct78_1.M23 = 0f - gstruct78_0.M23;
		gstruct78_1.M24 = 0f - gstruct78_0.M24;
		gstruct78_1.M31 = 0f - gstruct78_0.M31;
		gstruct78_1.M32 = 0f - gstruct78_0.M32;
		gstruct78_1.M33 = 0f - gstruct78_0.M33;
		gstruct78_1.M34 = 0f - gstruct78_0.M34;
		gstruct78_1.M41 = 0f - gstruct78_0.M41;
		gstruct78_1.M42 = 0f - gstruct78_0.M42;
		gstruct78_1.M43 = 0f - gstruct78_0.M43;
		gstruct78_1.M44 = 0f - gstruct78_0.M44;
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x00092158 File Offset: 0x00090358
	public static GStruct78 Add(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 + gstruct78_1.M11,
			M12 = gstruct78_0.M12 + gstruct78_1.M12,
			M13 = gstruct78_0.M13 + gstruct78_1.M13,
			M14 = gstruct78_0.M14 + gstruct78_1.M14,
			M21 = gstruct78_0.M21 + gstruct78_1.M21,
			M22 = gstruct78_0.M22 + gstruct78_1.M22,
			M23 = gstruct78_0.M23 + gstruct78_1.M23,
			M24 = gstruct78_0.M24 + gstruct78_1.M24,
			M31 = gstruct78_0.M31 + gstruct78_1.M31,
			M32 = gstruct78_0.M32 + gstruct78_1.M32,
			M33 = gstruct78_0.M33 + gstruct78_1.M33,
			M34 = gstruct78_0.M34 + gstruct78_1.M34,
			M41 = gstruct78_0.M41 + gstruct78_1.M41,
			M42 = gstruct78_0.M42 + gstruct78_1.M42,
			M43 = gstruct78_0.M43 + gstruct78_1.M43,
			M44 = gstruct78_0.M44 + gstruct78_1.M44
		};
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000922B0 File Offset: 0x000904B0
	public static void Add(ref GStruct78 gstruct78_0, ref GStruct78 gstruct78_1, out GStruct78 gstruct78_2)
	{
		gstruct78_2.M11 = gstruct78_0.M11 + gstruct78_1.M11;
		gstruct78_2.M12 = gstruct78_0.M12 + gstruct78_1.M12;
		gstruct78_2.M13 = gstruct78_0.M13 + gstruct78_1.M13;
		gstruct78_2.M14 = gstruct78_0.M14 + gstruct78_1.M14;
		gstruct78_2.M21 = gstruct78_0.M21 + gstruct78_1.M21;
		gstruct78_2.M22 = gstruct78_0.M22 + gstruct78_1.M22;
		gstruct78_2.M23 = gstruct78_0.M23 + gstruct78_1.M23;
		gstruct78_2.M24 = gstruct78_0.M24 + gstruct78_1.M24;
		gstruct78_2.M31 = gstruct78_0.M31 + gstruct78_1.M31;
		gstruct78_2.M32 = gstruct78_0.M32 + gstruct78_1.M32;
		gstruct78_2.M33 = gstruct78_0.M33 + gstruct78_1.M33;
		gstruct78_2.M34 = gstruct78_0.M34 + gstruct78_1.M34;
		gstruct78_2.M41 = gstruct78_0.M41 + gstruct78_1.M41;
		gstruct78_2.M42 = gstruct78_0.M42 + gstruct78_1.M42;
		gstruct78_2.M43 = gstruct78_0.M43 + gstruct78_1.M43;
		gstruct78_2.M44 = gstruct78_0.M44 + gstruct78_1.M44;
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000923F0 File Offset: 0x000905F0
	public static GStruct78 Subtract(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 - gstruct78_1.M11,
			M12 = gstruct78_0.M12 - gstruct78_1.M12,
			M13 = gstruct78_0.M13 - gstruct78_1.M13,
			M14 = gstruct78_0.M14 - gstruct78_1.M14,
			M21 = gstruct78_0.M21 - gstruct78_1.M21,
			M22 = gstruct78_0.M22 - gstruct78_1.M22,
			M23 = gstruct78_0.M23 - gstruct78_1.M23,
			M24 = gstruct78_0.M24 - gstruct78_1.M24,
			M31 = gstruct78_0.M31 - gstruct78_1.M31,
			M32 = gstruct78_0.M32 - gstruct78_1.M32,
			M33 = gstruct78_0.M33 - gstruct78_1.M33,
			M34 = gstruct78_0.M34 - gstruct78_1.M34,
			M41 = gstruct78_0.M41 - gstruct78_1.M41,
			M42 = gstruct78_0.M42 - gstruct78_1.M42,
			M43 = gstruct78_0.M43 - gstruct78_1.M43,
			M44 = gstruct78_0.M44 - gstruct78_1.M44
		};
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x00092548 File Offset: 0x00090748
	public static void Subtract(ref GStruct78 gstruct78_0, ref GStruct78 gstruct78_1, out GStruct78 gstruct78_2)
	{
		gstruct78_2.M11 = gstruct78_0.M11 - gstruct78_1.M11;
		gstruct78_2.M12 = gstruct78_0.M12 - gstruct78_1.M12;
		gstruct78_2.M13 = gstruct78_0.M13 - gstruct78_1.M13;
		gstruct78_2.M14 = gstruct78_0.M14 - gstruct78_1.M14;
		gstruct78_2.M21 = gstruct78_0.M21 - gstruct78_1.M21;
		gstruct78_2.M22 = gstruct78_0.M22 - gstruct78_1.M22;
		gstruct78_2.M23 = gstruct78_0.M23 - gstruct78_1.M23;
		gstruct78_2.M24 = gstruct78_0.M24 - gstruct78_1.M24;
		gstruct78_2.M31 = gstruct78_0.M31 - gstruct78_1.M31;
		gstruct78_2.M32 = gstruct78_0.M32 - gstruct78_1.M32;
		gstruct78_2.M33 = gstruct78_0.M33 - gstruct78_1.M33;
		gstruct78_2.M34 = gstruct78_0.M34 - gstruct78_1.M34;
		gstruct78_2.M41 = gstruct78_0.M41 - gstruct78_1.M41;
		gstruct78_2.M42 = gstruct78_0.M42 - gstruct78_1.M42;
		gstruct78_2.M43 = gstruct78_0.M43 - gstruct78_1.M43;
		gstruct78_2.M44 = gstruct78_0.M44 - gstruct78_1.M44;
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x00092688 File Offset: 0x00090888
	public static GStruct78 Multiply(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * gstruct78_1.M11 + gstruct78_0.M12 * gstruct78_1.M21 + gstruct78_0.M13 * gstruct78_1.M31 + gstruct78_0.M14 * gstruct78_1.M41,
			M12 = gstruct78_0.M11 * gstruct78_1.M12 + gstruct78_0.M12 * gstruct78_1.M22 + gstruct78_0.M13 * gstruct78_1.M32 + gstruct78_0.M14 * gstruct78_1.M42,
			M13 = gstruct78_0.M11 * gstruct78_1.M13 + gstruct78_0.M12 * gstruct78_1.M23 + gstruct78_0.M13 * gstruct78_1.M33 + gstruct78_0.M14 * gstruct78_1.M43,
			M14 = gstruct78_0.M11 * gstruct78_1.M14 + gstruct78_0.M12 * gstruct78_1.M24 + gstruct78_0.M13 * gstruct78_1.M34 + gstruct78_0.M14 * gstruct78_1.M44,
			M21 = gstruct78_0.M21 * gstruct78_1.M11 + gstruct78_0.M22 * gstruct78_1.M21 + gstruct78_0.M23 * gstruct78_1.M31 + gstruct78_0.M24 * gstruct78_1.M41,
			M22 = gstruct78_0.M21 * gstruct78_1.M12 + gstruct78_0.M22 * gstruct78_1.M22 + gstruct78_0.M23 * gstruct78_1.M32 + gstruct78_0.M24 * gstruct78_1.M42,
			M23 = gstruct78_0.M21 * gstruct78_1.M13 + gstruct78_0.M22 * gstruct78_1.M23 + gstruct78_0.M23 * gstruct78_1.M33 + gstruct78_0.M24 * gstruct78_1.M43,
			M24 = gstruct78_0.M21 * gstruct78_1.M14 + gstruct78_0.M22 * gstruct78_1.M24 + gstruct78_0.M23 * gstruct78_1.M34 + gstruct78_0.M24 * gstruct78_1.M44,
			M31 = gstruct78_0.M31 * gstruct78_1.M11 + gstruct78_0.M32 * gstruct78_1.M21 + gstruct78_0.M33 * gstruct78_1.M31 + gstruct78_0.M34 * gstruct78_1.M41,
			M32 = gstruct78_0.M31 * gstruct78_1.M12 + gstruct78_0.M32 * gstruct78_1.M22 + gstruct78_0.M33 * gstruct78_1.M32 + gstruct78_0.M34 * gstruct78_1.M42,
			M33 = gstruct78_0.M31 * gstruct78_1.M13 + gstruct78_0.M32 * gstruct78_1.M23 + gstruct78_0.M33 * gstruct78_1.M33 + gstruct78_0.M34 * gstruct78_1.M43,
			M34 = gstruct78_0.M31 * gstruct78_1.M14 + gstruct78_0.M32 * gstruct78_1.M24 + gstruct78_0.M33 * gstruct78_1.M34 + gstruct78_0.M34 * gstruct78_1.M44,
			M41 = gstruct78_0.M41 * gstruct78_1.M11 + gstruct78_0.M42 * gstruct78_1.M21 + gstruct78_0.M43 * gstruct78_1.M31 + gstruct78_0.M44 * gstruct78_1.M41,
			M42 = gstruct78_0.M41 * gstruct78_1.M12 + gstruct78_0.M42 * gstruct78_1.M22 + gstruct78_0.M43 * gstruct78_1.M32 + gstruct78_0.M44 * gstruct78_1.M42,
			M43 = gstruct78_0.M41 * gstruct78_1.M13 + gstruct78_0.M42 * gstruct78_1.M23 + gstruct78_0.M43 * gstruct78_1.M33 + gstruct78_0.M44 * gstruct78_1.M43,
			M44 = gstruct78_0.M41 * gstruct78_1.M14 + gstruct78_0.M42 * gstruct78_1.M24 + gstruct78_0.M43 * gstruct78_1.M34 + gstruct78_0.M44 * gstruct78_1.M44
		};
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x00092A80 File Offset: 0x00090C80
	public static void Multiply(ref GStruct78 gstruct78_0, ref GStruct78 gstruct78_1, out GStruct78 gstruct78_2)
	{
		float m = gstruct78_0.M11 * gstruct78_1.M11 + gstruct78_0.M12 * gstruct78_1.M21 + gstruct78_0.M13 * gstruct78_1.M31 + gstruct78_0.M14 * gstruct78_1.M41;
		float m2 = gstruct78_0.M11 * gstruct78_1.M12 + gstruct78_0.M12 * gstruct78_1.M22 + gstruct78_0.M13 * gstruct78_1.M32 + gstruct78_0.M14 * gstruct78_1.M42;
		float m3 = gstruct78_0.M11 * gstruct78_1.M13 + gstruct78_0.M12 * gstruct78_1.M23 + gstruct78_0.M13 * gstruct78_1.M33 + gstruct78_0.M14 * gstruct78_1.M43;
		float m4 = gstruct78_0.M11 * gstruct78_1.M14 + gstruct78_0.M12 * gstruct78_1.M24 + gstruct78_0.M13 * gstruct78_1.M34 + gstruct78_0.M14 * gstruct78_1.M44;
		float m5 = gstruct78_0.M21 * gstruct78_1.M11 + gstruct78_0.M22 * gstruct78_1.M21 + gstruct78_0.M23 * gstruct78_1.M31 + gstruct78_0.M24 * gstruct78_1.M41;
		float m6 = gstruct78_0.M21 * gstruct78_1.M12 + gstruct78_0.M22 * gstruct78_1.M22 + gstruct78_0.M23 * gstruct78_1.M32 + gstruct78_0.M24 * gstruct78_1.M42;
		float m7 = gstruct78_0.M21 * gstruct78_1.M13 + gstruct78_0.M22 * gstruct78_1.M23 + gstruct78_0.M23 * gstruct78_1.M33 + gstruct78_0.M24 * gstruct78_1.M43;
		float m8 = gstruct78_0.M21 * gstruct78_1.M14 + gstruct78_0.M22 * gstruct78_1.M24 + gstruct78_0.M23 * gstruct78_1.M34 + gstruct78_0.M24 * gstruct78_1.M44;
		float m9 = gstruct78_0.M31 * gstruct78_1.M11 + gstruct78_0.M32 * gstruct78_1.M21 + gstruct78_0.M33 * gstruct78_1.M31 + gstruct78_0.M34 * gstruct78_1.M41;
		float m10 = gstruct78_0.M31 * gstruct78_1.M12 + gstruct78_0.M32 * gstruct78_1.M22 + gstruct78_0.M33 * gstruct78_1.M32 + gstruct78_0.M34 * gstruct78_1.M42;
		float m11 = gstruct78_0.M31 * gstruct78_1.M13 + gstruct78_0.M32 * gstruct78_1.M23 + gstruct78_0.M33 * gstruct78_1.M33 + gstruct78_0.M34 * gstruct78_1.M43;
		float m12 = gstruct78_0.M31 * gstruct78_1.M14 + gstruct78_0.M32 * gstruct78_1.M24 + gstruct78_0.M33 * gstruct78_1.M34 + gstruct78_0.M34 * gstruct78_1.M44;
		float m13 = gstruct78_0.M41 * gstruct78_1.M11 + gstruct78_0.M42 * gstruct78_1.M21 + gstruct78_0.M43 * gstruct78_1.M31 + gstruct78_0.M44 * gstruct78_1.M41;
		float m14 = gstruct78_0.M41 * gstruct78_1.M12 + gstruct78_0.M42 * gstruct78_1.M22 + gstruct78_0.M43 * gstruct78_1.M32 + gstruct78_0.M44 * gstruct78_1.M42;
		float m15 = gstruct78_0.M41 * gstruct78_1.M13 + gstruct78_0.M42 * gstruct78_1.M23 + gstruct78_0.M43 * gstruct78_1.M33 + gstruct78_0.M44 * gstruct78_1.M43;
		float m16 = gstruct78_0.M41 * gstruct78_1.M14 + gstruct78_0.M42 * gstruct78_1.M24 + gstruct78_0.M43 * gstruct78_1.M34 + gstruct78_0.M44 * gstruct78_1.M44;
		gstruct78_2.M11 = m;
		gstruct78_2.M12 = m2;
		gstruct78_2.M13 = m3;
		gstruct78_2.M14 = m4;
		gstruct78_2.M21 = m5;
		gstruct78_2.M22 = m6;
		gstruct78_2.M23 = m7;
		gstruct78_2.M24 = m8;
		gstruct78_2.M31 = m9;
		gstruct78_2.M32 = m10;
		gstruct78_2.M33 = m11;
		gstruct78_2.M34 = m12;
		gstruct78_2.M41 = m13;
		gstruct78_2.M42 = m14;
		gstruct78_2.M43 = m15;
		gstruct78_2.M44 = m16;
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x00092E98 File Offset: 0x00091098
	public static GStruct78 Multiply(GStruct78 gstruct78_0, float float_0)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * float_0,
			M12 = gstruct78_0.M12 * float_0,
			M13 = gstruct78_0.M13 * float_0,
			M14 = gstruct78_0.M14 * float_0,
			M21 = gstruct78_0.M21 * float_0,
			M22 = gstruct78_0.M22 * float_0,
			M23 = gstruct78_0.M23 * float_0,
			M24 = gstruct78_0.M24 * float_0,
			M31 = gstruct78_0.M31 * float_0,
			M32 = gstruct78_0.M32 * float_0,
			M33 = gstruct78_0.M33 * float_0,
			M34 = gstruct78_0.M34 * float_0,
			M41 = gstruct78_0.M41 * float_0,
			M42 = gstruct78_0.M42 * float_0,
			M43 = gstruct78_0.M43 * float_0,
			M44 = gstruct78_0.M44 * float_0
		};
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x00092FA0 File Offset: 0x000911A0
	public static void Multiply(ref GStruct78 gstruct78_0, float float_0, out GStruct78 gstruct78_1)
	{
		gstruct78_1.M11 = gstruct78_0.M11 * float_0;
		gstruct78_1.M12 = gstruct78_0.M12 * float_0;
		gstruct78_1.M13 = gstruct78_0.M13 * float_0;
		gstruct78_1.M14 = gstruct78_0.M14 * float_0;
		gstruct78_1.M21 = gstruct78_0.M21 * float_0;
		gstruct78_1.M22 = gstruct78_0.M22 * float_0;
		gstruct78_1.M23 = gstruct78_0.M23 * float_0;
		gstruct78_1.M24 = gstruct78_0.M24 * float_0;
		gstruct78_1.M31 = gstruct78_0.M31 * float_0;
		gstruct78_1.M32 = gstruct78_0.M32 * float_0;
		gstruct78_1.M33 = gstruct78_0.M33 * float_0;
		gstruct78_1.M34 = gstruct78_0.M34 * float_0;
		gstruct78_1.M41 = gstruct78_0.M41 * float_0;
		gstruct78_1.M42 = gstruct78_0.M42 * float_0;
		gstruct78_1.M43 = gstruct78_0.M43 * float_0;
		gstruct78_1.M44 = gstruct78_0.M44 * float_0;
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x00093090 File Offset: 0x00091290
	public static GStruct78 Divide(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 / gstruct78_1.M11,
			M12 = gstruct78_0.M12 / gstruct78_1.M12,
			M13 = gstruct78_0.M13 / gstruct78_1.M13,
			M14 = gstruct78_0.M14 / gstruct78_1.M14,
			M21 = gstruct78_0.M21 / gstruct78_1.M21,
			M22 = gstruct78_0.M22 / gstruct78_1.M22,
			M23 = gstruct78_0.M23 / gstruct78_1.M23,
			M24 = gstruct78_0.M24 / gstruct78_1.M24,
			M31 = gstruct78_0.M31 / gstruct78_1.M31,
			M32 = gstruct78_0.M32 / gstruct78_1.M32,
			M33 = gstruct78_0.M33 / gstruct78_1.M33,
			M34 = gstruct78_0.M34 / gstruct78_1.M34,
			M41 = gstruct78_0.M41 / gstruct78_1.M41,
			M42 = gstruct78_0.M42 / gstruct78_1.M42,
			M43 = gstruct78_0.M43 / gstruct78_1.M43,
			M44 = gstruct78_0.M44 / gstruct78_1.M44
		};
	}

	// Token: 0x06001AFF RID: 6911 RVA: 0x000931E8 File Offset: 0x000913E8
	public static void Divide(ref GStruct78 gstruct78_0, ref GStruct78 gstruct78_1, out GStruct78 gstruct78_2)
	{
		gstruct78_2.M11 = gstruct78_0.M11 / gstruct78_1.M11;
		gstruct78_2.M12 = gstruct78_0.M12 / gstruct78_1.M12;
		gstruct78_2.M13 = gstruct78_0.M13 / gstruct78_1.M13;
		gstruct78_2.M14 = gstruct78_0.M14 / gstruct78_1.M14;
		gstruct78_2.M21 = gstruct78_0.M21 / gstruct78_1.M21;
		gstruct78_2.M22 = gstruct78_0.M22 / gstruct78_1.M22;
		gstruct78_2.M23 = gstruct78_0.M23 / gstruct78_1.M23;
		gstruct78_2.M24 = gstruct78_0.M24 / gstruct78_1.M24;
		gstruct78_2.M31 = gstruct78_0.M31 / gstruct78_1.M31;
		gstruct78_2.M32 = gstruct78_0.M32 / gstruct78_1.M32;
		gstruct78_2.M33 = gstruct78_0.M33 / gstruct78_1.M33;
		gstruct78_2.M34 = gstruct78_0.M34 / gstruct78_1.M34;
		gstruct78_2.M41 = gstruct78_0.M41 / gstruct78_1.M41;
		gstruct78_2.M42 = gstruct78_0.M42 / gstruct78_1.M42;
		gstruct78_2.M43 = gstruct78_0.M43 / gstruct78_1.M43;
		gstruct78_2.M44 = gstruct78_0.M44 / gstruct78_1.M44;
	}

	// Token: 0x06001B00 RID: 6912 RVA: 0x00093328 File Offset: 0x00091528
	public static GStruct78 Divide(GStruct78 gstruct78_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * num,
			M12 = gstruct78_0.M12 * num,
			M13 = gstruct78_0.M13 * num,
			M14 = gstruct78_0.M14 * num,
			M21 = gstruct78_0.M21 * num,
			M22 = gstruct78_0.M22 * num,
			M23 = gstruct78_0.M23 * num,
			M24 = gstruct78_0.M24 * num,
			M31 = gstruct78_0.M31 * num,
			M32 = gstruct78_0.M32 * num,
			M33 = gstruct78_0.M33 * num,
			M34 = gstruct78_0.M34 * num,
			M41 = gstruct78_0.M41 * num,
			M42 = gstruct78_0.M42 * num,
			M43 = gstruct78_0.M43 * num,
			M44 = gstruct78_0.M44 * num
		};
	}

	// Token: 0x06001B01 RID: 6913 RVA: 0x00093438 File Offset: 0x00091638
	public static void Divide(ref GStruct78 gstruct78_0, float float_0, out GStruct78 gstruct78_1)
	{
		float num = 1f / float_0;
		gstruct78_1.M11 = gstruct78_0.M11 * num;
		gstruct78_1.M12 = gstruct78_0.M12 * num;
		gstruct78_1.M13 = gstruct78_0.M13 * num;
		gstruct78_1.M14 = gstruct78_0.M14 * num;
		gstruct78_1.M21 = gstruct78_0.M21 * num;
		gstruct78_1.M22 = gstruct78_0.M22 * num;
		gstruct78_1.M23 = gstruct78_0.M23 * num;
		gstruct78_1.M24 = gstruct78_0.M24 * num;
		gstruct78_1.M31 = gstruct78_0.M31 * num;
		gstruct78_1.M32 = gstruct78_0.M32 * num;
		gstruct78_1.M33 = gstruct78_0.M33 * num;
		gstruct78_1.M34 = gstruct78_0.M34 * num;
		gstruct78_1.M41 = gstruct78_0.M41 * num;
		gstruct78_1.M42 = gstruct78_0.M42 * num;
		gstruct78_1.M43 = gstruct78_0.M43 * num;
		gstruct78_1.M44 = gstruct78_0.M44 * num;
	}

	// Token: 0x06001B02 RID: 6914 RVA: 0x00091EE0 File Offset: 0x000900E0
	public static GStruct78 operator -(GStruct78 gstruct78_0)
	{
		return new GStruct78
		{
			M11 = 0f - gstruct78_0.M11,
			M12 = 0f - gstruct78_0.M12,
			M13 = 0f - gstruct78_0.M13,
			M14 = 0f - gstruct78_0.M14,
			M21 = 0f - gstruct78_0.M21,
			M22 = 0f - gstruct78_0.M22,
			M23 = 0f - gstruct78_0.M23,
			M24 = 0f - gstruct78_0.M24,
			M31 = 0f - gstruct78_0.M31,
			M32 = 0f - gstruct78_0.M32,
			M33 = 0f - gstruct78_0.M33,
			M34 = 0f - gstruct78_0.M34,
			M41 = 0f - gstruct78_0.M41,
			M42 = 0f - gstruct78_0.M42,
			M43 = 0f - gstruct78_0.M43,
			M44 = 0f - gstruct78_0.M44
		};
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x00090F74 File Offset: 0x0008F174
	public static bool operator ==(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return gstruct78_0.M11 == gstruct78_1.M11 && gstruct78_0.M22 == gstruct78_1.M22 && gstruct78_0.M33 == gstruct78_1.M33 && gstruct78_0.M44 == gstruct78_1.M44 && gstruct78_0.M12 == gstruct78_1.M12 && gstruct78_0.M13 == gstruct78_1.M13 && gstruct78_0.M14 == gstruct78_1.M14 && gstruct78_0.M21 == gstruct78_1.M21 && gstruct78_0.M23 == gstruct78_1.M23 && gstruct78_0.M24 == gstruct78_1.M24 && gstruct78_0.M31 == gstruct78_1.M31 && gstruct78_0.M32 == gstruct78_1.M32 && gstruct78_0.M34 == gstruct78_1.M34 && gstruct78_0.M41 == gstruct78_1.M41 && gstruct78_0.M42 == gstruct78_1.M42 && gstruct78_0.M43 == gstruct78_1.M43;
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x00093530 File Offset: 0x00091730
	public static bool operator !=(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return gstruct78_0.M11 != gstruct78_1.M11 || gstruct78_0.M12 != gstruct78_1.M12 || gstruct78_0.M13 != gstruct78_1.M13 || gstruct78_0.M14 != gstruct78_1.M14 || gstruct78_0.M21 != gstruct78_1.M21 || gstruct78_0.M22 != gstruct78_1.M22 || gstruct78_0.M23 != gstruct78_1.M23 || gstruct78_0.M24 != gstruct78_1.M24 || gstruct78_0.M31 != gstruct78_1.M31 || gstruct78_0.M32 != gstruct78_1.M32 || gstruct78_0.M33 != gstruct78_1.M33 || gstruct78_0.M34 != gstruct78_1.M34 || gstruct78_0.M41 != gstruct78_1.M41 || gstruct78_0.M42 != gstruct78_1.M42 || gstruct78_0.M43 != gstruct78_1.M43 || gstruct78_0.M44 != gstruct78_1.M44;
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x00092158 File Offset: 0x00090358
	public static GStruct78 operator +(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 + gstruct78_1.M11,
			M12 = gstruct78_0.M12 + gstruct78_1.M12,
			M13 = gstruct78_0.M13 + gstruct78_1.M13,
			M14 = gstruct78_0.M14 + gstruct78_1.M14,
			M21 = gstruct78_0.M21 + gstruct78_1.M21,
			M22 = gstruct78_0.M22 + gstruct78_1.M22,
			M23 = gstruct78_0.M23 + gstruct78_1.M23,
			M24 = gstruct78_0.M24 + gstruct78_1.M24,
			M31 = gstruct78_0.M31 + gstruct78_1.M31,
			M32 = gstruct78_0.M32 + gstruct78_1.M32,
			M33 = gstruct78_0.M33 + gstruct78_1.M33,
			M34 = gstruct78_0.M34 + gstruct78_1.M34,
			M41 = gstruct78_0.M41 + gstruct78_1.M41,
			M42 = gstruct78_0.M42 + gstruct78_1.M42,
			M43 = gstruct78_0.M43 + gstruct78_1.M43,
			M44 = gstruct78_0.M44 + gstruct78_1.M44
		};
	}

	// Token: 0x06001B06 RID: 6918 RVA: 0x000923F0 File Offset: 0x000905F0
	public static GStruct78 operator -(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 - gstruct78_1.M11,
			M12 = gstruct78_0.M12 - gstruct78_1.M12,
			M13 = gstruct78_0.M13 - gstruct78_1.M13,
			M14 = gstruct78_0.M14 - gstruct78_1.M14,
			M21 = gstruct78_0.M21 - gstruct78_1.M21,
			M22 = gstruct78_0.M22 - gstruct78_1.M22,
			M23 = gstruct78_0.M23 - gstruct78_1.M23,
			M24 = gstruct78_0.M24 - gstruct78_1.M24,
			M31 = gstruct78_0.M31 - gstruct78_1.M31,
			M32 = gstruct78_0.M32 - gstruct78_1.M32,
			M33 = gstruct78_0.M33 - gstruct78_1.M33,
			M34 = gstruct78_0.M34 - gstruct78_1.M34,
			M41 = gstruct78_0.M41 - gstruct78_1.M41,
			M42 = gstruct78_0.M42 - gstruct78_1.M42,
			M43 = gstruct78_0.M43 - gstruct78_1.M43,
			M44 = gstruct78_0.M44 - gstruct78_1.M44
		};
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x00092688 File Offset: 0x00090888
	public static GStruct78 operator *(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * gstruct78_1.M11 + gstruct78_0.M12 * gstruct78_1.M21 + gstruct78_0.M13 * gstruct78_1.M31 + gstruct78_0.M14 * gstruct78_1.M41,
			M12 = gstruct78_0.M11 * gstruct78_1.M12 + gstruct78_0.M12 * gstruct78_1.M22 + gstruct78_0.M13 * gstruct78_1.M32 + gstruct78_0.M14 * gstruct78_1.M42,
			M13 = gstruct78_0.M11 * gstruct78_1.M13 + gstruct78_0.M12 * gstruct78_1.M23 + gstruct78_0.M13 * gstruct78_1.M33 + gstruct78_0.M14 * gstruct78_1.M43,
			M14 = gstruct78_0.M11 * gstruct78_1.M14 + gstruct78_0.M12 * gstruct78_1.M24 + gstruct78_0.M13 * gstruct78_1.M34 + gstruct78_0.M14 * gstruct78_1.M44,
			M21 = gstruct78_0.M21 * gstruct78_1.M11 + gstruct78_0.M22 * gstruct78_1.M21 + gstruct78_0.M23 * gstruct78_1.M31 + gstruct78_0.M24 * gstruct78_1.M41,
			M22 = gstruct78_0.M21 * gstruct78_1.M12 + gstruct78_0.M22 * gstruct78_1.M22 + gstruct78_0.M23 * gstruct78_1.M32 + gstruct78_0.M24 * gstruct78_1.M42,
			M23 = gstruct78_0.M21 * gstruct78_1.M13 + gstruct78_0.M22 * gstruct78_1.M23 + gstruct78_0.M23 * gstruct78_1.M33 + gstruct78_0.M24 * gstruct78_1.M43,
			M24 = gstruct78_0.M21 * gstruct78_1.M14 + gstruct78_0.M22 * gstruct78_1.M24 + gstruct78_0.M23 * gstruct78_1.M34 + gstruct78_0.M24 * gstruct78_1.M44,
			M31 = gstruct78_0.M31 * gstruct78_1.M11 + gstruct78_0.M32 * gstruct78_1.M21 + gstruct78_0.M33 * gstruct78_1.M31 + gstruct78_0.M34 * gstruct78_1.M41,
			M32 = gstruct78_0.M31 * gstruct78_1.M12 + gstruct78_0.M32 * gstruct78_1.M22 + gstruct78_0.M33 * gstruct78_1.M32 + gstruct78_0.M34 * gstruct78_1.M42,
			M33 = gstruct78_0.M31 * gstruct78_1.M13 + gstruct78_0.M32 * gstruct78_1.M23 + gstruct78_0.M33 * gstruct78_1.M33 + gstruct78_0.M34 * gstruct78_1.M43,
			M34 = gstruct78_0.M31 * gstruct78_1.M14 + gstruct78_0.M32 * gstruct78_1.M24 + gstruct78_0.M33 * gstruct78_1.M34 + gstruct78_0.M34 * gstruct78_1.M44,
			M41 = gstruct78_0.M41 * gstruct78_1.M11 + gstruct78_0.M42 * gstruct78_1.M21 + gstruct78_0.M43 * gstruct78_1.M31 + gstruct78_0.M44 * gstruct78_1.M41,
			M42 = gstruct78_0.M41 * gstruct78_1.M12 + gstruct78_0.M42 * gstruct78_1.M22 + gstruct78_0.M43 * gstruct78_1.M32 + gstruct78_0.M44 * gstruct78_1.M42,
			M43 = gstruct78_0.M41 * gstruct78_1.M13 + gstruct78_0.M42 * gstruct78_1.M23 + gstruct78_0.M43 * gstruct78_1.M33 + gstruct78_0.M44 * gstruct78_1.M43,
			M44 = gstruct78_0.M41 * gstruct78_1.M14 + gstruct78_0.M42 * gstruct78_1.M24 + gstruct78_0.M43 * gstruct78_1.M34 + gstruct78_0.M44 * gstruct78_1.M44
		};
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x00092E98 File Offset: 0x00091098
	public static GStruct78 operator *(GStruct78 gstruct78_0, float float_0)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * float_0,
			M12 = gstruct78_0.M12 * float_0,
			M13 = gstruct78_0.M13 * float_0,
			M14 = gstruct78_0.M14 * float_0,
			M21 = gstruct78_0.M21 * float_0,
			M22 = gstruct78_0.M22 * float_0,
			M23 = gstruct78_0.M23 * float_0,
			M24 = gstruct78_0.M24 * float_0,
			M31 = gstruct78_0.M31 * float_0,
			M32 = gstruct78_0.M32 * float_0,
			M33 = gstruct78_0.M33 * float_0,
			M34 = gstruct78_0.M34 * float_0,
			M41 = gstruct78_0.M41 * float_0,
			M42 = gstruct78_0.M42 * float_0,
			M43 = gstruct78_0.M43 * float_0,
			M44 = gstruct78_0.M44 * float_0
		};
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x00093638 File Offset: 0x00091838
	public static GStruct78 operator *(float float_0, GStruct78 gstruct78_0)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * float_0,
			M12 = gstruct78_0.M12 * float_0,
			M13 = gstruct78_0.M13 * float_0,
			M14 = gstruct78_0.M14 * float_0,
			M21 = gstruct78_0.M21 * float_0,
			M22 = gstruct78_0.M22 * float_0,
			M23 = gstruct78_0.M23 * float_0,
			M24 = gstruct78_0.M24 * float_0,
			M31 = gstruct78_0.M31 * float_0,
			M32 = gstruct78_0.M32 * float_0,
			M33 = gstruct78_0.M33 * float_0,
			M34 = gstruct78_0.M34 * float_0,
			M41 = gstruct78_0.M41 * float_0,
			M42 = gstruct78_0.M42 * float_0,
			M43 = gstruct78_0.M43 * float_0,
			M44 = gstruct78_0.M44 * float_0
		};
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x00093090 File Offset: 0x00091290
	public static GStruct78 operator /(GStruct78 gstruct78_0, GStruct78 gstruct78_1)
	{
		return new GStruct78
		{
			M11 = gstruct78_0.M11 / gstruct78_1.M11,
			M12 = gstruct78_0.M12 / gstruct78_1.M12,
			M13 = gstruct78_0.M13 / gstruct78_1.M13,
			M14 = gstruct78_0.M14 / gstruct78_1.M14,
			M21 = gstruct78_0.M21 / gstruct78_1.M21,
			M22 = gstruct78_0.M22 / gstruct78_1.M22,
			M23 = gstruct78_0.M23 / gstruct78_1.M23,
			M24 = gstruct78_0.M24 / gstruct78_1.M24,
			M31 = gstruct78_0.M31 / gstruct78_1.M31,
			M32 = gstruct78_0.M32 / gstruct78_1.M32,
			M33 = gstruct78_0.M33 / gstruct78_1.M33,
			M34 = gstruct78_0.M34 / gstruct78_1.M34,
			M41 = gstruct78_0.M41 / gstruct78_1.M41,
			M42 = gstruct78_0.M42 / gstruct78_1.M42,
			M43 = gstruct78_0.M43 / gstruct78_1.M43,
			M44 = gstruct78_0.M44 / gstruct78_1.M44
		};
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x00093328 File Offset: 0x00091528
	public static GStruct78 operator /(GStruct78 gstruct78_0, float float_0)
	{
		float num = 1f / float_0;
		return new GStruct78
		{
			M11 = gstruct78_0.M11 * num,
			M12 = gstruct78_0.M12 * num,
			M13 = gstruct78_0.M13 * num,
			M14 = gstruct78_0.M14 * num,
			M21 = gstruct78_0.M21 * num,
			M22 = gstruct78_0.M22 * num,
			M23 = gstruct78_0.M23 * num,
			M24 = gstruct78_0.M24 * num,
			M31 = gstruct78_0.M31 * num,
			M32 = gstruct78_0.M32 * num,
			M33 = gstruct78_0.M33 * num,
			M34 = gstruct78_0.M34 * num,
			M41 = gstruct78_0.M41 * num,
			M42 = gstruct78_0.M42 * num,
			M43 = gstruct78_0.M43 * num,
			M44 = gstruct78_0.M44 * num
		};
	}

	// Token: 0x04000CD7 RID: 3287
	public float M11;

	// Token: 0x04000CD8 RID: 3288
	public float M12;

	// Token: 0x04000CD9 RID: 3289
	public float M13;

	// Token: 0x04000CDA RID: 3290
	public float M14;

	// Token: 0x04000CDB RID: 3291
	public float M21;

	// Token: 0x04000CDC RID: 3292
	public float M22;

	// Token: 0x04000CDD RID: 3293
	public float M23;

	// Token: 0x04000CDE RID: 3294
	public float M24;

	// Token: 0x04000CDF RID: 3295
	public float M31;

	// Token: 0x04000CE0 RID: 3296
	public float M32;

	// Token: 0x04000CE1 RID: 3297
	public float M33;

	// Token: 0x04000CE2 RID: 3298
	public float M34;

	// Token: 0x04000CE3 RID: 3299
	public float M41;

	// Token: 0x04000CE4 RID: 3300
	public float M42;

	// Token: 0x04000CE5 RID: 3301
	public float M43;

	// Token: 0x04000CE6 RID: 3302
	public float M44;

	// Token: 0x04000CE7 RID: 3303
	private static GStruct78 identity = new GStruct78(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);

	// Token: 0x02000382 RID: 898
	public struct GStruct79
	{
		// Token: 0x04000CE8 RID: 3304
		public GStruct85 vector;

		// Token: 0x04000CE9 RID: 3305
		public GStruct85 vector2;

		// Token: 0x04000CEA RID: 3306
		public GStruct85 vector3;
	}

	// Token: 0x02000383 RID: 899
	public struct GStruct80
	{
		// Token: 0x04000CEB RID: 3307
		public unsafe GStruct85* value;

		// Token: 0x04000CEC RID: 3308
		public unsafe GStruct85* value2;

		// Token: 0x04000CED RID: 3309
		public unsafe GStruct85* value3;
	}
}
