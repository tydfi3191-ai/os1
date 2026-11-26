using System;
using System.Runtime.CompilerServices;

// Token: 0x0200050F RID: 1295
[Attribute2]
internal abstract class Class30 : Class22
{
	// Token: 0x0600279A RID: 10138 RVA: 0x0001EC3C File Offset: 0x0001CE3C
	protected Class30(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x000E666C File Offset: 0x000E486C
	protected void method_3()
	{
		this.class49_0.method_2(Class50.smethod_2("font", "Font", "The typeface of the text.", "aller", Class30.string_0, Class30.string_1));
		Class50 @class = this.class49_0.method_2(Class50.smethod_2("weight", "Text weight", "How bold the text is.", "regular", null, null));
		@class.func_0 = (() => Class30.smethod_2(this.class49_0.method_4("font")));
		@class.func_1 = delegate()
		{
			string[] array = Class30.smethod_2(this.class49_0.method_4("font"));
			Converter<string, string> converter;
			if ((converter = Class30.<>O.<0>__WeightName) == null)
			{
				converter = (Class30.<>O.<0>__WeightName = new Converter<string, string>(Class30.smethod_3));
			}
			return Array.ConvertAll<string, string>(array, converter);
		};
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x000E66F4 File Offset: 0x000E48F4
	private static string[] smethod_2(string string_3)
	{
		if (string_3 == "exo")
		{
			return new string[]
			{
				"thin",
				"extralight",
				"light",
				"regular",
				"medium",
				"semibold",
				"bold",
				"extrabold",
				"black"
			};
		}
		if (!(string_3 == "tahoma"))
		{
			return new string[]
			{
				"light",
				"regular",
				"bold"
			};
		}
		return new string[]
		{
			"regular",
			"bold"
		};
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x000E67A0 File Offset: 0x000E49A0
	private static string smethod_3(string string_3)
	{
		if (string_3 == "extralight")
		{
			return "Extra light";
		}
		if (string_3 == "semibold")
		{
			return "Semi bold";
		}
		if (!(string_3 == "extrabold"))
		{
			return char.ToUpperInvariant(string_3[0]).ToString() + string_3.Substring(1);
		}
		return "Extra bold";
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x000E6808 File Offset: 0x000E4A08
	private static GEnum272 smethod_4(string string_3, string string_4, out bool bool_1)
	{
		bool_1 = (string_4 == "bold");
		if (string_3 == "exo")
		{
			if (string_4 != null)
			{
				switch (string_4.Length)
				{
				case 4:
					if (string_4 == "thin")
					{
						return (GEnum272)11;
					}
					break;
				case 5:
				{
					char c = string_4[0];
					if (c != 'b')
					{
						if (c == 'l')
						{
							if (string_4 == "light")
							{
								return (GEnum272)8;
							}
						}
					}
					else if (string_4 == "black")
					{
						return (GEnum272)5;
					}
					break;
				}
				case 6:
					if (string_4 == "medium")
					{
						return (GEnum272)9;
					}
					break;
				case 8:
					if (string_4 == "semibold")
					{
						return (GEnum272)10;
					}
					break;
				case 9:
					if (string_4 == "extrabold")
					{
						return (GEnum272)6;
					}
					break;
				case 10:
					if (string_4 == "extralight")
					{
						return (GEnum272)7;
					}
					break;
				}
			}
			return (GEnum272)4;
		}
		if (string_3 == "tahoma")
		{
			return (GEnum272)2;
		}
		if (!(string_4 == "light"))
		{
			return (GEnum272)1;
		}
		return (GEnum272)0;
	}

	// Token: 0x0600279F RID: 10143
	protected abstract string GetText();

	// Token: 0x060027A0 RID: 10144 RVA: 0x000E6908 File Offset: 0x000E4B08
	internal override void Build()
	{
		string string_ = this.class49_0.method_4("font");
		string text = this.class49_0.method_4("weight");
		if (Array.IndexOf<string>(Class30.smethod_2(string_), text) < 0)
		{
			text = "regular";
		}
		this.string_2 = this.GetText();
		this.gclass1367_0 = base.method_0<GClass1367>(Class22.smethod_0(this.string_2, 25f, base.Pivot, GEnum275.CentreLeft, GStruct88.White, false), true);
		bool bool_;
		this.gclass1367_0.method_66(Class30.smethod_4(string_, text, out bool_));
		this.gclass1367_0.method_53(bool_);
	}

	// Token: 0x060027A1 RID: 10145 RVA: 0x000E69A4 File Offset: 0x000E4BA4
	protected override void OnSettingChanged(string string_3)
	{
		if (string_3 == "font" && Array.IndexOf<string>(Class30.smethod_2(this.class49_0.method_4("font")), this.class49_0.method_4("weight")) < 0)
		{
			this.class49_0.method_9("weight", "regular");
		}
		base.OnSettingChanged(string_3);
	}

	// Token: 0x060027A2 RID: 10146 RVA: 0x000E6A08 File Offset: 0x000E4C08
	internal override void Update()
	{
		if (this.gclass1367_0 == null)
		{
			return;
		}
		base.method_2(this.gclass1367_0, 25f);
		string text = this.GetText();
		if (text != this.string_2)
		{
			this.string_2 = text;
			this.gclass1367_0.SetText(text);
		}
	}

	// Token: 0x04001C9B RID: 7323
	private const float float_0 = 25f;

	// Token: 0x04001C9C RID: 7324
	private static readonly string[] string_0 = new string[]
	{
		"aller",
		"exo",
		"tahoma"
	};

	// Token: 0x04001C9D RID: 7325
	private static readonly string[] string_1 = new string[]
	{
		"Aller",
		"Exo 2.0",
		"Tahoma"
	};

	// Token: 0x04001C9E RID: 7326
	private GClass1367 gclass1367_0;

	// Token: 0x04001C9F RID: 7327
	private string string_2;

	// Token: 0x02000510 RID: 1296
	[Attribute2]
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04001CA0 RID: 7328
		public static Converter<string, string> <0>__WeightName;
	}
}
