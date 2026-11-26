using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

// Token: 0x02000160 RID: 352
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass234 : GClass232
{
	// Token: 0x06000C0E RID: 3086 RVA: 0x0000DD87 File Offset: 0x0000BF87
	public GClass234(GEnum45 genum45_0, object object_0, [GAttribute17(2)] object object_1) : base(genum45_0)
	{
		this.value3 = object_0;
		this.value4 = object_1;
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0005CF90 File Offset: 0x0005B190
	private IEnumerable<GClass495> Method7746(GClass495 gclass495_0, GClass495 gclass495_1, [GAttribute17(2)] object object_0)
	{
		GClass495 gclass = object_0 as GClass495;
		if (gclass != null)
		{
			return new GClass495[]
			{
				gclass
			};
		}
		List<GClass113> list = object_0 as List<GClass113>;
		if (list != null)
		{
			return GClass98.Method12272(list, gclass495_0, gclass495_1, null);
		}
		return GClass131.GetItemArray2540_3182<GClass495>();
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x0005CFCC File Offset: 0x0005B1CC
	public override bool Method12763(GClass495 gclass495_0, GClass495 gclass495_1, [GAttribute17(2)] GClass166 gclass166_0)
	{
		if (this._recoveredType19089989 == (GEnum45)3)
		{
			return this.Method7746(gclass495_0, gclass495_1, this.value3).Any<GClass495>();
		}
		using (IEnumerator<GClass495> enumerator = this.Method7746(gclass495_0, gclass495_1, this.value3).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				IEnumerable<GClass495> enumerable = this.Method7746(gclass495_0, gclass495_1, this.value4);
				ICollection<GClass495> collection = (enumerable as ICollection<GClass495>) ?? enumerable.ToList<GClass495>();
				do
				{
					GClass495 gclass495_2 = enumerator.Current;
					foreach (GClass495 gclass495_3 in collection)
					{
						if (this.Method7748(gclass495_2, gclass495_3, gclass166_0))
						{
							return true;
						}
					}
				}
				while (enumerator.MoveNext());
			}
		}
		return false;
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x0005D0B0 File Offset: 0x0005B2B0
	private bool Method7748(GClass495 gclass495_0, GClass495 gclass495_1, [GAttribute17(2)] GClass166 gclass166_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		if (gclass != null)
		{
			GClass501 gclass2 = gclass495_1 as GClass501;
			if (gclass2 != null)
			{
				switch (this._recoveredType19089989)
				{
				case (GEnum45)1:
					if (GClass234.Method7750(gclass, gclass2))
					{
						return true;
					}
					return false;
				case (GEnum45)2:
					if (!GClass234.Method7750(gclass, gclass2))
					{
						return true;
					}
					return false;
				case (GEnum45)3:
					return true;
				case (GEnum45)4:
					if (gclass.CompareTo(gclass2) < 0)
					{
						return true;
					}
					return false;
				case (GEnum45)5:
					if (gclass.CompareTo(gclass2) <= 0)
					{
						return true;
					}
					return false;
				case (GEnum45)6:
					if (gclass.CompareTo(gclass2) > 0)
					{
						return true;
					}
					return false;
				case (GEnum45)7:
					if (gclass.CompareTo(gclass2) >= 0)
					{
						return true;
					}
					return false;
				case (GEnum45)8:
				case (GEnum45)9:
					return false;
				case (GEnum45)10:
					if (GClass234.Method7749(gclass, gclass2, gclass166_0))
					{
						return true;
					}
					return false;
				case (GEnum45)11:
					if (GClass234.Method7751(gclass, gclass2))
					{
						return true;
					}
					return false;
				case (GEnum45)12:
					if (!GClass234.Method7751(gclass, gclass2))
					{
						return true;
					}
					return false;
				default:
					return false;
				}
			}
		}
		if (this._recoveredType19089989 - (GEnum45)2 <= 1)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x0005D190 File Offset: 0x0005B390
	private static bool Method7749(GClass501 gclass501_0, GClass501 gclass501_1, [GAttribute17(2)] GClass166 gclass166_0)
	{
		if (gclass501_0.Type == GEnum49.String)
		{
			if (gclass501_1.Type == GEnum49.String)
			{
				string text = (string)gclass501_1.Value;
				int num = text.LastIndexOf('/');
				string pattern = text.Substring(1, num - 1);
				string string_ = text.Substring(num + 1);
				return Regex.IsMatch((string)gclass501_0.Value, pattern, GClass221.Method11635(string_));
			}
		}
		return false;
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x0005D1F4 File Offset: 0x0005B3F4
	internal static bool Method7750(GClass501 gclass501_0, GClass501 gclass501_1)
	{
		if (gclass501_0.Equals(gclass501_1))
		{
			return true;
		}
		if ((gclass501_0.Type == GEnum49.Integer && gclass501_1.Type == GEnum49.Float) || (gclass501_0.Type == GEnum49.Float && gclass501_1.Type == GEnum49.Integer))
		{
			return GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, gclass501_1.Value) == 0;
		}
		if (gclass501_1.Type != GEnum49.String)
		{
			return false;
		}
		string b = (string)gclass501_1.Value;
		string a;
		switch (gclass501_0.Type)
		{
		case GEnum49.Date:
			using (StringWriter stringWriter = GClass164.Method6831(64))
			{
				object value = gclass501_0.Value;
				if (value is DateTimeOffset)
				{
					DateTimeOffset dateTimeOffset_ = (DateTimeOffset)value;
					GClass125.Method2136(stringWriter, dateTimeOffset_, (GEnum14)0, null, CultureInfo.InvariantCulture);
				}
				else
				{
					GClass125.Method2131(stringWriter, (DateTime)gclass501_0.Value, (GEnum14)0, null, CultureInfo.InvariantCulture);
				}
				a = stringWriter.ToString();
				goto IL_11D;
			}
			break;
		case GEnum49.Bytes:
			a = Convert.ToBase64String((byte[])gclass501_0.Value);
			goto IL_11D;
		case GEnum49.Guid:
		case GEnum49.TimeSpan:
			a = gclass501_0.Value.ToString();
			goto IL_11D;
		case GEnum49.Uri:
			a = ((Uri)gclass501_0.Value).OriginalString;
			goto IL_11D;
		}
		return false;
		IL_11D:
		return string.Equals(a, b, StringComparison.Ordinal);
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x0005D338 File Offset: 0x0005B538
	internal static bool Method7751(GClass501 gclass501_0, GClass501 gclass501_1)
	{
		if ((gclass501_0.Type == GEnum49.Integer && gclass501_1.Type == GEnum49.Float) || (gclass501_0.Type == GEnum49.Float && gclass501_1.Type == GEnum49.Integer))
		{
			return GClass501.Method14358(gclass501_0.Type, gclass501_0.Value, gclass501_1.Value) == 0;
		}
		return gclass501_0.Type == gclass501_1.Type && gclass501_0.Equals(gclass501_1);
	}

	// Token: 0x040005EE RID: 1518
	public readonly object value3;

	// Token: 0x040005EF RID: 1519
	[GAttribute17(2)]
	public readonly object value4;
}
