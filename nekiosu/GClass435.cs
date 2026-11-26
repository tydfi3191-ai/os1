using System;
using System.Runtime.InteropServices;

// Token: 0x02000318 RID: 792
[ComVisible(false)]
public abstract class GClass435
{
	// Token: 0x060017D5 RID: 6101 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass435()
	{
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x0007E1E8 File Offset: 0x0007C3E8
	public static string Method11154(string string_0)
	{
		string text = string_0;
		if (string_0 != null && string_0.Length > 0)
		{
			if (string_0[0] != '\\')
			{
				if (string_0[0] != '/')
				{
					if (string_0.Length > 1 && string_0[1] == ':')
					{
						int count = 2;
						if (string_0.Length > 2 && (string_0[2] == '\\' || string_0[2] == '/'))
						{
							count = 3;
						}
						return text.Remove(0, count);
					}
					return text;
				}
			}
			if (string_0.Length > 1 && (string_0[1] == '\\' || string_0[1] == '/'))
			{
				int num = 2;
				int num2 = 2;
				while (num <= string_0.Length && ((string_0[num] != '\\' && string_0[num] != '/') || --num2 > 0))
				{
					num++;
				}
				num++;
				text = ((num >= string_0.Length) ? string.Empty : string_0.Substring(num));
			}
		}
		return text;
	}
}
