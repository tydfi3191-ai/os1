using System;
using System.Globalization;
using System.Runtime.Serialization;

// Token: 0x02000195 RID: 405
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass203 : IFormatterConverter
{
	// Token: 0x06000D2C RID: 3372 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
	public GClass203(GClass105 gclass105_0, GClass267 gclass267_0, [GAttribute17(2)] GClass200 gclass200_0)
	{
		GClass228.Method12216(gclass105_0, "reader");
		GClass228.Method12216(gclass267_0, "contract");
		this.jsonSerializerInternalReader2 = gclass105_0;
		this._recoveredType10437864 = gclass267_0;
		this._recoveredType17827865 = gclass200_0;
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x0000E71B File Offset: 0x0000C91B
	private T Method10008<[GAttribute17(2)] T>(object object_0)
	{
		GClass228.Method12216(object_0, "value");
		return (T)((object)System.Convert.ChangeType(((GClass501)object_0).Value, typeof(T), CultureInfo.InvariantCulture));
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x0005F300 File Offset: 0x0005D500
	public object Convert(object value, Type type)
	{
		GClass228.Method12216(value, "value");
		GClass495 gclass = value as GClass495;
		if (gclass == null)
		{
			throw new ArgumentException("Value is not a JToken.", "#=zUkSU2UA=");
		}
		return this.jsonSerializerInternalReader2.Method11677(gclass, type, this._recoveredType10437864, this._recoveredType17827865);
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x0005F34C File Offset: 0x0005D54C
	public object Convert(object value, TypeCode typeCode)
	{
		GClass228.Method12216(value, "value");
		GClass501 gclass = value as GClass501;
		return System.Convert.ChangeType((gclass != null) ? gclass.Value : value, typeCode, CultureInfo.InvariantCulture);
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x0000E74C File Offset: 0x0000C94C
	public bool ToBoolean(object value)
	{
		return this.Method10008<bool>(value);
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x0000E755 File Offset: 0x0000C955
	public byte ToByte(object value)
	{
		return this.Method10008<byte>(value);
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x0000E75E File Offset: 0x0000C95E
	public char ToChar(object value)
	{
		return this.Method10008<char>(value);
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x0000E767 File Offset: 0x0000C967
	public DateTime ToDateTime(object value)
	{
		return this.Method10008<DateTime>(value);
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x0000E770 File Offset: 0x0000C970
	public decimal ToDecimal(object value)
	{
		return this.Method10008<decimal>(value);
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x0000E779 File Offset: 0x0000C979
	public double ToDouble(object value)
	{
		return this.Method10008<double>(value);
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x0000E782 File Offset: 0x0000C982
	public short ToInt16(object value)
	{
		return this.Method10008<short>(value);
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x0000E78B File Offset: 0x0000C98B
	public int ToInt32(object value)
	{
		return this.Method10008<int>(value);
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x0000E794 File Offset: 0x0000C994
	public long ToInt64(object value)
	{
		return this.Method10008<long>(value);
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x0000E79D File Offset: 0x0000C99D
	public sbyte ToSByte(object value)
	{
		return this.Method10008<sbyte>(value);
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x0000E7A6 File Offset: 0x0000C9A6
	public float ToSingle(object value)
	{
		return this.Method10008<float>(value);
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x0000E7AF File Offset: 0x0000C9AF
	public string ToString(object value)
	{
		return this.Method10008<string>(value);
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
	public ushort ToUInt16(object value)
	{
		return this.Method10008<ushort>(value);
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0000E7C1 File Offset: 0x0000C9C1
	public uint ToUInt32(object value)
	{
		return this.Method10008<uint>(value);
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0000E7CA File Offset: 0x0000C9CA
	public ulong ToUInt64(object value)
	{
		return this.Method10008<ulong>(value);
	}

	// Token: 0x04000664 RID: 1636
	private readonly GClass105 jsonSerializerInternalReader2;

	// Token: 0x04000665 RID: 1637
	private readonly GClass267 _recoveredType10437864;

	// Token: 0x04000666 RID: 1638
	[GAttribute17(2)]
	private readonly GClass200 _recoveredType17827865;
}
