using System;
using System.Security;

// Token: 0x02000017 RID: 23
[SuppressUnmanagedCodeSecurity]
public sealed class GClass11
{
	// Token: 0x06000069 RID: 105 RVA: 0x0003C008 File Offset: 0x0003A208
	public GClass11(int int_0, string string_0, GEnum2 genum2_0, object object_0)
	{
		this.number2 = int_0;
		this.text2 = string_0.TrimEnd(new char[1]);
		this._recoveredType14048766 = genum2_0;
		switch (genum2_0)
		{
		case (GEnum2)0:
			this.value2 = Convert.ToUInt32(object_0);
			return;
		case (GEnum2)1:
			this.value2 = Convert.ToString(object_0).Trim();
			return;
		case (GEnum2)2:
			this.value2 = (byte[])object_0;
			return;
		case (GEnum2)3:
			this.value2 = Convert.ToBoolean(object_0);
			return;
		case (GEnum2)4:
			this.value2 = Convert.ToUInt64(object_0);
			return;
		case (GEnum2)5:
			this.value2 = Convert.ToUInt16(object_0);
			return;
		case (GEnum2)6:
			this.value2 = (Guid)object_0;
			return;
		default:
			throw new ArgumentException("Invalid data type", "type");
		}
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00006BB7 File Offset: 0x00004DB7
	public static explicit operator byte[](GClass11 gclass11_0)
	{
		if (gclass11_0._recoveredType14048766 != (GEnum2)2)
		{
			throw new InvalidCastException("Tag can not be converted to a byte array.");
		}
		return (byte[])gclass11_0.value2;
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00006BD8 File Offset: 0x00004DD8
	public static explicit operator string(GClass11 gclass11_0)
	{
		if (gclass11_0._recoveredType14048766 != (GEnum2)1)
		{
			throw new InvalidCastException("Tag can not be converted to a string.");
		}
		return (string)gclass11_0.value2;
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00006BF9 File Offset: 0x00004DF9
	public static explicit operator bool(GClass11 gclass11_0)
	{
		if (gclass11_0._recoveredType14048766 != (GEnum2)3)
		{
			throw new InvalidCastException("Tag can not be converted to a bool.");
		}
		return (bool)gclass11_0.value2;
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00006C1A File Offset: 0x00004E1A
	public static explicit operator Guid(GClass11 gclass11_0)
	{
		if (gclass11_0._recoveredType14048766 != (GEnum2)6)
		{
			throw new InvalidCastException("Tag can not be converted to a Guid.");
		}
		return (Guid)gclass11_0.value2;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00006C3B File Offset: 0x00004E3B
	public static explicit operator int(GClass11 gclass11_0)
	{
		return (int)((ulong)gclass11_0);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00006C44 File Offset: 0x00004E44
	public static explicit operator long(GClass11 gclass11_0)
	{
		return (long)((ulong)gclass11_0);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00006C4C File Offset: 0x00004E4C
	public static explicit operator ushort(GClass11 gclass11_0)
	{
		return (ushort)((ulong)gclass11_0);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00006C55 File Offset: 0x00004E55
	public static explicit operator uint(GClass11 gclass11_0)
	{
		return (uint)((ulong)gclass11_0);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x0003C0EC File Offset: 0x0003A2EC
	public static explicit operator ulong(GClass11 gclass11_0)
	{
		GEnum2 recoveredType = gclass11_0._recoveredType14048766;
		if (recoveredType != (GEnum2)0 && recoveredType - (GEnum2)4 > 1)
		{
			throw new InvalidCastException("Tag can not be converted to a number.");
		}
		return (ulong)gclass11_0.value2;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00006C5E File Offset: 0x00004E5E
	public override string ToString()
	{
		return string.Format("{0}={1}", this.text2, this.Method11137());
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00006C76 File Offset: 0x00004E76
	public GEnum2 GetRecoveredType14048766_11132()
	{
		return this._recoveredType14048766;
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00006C7E File Offset: 0x00004E7E
	public int GetNumber8767_11133()
	{
		return this.number2;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00006C86 File Offset: 0x00004E86
	public string GetText8768_11134()
	{
		return this.text2;
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00006C8E File Offset: 0x00004E8E
	public object GetValue8769_11135()
	{
		return this.value2;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x0003C120 File Offset: 0x0003A320
	public void Method11136(object object_0)
	{
		switch (this._recoveredType14048766)
		{
		case (GEnum2)0:
			this.value2 = (uint)object_0;
			return;
		case (GEnum2)1:
			this.value2 = (string)object_0;
			return;
		case (GEnum2)2:
			this.value2 = (byte[])object_0;
			return;
		case (GEnum2)3:
			this.value2 = (bool)object_0;
			return;
		case (GEnum2)4:
			this.value2 = (ulong)object_0;
			return;
		case (GEnum2)5:
			this.value2 = (ushort)object_0;
			return;
		case (GEnum2)6:
			this.value2 = (Guid)object_0;
			return;
		default:
			return;
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0003C1CC File Offset: 0x0003A3CC
	public string Method11137()
	{
		string empty = string.Empty;
		switch (this._recoveredType14048766)
		{
		case (GEnum2)0:
			return ((uint)this.value2).ToString();
		case (GEnum2)1:
			return (string)this.value2;
		case (GEnum2)2:
			return "[" + ((byte[])this.value2).Length.ToString() + " bytes]";
		case (GEnum2)3:
			return ((bool)this.value2).ToString();
		case (GEnum2)4:
			return ((ulong)this.value2).ToString();
		case (GEnum2)5:
			return ((ushort)this.value2).ToString();
		case (GEnum2)6:
			return ((Guid)this.value2).ToString();
		default:
			return empty;
		}
	}

	// Token: 0x04000044 RID: 68
	private GEnum2 _recoveredType14048766;

	// Token: 0x04000045 RID: 69
	private int number2;

	// Token: 0x04000046 RID: 70
	private string text2;

	// Token: 0x04000047 RID: 71
	private object value2;
}
