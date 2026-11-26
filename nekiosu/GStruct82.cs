using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000385 RID: 901
[ComVisible(false)]
[Serializable]
public struct GStruct82 : IEquatable<GStruct82>
{
	// Token: 0x06001B24 RID: 6948 RVA: 0x00017347 File Offset: 0x00015547
	public GStruct82(int int_0, int int_1)
	{
		this.X = int_0;
		this.Y = int_1;
	}

	// Token: 0x06001B25 RID: 6949 RVA: 0x00017357 File Offset: 0x00015557
	public static GStruct82 GetZero()
	{
		return GStruct82.Zero;
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x0001735E File Offset: 0x0001555E
	public bool Equals(GStruct82 other)
	{
		return this.X == other.X && this.Y == other.Y;
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x000943E0 File Offset: 0x000925E0
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is GStruct82)
		{
			result = this.Equals((GStruct82)obj);
		}
		return result;
	}

	// Token: 0x06001B28 RID: 6952 RVA: 0x0001737E File Offset: 0x0001557E
	public override int GetHashCode()
	{
		return this.X.GetHashCode() + this.Y.GetHashCode();
	}

	// Token: 0x06001B29 RID: 6953 RVA: 0x00094408 File Offset: 0x00092608
	public override string ToString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		return string.Format(currentCulture, "{{X:{0} Y:{1}}}", new object[]
		{
			this.X.ToString(currentCulture),
			this.Y.ToString(currentCulture)
		});
	}

	// Token: 0x06001B2A RID: 6954 RVA: 0x00017397 File Offset: 0x00015597
	public static bool operator ==(GStruct82 gstruct82_0, GStruct82 gstruct82_1)
	{
		return gstruct82_0.Equals(gstruct82_1);
	}

	// Token: 0x06001B2B RID: 6955 RVA: 0x000173A1 File Offset: 0x000155A1
	public static bool operator !=(GStruct82 gstruct82_0, GStruct82 gstruct82_1)
	{
		return gstruct82_0.X != gstruct82_1.X || gstruct82_0.Y != gstruct82_1.Y;
	}

	// Token: 0x04000CF0 RID: 3312
	public int X;

	// Token: 0x04000CF1 RID: 3313
	public int Y;

	// Token: 0x04000CF2 RID: 3314
	private static GStruct82 Zero;
}
