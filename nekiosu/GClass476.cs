using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

// Token: 0x020000CD RID: 205
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
public sealed class GClass476 : GClass470
{
	// Token: 0x0600053F RID: 1343 RVA: 0x00046494 File Offset: 0x00044694
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		Regex regex_ = (Regex)object_0;
		GClass93 gclass = gclass92_0 as GClass93;
		if (gclass != null)
		{
			this.Method12721(gclass, regex_);
			return;
		}
		this.Method12722(gclass92_0, regex_, gclass102_0);
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x000090FA File Offset: 0x000072FA
	private bool Method12720(RegexOptions regexOptions_0, RegexOptions regexOptions_1)
	{
		return (regexOptions_0 & regexOptions_1) == regexOptions_1;
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x000464D0 File Offset: 0x000446D0
	private void Method12721(GClass93 gclass93_0, Regex regex_0)
	{
		string text = null;
		if (this.Method12720(regex_0.Options, RegexOptions.IgnoreCase))
		{
			text += "i";
		}
		if (this.Method12720(regex_0.Options, RegexOptions.Multiline))
		{
			text += "m";
		}
		if (this.Method12720(regex_0.Options, RegexOptions.Singleline))
		{
			text += "s";
		}
		text += "u";
		if (this.Method12720(regex_0.Options, RegexOptions.ExplicitCapture))
		{
			text += "x";
		}
		gclass93_0.Method12992(regex_0.ToString(), text);
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x00046568 File Offset: 0x00044768
	private void Method12722(GClass92 gclass92_0, Regex regex_0, GClass102 gclass102_0)
	{
		GClass54 gclass = gclass102_0.Method1759() as GClass54;
		gclass92_0.WriteStartObject();
		gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Pattern") : "Pattern");
		gclass92_0.WriteValue(regex_0.ToString());
		gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Options") : "Options");
		gclass102_0.Method3848(gclass92_0, regex_0.Options);
		gclass92_0.WriteEndObject();
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x000465E4 File Offset: 0x000447E4
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		GEnum108 tokenType = gclass86_0.GetTokenType();
		object result;
		if (tokenType != GEnum108.StartObject)
		{
			if (tokenType != GEnum108.String)
			{
				if (tokenType != GEnum108.Null)
				{
					throw GException3.Method1687(gclass86_0, "Unexpected token when reading Regex.");
				}
				result = null;
			}
			else
			{
				result = this.Method12723(gclass86_0);
			}
		}
		else
		{
			result = this.Method12724(gclass86_0, gclass102_0);
		}
		return result;
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x0004662C File Offset: 0x0004482C
	private object Method12723(GClass86 gclass86_0)
	{
		string text = (string)gclass86_0.GetValue();
		if (text.Length > 0 && text[0] == '/')
		{
			int num = text.LastIndexOf('/');
			if (num > 0)
			{
				string pattern = text.Substring(1, num - 1);
				RegexOptions options = GClass221.Method11635(text.Substring(num + 1));
				return new Regex(pattern, options);
			}
		}
		throw GException3.Method1687(gclass86_0, "Regex pattern must be enclosed by slashes.");
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00046694 File Offset: 0x00044894
	private Regex Method12724(GClass86 gclass86_0, GClass102 gclass102_0)
	{
		string text = null;
		RegexOptions? regexOptions = null;
		while (gclass86_0.Read())
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType == GEnum108.EndObject)
				{
					if (text == null)
					{
						throw GException3.Method1687(gclass86_0, "Error deserializing Regex. No pattern found.");
					}
					return new Regex(text, regexOptions.GetValueOrDefault());
				}
			}
			else
			{
				string a = gclass86_0.GetValue().ToString();
				if (!gclass86_0.Read())
				{
					throw GException3.Method1687(gclass86_0, "Unexpected end when reading Regex.");
				}
				if (string.Equals(a, "Pattern", StringComparison.OrdinalIgnoreCase))
				{
					text = (string)gclass86_0.GetValue();
				}
				else if (string.Equals(a, "Options", StringComparison.OrdinalIgnoreCase))
				{
					regexOptions = new RegexOptions?(gclass102_0.Method3841<RegexOptions>(gclass86_0));
				}
				else
				{
					gclass86_0.Skip();
				}
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected end when reading Regex.");
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x00009102 File Offset: 0x00007302
	public override bool CanConvert(Type type_0)
	{
		return type_0.Name == "Regex" && this.Method12725(type_0);
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x0000911F File Offset: 0x0000731F
	private bool Method12725(Type type_0)
	{
		return type_0 == typeof(Regex);
	}
}
