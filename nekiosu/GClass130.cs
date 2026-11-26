using System;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x0200016C RID: 364
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
public sealed class GClass130 : GClass129
{
	// Token: 0x06000C3B RID: 3131 RVA: 0x0000DF59 File Offset: 0x0000C159
	public GClass130()
	{
		this._recoveredType1398Array6174 = new GClass130.GClass175[this.number5 + 1];
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0005D770 File Offset: 0x0005B970
	[return: GAttribute17(2)]
	public override string Method7974(char[] char_0, int int_0, int int_1)
	{
		if (int_1 == 0)
		{
			return string.Empty;
		}
		int num = int_1 + GClass130.number3;
		num += (num << 7 ^ (int)char_0[int_0]);
		int num2 = int_0 + int_1;
		for (int i = int_0 + 1; i < num2; i++)
		{
			num += (num << 7 ^ (int)char_0[i]);
		}
		num -= num >> 17;
		num -= num >> 11;
		num -= num >> 5;
		int num3 = Thread.VolatileRead(ref this.number5);
		int num4 = num & num3;
		for (GClass130.GClass175 gclass = this._recoveredType1398Array6174[num4]; gclass != null; gclass = gclass._recoveredType13986171)
		{
			if (gclass.number2 == num && GClass130.Method7978(gclass.text2, char_0, int_0, int_1))
			{
				return gclass.text2;
			}
		}
		return null;
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x0005D81C File Offset: 0x0005BA1C
	public string Method7975(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zGDlk81Y=");
		}
		int length = string_0.Length;
		if (length == 0)
		{
			return string.Empty;
		}
		int num = length + GClass130.number3;
		for (int i = 0; i < string_0.Length; i++)
		{
			num += (num << 7 ^ (int)string_0[i]);
		}
		num -= num >> 17;
		num -= num >> 11;
		num -= num >> 5;
		for (GClass130.GClass175 gclass = this._recoveredType1398Array6174[num & this.number5]; gclass != null; gclass = gclass._recoveredType13986171)
		{
			if (gclass.number2 == num && gclass.text2.Equals(string_0, StringComparison.Ordinal))
			{
				return gclass.text2;
			}
		}
		return this.Method7976(string_0, num);
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x0005D8C8 File Offset: 0x0005BAC8
	private string Method7976(string string_0, int int_0)
	{
		int num = int_0 & this.number5;
		GClass130.GClass175 gclass = new GClass130.GClass175(string_0, int_0, this._recoveredType1398Array6174[num]);
		this._recoveredType1398Array6174[num] = gclass;
		int num2 = this.number4;
		this.number4 = num2 + 1;
		if (num2 == this.number5)
		{
			this.Method7977();
		}
		return gclass.text2;
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x0005D91C File Offset: 0x0005BB1C
	private void Method7977()
	{
		GClass130.GClass175[] recoveredType1398Array = this._recoveredType1398Array6174;
		int num = this.number5 * 2 + 1;
		GClass130.GClass175[] array = new GClass130.GClass175[num + 1];
		foreach (GClass130.GClass175 gclass in recoveredType1398Array)
		{
			while (gclass != null)
			{
				int num2 = gclass.number2 & num;
				GClass130.GClass175 recoveredType = gclass._recoveredType13986171;
				gclass._recoveredType13986171 = array[num2];
				array[num2] = gclass;
				gclass = recoveredType;
			}
		}
		this._recoveredType1398Array6174 = array;
		Thread.VolatileWrite(ref this.number5, num);
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x0005D998 File Offset: 0x0005BB98
	private static bool Method7978(string string_0, char[] char_0, int int_0, int int_1)
	{
		if (string_0.Length != int_1)
		{
			return false;
		}
		for (int i = 0; i < string_0.Length; i++)
		{
			if (string_0[i] != char_0[int_0 + i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040005FD RID: 1533
	private static readonly int number3 = Environment.TickCount;

	// Token: 0x040005FE RID: 1534
	private int number4;

	// Token: 0x040005FF RID: 1535
	private GClass130.GClass175[] _recoveredType1398Array6174;

	// Token: 0x04000600 RID: 1536
	private int number5 = 31;

	// Token: 0x0200016D RID: 365
	[GAttribute17(0)]
	public sealed class GClass175
	{
		// Token: 0x06000C41 RID: 3137 RVA: 0x0000DF7C File Offset: 0x0000C17C
		internal GClass175(string string_0, int int_0, GClass130.GClass175 gclass175_0)
		{
			this.text2 = string_0;
			this.number2 = int_0;
			this._recoveredType13986171 = gclass175_0;
		}

		// Token: 0x04000601 RID: 1537
		internal readonly string text2;

		// Token: 0x04000602 RID: 1538
		internal readonly int number2;

		// Token: 0x04000603 RID: 1539
		internal GClass130.GClass175 _recoveredType13986171;
	}
}
