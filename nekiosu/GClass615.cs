using System;
using System.Collections.Generic;

// Token: 0x02000441 RID: 1089
public sealed class GClass615<TItem>
{
	// Token: 0x060021D5 RID: 8661 RVA: 0x0001B10B File Offset: 0x0001930B
	public GClass615(TItem gparam_1)
	{
		this.method_1(gparam_1);
	}

	// Token: 0x060021D6 RID: 8662 RVA: 0x0001B146 File Offset: 0x00019346
	public GClass615() : this(new object[0])
	{
	}

	// Token: 0x060021D7 RID: 8663 RVA: 0x000B5EE4 File Offset: 0x000B40E4
	public GClass615(params object[] object_0)
	{
		Type typeFromHandle = typeof(TItem);
		List<Type> list = new List<Type>();
		if (object_0.Length != 0)
		{
			foreach (object obj in object_0)
			{
				list.Add(obj.GetType());
			}
		}
		else
		{
			list = null;
		}
		TItem titem = (TItem)((object)typeFromHandle.GetConstructor(list.ToArray()).Invoke(object_0));
		this.gparam_0 = titem;
	}

	// Token: 0x060021D8 RID: 8664 RVA: 0x000B5F84 File Offset: 0x000B4184
	~GClass615()
	{
		if (!this.bool_0)
		{
			GClass1187.gclass621_0.method_1(new GDelegate130(GClass615<TItem>.GClass616.instance.method_0), 1000, false);
		}
	}

	// Token: 0x060021D9 RID: 8665 RVA: 0x0001B154 File Offset: 0x00019354
	public TItem method_0()
	{
		return this.ginterface56_0.Decrypt(this.gparam_0, this.int_0);
	}

	// Token: 0x060021DA RID: 8666 RVA: 0x0001B16D File Offset: 0x0001936D
	public void method_1(TItem gparam_1)
	{
		this.int_0 = (int)GClass615<TItem>.gclass1543_0.method_1();
		this.gparam_0 = this.ginterface56_0.Encrypt(gparam_1, this.int_0);
		this.int_1++;
	}

	// Token: 0x060021DB RID: 8667 RVA: 0x0001B1A5 File Offset: 0x000193A5
	public static implicit operator TItem(GClass615<TItem> gclass615_0)
	{
		return gclass615_0.method_0();
	}

	// Token: 0x060021DC RID: 8668 RVA: 0x0001B1AD File Offset: 0x000193AD
	public static implicit operator GClass615<TItem>(TItem gparam_1)
	{
		return new GClass615<TItem>(gparam_1);
	}

	// Token: 0x060021DD RID: 8669 RVA: 0x000B5FD4 File Offset: 0x000B41D4
	public override string ToString()
	{
		TItem titem = this.method_0();
		return titem.ToString();
	}

	// Token: 0x04001730 RID: 5936
	public static GClass1543 gclass1543_0 = new GClass1543();

	// Token: 0x04001731 RID: 5937
	private TItem gparam_0;

	// Token: 0x04001732 RID: 5938
	private int int_0 = GClass615<TItem>.gclass1543_0.Next(int.MinValue, int.MaxValue);

	// Token: 0x04001733 RID: 5939
	private GInterface56<TItem> ginterface56_0 = new GClass1549<TItem>();

	// Token: 0x04001734 RID: 5940
	internal int int_1;

	// Token: 0x04001735 RID: 5941
	internal bool bool_0 = true;

	// Token: 0x02000442 RID: 1090
	[Serializable]
	public sealed class GClass616
	{
		// Token: 0x060021DF RID: 8671 RVA: 0x0001B1C1 File Offset: 0x000193C1
		internal void method_0()
		{
			Environment.Exit(-1);
		}

		// Token: 0x04001736 RID: 5942
		public static readonly GClass615<TItem>.GClass616 instance = new GClass615<TItem>.GClass616();

		// Token: 0x04001737 RID: 5943
		public static GDelegate130 _recoveredType06566971;
	}
}
