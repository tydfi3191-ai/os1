using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020000E6 RID: 230
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public abstract class GClass92 : IDisposable
{
	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0000A284 File Offset: 0x00008484
	// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0000A28C File Offset: 0x0000848C
	[GAttribute17(2)]
	public string DateFormatString
	{
		[GAttribute18(2)]
		get
		{
			return this.text3;
		}
		[GAttribute18(2)]
		set
		{
			this.text3 = value;
		}
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0004CBB8 File Offset: 0x0004ADB8
	static GClass92()
	{
		GClass92._recoveredType1272ArrayArray5701 = GClass92.Method7314();
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0000A295 File Offset: 0x00008495
	protected GClass92()
	{
		this.writerState2 = GClass92.GEnum23.Start;
		this.formatting2 = (GEnum20)0;
		this.dateTimeZoneHandling2 = (GEnum16)3;
		this.SetCloseOutput(true);
		this.SetAutoCompleteOnClose(true);
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0004CC84 File Offset: 0x0004AE84
	internal static GClass92.GEnum23[][] Method7314()
	{
		List<GClass92.GEnum23[]> list = GClass92._recoveredType1272ArrayArray5702.ToList<GClass92.GEnum23[]>();
		GClass92.GEnum23[] item = GClass92._recoveredType1272ArrayArray5702[0];
		GClass92.GEnum23[] item2 = GClass92._recoveredType1272ArrayArray5702[7];
		foreach (ulong num in GClass275.GetEnumValuesAndNames(typeof(GEnum108)).numberArray2)
		{
			if (list.Count <= (int)num)
			{
				GEnum108 genum = (GEnum108)num;
				if (genum - GEnum108.Integer > 5 && genum - GEnum108.Date > 1)
				{
					list.Add(item);
				}
				else
				{
					list.Add(item2);
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x0000A2C0 File Offset: 0x000084C0
	public bool GetCloseOutput()
	{
		return this.flag4;
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0000A2C8 File Offset: 0x000084C8
	public void SetCloseOutput(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0000A2D1 File Offset: 0x000084D1
	public bool GetAutoCompleteOnClose()
	{
		return this.flag5;
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0000A2D9 File Offset: 0x000084D9
	public void SetAutoCompleteOnClose(bool bool_0)
	{
		this.flag5 = bool_0;
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0004CD10 File Offset: 0x0004AF10
	protected internal int GetTop()
	{
		List<GStruct29> list = this.list2;
		int num = (list != null) ? list.Count : 0;
		if (this.GetRecoveredType24302792_7339() != GEnum21.None)
		{
			num++;
		}
		return num;
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0004CD40 File Offset: 0x0004AF40
	public GEnum31 GetWriteState()
	{
		switch (this.writerState2)
		{
		case GClass92.GEnum23.Start:
			return (GEnum31)6;
		case GClass92.GEnum23.Property:
			return (GEnum31)5;
		case GClass92.GEnum23.ObjectStart:
		case GClass92.GEnum23.Object:
			return (GEnum31)2;
		case GClass92.GEnum23.ArrayStart:
		case GClass92.GEnum23.Array:
			return (GEnum31)3;
		case GClass92.GEnum23.ConstructorStart:
		case GClass92.GEnum23.Constructor:
			return (GEnum31)4;
		case GClass92.GEnum23.Closed:
			return (GEnum31)1;
		case GClass92.GEnum23.Error:
			return (GEnum31)0;
		default:
			throw GException4.Method12341(this, "Invalid state: " + this.writerState2.ToString(), null);
		}
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0004CDB4 File Offset: 0x0004AFB4
	internal string GetContainerPath()
	{
		if (this.jsonPosition.jsonContainerType2 != GEnum21.None && this.list2 != null)
		{
			return GStruct29.Method3521(this.list2, null);
		}
		return string.Empty;
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0004CDF0 File Offset: 0x0004AFF0
	public string GetPath()
	{
		if (this.jsonPosition.jsonContainerType2 == GEnum21.None)
		{
			return string.Empty;
		}
		GStruct29? gstruct;
		if (this.writerState2 != GClass92.GEnum23.ArrayStart && this.writerState2 != GClass92.GEnum23.ConstructorStart)
		{
			if (this.writerState2 != GClass92.GEnum23.ObjectStart)
			{
				gstruct = new GStruct29?(this.jsonPosition);
				goto IL_46;
			}
		}
		gstruct = null;
		IL_46:
		GStruct29? nullable_ = gstruct;
		return GStruct29.Method3521(this.list2, nullable_);
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0000A2E2 File Offset: 0x000084E2
	public GEnum20 GetFormatting()
	{
		return this.formatting2;
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0000A2EA File Offset: 0x000084EA
	public void SetFormatting(GEnum20 genum20_0)
	{
		if (genum20_0 < (GEnum20)0 || genum20_0 > (GEnum20)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.formatting2 = genum20_0;
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0000A306 File Offset: 0x00008506
	public GEnum14 GetDateFormatHandling()
	{
		return this.dateFormatHandling2;
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0000A30E File Offset: 0x0000850E
	public void SetDateFormatHandling(GEnum14 genum14_0)
	{
		if (genum14_0 < (GEnum14)0 || genum14_0 > (GEnum14)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.dateFormatHandling2 = genum14_0;
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0000A32A File Offset: 0x0000852A
	public GEnum16 GetDateTimeZoneHandling()
	{
		return this.dateTimeZoneHandling2;
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0000A332 File Offset: 0x00008532
	public void SetDateTimeZoneHandling(GEnum16 genum16_0)
	{
		if (genum16_0 < (GEnum16)0 || genum16_0 > (GEnum16)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.dateTimeZoneHandling2 = genum16_0;
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0000A34E File Offset: 0x0000854E
	public GEnum29 GetStringEscapeHandling()
	{
		return this.stringEscapeHandling2;
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0000A356 File Offset: 0x00008556
	public void SetStringEscapeHandling(GEnum29 genum29_0)
	{
		if (genum29_0 < (GEnum29)0 || genum29_0 > (GEnum29)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.stringEscapeHandling2 = genum29_0;
		this.Method2961();
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Method2961()
	{
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x0000A378 File Offset: 0x00008578
	public GEnum18 GetFloatFormatHandling()
	{
		return this.floatFormatHandling2;
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0000A380 File Offset: 0x00008580
	public void SetFloatFormatHandling(GEnum18 genum18_0)
	{
		if (genum18_0 < (GEnum18)0 || genum18_0 > (GEnum18)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.floatFormatHandling2 = genum18_0;
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x0000A39C File Offset: 0x0000859C
	public CultureInfo GetCulture()
	{
		return this.cultureInfo2 ?? CultureInfo.InvariantCulture;
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0000A3AD File Offset: 0x000085AD
	public void SetCulture(CultureInfo cultureInfo_0)
	{
		this.cultureInfo2 = cultureInfo_0;
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0000A3B6 File Offset: 0x000085B6
	internal void Method7336()
	{
		if (this.jsonPosition.flag)
		{
			this.jsonPosition.number = this.jsonPosition.number + 1;
		}
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0000A3D5 File Offset: 0x000085D5
	private void Method7337(GEnum21 genum21_0)
	{
		if (this.jsonPosition.jsonContainerType2 != GEnum21.None)
		{
			if (this.list2 == null)
			{
				this.list2 = new List<GStruct29>();
			}
			this.list2.Add(this.jsonPosition);
		}
		this.jsonPosition = new GStruct29(genum21_0);
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0004CE50 File Offset: 0x0004B050
	private GEnum21 Method7338()
	{
		ref GStruct29 ptr = this.jsonPosition;
		if (this.list2 != null && this.list2.Count > 0)
		{
			this.jsonPosition = this.list2[this.list2.Count - 1];
			this.list2.RemoveAt(this.list2.Count - 1);
		}
		else
		{
			this.jsonPosition = default(GStruct29);
		}
		return ptr.jsonContainerType2;
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x0000A414 File Offset: 0x00008614
	private GEnum21 GetRecoveredType24302792_7339()
	{
		return this.jsonPosition.jsonContainerType2;
	}

	// Token: 0x060006D4 RID: 1748
	public abstract void Flush();

	// Token: 0x060006D5 RID: 1749 RVA: 0x0000A421 File Offset: 0x00008621
	public virtual void Close()
	{
		if (this.GetAutoCompleteOnClose())
		{
			this.Method7361();
		}
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x0000A431 File Offset: 0x00008631
	public virtual void WriteStartObject()
	{
		this.Method7424(GEnum108.StartObject, GEnum21.Object);
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x0000A43B File Offset: 0x0000863B
	public virtual void WriteEndObject()
	{
		this.Method7421(GEnum21.Object);
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x0000A444 File Offset: 0x00008644
	public virtual void WriteStartArray()
	{
		this.Method7424(GEnum108.StartArray, GEnum21.Array);
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x0000A44E File Offset: 0x0000864E
	public virtual void WriteEndArray()
	{
		this.Method7421(GEnum21.Array);
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x0000A457 File Offset: 0x00008657
	public virtual void WriteStartConstructor(string string_0)
	{
		this.Method7424(GEnum108.StartConstructor, GEnum21.Constructor);
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0000A461 File Offset: 0x00008661
	public virtual void WriteEndConstructor()
	{
		this.Method7421(GEnum21.Constructor);
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x0000A46A File Offset: 0x0000866A
	public virtual void WritePropertyName(string string_0)
	{
		this.Method7422(string_0);
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0000A473 File Offset: 0x00008673
	public virtual void WritePropertyName(string string_0, bool bool_0)
	{
		this.WritePropertyName(string_0);
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x0000A47C File Offset: 0x0000867C
	public virtual void WriteEnd()
	{
		this.WriteEnd(this.GetRecoveredType24302792_7339());
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0000A48A File Offset: 0x0000868A
	public void WriteToken(GClass86 gclass86_0)
	{
		this.WriteToken(gclass86_0, true);
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0000A494 File Offset: 0x00008694
	public void WriteToken(GClass86 gclass86_0, bool bool_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		this.WriteToken(gclass86_0, bool_0, true, true);
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0004CEC4 File Offset: 0x0004B0C4
	[GAttribute18(2)]
	public void WriteToken(GEnum108 genum108_0, object object_0)
	{
		switch (genum108_0)
		{
		case GEnum108.None:
			return;
		case GEnum108.StartObject:
			this.WriteStartObject();
			return;
		case GEnum108.StartArray:
			this.WriteStartArray();
			return;
		case GEnum108.StartConstructor:
			GClass228.Method12216(object_0, "value");
			this.WriteStartConstructor(object_0.ToString());
			return;
		case GEnum108.PropertyName:
			GClass228.Method12216(object_0, "value");
			this.WritePropertyName(object_0.ToString());
			return;
		case GEnum108.Comment:
			this.WriteComment((object_0 != null) ? object_0.ToString() : null);
			return;
		case GEnum108.Raw:
			this.WriteRawValue((object_0 != null) ? object_0.ToString() : null);
			return;
		case GEnum108.Integer:
			GClass228.Method12216(object_0, "value");
			if (object_0 is BigInteger)
			{
				BigInteger bigInteger = (BigInteger)object_0;
				this.WriteValue(bigInteger);
				return;
			}
			this.WriteValue(Convert.ToInt64(object_0, CultureInfo.InvariantCulture));
			return;
		case GEnum108.Float:
			GClass228.Method12216(object_0, "value");
			if (object_0 is decimal)
			{
				decimal decimal_ = (decimal)object_0;
				this.WriteValue(decimal_);
				return;
			}
			if (object_0 is double)
			{
				double double_ = (double)object_0;
				this.WriteValue(double_);
				return;
			}
			if (object_0 is float)
			{
				float float_ = (float)object_0;
				this.WriteValue(float_);
				return;
			}
			this.WriteValue(Convert.ToDouble(object_0, CultureInfo.InvariantCulture));
			return;
		case GEnum108.String:
			this.WriteValue((object_0 != null) ? object_0.ToString() : null);
			return;
		case GEnum108.Boolean:
			GClass228.Method12216(object_0, "value");
			this.WriteValue(Convert.ToBoolean(object_0, CultureInfo.InvariantCulture));
			return;
		case GEnum108.Null:
			this.WriteNull();
			return;
		case GEnum108.Undefined:
			this.WriteUndefined();
			return;
		case GEnum108.EndObject:
			this.WriteEndObject();
			return;
		case GEnum108.EndArray:
			this.WriteEndArray();
			return;
		case GEnum108.EndConstructor:
			this.WriteEndConstructor();
			return;
		case GEnum108.Date:
			GClass228.Method12216(object_0, "value");
			if (object_0 is DateTimeOffset)
			{
				DateTimeOffset dateTimeOffset_ = (DateTimeOffset)object_0;
				this.WriteValue(dateTimeOffset_);
				return;
			}
			this.WriteValue(Convert.ToDateTime(object_0, CultureInfo.InvariantCulture));
			return;
		case GEnum108.Bytes:
			GClass228.Method12216(object_0, "value");
			if (object_0 is Guid)
			{
				Guid guid_ = (Guid)object_0;
				this.WriteValue(guid_);
				return;
			}
			this.WriteValue((byte[])object_0);
			return;
		default:
			throw GClass221.Method11629("token", genum108_0, "Unexpected token type.");
		}
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0000A4AB File Offset: 0x000086AB
	public void WriteToken(GEnum108 genum108_0)
	{
		this.WriteToken(genum108_0, null);
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0004D0F0 File Offset: 0x0004B2F0
	internal virtual void WriteToken(GClass86 gclass86_0, bool bool_0, bool bool_1, bool bool_2)
	{
		int num = this.Method7357(gclass86_0);
		for (;;)
		{
			if (!bool_1 || gclass86_0.GetTokenType() != GEnum108.StartConstructor)
			{
				goto IL_0A;
			}
			object value = gclass86_0.GetValue();
			if (!string.Equals((value != null) ? value.ToString() : null, "Date", StringComparison.Ordinal))
			{
				goto IL_0A;
			}
			this.Method7359(gclass86_0);
			IL_29:
			if (num - 1 >= gclass86_0.GetDepth() - ((GClass71.IsEndToken(gclass86_0.GetTokenType()) > false) ? 1 : 0) || !bool_0)
			{
				break;
			}
			if (!gclass86_0.Read())
			{
				break;
			}
			continue;
			IL_0A:
			if (bool_2 || gclass86_0.GetTokenType() != GEnum108.Comment)
			{
				this.WriteToken(gclass86_0.GetTokenType(), gclass86_0.GetValue());
				goto IL_29;
			}
			goto IL_29;
		}
		if (this.Method7356(gclass86_0, bool_0, num))
		{
			throw GException4.Method12341(this, "Unexpected end when reading token.", null);
		}
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0004D19C File Offset: 0x0004B39C
	private bool Method7356(GClass86 gclass86_0, bool bool_0, int int_0)
	{
		int num = this.Method7358(gclass86_0);
		return int_0 < num || (bool_0 && int_0 == num && GClass71.IsStartToken(gclass86_0.GetTokenType()));
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0004D1CC File Offset: 0x0004B3CC
	private int Method7357(GClass86 gclass86_0)
	{
		GEnum108 tokenType = gclass86_0.GetTokenType();
		if (tokenType == GEnum108.None)
		{
			return -1;
		}
		if (!GClass71.IsStartToken(tokenType))
		{
			return gclass86_0.GetDepth() + 1;
		}
		return gclass86_0.GetDepth();
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0004D1FC File Offset: 0x0004B3FC
	private int Method7358(GClass86 gclass86_0)
	{
		GEnum108 tokenType = gclass86_0.GetTokenType();
		if (tokenType == GEnum108.None)
		{
			return -1;
		}
		if (!GClass71.IsEndToken(tokenType))
		{
			return gclass86_0.GetDepth();
		}
		return gclass86_0.GetDepth() - 1;
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0004D22C File Offset: 0x0004B42C
	private void Method7359(GClass86 gclass86_0)
	{
		DateTime dateTime_;
		string string_;
		if (!GClass148.Method4465(gclass86_0, out dateTime_, out string_))
		{
			throw GException4.Method12341(this, string_, null);
		}
		this.WriteValue(dateTime_);
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0004D258 File Offset: 0x0004B458
	private void WriteEnd(GEnum21 genum21_0)
	{
		switch (genum21_0)
		{
		case GEnum21.Object:
			this.WriteEndObject();
			return;
		case GEnum21.Array:
			this.WriteEndArray();
			return;
		case GEnum21.Constructor:
			this.WriteEndConstructor();
			return;
		default:
			throw GException4.Method12341(this, "Unexpected type when writing end: " + genum21_0.ToString(), null);
		}
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0000A4B5 File Offset: 0x000086B5
	private void Method7361()
	{
		while (this.GetTop() > 0)
		{
			this.WriteEnd();
		}
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0004D2AC File Offset: 0x0004B4AC
	private GEnum108 Method7362(GEnum21 genum21_0)
	{
		GEnum108 result;
		switch (genum21_0)
		{
		case GEnum21.Object:
			result = GEnum108.EndObject;
			break;
		case GEnum21.Array:
			result = GEnum108.EndArray;
			break;
		case GEnum21.Constructor:
			result = GEnum108.EndConstructor;
			break;
		default:
			throw GException4.Method12341(this, "No close token for type: " + genum21_0.ToString(), null);
		}
		return result;
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0004D2FC File Offset: 0x0004B4FC
	private void Method7363(GEnum21 genum21_0)
	{
		int num = this.Method7364(genum21_0);
		for (int i = 0; i < num; i++)
		{
			GEnum108 genum108_ = this.Method7362(this.Method7338());
			if (this.writerState2 == GClass92.GEnum23.Property)
			{
				this.WriteNull();
			}
			if (this.formatting2 == (GEnum20)1 && this.writerState2 != GClass92.GEnum23.ObjectStart && this.writerState2 != GClass92.GEnum23.ArrayStart)
			{
				this.Method2963();
			}
			this.WriteEnd(genum108_);
			this.Method7365();
		}
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0004D368 File Offset: 0x0004B568
	private int Method7364(GEnum21 genum21_0)
	{
		int num = 0;
		if (this.jsonPosition.jsonContainerType2 == genum21_0)
		{
			num = 1;
		}
		else
		{
			int num2 = this.GetTop() - 2;
			for (int i = num2; i >= 0; i--)
			{
				int index = num2 - i;
				if (this.list2[index].jsonContainerType2 == genum21_0)
				{
					num = i + 2;
					break;
				}
			}
		}
		if (num == 0)
		{
			throw GException4.Method12341(this, "No token to close.", null);
		}
		return num;
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x0004D3D0 File Offset: 0x0004B5D0
	private void Method7365()
	{
		GEnum21 recoveredType24302792_ = this.GetRecoveredType24302792_7339();
		switch (recoveredType24302792_)
		{
		case GEnum21.None:
			this.writerState2 = GClass92.GEnum23.Start;
			return;
		case GEnum21.Object:
			this.writerState2 = GClass92.GEnum23.Object;
			return;
		case GEnum21.Array:
			this.writerState2 = GClass92.GEnum23.Array;
			return;
		case GEnum21.Constructor:
			this.writerState2 = GClass92.GEnum23.Array;
			return;
		default:
			throw GException4.Method12341(this, "Unknown JsonType: " + recoveredType24302792_.ToString(), null);
		}
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void WriteEnd(GEnum108 genum108_0)
	{
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void Method2963()
	{
	}

	// Token: 0x060006F0 RID: 1776 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void Method2965()
	{
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void Method2966()
	{
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x0004D438 File Offset: 0x0004B638
	internal void Method7370(GEnum108 genum108_0)
	{
		GClass92.GEnum23 genum = GClass92._recoveredType1272ArrayArray5701[(int)genum108_0][(int)this.writerState2];
		if (genum == GClass92.GEnum23.Error)
		{
			throw GException4.Method12341(this, "Token {0} in state {1} would result in an invalid JSON object.".Method6825(CultureInfo.InvariantCulture, genum108_0.ToString(), this.writerState2.ToString()), null);
		}
		if ((this.writerState2 == GClass92.GEnum23.Object || this.writerState2 == GClass92.GEnum23.Array || this.writerState2 == GClass92.GEnum23.Constructor) && genum108_0 != GEnum108.Comment)
		{
			this.Method2965();
		}
		if (this.formatting2 == (GEnum20)1)
		{
			if (this.writerState2 == GClass92.GEnum23.Property)
			{
				this.Method2966();
			}
			if (this.writerState2 == GClass92.GEnum23.Array || this.writerState2 == GClass92.GEnum23.ArrayStart || this.writerState2 == GClass92.GEnum23.Constructor || this.writerState2 == GClass92.GEnum23.ConstructorStart || (genum108_0 == GEnum108.PropertyName && this.writerState2 != GClass92.GEnum23.Start))
			{
				this.Method2963();
			}
		}
		this.writerState2 = genum;
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0000A4C9 File Offset: 0x000086C9
	public virtual void WriteNull()
	{
		this.Method7425(GEnum108.Null);
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0000A4D3 File Offset: 0x000086D3
	public virtual void WriteUndefined()
	{
		this.Method7425(GEnum108.Undefined);
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0000A4DD File Offset: 0x000086DD
	[GAttribute18(2)]
	public virtual void WriteRaw(string string_0)
	{
		this.Method7423();
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x0000A4E5 File Offset: 0x000086E5
	[GAttribute18(2)]
	public virtual void WriteRawValue(string string_0)
	{
		this.Method7336();
		this.Method7370(GEnum108.Undefined);
		this.WriteRaw(string_0);
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x0000A4FC File Offset: 0x000086FC
	[GAttribute18(2)]
	public virtual void WriteValue(string string_0)
	{
		this.Method7425(GEnum108.String);
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x0000A506 File Offset: 0x00008706
	public virtual void WriteValue(int int_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x060006F9 RID: 1785 RVA: 0x0000A506 File Offset: 0x00008706
	[CLSCompliant(false)]
	public virtual void WriteValue(uint uint_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x0000A506 File Offset: 0x00008706
	public virtual void WriteValue(long long_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x0000A506 File Offset: 0x00008706
	[CLSCompliant(false)]
	public virtual void WriteValue(ulong ulong_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0000A50F File Offset: 0x0000870F
	public virtual void WriteValue(float float_0)
	{
		this.Method7425(GEnum108.Float);
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x0000A50F File Offset: 0x0000870F
	public virtual void WriteValue(double double_0)
	{
		this.Method7425(GEnum108.Float);
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x0000A518 File Offset: 0x00008718
	public virtual void WriteValue(bool bool_0)
	{
		this.Method7425(GEnum108.Boolean);
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x0000A506 File Offset: 0x00008706
	public virtual void WriteValue(short short_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0000A506 File Offset: 0x00008706
	[CLSCompliant(false)]
	public virtual void WriteValue(ushort ushort_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x0000A4FC File Offset: 0x000086FC
	public virtual void WriteValue(char char_0)
	{
		this.Method7425(GEnum108.String);
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x0000A506 File Offset: 0x00008706
	public virtual void WriteValue(byte byte_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x0000A506 File Offset: 0x00008706
	[CLSCompliant(false)]
	public virtual void WriteValue(sbyte sbyte_0)
	{
		this.Method7425(GEnum108.Integer);
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x0000A50F File Offset: 0x0000870F
	public virtual void WriteValue(decimal decimal_0)
	{
		this.Method7425(GEnum108.Float);
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x0000A522 File Offset: 0x00008722
	public virtual void WriteValue(DateTime dateTime_0)
	{
		this.Method7425(GEnum108.Date);
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x0000A522 File Offset: 0x00008722
	public virtual void WriteValue(DateTimeOffset dateTimeOffset_0)
	{
		this.Method7425(GEnum108.Date);
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x0000A4FC File Offset: 0x000086FC
	public virtual void WriteValue(Guid guid_0)
	{
		this.Method7425(GEnum108.String);
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x0000A4FC File Offset: 0x000086FC
	public virtual void WriteValue(TimeSpan timeSpan_0)
	{
		this.Method7425(GEnum108.String);
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x0000A52C File Offset: 0x0000872C
	public virtual void WriteValue(int? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x0000A54B File Offset: 0x0000874B
	[CLSCompliant(false)]
	public virtual void WriteValue(uint? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0000A56A File Offset: 0x0000876A
	public virtual void WriteValue(long? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x0000A589 File Offset: 0x00008789
	[CLSCompliant(false)]
	public virtual void WriteValue(ulong? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x0000A5A8 File Offset: 0x000087A8
	public virtual void WriteValue(float? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x0000A5C7 File Offset: 0x000087C7
	public virtual void WriteValue(double? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x0000A5E6 File Offset: 0x000087E6
	public virtual void WriteValue(bool? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x0000A605 File Offset: 0x00008805
	public virtual void WriteValue(short? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0000A624 File Offset: 0x00008824
	[CLSCompliant(false)]
	public virtual void WriteValue(ushort? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x0000A643 File Offset: 0x00008843
	public virtual void WriteValue(char? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0000A662 File Offset: 0x00008862
	public virtual void WriteValue(byte? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x0000A681 File Offset: 0x00008881
	[CLSCompliant(false)]
	public virtual void WriteValue(sbyte? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x0000A6A0 File Offset: 0x000088A0
	public virtual void WriteValue(decimal? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0000A6BF File Offset: 0x000088BF
	public virtual void WriteValue(DateTime? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x0000A6DE File Offset: 0x000088DE
	public virtual void WriteValue(DateTimeOffset? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0000A6FD File Offset: 0x000088FD
	public virtual void WriteValue(Guid? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0000A71C File Offset: 0x0000891C
	public virtual void WriteValue(TimeSpan? nullable_0)
	{
		if (nullable_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.WriteValue(nullable_0.GetValueOrDefault());
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0000A73B File Offset: 0x0000893B
	[GAttribute18(2)]
	public virtual void WriteValue(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.Method7425(GEnum108.Bytes);
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x0000A74F File Offset: 0x0000894F
	[GAttribute18(2)]
	public virtual void WriteValue(Uri uri_0)
	{
		if (uri_0 == null)
		{
			this.WriteNull();
			return;
		}
		this.Method7425(GEnum108.String);
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x0000A769 File Offset: 0x00008969
	[GAttribute18(2)]
	public virtual void WriteValue(object object_0)
	{
		if (object_0 == null)
		{
			this.WriteNull();
			return;
		}
		if (object_0 is BigInteger)
		{
			throw GClass92.Method7419(this, object_0);
		}
		GClass92.WriteValue(this, GClass111.Method1490(object_0.GetType()), object_0);
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x0000A797 File Offset: 0x00008997
	[GAttribute18(2)]
	public virtual void WriteComment(string string_0)
	{
		this.Method7427();
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x0000A79F File Offset: 0x0000899F
	public virtual void WriteWhitespace(string string_0)
	{
		this.Method7426(string_0);
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x0000A7A8 File Offset: 0x000089A8
	private void Method7415()
	{
		this.Method7416(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x0000A7B7 File Offset: 0x000089B7
	void IDisposable.Dispose()
	{
		this.Method7415();
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0000A7BF File Offset: 0x000089BF
	protected virtual void Method7416(bool bool_0)
	{
		if (this.writerState2 != GClass92.GEnum23.Closed && bool_0)
		{
			this.Close();
		}
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x0004D508 File Offset: 0x0004B708
	internal static void WriteValue(GClass92 gclass92_0, GEnum50 genum50_0, object object_0)
	{
		for (;;)
		{
			switch (genum50_0)
			{
			case GEnum50.Char:
				goto IL_D3;
			case GEnum50.CharNullable:
				goto IL_E0;
			case GEnum50.Boolean:
				goto IL_100;
			case GEnum50.BooleanNullable:
				goto IL_10D;
			case GEnum50.SByte:
				goto IL_12D;
			case GEnum50.SByteNullable:
				goto IL_13A;
			case GEnum50.Int16:
				goto IL_15A;
			case GEnum50.Int16Nullable:
				goto IL_167;
			case GEnum50.UInt16:
				goto IL_188;
			case GEnum50.UInt16Nullable:
				goto IL_195;
			case GEnum50.Int32:
				goto IL_1B6;
			case GEnum50.Int32Nullable:
				goto IL_1C3;
			case GEnum50.Byte:
				goto IL_1E4;
			case GEnum50.ByteNullable:
				goto IL_1F1;
			case GEnum50.UInt32:
				goto IL_212;
			case GEnum50.UInt32Nullable:
				goto IL_21F;
			case GEnum50.Int64:
				goto IL_240;
			case GEnum50.Int64Nullable:
				goto IL_24D;
			case GEnum50.UInt64:
				goto IL_26E;
			case GEnum50.UInt64Nullable:
				goto IL_27B;
			case GEnum50.Single:
				goto IL_29C;
			case GEnum50.SingleNullable:
				goto IL_2A9;
			case GEnum50.Double:
				goto IL_2CA;
			case GEnum50.DoubleNullable:
				goto IL_2D7;
			case GEnum50.DateTime:
				goto IL_2F8;
			case GEnum50.DateTimeNullable:
				goto IL_305;
			case GEnum50.DateTimeOffset:
				goto IL_326;
			case GEnum50.DateTimeOffsetNullable:
				goto IL_333;
			case GEnum50.Decimal:
				goto IL_354;
			case GEnum50.DecimalNullable:
				goto IL_361;
			case GEnum50.Guid:
				goto IL_382;
			case GEnum50.GuidNullable:
				goto IL_38F;
			case GEnum50.TimeSpan:
				goto IL_3B0;
			case GEnum50.TimeSpanNullable:
				goto IL_3BD;
			case GEnum50.BigInteger:
				goto IL_3DE;
			case GEnum50.BigIntegerNullable:
				goto IL_3F0;
			case GEnum50.Uri:
				goto IL_416;
			case GEnum50.String:
				goto IL_423;
			case GEnum50.Bytes:
				goto IL_430;
			case GEnum50.DBNull:
				goto IL_43D;
			default:
			{
				IConvertible convertible = object_0 as IConvertible;
				if (convertible == null)
				{
					goto IL_C1;
				}
				GClass92.Method7418(convertible, out genum50_0, out object_0);
				break;
			}
			}
		}
		IL_C1:
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		throw GClass92.Method7419(gclass92_0, object_0);
		IL_D3:
		gclass92_0.WriteValue((char)object_0);
		return;
		IL_E0:
		gclass92_0.WriteValue((object_0 == null) ? null : new char?((char)object_0));
		return;
		IL_100:
		gclass92_0.WriteValue((bool)object_0);
		return;
		IL_10D:
		gclass92_0.WriteValue((object_0 == null) ? null : new bool?((bool)object_0));
		return;
		IL_12D:
		gclass92_0.WriteValue((sbyte)object_0);
		return;
		IL_13A:
		gclass92_0.WriteValue((object_0 == null) ? null : new sbyte?((sbyte)object_0));
		return;
		IL_15A:
		gclass92_0.WriteValue((short)object_0);
		return;
		IL_167:
		gclass92_0.WriteValue((object_0 == null) ? null : new short?((short)object_0));
		return;
		IL_188:
		gclass92_0.WriteValue((ushort)object_0);
		return;
		IL_195:
		gclass92_0.WriteValue((object_0 == null) ? null : new ushort?((ushort)object_0));
		return;
		IL_1B6:
		gclass92_0.WriteValue((int)object_0);
		return;
		IL_1C3:
		gclass92_0.WriteValue((object_0 == null) ? null : new int?((int)object_0));
		return;
		IL_1E4:
		gclass92_0.WriteValue((byte)object_0);
		return;
		IL_1F1:
		gclass92_0.WriteValue((object_0 == null) ? null : new byte?((byte)object_0));
		return;
		IL_212:
		gclass92_0.WriteValue((uint)object_0);
		return;
		IL_21F:
		gclass92_0.WriteValue((object_0 == null) ? null : new uint?((uint)object_0));
		return;
		IL_240:
		gclass92_0.WriteValue((long)object_0);
		return;
		IL_24D:
		gclass92_0.WriteValue((object_0 == null) ? null : new long?((long)object_0));
		return;
		IL_26E:
		gclass92_0.WriteValue((ulong)object_0);
		return;
		IL_27B:
		gclass92_0.WriteValue((object_0 == null) ? null : new ulong?((ulong)object_0));
		return;
		IL_29C:
		gclass92_0.WriteValue((float)object_0);
		return;
		IL_2A9:
		gclass92_0.WriteValue((object_0 == null) ? null : new float?((float)object_0));
		return;
		IL_2CA:
		gclass92_0.WriteValue((double)object_0);
		return;
		IL_2D7:
		gclass92_0.WriteValue((object_0 == null) ? null : new double?((double)object_0));
		return;
		IL_2F8:
		gclass92_0.WriteValue((DateTime)object_0);
		return;
		IL_305:
		gclass92_0.WriteValue((object_0 == null) ? null : new DateTime?((DateTime)object_0));
		return;
		IL_326:
		gclass92_0.WriteValue((DateTimeOffset)object_0);
		return;
		IL_333:
		gclass92_0.WriteValue((object_0 == null) ? null : new DateTimeOffset?((DateTimeOffset)object_0));
		return;
		IL_354:
		gclass92_0.WriteValue((decimal)object_0);
		return;
		IL_361:
		gclass92_0.WriteValue((object_0 == null) ? null : new decimal?((decimal)object_0));
		return;
		IL_382:
		gclass92_0.WriteValue((Guid)object_0);
		return;
		IL_38F:
		gclass92_0.WriteValue((object_0 == null) ? null : new Guid?((Guid)object_0));
		return;
		IL_3B0:
		gclass92_0.WriteValue((TimeSpan)object_0);
		return;
		IL_3BD:
		gclass92_0.WriteValue((object_0 == null) ? null : new TimeSpan?((TimeSpan)object_0));
		return;
		IL_3DE:
		gclass92_0.WriteValue((BigInteger)object_0);
		return;
		IL_3F0:
		gclass92_0.WriteValue((object_0 == null) ? null : new BigInteger?((BigInteger)object_0));
		return;
		IL_416:
		gclass92_0.WriteValue((Uri)object_0);
		return;
		IL_423:
		gclass92_0.WriteValue((string)object_0);
		return;
		IL_430:
		gclass92_0.WriteValue((byte[])object_0);
		return;
		IL_43D:
		gclass92_0.WriteNull();
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x0004D958 File Offset: 0x0004BB58
	private static void Method7418(IConvertible iconvertible_0, out GEnum50 genum50_0, out object object_0)
	{
		GClass217 gclass = GClass111.Method1492(iconvertible_0);
		genum50_0 = ((gclass.GetRecoveredType20618318_10685() == GEnum50.Object) ? GEnum50.String : gclass.GetRecoveredType20618318_10685());
		Type conversionType = (gclass.GetRecoveredType20618318_10685() == GEnum50.Object) ? typeof(string) : gclass.GetType8317_10684();
		object_0 = iconvertible_0.ToType(conversionType, CultureInfo.InvariantCulture);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x0000A7D7 File Offset: 0x000089D7
	private static GException4 Method7419(GClass92 gclass92_0, object object_0)
	{
		return GException4.Method12341(gclass92_0, "Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()), null);
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x0004D9AC File Offset: 0x0004BBAC
	protected void Method7420(GEnum108 genum108_0, object object_0)
	{
		switch (genum108_0)
		{
		case GEnum108.StartObject:
			this.Method7424(genum108_0, GEnum21.Object);
			return;
		case GEnum108.StartArray:
			this.Method7424(genum108_0, GEnum21.Array);
			return;
		case GEnum108.StartConstructor:
			this.Method7424(genum108_0, GEnum21.Constructor);
			return;
		case GEnum108.PropertyName:
		{
			string text = object_0 as string;
			if (text == null)
			{
				throw new ArgumentException("A name is required when setting property name state.", "#=zUkSU2UA=");
			}
			this.Method7422(text);
			return;
		}
		case GEnum108.Comment:
			this.Method7427();
			return;
		case GEnum108.Raw:
			this.Method7423();
			return;
		case GEnum108.Integer:
		case GEnum108.Float:
		case GEnum108.String:
		case GEnum108.Boolean:
		case GEnum108.Null:
		case GEnum108.Undefined:
		case GEnum108.Date:
		case GEnum108.Bytes:
			this.Method7425(genum108_0);
			return;
		case GEnum108.EndObject:
			this.Method7421(GEnum21.Object);
			return;
		case GEnum108.EndArray:
			this.Method7421(GEnum21.Array);
			return;
		case GEnum108.EndConstructor:
			this.Method7421(GEnum21.Constructor);
			return;
		default:
			throw new ArgumentOutOfRangeException("#=zYsNdI_Q=");
		}
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0000A7F5 File Offset: 0x000089F5
	internal void Method7421(GEnum21 genum21_0)
	{
		this.Method7363(genum21_0);
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0000A7FE File Offset: 0x000089FE
	internal void Method7422(string string_0)
	{
		this.jsonPosition.text3 = string_0;
		this.Method7370(GEnum108.PropertyName);
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00006E54 File Offset: 0x00005054
	internal void Method7423()
	{
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x0000A813 File Offset: 0x00008A13
	internal void Method7424(GEnum108 genum108_0, GEnum21 genum21_0)
	{
		this.Method7336();
		this.Method7370(genum108_0);
		this.Method7337(genum21_0);
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x0000A829 File Offset: 0x00008A29
	internal void Method7425(GEnum108 genum108_0)
	{
		this.Method7336();
		this.Method7370(genum108_0);
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x0000A838 File Offset: 0x00008A38
	internal void Method7426(string string_0)
	{
		if (string_0 != null && !GClass164.Method6830(string_0))
		{
			throw GException4.Method12341(this, "Only white space characters should be used.", null);
		}
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x0000A852 File Offset: 0x00008A52
	internal void Method7427()
	{
		this.Method7370(GEnum108.Comment);
	}

	// Token: 0x04000480 RID: 1152
	private static readonly GClass92.GEnum23[][] _recoveredType1272ArrayArray5701;

	// Token: 0x04000481 RID: 1153
	internal static readonly GClass92.GEnum23[][] _recoveredType1272ArrayArray5702 = new GClass92.GEnum23[][]
	{
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.ConstructorStart,
			GClass92.GEnum23.ConstructorStart,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.ConstructorStart,
			GClass92.GEnum23.ConstructorStart,
			GClass92.GEnum23.ConstructorStart,
			GClass92.GEnum23.ConstructorStart,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.Property,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Property,
			GClass92.GEnum23.Property,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.Start,
			GClass92.GEnum23.Property,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.Object,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.Array,
			GClass92.GEnum23.Constructor,
			GClass92.GEnum23.Constructor,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.Start,
			GClass92.GEnum23.Property,
			GClass92.GEnum23.ObjectStart,
			GClass92.GEnum23.Object,
			GClass92.GEnum23.ArrayStart,
			GClass92.GEnum23.Array,
			GClass92.GEnum23.Constructor,
			GClass92.GEnum23.Constructor,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		},
		new GClass92.GEnum23[]
		{
			GClass92.GEnum23.Start,
			GClass92.GEnum23.Object,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Array,
			GClass92.GEnum23.Array,
			GClass92.GEnum23.Constructor,
			GClass92.GEnum23.Constructor,
			GClass92.GEnum23.Error,
			GClass92.GEnum23.Error
		}
	};

	// Token: 0x04000482 RID: 1154
	[GAttribute17(2)]
	private List<GStruct29> list2;

	// Token: 0x04000483 RID: 1155
	private GStruct29 jsonPosition;

	// Token: 0x04000484 RID: 1156
	private GClass92.GEnum23 writerState2;

	// Token: 0x04000485 RID: 1157
	private GEnum20 formatting2;

	// Token: 0x04000486 RID: 1158
	private bool flag4;

	// Token: 0x04000487 RID: 1159
	private bool flag5;

	// Token: 0x04000488 RID: 1160
	private GEnum14 dateFormatHandling2;

	// Token: 0x04000489 RID: 1161
	private GEnum16 dateTimeZoneHandling2;

	// Token: 0x0400048A RID: 1162
	private GEnum29 stringEscapeHandling2;

	// Token: 0x0400048B RID: 1163
	private GEnum18 floatFormatHandling2;

	// Token: 0x0400048C RID: 1164
	[GAttribute17(2)]
	private string text3;

	// Token: 0x0400048D RID: 1165
	[GAttribute17(2)]
	private CultureInfo cultureInfo2;

	// Token: 0x020000E7 RID: 231
	[GAttribute18(0)]
	public enum GEnum23
	{
		// Token: 0x0400048F RID: 1167
		Start,
		// Token: 0x04000490 RID: 1168
		Property,
		// Token: 0x04000491 RID: 1169
		ObjectStart,
		// Token: 0x04000492 RID: 1170
		Object,
		// Token: 0x04000493 RID: 1171
		ArrayStart,
		// Token: 0x04000494 RID: 1172
		Array,
		// Token: 0x04000495 RID: 1173
		ConstructorStart,
		// Token: 0x04000496 RID: 1174
		Constructor,
		// Token: 0x04000497 RID: 1175
		Closed,
		// Token: 0x04000498 RID: 1176
		Error
	}
}
