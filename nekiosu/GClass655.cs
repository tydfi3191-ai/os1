using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000474 RID: 1140
public sealed class GClass655 : IEnumerable, IEnumerable<GClass650>
{
	// Token: 0x060022C6 RID: 8902 RVA: 0x0001B9A4 File Offset: 0x00019BA4
	internal GClass655(GClass645 gclass645_1, string string_1)
	{
		this.gclass645_0 = gclass645_1;
		this.string_0 = string_1;
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x0001B9D0 File Offset: 0x00019BD0
	internal bool method_0()
	{
		return this.list_0.Count == 0;
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x000BA390 File Offset: 0x000B8590
	internal void method_1(string string_1, int int_0)
	{
		if (string_1 != null)
		{
			string_1 = string_1.Trim();
			GClass650 gclass = new GClass650(string_1, int_0);
			this.list_0.Add(gclass);
			if (!this.dictionary_0.ContainsKey(gclass.string_1) && !string.IsNullOrEmpty(string_1) && !gclass.bool_0)
			{
				this.dictionary_0.Add(gclass.string_1, gclass.string_2);
			}
		}
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x000BA3F8 File Offset: 0x000B85F8
	internal bool method_2(string string_1, out object object_0, Type type_0)
	{
		object_0 = this.method_7(type_0);
		string text;
		if (!this.dictionary_0.TryGetValue(string_1, out text))
		{
			return false;
		}
		if (string.IsNullOrEmpty(text) && object_0 != null)
		{
			this.method_3("Value is empty", string_1);
			return false;
		}
		if (!this.method_4(text, ref object_0, type_0))
		{
			this.method_3("Expected type " + type_0.Name.ToLower(), string_1);
			return false;
		}
		return true;
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x000BA464 File Offset: 0x000B8664
	private void method_3(string string_1, string string_2)
	{
		GClass655.GClass658 gclass = new GClass655.GClass658();
		gclass.string_0 = string_2;
		string text = ("[" + this.string_0 + "]").PadRight(14);
		string text2 = (this.list_0.Find(new Predicate<GClass650>(gclass.method_0)).int_0.ToString() + ":").PadRight(4);
		GClass1479.smethod_4(string.Concat(new string[]
		{
			"Error in ",
			text,
			" Line ",
			text2,
			" ",
			string_1,
			" (name = ",
			gclass.string_0,
			")"
		}), GEnum206.Runtime, (GEnum245)3);
		GClass1187.gclass621_0.method_2(new GDelegate130(GClass655.GClass657.instance.method_0));
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x000BA538 File Offset: 0x000B8738
	internal bool method_4(string string_1, ref object object_0, Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		Type left = type_0.IsGenericType ? type_0.GetGenericTypeDefinition() : null;
		try
		{
			if (string.IsNullOrEmpty(string_1) && this.method_7(type_0) == null)
			{
				object_0 = null;
			}
			else if (left == typeof(List<>))
			{
				IList list = (IList)Activator.CreateInstance(type_0);
				Type type_ = type_0.GetGenericArguments()[0];
				foreach (string string_2 in string_1.Split(new char[]
				{
					','
				}))
				{
					object value = this.method_7(type_);
					this.method_4(string_2, ref value, type_);
					list.Add(value);
				}
				object_0 = list;
			}
			else if (type == typeof(GStruct88))
			{
				string[] array2 = string_1.Split(new char[]
				{
					','
				});
				int i = array2.Length;
				if (i == 3)
				{
					object_0 = Convert.ChangeType(new GStruct88((byte)Convert.ToInt32(array2[0]), (byte)Convert.ToInt32(array2[1]), (byte)Convert.ToInt32(array2[2])), type, GClass1187.numberFormatInfo_0);
					return true;
				}
				if (i != 4)
				{
					return false;
				}
				object_0 = Convert.ChangeType(new GStruct88((byte)Convert.ToInt32(array2[0]), (byte)Convert.ToInt32(array2[1]), (byte)Convert.ToInt32(array2[2]), (byte)(this.gclass645_0.AllowTransparentColours ? Convert.ToInt32(array2[3]) : 255)), type, GClass1187.numberFormatInfo_0);
				return true;
			}
			else if (type == typeof(bool))
			{
				bool flag;
				if (bool.TryParse(string_1, out flag))
				{
					object_0 = Convert.ChangeType(flag, type, GClass1187.numberFormatInfo_0);
				}
				else
				{
					object_0 = Convert.ChangeType(Convert.ToInt32(string_1), type, GClass1187.numberFormatInfo_0);
				}
			}
			else if (type.IsEnum)
			{
				object_0 = Enum.Parse(type, string_1, true);
			}
			else
			{
				object_0 = Convert.ChangeType(string_1, type, GClass1187.numberFormatInfo_0);
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x000BA764 File Offset: 0x000B8964
	internal string method_5(object object_0, Type type_0)
	{
		GClass655.GClass659 gclass = new GClass655.GClass659();
		gclass.gclass655_0 = this;
		if (object_0 == null)
		{
			return null;
		}
		Type left = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if ((type_0.IsGenericType ? type_0.GetGenericTypeDefinition() : null) == typeof(List<>))
		{
			List<object> list = (object_0 as IEnumerable).Cast<object>().ToList<object>();
			gclass.type_0 = type_0.GetGenericArguments()[0];
			return string.Join(",", list.ConvertAll<string>(new Converter<object, string>(gclass.method_0)));
		}
		if (left == typeof(GStruct88))
		{
			GStruct88? gstruct = object_0 as GStruct88?;
			return string.Format("{0},{1},{2}" + (this.gclass645_0.AllowTransparentColours ? ",{3}" : string.Empty), new object[]
			{
				gstruct.Value.R,
				gstruct.Value.G,
				gstruct.Value.B,
				gstruct.Value.A
			});
		}
		if (left == typeof(bool))
		{
			return Convert.ToInt32(object_0).ToString(GClass1187.numberFormatInfo_0);
		}
		if (!(left == typeof(double)) && !(left == typeof(float)))
		{
			return object_0.ToString();
		}
		return Convert.ToDouble(object_0).ToString(GClass1187.numberFormatInfo_0);
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x000BA8F4 File Offset: 0x000B8AF4
	internal void method_6(string string_1, object object_0, object object_1, Type type_0, bool bool_0)
	{
		GClass655.GClass656 CS_0024_003C_003E8__locals6 = new GClass655.GClass656();
		CS_0024_003C_003E8__locals6.string_0 = string_1;
		object object_2;
		GClass650 gclass;
		if (this.method_2(CS_0024_003C_003E8__locals6.string_0, out object_2, type_0) && (gclass = this.list_0.Find((GClass650 gclass650_0) => gclass650_0.string_1 == CS_0024_003C_003E8__locals6.string_0)) != null)
		{
			if (this.method_5(object_2, type_0) != this.method_5(object_0, type_0))
			{
				gclass.string_2 = this.method_5(object_0, type_0);
			}
		}
		else if ((object_1 == null && object_0 != null) || this.method_5(object_0, type_0) != this.method_5(object_1, type_0))
		{
			if (bool_0)
			{
				this.list_0.Insert(0, new GClass650(CS_0024_003C_003E8__locals6.string_0, this.method_5(object_0, type_0)));
			}
			else
			{
				this.list_0.Add(new GClass650(CS_0024_003C_003E8__locals6.string_0, this.method_5(object_0, type_0)));
			}
		}
		this.dictionary_0[CS_0024_003C_003E8__locals6.string_0] = this.method_5(object_0, type_0);
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x0001B9E0 File Offset: 0x00019BE0
	private object method_7(Type type_0)
	{
		if (type_0.IsValueType)
		{
			return Activator.CreateInstance(type_0, true);
		}
		return null;
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x0001B9F3 File Offset: 0x00019BF3
	public IEnumerator<GClass650> GetEnumerator()
	{
		return this.list_0.GetEnumerator();
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x0001BA05 File Offset: 0x00019C05
	private IEnumerator method_8()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x0001BA0D File Offset: 0x00019C0D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.method_8();
	}

	// Token: 0x0400181B RID: 6171
	private GClass645 gclass645_0;

	// Token: 0x0400181C RID: 6172
	private List<GClass650> list_0 = new List<GClass650>();

	// Token: 0x0400181D RID: 6173
	internal string string_0;

	// Token: 0x0400181E RID: 6174
	internal Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	// Token: 0x02000475 RID: 1141
	public sealed class GClass656
	{
		// Token: 0x0400181F RID: 6175
		public string string_0;
	}

	// Token: 0x02000476 RID: 1142
	[Serializable]
	public sealed class GClass657
	{
		// Token: 0x060022D3 RID: 8915 RVA: 0x0001BA15 File Offset: 0x00019C15
		internal void method_0()
		{
			GClass1233.smethod_5(new GClass1451(GClass1311.smethod_0(GEnum116.Skin_ErrorEncountered), 10000, GStruct88.Red, new GDelegate130(GClass655.GClass657.instance.method_1)));
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x0001BA45 File Offset: 0x00019C45
		internal void method_1()
		{
			Class119.smethod_4(GClass1479.smethod_6(GEnum206.Runtime, false).method_2(), null);
		}

		// Token: 0x04001820 RID: 6176
		public static readonly GClass655.GClass657 instance = new GClass655.GClass657();

		// Token: 0x04001821 RID: 6177
		public static GDelegate130 voidDelegate;

		// Token: 0x04001822 RID: 6178
		public static GDelegate130 voidDelegate2;
	}

	// Token: 0x02000477 RID: 1143
	public sealed class GClass658
	{
		// Token: 0x060022D7 RID: 8919 RVA: 0x0001BA65 File Offset: 0x00019C65
		internal bool method_0(GClass650 gclass650_0)
		{
			return gclass650_0.string_1 == this.string_0;
		}

		// Token: 0x04001823 RID: 6179
		public string string_0;
	}

	// Token: 0x02000478 RID: 1144
	public sealed class GClass659
	{
		// Token: 0x060022D9 RID: 8921 RVA: 0x0001BA78 File Offset: 0x00019C78
		internal string method_0(object object_0)
		{
			return this.gclass655_0.method_5(object_0, this.type_0);
		}

		// Token: 0x04001824 RID: 6180
		public GClass655 gclass655_0;

		// Token: 0x04001825 RID: 6181
		public Type type_0;
	}
}
