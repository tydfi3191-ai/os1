using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x02000B42 RID: 2882
[ComVisible(false)]
public sealed class GClass1485 : IDisposable
{
	// Token: 0x06004F80 RID: 20352 RVA: 0x000374B5 File Offset: 0x000356B5
	public GClass1485(string string_1, bool bool_3 = false, bool bool_4 = false)
	{
		this.bool_0 = bool_4;
		this.method_3(string_1, bool_3);
	}

	// Token: 0x06004F81 RID: 20353 RVA: 0x000374E2 File Offset: 0x000356E2
	public bool method_0()
	{
		return this.bool_2;
	}

	// Token: 0x06004F82 RID: 20354 RVA: 0x001FCDF8 File Offset: 0x001FAFF8
	~GClass1485()
	{
		this.Dispose();
	}

	// Token: 0x06004F83 RID: 20355 RVA: 0x000374EA File Offset: 0x000356EA
	public void Dispose()
	{
		if (this.bool_1)
		{
			this.Save();
		}
	}

	// Token: 0x06004F84 RID: 20356 RVA: 0x001FCE24 File Offset: 0x001FB024
	public T method_1<T>(string string_1, T gparam_0)
	{
		object obj;
		if (this.dictionary_1.TryGetValue(string_1, out obj))
		{
			return (T)((object)obj);
		}
		string text;
		if (!this.dictionary_0.TryGetValue(string_1, out text))
		{
			this.method_2<T>(string_1, gparam_0);
			return gparam_0;
		}
		string name = typeof(T).Name;
		if (this.bool_0)
		{
			if (!(name == "Boolean"))
			{
				if (!(name == "Int32"))
				{
					if (!(name == "Int64"))
					{
						if (!(name == "Double"))
						{
							if (name == "String")
							{
								obj = text;
							}
						}
						else
						{
							obj = double.Parse(text, NumberFormatInfo.InvariantInfo);
						}
					}
					else
					{
						obj = long.Parse(text, NumberFormatInfo.InvariantInfo);
					}
				}
				else
				{
					obj = int.Parse(text, NumberFormatInfo.InvariantInfo);
				}
			}
			else
			{
				obj = (text[0] == '1');
			}
		}
		else if (!(name == "Boolean"))
		{
			if (!(name == "Int32"))
			{
				if (!(name == "Int64"))
				{
					if (!(name == "Double"))
					{
						if (name == "String")
						{
							obj = text;
						}
					}
					else
					{
						obj = double.Parse(text);
					}
				}
				else
				{
					obj = long.Parse(text);
				}
			}
			else
			{
				obj = int.Parse(text);
			}
		}
		else
		{
			obj = (text[0] == '1');
		}
		this.dictionary_1[string_1] = obj;
		this.dictionary_0[string_1] = text;
		return (T)((object)obj);
	}

	// Token: 0x06004F85 RID: 20357 RVA: 0x001FCFC4 File Offset: 0x001FB1C4
	public void method_2<T>(string string_1, T gparam_0)
	{
		if (!(typeof(T).Name == "Boolean"))
		{
			Dictionary<string, string> dictionary = this.dictionary_0;
			ref T ptr = ref gparam_0;
			T t = default(T);
			string value;
			if (t == null)
			{
				t = gparam_0;
				ptr = ref t;
				if (t == null)
				{
					value = null;
					goto IL_53;
				}
			}
			value = ptr.ToString();
			IL_53:
			dictionary[string_1] = value;
		}
		else
		{
			this.dictionary_0[string_1] = ((gparam_0.ToString() == "True") ? "1" : "0");
		}
		this.dictionary_1[string_1] = gparam_0;
		this.bool_1 = true;
		if (this.method_0())
		{
			this.Save();
		}
	}

	// Token: 0x06004F86 RID: 20358 RVA: 0x000374FA File Offset: 0x000356FA
	public void method_3(string string_1, bool bool_3)
	{
		this.dictionary_0.Clear();
		this.dictionary_1.Clear();
		if (this.method_4(string_1) || bool_3)
		{
			this.string_0 = string_1;
		}
	}

	// Token: 0x06004F87 RID: 20359 RVA: 0x001FD084 File Offset: 0x001FB284
	private bool method_4(string string_1)
	{
		if (!File.Exists(string_1))
		{
			return false;
		}
		try
		{
			using (StreamReader streamReader = File.OpenText(string_1))
			{
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine();
					if (text.Length >= 2 && !text.StartsWith("#"))
					{
						int num = text.IndexOf('=');
						string key = text.Remove(num).Trim();
						string value = text.Substring(num + 1).Trim();
						this.dictionary_0[key] = value;
					}
				}
			}
		}
		catch
		{
		}
		return true;
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x00037524 File Offset: 0x00035724
	public void Save()
	{
		if (this.string_0 != null)
		{
			this.method_5(this.string_0);
			this.bool_1 = false;
		}
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x001FD130 File Offset: 0x001FB330
	private bool method_5(string string_1)
	{
		if (this.bool_0)
		{
			throw new InvalidOperationException("Saving is not supported when in culture invariant mode");
		}
		bool result;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in this.dictionary_0)
			{
				stringBuilder.AppendLine(keyValuePair.Key + " = " + keyValuePair.Value);
			}
			File.WriteAllText(string_1, stringBuilder.ToString());
			return true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x04003B7D RID: 15229
	private readonly bool bool_0;

	// Token: 0x04003B7E RID: 15230
	private readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	// Token: 0x04003B7F RID: 15231
	private readonly Dictionary<string, object> dictionary_1 = new Dictionary<string, object>();

	// Token: 0x04003B80 RID: 15232
	private string string_0;

	// Token: 0x04003B81 RID: 15233
	private bool bool_1;

	// Token: 0x04003B82 RID: 15234
	private bool bool_2;
}
