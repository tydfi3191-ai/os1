using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000862 RID: 2146
public sealed class GClass1171<TItem, TItem2>
{
	// Token: 0x06003E25 RID: 15909 RVA: 0x0002C920 File Offset: 0x0002AB20
	[DebuggerHidden]
	public GClass1171(TItem gparam_2, TItem2 gparam_3)
	{
		this.gparam_0 = gparam_2;
		this.gparam_1 = gparam_3;
	}

	// Token: 0x06003E26 RID: 15910 RVA: 0x00197A6C File Offset: 0x00195C6C
	[DebuggerHidden]
	public override bool Equals(object obj)
	{
		GClass1171<TItem, TItem2> gclass = obj as GClass1171<TItem, TItem2>;
		return this == gclass || (gclass != null && EqualityComparer<TItem>.Default.Equals(this.gparam_0, gclass.gparam_0) && EqualityComparer<TItem2>.Default.Equals(this.gparam_1, gclass.gparam_1));
	}

	// Token: 0x06003E27 RID: 15911 RVA: 0x0002C936 File Offset: 0x0002AB36
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-84102249 + EqualityComparer<TItem>.Default.GetHashCode(this.gparam_0)) * -1521134295 + EqualityComparer<TItem2>.Default.GetHashCode(this.gparam_1);
	}

	// Token: 0x06003E28 RID: 15912 RVA: 0x00197ABC File Offset: 0x00195CBC
	[DebuggerHidden]
	public override string ToString()
	{
		string format = "{{ Type = {0}, Mods = {1} }}";
		object[] array = new object[2];
		TItem titem = this.gparam_0;
		array[0] = ((titem != null) ? titem.ToString() : null);
		TItem2 titem2 = this.gparam_1;
		array[1] = ((titem2 != null) ? titem2.ToString() : null);
		return string.Format(null, format, array);
	}

	// Token: 0x04002D8E RID: 11662
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly TItem gparam_0;

	// Token: 0x04002D8F RID: 11663
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly TItem2 gparam_1;
}
