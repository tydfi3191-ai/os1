using System;

// Token: 0x02000763 RID: 1891
public sealed class GClass1001
{
	// Token: 0x17000296 RID: 662
	internal GEnum104 this[int int_1, GEnum154 genum154_0]
	{
		get
		{
			return this.genum104_0[this.method_1(int_1, genum154_0)];
		}
		set
		{
			for (int i = 0; i < this.genum104_0.Length; i++)
			{
				if (this.genum104_0[i] == value)
				{
					this.genum104_0[i] = GEnum104.None;
				}
			}
			this.genum104_0[this.method_1(int_1, genum154_0)] = value;
		}
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x0017211C File Offset: 0x0017031C
	internal GClass1001(int int_1, GEnum155 genum155_1, string string_0 = "")
	{
		this.int_0 = int_1;
		this.genum155_0 = genum155_1;
		this.genum104_0 = new GEnum104[this.int_0 + this.method_0()];
		string[] array = string_0.Split(null, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < this.genum104_0.Length; i++)
		{
			GEnum104 value = GEnum104.None;
			if (i < array.Length)
			{
				Enum.TryParse<GEnum104>(array[i], out value);
			}
			this[i, (GEnum154)(-1)] = value;
		}
	}

	// Token: 0x06003791 RID: 14225 RVA: 0x00028B66 File Offset: 0x00026D66
	internal int method_0()
	{
		if (this.genum155_0 != GEnum155.Split)
		{
			return 1;
		}
		return 2;
	}

	// Token: 0x06003792 RID: 14226 RVA: 0x00028B74 File Offset: 0x00026D74
	private int method_1(int int_1, GEnum154 genum154_0)
	{
		switch (genum154_0)
		{
		case (GEnum154)(-1):
			return int_1;
		case (GEnum154)0:
			if (int_1 < this.int_0)
			{
				return int_1;
			}
			break;
		case (GEnum154)1:
			if (int_1 < this.method_0())
			{
				return int_1 + this.int_0;
			}
			break;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x00172190 File Offset: 0x00170390
	public override string ToString()
	{
		int num = this.int_0 - 1;
		for (int i = this.int_0; i < this.genum104_0.Length; i++)
		{
			if (this[i, (GEnum154)(-1)] != GEnum104.None)
			{
				num = i;
			}
		}
		string text = string.Empty;
		for (int j = 0; j <= num; j++)
		{
			text = text + this[j, (GEnum154)(-1)].ToString() + " ";
		}
		return text.TrimEnd(Array.Empty<char>());
	}

	// Token: 0x0400292F RID: 10543
	internal int int_0;

	// Token: 0x04002930 RID: 10544
	internal GEnum155 genum155_0;

	// Token: 0x04002931 RID: 10545
	private GEnum104[] genum104_0;
}
