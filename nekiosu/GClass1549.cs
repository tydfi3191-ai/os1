using System;

// Token: 0x02000BD8 RID: 3032
public sealed class GClass1549<TItem> : GInterface56<TItem>
{
	// Token: 0x06005300 RID: 21248 RVA: 0x0020E5BC File Offset: 0x0020C7BC
	public TItem method_0(TItem gparam_0, int int_0, bool bool_0)
	{
		Type type = gparam_0.GetType();
		if (type == typeof(string))
		{
			string text = Convert.ToString(gparam_0);
			char[] array = new char[text.Length];
			for (int i = 0; i < text.Length; i++)
			{
				array[i] = (char)((int)text[i] ^ int_0);
			}
			return (TItem)((object)Convert.ChangeType(new string(array), type));
		}
		if (type == typeof(int))
		{
			return (TItem)((object)((int)Convert.ChangeType(gparam_0, typeof(int)) ^ int_0));
		}
		if (type == typeof(double))
		{
			return (TItem)((object)((double)Convert.ChangeType(gparam_0, typeof(double)) * (bool_0 ? (1.0 / (double)int_0) : ((double)int_0))));
		}
		if (type == typeof(float))
		{
			return (TItem)((object)((float)Convert.ChangeType(gparam_0, typeof(float)) * (bool_0 ? (1f / (float)int_0) : ((float)int_0))));
		}
		if (type.BaseType == typeof(Enum))
		{
			return (TItem)((object)((int)Convert.ChangeType(gparam_0, typeof(int)) ^ int_0));
		}
		return (TItem)((object)gparam_0.GetType().GetMethod("op_ExclusiveOr").Invoke(gparam_0, new object[]
		{
			int_0
		}));
	}

	// Token: 0x06005301 RID: 21249 RVA: 0x000398FB File Offset: 0x00037AFB
	public TItem Encrypt(TItem gparam_0, int int_0)
	{
		return this.method_0(gparam_0, int_0, false);
	}

	// Token: 0x06005302 RID: 21250 RVA: 0x00039906 File Offset: 0x00037B06
	public TItem Decrypt(TItem gparam_0, int int_0)
	{
		return this.method_0(gparam_0, int_0, true);
	}
}
