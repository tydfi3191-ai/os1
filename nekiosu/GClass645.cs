using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

// Token: 0x0200046B RID: 1131
[Serializable]
public abstract class GClass645
{
	// Token: 0x0600228C RID: 8844 RVA: 0x0001B7A0 File Offset: 0x000199A0
	internal GClass648 method_0()
	{
		if (this.fruitsSkin == null)
		{
			this.fruitsSkin = new GClass648();
		}
		return this.fruitsSkin;
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x0001B7BB File Offset: 0x000199BB
	internal void method_1(GClass648 gclass648_0)
	{
		this.fruitsSkin = gclass648_0;
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x000B8EC4 File Offset: 0x000B70C4
	internal void method_2(string string_0)
	{
		this.ManiaSkins.Clear();
		this.method_1(new GClass648());
		this.sections.Clear();
		this.currentSection = null;
		this.Filename = string_0;
		GClass1479.smethod_4("Loading Skin " + this.Filename, GEnum206.Runtime, (GEnum245)1);
		string text = "General";
		if (base.GetType() == typeof(GClass647))
		{
			text = "Mania";
		}
		else if (base.GetType() == typeof(GClass648))
		{
			text = "CatchTheBeat";
		}
		StreamReader streamReader = new StreamReader(File.OpenRead(string_0));
		try
		{
			int num = 0;
			GClass646 gclass = null;
			while (streamReader.Peek() != -1)
			{
				num++;
				string text2 = streamReader.ReadLine();
				if (text2.StartsWith("["))
				{
					int num2 = text2.IndexOf(']');
					text = ((num2 < 0) ? text2.Trim(new char[]
					{
						'['
					}) : text2.Substring(1, num2 - 1));
					gclass = ((text == "Mania") ? new GClass646() : null);
				}
				else if (gclass != null)
				{
					gclass.LoadLine(text, text2, num);
					string s = null;
					if (gclass.method_5<string>("Keys", ref s))
					{
						int num3;
						int.TryParse(s, out num3);
						if (num3 < 0 || num3 > 18)
						{
							num3 = 0;
						}
						this.ManiaSkins.Add(new GClass647(num3));
						foreach (GClass650 gclass2 in gclass.currentSection)
						{
							this.ManiaSkins[this.ManiaSkins.Count - 1].LoadLine(text, gclass2.ToString(), gclass2.int_0);
						}
						gclass = null;
					}
				}
				else if (!(text == "Mania"))
				{
					if (text == "CatchTheBeat")
					{
						this.method_0().LoadLine(text, text2, num);
					}
					else
					{
						this.LoadLine(text, text2, num);
					}
				}
				else
				{
					this.ManiaSkins[this.ManiaSkins.Count - 1].LoadLine(text, text2, num);
				}
			}
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
		this.ReadSettings();
		for (int i = 0; i < this.ManiaSkins.Count; i++)
		{
			this.ManiaSkins[i].ReadSettings();
		}
		this.method_0().ReadSettings();
		GClass1479.smethod_4("Finished loading Skin", GEnum206.Runtime, (GEnum245)1);
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x000B9170 File Offset: 0x000B7370
	internal void method_3(StreamWriter streamWriter_0)
	{
		this.WriteSettings();
		foreach (KeyValuePair<string, GClass655> keyValuePair in this.sections)
		{
			if (!keyValuePair.Value.method_0())
			{
				streamWriter_0.WriteLine("[" + keyValuePair.Key + "]");
				foreach (GClass650 gclass in keyValuePair.Value)
				{
					streamWriter_0.WriteLine(gclass.ToString());
				}
			}
		}
		if (this.fruitsSkin != null)
		{
			this.fruitsSkin.method_3(streamWriter_0);
		}
		for (int i = 0; i < this.ManiaSkins.Count; i++)
		{
			this.ManiaSkins[i].method_3(streamWriter_0);
		}
	}

	// Token: 0x06002290 RID: 8848
	protected abstract void WriteSettings();

	// Token: 0x06002291 RID: 8849
	protected abstract void ReadSettings();

	// Token: 0x06002292 RID: 8850 RVA: 0x000B9274 File Offset: 0x000B7474
	protected void method_4(string string_0)
	{
		if (!this.sections.TryGetValue(string_0, out this.currentSection))
		{
			this.sections[string_0] = (this.currentSection = new GClass655(this, string_0));
		}
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x000B92B4 File Offset: 0x000B74B4
	protected bool method_5<T>(string string_0, ref T gparam_0)
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		object obj;
		if (this.currentSection.method_2(string_0, out obj, typeof(T)))
		{
			gparam_0 = (T)((object)obj);
			return true;
		}
		return false;
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x000B9300 File Offset: 0x000B7500
	protected void method_6<T>(Dictionary<string, T> dictionary_0)
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		foreach (string text in dictionary_0.Keys.ToList<string>())
		{
			object obj;
			if (this.currentSection.method_2(text, out obj, typeof(T)))
			{
				dictionary_0[text] = (T)((object)obj);
			}
		}
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x000B938C File Offset: 0x000B758C
	protected void method_7<T>(string string_0, List<T> list_0, GDelegate73<T> gdelegate73_0)
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		object obj;
		if (!this.currentSection.method_2(string_0, out obj, typeof(List<T>)))
		{
			return;
		}
		List<T> list = (List<T>)obj;
		int num = (list_0.Count == 0) ? list.Count : Math.Min(list.Count, list_0.Count);
		for (int i = 0; i < num; i++)
		{
			T t = (gdelegate73_0 != null) ? gdelegate73_0(list[i]) : list[i];
			if (i == list_0.Count)
			{
				list_0.Add(t);
			}
			else
			{
				list_0[i] = t;
			}
		}
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x000B9434 File Offset: 0x000B7634
	protected Dictionary<string, T> method_8<T>()
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		Dictionary<string, T> dictionary = new Dictionary<string, T>();
		foreach (KeyValuePair<string, string> keyValuePair in this.currentSection.dictionary_0)
		{
			T value = default(T);
			if (this.method_5<T>(keyValuePair.Key, ref value))
			{
				dictionary[keyValuePair.Key] = value;
			}
		}
		return dictionary;
	}

	// Token: 0x06002297 RID: 8855 RVA: 0x0001B7C4 File Offset: 0x000199C4
	protected void method_9<T>(string string_0, T gparam_0, T gparam_1, bool bool_0)
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		this.currentSection.method_6(string_0, gparam_0, gparam_1, typeof(T), bool_0);
	}

	// Token: 0x06002298 RID: 8856 RVA: 0x000B94C8 File Offset: 0x000B76C8
	protected void method_10(string string_0, string string_1, bool bool_0)
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		object object_;
		object object_2;
		Type type_;
		if (this.method_11(string_1, out object_, out object_2, out type_))
		{
			this.currentSection.method_6(string_0, object_, object_2, type_, bool_0);
		}
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x000B9508 File Offset: 0x000B7708
	private bool method_11(string string_0, out object object_0, out object object_1, out Type type_0)
	{
		GClass645.GClass649 CS_0024_003C_003E8__locals4 = new GClass645.GClass649();
		CS_0024_003C_003E8__locals4.string_0 = string_0;
		if (this.defaultSkin == null || base.GetType() != this.defaultSkin.GetType())
		{
			this.defaultSkin = (GClass645)Activator.CreateInstance(base.GetType(), new object[]
			{
				this
			});
			this.defaultProperties = new List<PropertyInfo>(base.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			this.defaultFields = new List<FieldInfo>(base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
		}
		PropertyInfo propertyInfo = this.defaultProperties.Find((PropertyInfo propertyInfo_0) => propertyInfo_0.Name == CS_0024_003C_003E8__locals4.string_0);
		FieldInfo fieldInfo = this.defaultFields.Find((FieldInfo fieldInfo_0) => fieldInfo_0.Name == CS_0024_003C_003E8__locals4.string_0);
		if (propertyInfo != null)
		{
			object_0 = propertyInfo.GetValue(this, null);
			object_1 = propertyInfo.GetValue(this.defaultSkin, null);
			type_0 = propertyInfo.PropertyType;
		}
		else
		{
			if (!(fieldInfo != null))
			{
				object obj;
				object_1 = (obj = null);
				object_0 = obj;
				type_0 = null;
				GClass1479.smethod_4("Error writing " + this.Filename + ": Property not found: " + CS_0024_003C_003E8__locals4.string_0, GEnum206.Runtime, (GEnum245)1);
				return false;
			}
			object_0 = fieldInfo.GetValue(this);
			object_1 = fieldInfo.GetValue(this.defaultSkin);
			type_0 = fieldInfo.FieldType;
		}
		return true;
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x000B9660 File Offset: 0x000B7860
	protected void method_12<T>(string string_0)
	{
		if (this.currentSection == null)
		{
			throw new ArgumentException("No section is bound.");
		}
		object obj;
		object obj2;
		Type type;
		if (!this.method_11(string_0, out obj, out obj2, out type))
		{
			return;
		}
		Dictionary<string, T> dictionary = (Dictionary<string, T>)obj;
		Dictionary<string, T> dictionary2 = (Dictionary<string, T>)obj2;
		foreach (string text in dictionary2.Keys)
		{
			this.currentSection.method_6(text, dictionary[text], dictionary2[text], typeof(T), false);
		}
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x0001B7FD File Offset: 0x000199FD
	protected virtual void LoadLine(string string_0, string string_1, int int_0)
	{
		if (!string_1.StartsWith("["))
		{
			this.method_4(string_0);
			this.currentSection.method_1(string_1, int_0);
		}
	}

	// Token: 0x040017F4 RID: 6132
	internal List<GClass647> ManiaSkins = new List<GClass647>();

	// Token: 0x040017F5 RID: 6133
	private GClass648 fruitsSkin;

	// Token: 0x040017F6 RID: 6134
	internal string Filename;

	// Token: 0x040017F7 RID: 6135
	private Dictionary<string, GClass655> sections = new Dictionary<string, GClass655>();

	// Token: 0x040017F8 RID: 6136
	private GClass655 currentSection;

	// Token: 0x040017F9 RID: 6137
	private GClass645 defaultSkin;

	// Token: 0x040017FA RID: 6138
	private List<PropertyInfo> defaultProperties;

	// Token: 0x040017FB RID: 6139
	private List<FieldInfo> defaultFields;

	// Token: 0x040017FC RID: 6140
	internal bool AllowTransparentColours = true;

	// Token: 0x0200046C RID: 1132
	public sealed class GClass649
	{
		// Token: 0x040017FD RID: 6141
		public string string_0;
	}
}
