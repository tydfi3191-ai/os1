using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001F7 RID: 503
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public class GClass270 : GClass262
{
	// Token: 0x06000FED RID: 4077 RVA: 0x00064E88 File Offset: 0x00063088
	public GClass270(Type type_0) : base(type_0)
	{
		this._recoveredType17440783 = (GEnum44)3;
		this.SetRecoveredType206110432_13503(GClass111.Method1490(type_0));
		this.flag5 = true;
		GEnum52 internalReadType;
		if (GClass270.dictionary.TryGetValue(this.nonNullableUnderlyingType, out internalReadType))
		{
			this.internalReadType = internalReadType;
		}
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x00010851 File Offset: 0x0000EA51
	internal GEnum50 GetRecoveredType206110432_13502()
	{
		return this._recoveredType206110432;
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00010859 File Offset: 0x0000EA59
	internal void SetRecoveredType206110432_13503(GEnum50 genum50_0)
	{
		this._recoveredType206110432 = genum50_0;
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x00064ED4 File Offset: 0x000630D4
	// Note: this type is marked as 'beforefieldinit'.
	static GClass270()
	{
		Dictionary<Type, GEnum52> dictionary = new Dictionary<Type, GEnum52>();
		Type typeFromHandle = typeof(byte[]);
		dictionary[typeFromHandle] = (GEnum52)3;
		Type typeFromHandle2 = typeof(byte);
		dictionary[typeFromHandle2] = (GEnum52)1;
		Type typeFromHandle3 = typeof(short);
		dictionary[typeFromHandle3] = (GEnum52)1;
		Type typeFromHandle4 = typeof(int);
		dictionary[typeFromHandle4] = (GEnum52)1;
		Type typeFromHandle5 = typeof(decimal);
		dictionary[typeFromHandle5] = (GEnum52)5;
		Type typeFromHandle6 = typeof(bool);
		dictionary[typeFromHandle6] = (GEnum52)9;
		Type typeFromHandle7 = typeof(string);
		dictionary[typeFromHandle7] = (GEnum52)4;
		Type typeFromHandle8 = typeof(DateTime);
		dictionary[typeFromHandle8] = (GEnum52)6;
		Type typeFromHandle9 = typeof(DateTimeOffset);
		dictionary[typeFromHandle9] = (GEnum52)7;
		Type typeFromHandle10 = typeof(float);
		dictionary[typeFromHandle10] = (GEnum52)8;
		Type typeFromHandle11 = typeof(double);
		dictionary[typeFromHandle11] = (GEnum52)8;
		Type typeFromHandle12 = typeof(long);
		dictionary[typeFromHandle12] = (GEnum52)2;
		GClass270.dictionary = dictionary;
	}

	// Token: 0x040007B7 RID: 1975
	private GEnum50 _recoveredType206110432;

	// Token: 0x040007B8 RID: 1976
	private static readonly Dictionary<Type, GEnum52> dictionary;
}
