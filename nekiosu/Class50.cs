using System;
using System.Globalization;

// Token: 0x02000546 RID: 1350
[Attribute2]
internal sealed class Class50
{
	// Token: 0x06002982 RID: 10626 RVA: 0x000F67E8 File Offset: 0x000F49E8
	internal Class50(string string_8, string string_9, string string_10, Enum7 enum7_1, string string_11)
	{
		this.string_0 = string_8;
		this.string_1 = string_9;
		this.string_2 = string_10;
		this.enum7_0 = enum7_1;
		this.string_3 = string_11;
	}

	// Token: 0x06002983 RID: 10627 RVA: 0x0001FEE2 File Offset: 0x0001E0E2
	internal static Class50 smethod_0(string string_8, string string_9, string string_10, bool bool_1)
	{
		return new Class50(string_8, string_9, string_10, Enum7.Toggle, bool_1 ? "1" : "0");
	}

	// Token: 0x06002984 RID: 10628 RVA: 0x0001FEFC File Offset: 0x0001E0FC
	internal static Class50 smethod_1(string string_8, string string_9, string string_10, float float_3, float float_4, float float_5, float float_6, string string_11 = "0.##")
	{
		return new Class50(string_8, string_9, string_10, Enum7.Number, Class50.smethod_3(float_3))
		{
			float_0 = float_4,
			float_1 = float_5,
			float_2 = float_6,
			string_4 = string_11
		};
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x0001FF2D File Offset: 0x0001E12D
	internal static Class50 smethod_2(string string_8, string string_9, string string_10, string string_11, string[] string_12, string[] string_13 = null)
	{
		return new Class50(string_8, string_9, string_10, Enum7.Choice, string_11)
		{
			string_6 = string_12,
			string_7 = (string_13 ?? string_12)
		};
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x0001FF4F File Offset: 0x0001E14F
	internal static Class50 Colour(string string_8, string string_9, string string_10, GStruct88 gstruct88_0)
	{
		return new Class50(string_8, string_9, string_10, Enum7.Colour, Class50.smethod_4(gstruct88_0));
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x0001FF60 File Offset: 0x0001E160
	internal static Class50 Text(string string_8, string string_9, string string_10, string string_11, int int_1 = 200)
	{
		return new Class50(string_8, string_9, string_10, Enum7.Text, string_11)
		{
			int_0 = int_1
		};
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x0001FF74 File Offset: 0x0001E174
	internal string[] method_0()
	{
		string[] result;
		if (this.func_0 == null)
		{
			if ((result = this.string_6) == null)
			{
				return new string[0];
			}
		}
		else
		{
			result = this.func_0();
		}
		return result;
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x0001FF9A File Offset: 0x0001E19A
	internal string[] method_1()
	{
		string[] result;
		if (this.func_1 == null)
		{
			if ((result = this.string_7) != null)
			{
				return result;
			}
		}
		else if ((result = this.func_1()) != null)
		{
			return result;
		}
		result = this.method_0();
		return result;
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x000F684C File Offset: 0x000F4A4C
	internal string method_2(string string_8)
	{
		string[] array = this.method_0();
		string[] array2 = this.method_1();
		int i = 0;
		while (i < array.Length)
		{
			if (!string.Equals(array[i], string_8, StringComparison.OrdinalIgnoreCase))
			{
				i++;
			}
			else
			{
				if (i >= array2.Length)
				{
					return array[i];
				}
				return array2[i];
			}
		}
		return string_8;
	}

	// Token: 0x0600298B RID: 10635 RVA: 0x000F6890 File Offset: 0x000F4A90
	internal string method_3(string string_8)
	{
		switch (this.enum7_0)
		{
		case Enum7.Toggle:
			if (!(string_8 == "1") && !string.Equals(string_8, "true", StringComparison.OrdinalIgnoreCase))
			{
				return "0";
			}
			return "1";
		case Enum7.Number:
		{
			float num;
			if (float.TryParse(string_8, NumberStyles.Float, CultureInfo.InvariantCulture, out num) && !float.IsNaN(num) && !float.IsInfinity(num))
			{
				if (this.float_2 > 0f)
				{
					num = (float)(Math.Round((double)((num - this.float_0) / this.float_2)) * (double)this.float_2 + (double)this.float_0);
				}
				return Class50.smethod_3(Math.Max(this.float_0, Math.Min(this.float_1, num)));
			}
			return this.string_3;
		}
		case Enum7.Choice:
			foreach (string text in this.method_0())
			{
				if (string.Equals(text, string_8, StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
			}
			if (this.func_0 != null && !string.IsNullOrEmpty(string_8))
			{
				return string_8;
			}
			return this.string_3;
		case Enum7.Colour:
		{
			GStruct88 gstruct88_;
			if (!Class50.smethod_5(string_8, out gstruct88_))
			{
				return this.string_3;
			}
			return Class50.smethod_4(gstruct88_);
		}
		default:
			string_8 = (string_8 ?? string.Empty);
			if (string_8.Length <= this.int_0)
			{
				return string_8;
			}
			return string_8.Substring(0, this.int_0);
		}
	}

	// Token: 0x0600298C RID: 10636 RVA: 0x000F69E4 File Offset: 0x000F4BE4
	internal string Display(float float_3)
	{
		if (float_3 == 0f && this.string_5 != null)
		{
			return this.string_5;
		}
		if (!this.bool_0)
		{
			return float_3.ToString(this.string_4, CultureInfo.InvariantCulture);
		}
		return (float_3 * 100f).ToString("0", CultureInfo.InvariantCulture) + "%";
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x0001FFC4 File Offset: 0x0001E1C4
	internal static string smethod_3(float float_3)
	{
		return float_3.ToString("0.####", CultureInfo.InvariantCulture);
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x000F6A48 File Offset: 0x000F4C48
	internal static string smethod_4(GStruct88 gstruct88_0)
	{
		return "#" + gstruct88_0.R.ToString("X2", CultureInfo.InvariantCulture) + gstruct88_0.G.ToString("X2", CultureInfo.InvariantCulture) + gstruct88_0.B.ToString("X2", CultureInfo.InvariantCulture);
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x000F6AA4 File Offset: 0x000F4CA4
	internal static bool smethod_5(string string_8, out GStruct88 gstruct88_0)
	{
		gstruct88_0 = GStruct88.White;
		if (string.IsNullOrEmpty(string_8))
		{
			return false;
		}
		string text = string_8.Trim().TrimStart(new char[]
		{
			'#'
		});
		if (text.Length == 3)
		{
			text = new string(new char[]
			{
				text[0],
				text[0],
				text[1],
				text[1],
				text[2],
				text[2]
			});
		}
		int num;
		if (text.Length == 6 && int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num))
		{
			gstruct88_0 = new GStruct88((byte)(num >> 16), (byte)(num >> 8), (byte)num);
			return true;
		}
		return false;
	}

	// Token: 0x04001E23 RID: 7715
	internal readonly string string_0;

	// Token: 0x04001E24 RID: 7716
	internal readonly string string_1;

	// Token: 0x04001E25 RID: 7717
	internal readonly string string_2;

	// Token: 0x04001E26 RID: 7718
	internal readonly Enum7 enum7_0;

	// Token: 0x04001E27 RID: 7719
	internal readonly string string_3;

	// Token: 0x04001E28 RID: 7720
	internal float float_0;

	// Token: 0x04001E29 RID: 7721
	internal float float_1 = 1f;

	// Token: 0x04001E2A RID: 7722
	internal float float_2 = 1f;

	// Token: 0x04001E2B RID: 7723
	internal string string_4 = "0";

	// Token: 0x04001E2C RID: 7724
	internal bool bool_0;

	// Token: 0x04001E2D RID: 7725
	internal string string_5;

	// Token: 0x04001E2E RID: 7726
	internal string[] string_6;

	// Token: 0x04001E2F RID: 7727
	internal string[] string_7;

	// Token: 0x04001E30 RID: 7728
	internal Func<string[]> func_0;

	// Token: 0x04001E31 RID: 7729
	internal Func<string[]> func_1;

	// Token: 0x04001E32 RID: 7730
	internal Func<bool> func_2;

	// Token: 0x04001E33 RID: 7731
	internal Func<string> func_3;

	// Token: 0x04001E34 RID: 7732
	internal Action<string> action_0;

	// Token: 0x04001E35 RID: 7733
	internal int int_0 = 200;
}
