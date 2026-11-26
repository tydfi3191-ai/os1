using System;

// Token: 0x0200015E RID: 350
[GAttribute18(1)]
[GAttribute17(0)]
[GAttribute13]
public struct GStruct31<[GAttribute17(2)] TItem, [GAttribute17(2)] TItem2> : IEquatable<GStruct31<TItem, TItem2>>
{
	// Token: 0x06000C03 RID: 3075 RVA: 0x0000DCDC File Offset: 0x0000BEDC
	public GStruct31(TItem gparam_0, TItem2 gparam_1)
	{
		this._item5821 = gparam_0;
		this._item5822 = gparam_1;
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x0005CD2C File Offset: 0x0005AF2C
	public override int GetHashCode()
	{
		TItem item = this._item5821;
		int num = (item != null) ? item.GetHashCode() : 0;
		TItem2 item2 = this._item5822;
		return num ^ ((item2 != null) ? item2.GetHashCode() : 0);
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0005CD78 File Offset: 0x0005AF78
	[GAttribute18(2)]
	public override bool Equals(object obj)
	{
		if (obj is GStruct31<TItem, TItem2>)
		{
			GStruct31<TItem, TItem2> other = (GStruct31<TItem, TItem2>)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x0000DCEC File Offset: 0x0000BEEC
	public bool Equals([GAttribute17(new byte[]
	{
		0,
		1,
		1
	})] GStruct31<TItem, TItem2> other)
	{
		return object.Equals(this._item5821, other._item5821) && object.Equals(this._item5822, other._item5822);
	}

	// Token: 0x040005EA RID: 1514
	public readonly TItem _item5821;

	// Token: 0x040005EB RID: 1515
	public readonly TItem2 _item5822;
}
