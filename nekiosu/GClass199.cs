using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x0200018E RID: 398
[GAttribute17(new byte[]
{
	0,
	1,
	1
})]
[GAttribute18(1)]
[ComVisible(false)]
public sealed class GClass199 : KeyedCollection<string, GClass200>
{
	// Token: 0x06000CC3 RID: 3267 RVA: 0x0000E37C File Offset: 0x0000C57C
	public GClass199(Type type_0) : base(StringComparer.Ordinal)
	{
		GClass228.Method12216(type_0, "type");
		this.type2 = type_0;
		this.list = (List<GClass200>)base.Items;
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x0000BCDE File Offset: 0x00009EDE
	protected override string GetKeyForItem(GClass200 item)
	{
		return item.GetText7760_9879();
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0005E82C File Offset: 0x0005CA2C
	public void Method9818(GClass200 gclass200_0)
	{
		if (base.Contains(gclass200_0.GetText7760_9879()))
		{
			if (gclass200_0.GetFlag7770_9897())
			{
				return;
			}
			GClass200 gclass = base[gclass200_0.GetText7760_9879()];
			bool flag = true;
			if (gclass.GetFlag7770_9897())
			{
				base.Remove(gclass);
				flag = false;
			}
			else if (gclass200_0.GetType7764_9881() != null && gclass.GetType7764_9881() != null)
			{
				if (gclass200_0.GetType7764_9881().IsSubclassOf(gclass.GetType7764_9881()) || (gclass.GetType7764_9881().Method6704() && gclass200_0.GetType7764_9881().Method6718(gclass.GetType7764_9881())))
				{
					base.Remove(gclass);
					flag = false;
				}
				if (gclass.GetType7764_9881().IsSubclassOf(gclass200_0.GetType7764_9881()) || (gclass200_0.GetType7764_9881().Method6704() && gclass.GetType7764_9881().Method6718(gclass200_0.GetType7764_9881())) || (this.type2.Method6718(gclass.GetType7764_9881()) && this.type2.Method6718(gclass200_0.GetType7764_9881())))
				{
					return;
				}
			}
			if (flag)
			{
				throw new GException3("A member with the name '{0}' already exists on '{1}'. Use the JsonPropertyAttribute to specify another name.".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879(), this.type2));
			}
		}
		base.Add(gclass200_0);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0005E960 File Offset: 0x0005CB60
	[return: GAttribute17(2)]
	public GClass200 Method9819(string string_0)
	{
		GClass200 gclass = this.Method9821(string_0, StringComparison.Ordinal);
		if (gclass == null)
		{
			gclass = this.Method9821(string_0, StringComparison.OrdinalIgnoreCase);
		}
		return gclass;
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0000E3AC File Offset: 0x0000C5AC
	private bool Method9820(string string_0, [GAttribute16(true)] [GAttribute17(2)] out GClass200 gclass200_0)
	{
		if (base.Dictionary == null)
		{
			gclass200_0 = null;
			return false;
		}
		return base.Dictionary.TryGetValue(string_0, out gclass200_0);
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0005E984 File Offset: 0x0005CB84
	[return: GAttribute17(2)]
	public GClass200 Method9821(string string_0, StringComparison stringComparison_0)
	{
		if (stringComparison_0 != StringComparison.Ordinal)
		{
			for (int i = 0; i < this.list.Count; i++)
			{
				GClass200 gclass = this.list[i];
				if (string.Equals(string_0, gclass.GetText7760_9879(), stringComparison_0))
				{
					return gclass;
				}
			}
			return null;
		}
		GClass200 result;
		if (this.Method9820(string_0, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x04000640 RID: 1600
	private readonly Type type2;

	// Token: 0x04000641 RID: 1601
	private readonly List<GClass200> list;
}
