using System;

// Token: 0x0200046E RID: 1134
public sealed class GClass650
{
	// Token: 0x060022A1 RID: 8865 RVA: 0x000B9714 File Offset: 0x000B7914
	internal GClass650(string string_3, int int_1)
	{
		int i = string_3.IndexOf("//");
		if (i == 0)
		{
			this.bool_0 = true;
		}
		else if (i > 0)
		{
			while (i > 0)
			{
				if (string_3[i - 1] != ' ')
				{
					break;
				}
				i--;
			}
			this.string_0 = string_3.Substring(i);
			string_3 = string_3.Remove(i, string_3.Length - i).Trim();
		}
		this.string_1 = string_3;
		this.int_0 = int_1;
		if (string_3.Contains(":"))
		{
			string[] array = string_3.Trim().Split(new char[]
			{
				':'
			});
			if (array.Length > 1)
			{
				this.string_1 = array[0].Trim();
				this.string_2 = array[1].Trim();
			}
		}
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x0001B85D File Offset: 0x00019A5D
	internal GClass650(string string_3, string string_4)
	{
		this.string_1 = string_3;
		this.string_2 = string_4;
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x000B97D4 File Offset: 0x000B79D4
	public override string ToString()
	{
		string str = this.string_0 ?? string.Empty;
		if (this.string_2 == null)
		{
			return this.string_1 + str;
		}
		return string.Format("{0}: {1}", this.string_1, this.string_2).Trim() + str;
	}

	// Token: 0x040017FF RID: 6143
	internal bool bool_0;

	// Token: 0x04001800 RID: 6144
	internal string string_0;

	// Token: 0x04001801 RID: 6145
	internal string string_1;

	// Token: 0x04001802 RID: 6146
	internal string string_2;

	// Token: 0x04001803 RID: 6147
	internal int int_0;
}
