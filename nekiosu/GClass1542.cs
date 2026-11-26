using System;
using System.Collections;

// Token: 0x02000BC4 RID: 3012
public static class GClass1542
{
	// Token: 0x060052DB RID: 21211 RVA: 0x0020DD70 File Offset: 0x0020BF70
	internal static bool smethod_0<TEnum>(string string_0, out TEnum gparam_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (string_0.Length > 0)
		{
			using (IEnumerator enumerator = Enum.GetValues(typeof(TEnum)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (string_0.StartsWith(obj.ToString()))
					{
						gparam_0 = (TEnum)((object)obj);
						return true;
					}
				}
				goto IL_6C;
			}
			bool result;
			return result;
		}
		IL_6C:
		gparam_0 = default(TEnum);
		return false;
	}
}
