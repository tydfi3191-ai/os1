using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020001C7 RID: 455
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass484 : GClass482
{
	// Token: 0x06000E7F RID: 3711 RVA: 0x0000F95E File Offset: 0x0000DB5E
	public GClass484() : this(false)
	{
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x0000F967 File Offset: 0x0000DB67
	public GClass484(bool bool_0)
	{
		this.SetFlag10068_12899(bool_0);
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x0000F976 File Offset: 0x0000DB76
	public bool GetFlag10068_12898()
	{
		return this.flag2;
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x0000F97E File Offset: 0x0000DB7E
	public void SetFlag10068_12899(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x00060914 File Offset: 0x0005EB14
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		long num;
		if (object_0 is DateTime)
		{
			num = (long)(((DateTime)object_0).ToUniversalTime() - GClass484.dateTime2).TotalSeconds;
		}
		else
		{
			if (!(object_0 is DateTimeOffset))
			{
				throw new GException3("Expected date object value.");
			}
			num = (long)(((DateTimeOffset)object_0).ToUniversalTime() - GClass484.dateTime2).TotalSeconds;
		}
		if (!this.GetFlag10068_12898() && num < 0L)
		{
			throw new GException3("Cannot convert date value that is before Unix epoch of 00:00:00 UTC on 1 January 1970.");
		}
		gclass92_0.WriteValue(num);
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x000609B0 File Offset: 0x0005EBB0
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		bool flag = GClass279.IsNullable(type_0);
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			if (!flag)
			{
				throw GException3.Method1687(gclass86_0, "Cannot convert null value to {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			return null;
		}
		else
		{
			long num;
			if (gclass86_0.GetTokenType() == GEnum108.Integer)
			{
				num = (long)gclass86_0.GetValue();
			}
			else
			{
				if (gclass86_0.GetTokenType() != GEnum108.String)
				{
					throw GException3.Method1687(gclass86_0, "Unexpected token parsing date. Expected Integer or String, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
				}
				if (!long.TryParse((string)gclass86_0.GetValue(), out num))
				{
					throw GException3.Method1687(gclass86_0, "Cannot convert invalid value to {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
				}
			}
			if (!this.GetFlag10068_12898() && num < 0L)
			{
				throw GException3.Method1687(gclass86_0, "Cannot convert value that is before Unix epoch of 00:00:00 UTC on 1 January 1970 to {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			DateTime dateTime = GClass484.dateTime2.AddSeconds((double)num);
			if ((flag ? Nullable.GetUnderlyingType(type_0) : type_0) == typeof(DateTimeOffset))
			{
				return new DateTimeOffset(dateTime, TimeSpan.Zero);
			}
			return dateTime;
		}
	}

	// Token: 0x04000718 RID: 1816
	internal static readonly DateTime dateTime2 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	// Token: 0x04000719 RID: 1817
	private bool flag2;
}
