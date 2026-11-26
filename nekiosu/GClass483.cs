using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x0200015C RID: 348
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass483 : GClass482
{
	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
	// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0000DC01 File Offset: 0x0000BE01
	[GAttribute17(2)]
	public string Text5682
	{
		[GAttribute18(2)]
		get
		{
			return this.text2 ?? string.Empty;
		}
		[GAttribute18(2)]
		set
		{
			this.text2 = (GClass164.Method6824(value) ? null : value);
		}
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x0000DC15 File Offset: 0x0000BE15
	public DateTimeStyles GetDateTimeStyles5679_7214()
	{
		return this.dateTimeStyles2;
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x0000DC1D File Offset: 0x0000BE1D
	public void SetDateTimeStyles5679_7215(DateTimeStyles dateTimeStyles_0)
	{
		this.dateTimeStyles2 = dateTimeStyles_0;
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x0000DC26 File Offset: 0x0000BE26
	public CultureInfo Method7216()
	{
		return this.cultureInfo2 ?? CultureInfo.CurrentCulture;
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x0000DC37 File Offset: 0x0000BE37
	public void SetCultureInfo5681_7217(CultureInfo cultureInfo_0)
	{
		this.cultureInfo2 = cultureInfo_0;
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x0005CAC0 File Offset: 0x0005ACC0
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		string string_;
		if (object_0 is DateTime)
		{
			DateTime dateTime = (DateTime)object_0;
			if ((this.dateTimeStyles2 & DateTimeStyles.AdjustToUniversal) == DateTimeStyles.AdjustToUniversal || (this.dateTimeStyles2 & DateTimeStyles.AssumeUniversal) == DateTimeStyles.AssumeUniversal)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			string_ = dateTime.ToString(this.text2 ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK", this.Method7216());
		}
		else
		{
			if (!(object_0 is DateTimeOffset))
			{
				throw new GException3("Unexpected value when converting date. Expected DateTime or DateTimeOffset, got {0}.".Method6825(CultureInfo.InvariantCulture, GClass279.GetObjectType(object_0)));
			}
			DateTimeOffset dateTimeOffset = (DateTimeOffset)object_0;
			if ((this.dateTimeStyles2 & DateTimeStyles.AdjustToUniversal) == DateTimeStyles.AdjustToUniversal || (this.dateTimeStyles2 & DateTimeStyles.AssumeUniversal) == DateTimeStyles.AssumeUniversal)
			{
				dateTimeOffset = dateTimeOffset.ToUniversalTime();
			}
			string_ = dateTimeOffset.ToString(this.text2 ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK", this.Method7216());
		}
		gclass92_0.WriteValue(string_);
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x0005CB90 File Offset: 0x0005AD90
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		bool flag = GClass279.IsNullableType(type_0);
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
			Type left = flag ? Nullable.GetUnderlyingType(type_0) : type_0;
			if (gclass86_0.GetTokenType() == GEnum108.Date)
			{
				if (left == typeof(DateTimeOffset))
				{
					if (!(gclass86_0.GetValue() is DateTimeOffset))
					{
						return new DateTimeOffset((DateTime)gclass86_0.GetValue());
					}
					return gclass86_0.GetValue();
				}
				else
				{
					object value = gclass86_0.GetValue();
					if (value is DateTimeOffset)
					{
						return ((DateTimeOffset)value).DateTime;
					}
					return gclass86_0.GetValue();
				}
			}
			else
			{
				if (gclass86_0.GetTokenType() != GEnum108.String)
				{
					throw GException3.Method1687(gclass86_0, "Unexpected token parsing date. Expected String, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
				}
				object value2 = gclass86_0.GetValue();
				string text = (value2 != null) ? value2.ToString() : null;
				if (GClass164.Method6824(text) && flag)
				{
					return null;
				}
				if (left == typeof(DateTimeOffset))
				{
					if (!GClass164.Method6824(this.text2))
					{
						return DateTimeOffset.ParseExact(text, this.text2, this.Method7216(), this.dateTimeStyles2);
					}
					return DateTimeOffset.Parse(text, this.Method7216(), this.dateTimeStyles2);
				}
				else
				{
					if (!GClass164.Method6824(this.text2))
					{
						return DateTime.ParseExact(text, this.text2, this.Method7216(), this.dateTimeStyles2);
					}
					return DateTime.Parse(text, this.Method7216(), this.dateTimeStyles2);
				}
			}
		}
	}

	// Token: 0x040005E4 RID: 1508
	private DateTimeStyles dateTimeStyles2 = DateTimeStyles.RoundtripKind;

	// Token: 0x040005E5 RID: 1509
	[GAttribute17(2)]
	private string text2;

	// Token: 0x040005E6 RID: 1510
	[GAttribute17(2)]
	private CultureInfo cultureInfo2;
}
