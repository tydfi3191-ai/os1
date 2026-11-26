using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Token: 0x020000DE RID: 222
[GAttribute18(1)]
[GAttribute17(0)]
public struct GStruct29
{
	// Token: 0x060005AB RID: 1451 RVA: 0x00009519 File Offset: 0x00007719
	public GStruct29(GEnum21 genum21_0)
	{
		this.jsonContainerType2 = genum21_0;
		this.flag = GStruct29.Method3520(genum21_0);
		this.number = -1;
		this.text3 = null;
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x0004848C File Offset: 0x0004668C
	internal int Method3518()
	{
		GEnum21 genum = this.jsonContainerType2;
		if (genum == GEnum21.Object)
		{
			return this.text3.Length + 5;
		}
		if (genum - GEnum21.Array > 1)
		{
			throw new ArgumentOutOfRangeException("Type");
		}
		return GClass134.Method3211((ulong)((long)this.number)) + 2;
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x000484D4 File Offset: 0x000466D4
	[GAttribute18(2)]
	internal void Method3519([GAttribute17(1)] StringBuilder stringBuilder_0, ref StringWriter stringWriter_0, ref char[] char_0)
	{
		GEnum21 genum = this.jsonContainerType2;
		if (genum != GEnum21.Object)
		{
			if (genum - GEnum21.Array > 1)
			{
				return;
			}
			stringBuilder_0.Append('[');
			stringBuilder_0.Append(this.number);
			stringBuilder_0.Append(']');
			return;
		}
		else
		{
			string text = this.text3;
			if (text.IndexOfAny(GStruct29.charArray2) != -1)
			{
				stringBuilder_0.Append("['");
				if (stringWriter_0 == null)
				{
					stringWriter_0 = new StringWriter(stringBuilder_0);
				}
				GClass148.Method4462(stringWriter_0, text, '\'', false, GClass148.flagArray2, (GEnum29)0, null, ref char_0);
				stringBuilder_0.Append("']");
				return;
			}
			if (stringBuilder_0.Length > 0)
			{
				stringBuilder_0.Append('.');
			}
			stringBuilder_0.Append(text);
			return;
		}
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x0000953C File Offset: 0x0000773C
	internal static bool Method3520(GEnum21 genum21_0)
	{
		return genum21_0 == GEnum21.Array || genum21_0 == GEnum21.Constructor;
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x0004857C File Offset: 0x0004677C
	internal static string Method3521(List<GStruct29> list_0, GStruct29? nullable_0)
	{
		int num = 0;
		if (list_0 != null)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				num += list_0[i].Method3518();
			}
		}
		if (nullable_0 != null)
		{
			num += nullable_0.GetValueOrDefault().Method3518();
		}
		StringBuilder stringBuilder = new StringBuilder(num);
		StringWriter stringWriter = null;
		char[] array = null;
		if (list_0 != null)
		{
			foreach (GStruct29 gstruct in list_0)
			{
				gstruct.Method3519(stringBuilder, ref stringWriter, ref array);
			}
		}
		if (nullable_0 != null)
		{
			nullable_0.GetValueOrDefault().Method3519(stringBuilder, ref stringWriter, ref array);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x00048650 File Offset: 0x00046850
	internal static string Method3522([GAttribute17(2)] GInterface5 ginterface5_0, string string_0, string string_1)
	{
		if (!string_1.EndsWith(Environment.NewLine, StringComparison.Ordinal))
		{
			string_1 = string_1.Trim();
			if (!string_1.Method6844('.'))
			{
				string_1 += ".";
			}
			string_1 += " ";
		}
		string_1 += "Path '{0}'".Method6825(CultureInfo.InvariantCulture, string_0);
		if (ginterface5_0 != null && ginterface5_0.HasLineInfo())
		{
			string_1 += ", line {0}, position {1}".Method6825(CultureInfo.InvariantCulture, ginterface5_0.GetLineNumber(), ginterface5_0.GetLinePosition());
		}
		string_1 += ".";
		return string_1;
	}

	// Token: 0x04000436 RID: 1078
	private static readonly char[] charArray2 = new char[]
	{
		'.',
		' ',
		'\'',
		'/',
		'"',
		'[',
		']',
		'(',
		')',
		'\t',
		'\n',
		'\r',
		'\f',
		'\b',
		'\\',
		'\u0085',
		'\u2028',
		'\u2029'
	};

	// Token: 0x04000437 RID: 1079
	internal GEnum21 jsonContainerType2;

	// Token: 0x04000438 RID: 1080
	internal int number;

	// Token: 0x04000439 RID: 1081
	[GAttribute17(2)]
	internal string text3;

	// Token: 0x0400043A RID: 1082
	internal bool flag;
}
