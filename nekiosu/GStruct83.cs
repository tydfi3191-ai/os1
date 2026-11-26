using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000386 RID: 902
[ComVisible(false)]
[Serializable]
public struct GStruct83 : IEquatable<GStruct83>
{
	// Token: 0x06001B2C RID: 6956 RVA: 0x000173C4 File Offset: 0x000155C4
	public GStruct83(int int_0, int int_1, int int_2, int int_3)
	{
		this.X = int_0;
		this.Y = int_1;
		this.Width = int_2;
		this.Height = int_3;
	}

	// Token: 0x06001B2D RID: 6957 RVA: 0x000173E3 File Offset: 0x000155E3
	public int GetLeft()
	{
		return this.X;
	}

	// Token: 0x06001B2E RID: 6958 RVA: 0x000173EB File Offset: 0x000155EB
	public int GetRight()
	{
		return this.X + this.Width;
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x000173FA File Offset: 0x000155FA
	public int GetTop()
	{
		return this.Y;
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x00017402 File Offset: 0x00015602
	public int GetBottom()
	{
		return this.Y + this.Height;
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x00017411 File Offset: 0x00015611
	public static GStruct83 GetEmpty()
	{
		return GStruct83.Empty;
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x00017418 File Offset: 0x00015618
	public void Offset(GStruct82 gstruct82_0)
	{
		this.X += gstruct82_0.X;
		this.Y += gstruct82_0.Y;
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x00017440 File Offset: 0x00015640
	public void Offset(int int_0, int int_1)
	{
		this.X += int_0;
		this.Y += int_1;
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x0001745E File Offset: 0x0001565E
	public void Inflate(int int_0, int int_1)
	{
		this.X -= int_0;
		this.Y -= int_1;
		this.Width += int_0 * 2;
		this.Height += int_1 * 2;
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x0001749C File Offset: 0x0001569C
	public bool Contains(int int_0, int int_1)
	{
		return this.X <= int_0 && int_0 < this.X + this.Width && this.Y <= int_1 && int_1 < this.Y + this.Height;
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x0009444C File Offset: 0x0009264C
	public bool Contains(GStruct82 gstruct82_0)
	{
		return this.X <= gstruct82_0.X && gstruct82_0.X < this.X + this.Width && this.Y <= gstruct82_0.Y && gstruct82_0.Y < this.Y + this.Height;
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x000944A4 File Offset: 0x000926A4
	public void Contains(ref GStruct82 gstruct82_0, out bool bool_0)
	{
		bool_0 = (this.X <= gstruct82_0.X && gstruct82_0.X < this.X + this.Width && this.Y <= gstruct82_0.Y && gstruct82_0.Y < this.Y + this.Height);
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x000944FC File Offset: 0x000926FC
	public bool Contains(GStruct83 gstruct83_0)
	{
		return this.X <= gstruct83_0.X && gstruct83_0.X + gstruct83_0.Width <= this.X + this.Width && this.Y <= gstruct83_0.Y && gstruct83_0.Y + gstruct83_0.Height <= this.Y + this.Height;
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x00094564 File Offset: 0x00092764
	public void Contains(ref GStruct83 gstruct83_0, out bool bool_0)
	{
		bool_0 = (this.X <= gstruct83_0.X && gstruct83_0.X + gstruct83_0.Width <= this.X + this.Width && this.Y <= gstruct83_0.Y && gstruct83_0.Y + gstruct83_0.Height <= this.Y + this.Height);
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x000945D0 File Offset: 0x000927D0
	public bool Intersects(GStruct83 gstruct83_0)
	{
		return gstruct83_0.X < this.X + this.Width && this.X < gstruct83_0.X + gstruct83_0.Width && gstruct83_0.Y < this.Y + this.Height && this.Y < gstruct83_0.Y + gstruct83_0.Height;
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x00094634 File Offset: 0x00092834
	public void Intersects(ref GStruct83 gstruct83_0, out bool bool_0)
	{
		bool_0 = (gstruct83_0.X < this.X + this.Width && this.X < gstruct83_0.X + gstruct83_0.Width && gstruct83_0.Y < this.Y + this.Height && this.Y < gstruct83_0.Y + gstruct83_0.Height);
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x000174D2 File Offset: 0x000156D2
	public bool Equals(GStruct83 other)
	{
		return this.X == other.X && this.Y == other.Y && this.Width == other.Width && this.Height == other.Height;
	}

	// Token: 0x06001B3D RID: 6973 RVA: 0x0009469C File Offset: 0x0009289C
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct83)
		{
			result = this.Equals((GStruct83)obj);
		}
		return result;
	}

	// Token: 0x06001B3E RID: 6974 RVA: 0x000946C4 File Offset: 0x000928C4
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Format(currentCulture, "{{X:{0} Y:{1} Width:{2} Height:{3}}}", new object[]
		{
			this.X.ToString(currentCulture),
			this.Y.ToString(currentCulture),
			this.Width.ToString(currentCulture),
			this.Height.ToString(currentCulture)
		});
	}

	// Token: 0x06001B3F RID: 6975 RVA: 0x0001750E File Offset: 0x0001570E
	public override int GetHashCode()
	{
		return this.X.GetHashCode() + this.Y.GetHashCode() + this.Width.GetHashCode() + this.Height.GetHashCode();
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x000174D2 File Offset: 0x000156D2
	public static bool operator ==(GStruct83 gstruct83_0, GStruct83 gstruct83_1)
	{
		return gstruct83_0.X == gstruct83_1.X && gstruct83_0.Y == gstruct83_1.Y && gstruct83_0.Width == gstruct83_1.Width && gstruct83_0.Height == gstruct83_1.Height;
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x0001753F File Offset: 0x0001573F
	public static bool operator !=(GStruct83 gstruct83_0, GStruct83 gstruct83_1)
	{
		return gstruct83_0.X != gstruct83_1.X || gstruct83_0.Y != gstruct83_1.Y || gstruct83_0.Width != gstruct83_1.Width || gstruct83_0.Height != gstruct83_1.Height;
	}

	// Token: 0x04000CF3 RID: 3315
	public int X;

	// Token: 0x04000CF4 RID: 3316
	public int Y;

	// Token: 0x04000CF5 RID: 3317
	public int Width;

	// Token: 0x04000CF6 RID: 3318
	public int Height;

	// Token: 0x04000CF7 RID: 3319
	private static GStruct83 Empty;
}
