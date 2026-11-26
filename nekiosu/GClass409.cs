using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

// Token: 0x020002DC RID: 732
[ComVisible(false)]
public sealed class GClass409 : GInterface41
{
	// Token: 0x060015F2 RID: 5618 RVA: 0x00013E67 File Offset: 0x00012067
	public GClass409(string string_0)
	{
		this.text2 = string_0;
		this.arrayList2 = new ArrayList();
		this.arrayList3 = new ArrayList();
		this.Method1485();
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x0007737C File Offset: 0x0007557C
	public static bool Method1479(string string_0)
	{
		bool result = true;
		try
		{
			new Regex(string_0, RegexOptions.IgnoreCase | RegexOptions.Singleline);
		}
		catch (ArgumentException)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x000773AC File Offset: 0x000755AC
	public static bool Method1480(string string_0)
	{
		bool result = true;
		try
		{
			if (string_0 != null)
			{
				string[] array = GClass409.Method1481(string_0);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null && array[i].Length > 0)
					{
						new Regex((array[i][0] == '+') ? array[i].Substring(1, array[i].Length - 1) : ((array[i][0] != '-') ? array[i] : array[i].Substring(1, array[i].Length - 1)), RegexOptions.IgnoreCase | RegexOptions.Singleline);
					}
				}
			}
		}
		catch (ArgumentException)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x0007744C File Offset: 0x0007564C
	public static string[] Method1481(string string_0)
	{
		char c = '\\';
		char[] array = new char[]
		{
			';'
		};
		ArrayList arrayList = new ArrayList();
		if (string_0 != null && string_0.Length > 0)
		{
			int i = -1;
			StringBuilder stringBuilder = new StringBuilder();
			while (i < string_0.Length)
			{
				i++;
				if (i >= string_0.Length)
				{
					arrayList.Add(stringBuilder.ToString());
				}
				else if (string_0[i] == c)
				{
					i++;
					if (i >= string_0.Length)
					{
						throw new ArgumentException("Missing terminating escape character", "#=zcep$eNQ=");
					}
					if (Array.IndexOf<char>(array, string_0[i]) < 0)
					{
						stringBuilder.Append(c);
					}
					stringBuilder.Append(string_0[i]);
				}
				else if (Array.IndexOf<char>(array, string_0[i]) >= 0)
				{
					arrayList.Add(stringBuilder.ToString());
					stringBuilder.Length = 0;
				}
				else
				{
					stringBuilder.Append(string_0[i]);
				}
			}
		}
		return (string[])arrayList.ToArray(typeof(string));
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x00013E92 File Offset: 0x00012092
	public override string ToString()
	{
		return this.text2;
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x00077558 File Offset: 0x00075758
	public bool Method1482(string string_0)
	{
		bool result = false;
		if (this.arrayList2.Count == 0)
		{
			result = true;
		}
		else
		{
			using (IEnumerator enumerator = this.arrayList2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((Regex)enumerator.Current).IsMatch(string_0))
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x000775CC File Offset: 0x000757CC
	public bool Method1483(string string_0)
	{
		bool result = false;
		using (IEnumerator enumerator = this.arrayList3.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((Regex)enumerator.Current).IsMatch(string_0))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00013E9A File Offset: 0x0001209A
	public bool Method11363(string string_0)
	{
		return this.Method1482(string_0) && !this.Method1483(string_0);
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x00077630 File Offset: 0x00075830
	private void Method1485()
	{
		if (this.text2 == null)
		{
			return;
		}
		string[] array = GClass409.Method1481(this.text2);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i].Length > 0)
			{
				bool flag = array[i][0] != '-';
				string pattern = (array[i][0] == '+') ? array[i].Substring(1, array[i].Length - 1) : ((array[i][0] != '-') ? array[i] : array[i].Substring(1, array[i].Length - 1));
				if (flag)
				{
					this.arrayList2.Add(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline));
				}
				else
				{
					this.arrayList3.Add(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline));
				}
			}
		}
	}

	// Token: 0x04000A62 RID: 2658
	private string text2;

	// Token: 0x04000A63 RID: 2659
	private ArrayList arrayList2;

	// Token: 0x04000A64 RID: 2660
	private ArrayList arrayList3;
}
