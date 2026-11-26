using System;
using System.Collections.Generic;

// Token: 0x020002A5 RID: 677
public sealed class GClass382
{
	// Token: 0x06001482 RID: 5250 RVA: 0x000131F9 File Offset: 0x000113F9
	public GClass382(GClass389 gclass389_0)
	{
		this._recoveredType02000278 = gclass389_0;
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x00073490 File Offset: 0x00071690
	private void Method0780()
	{
		if (this.flag2)
		{
			return;
		}
		object obj = this.value2;
		lock (obj)
		{
			if (!this.flag2)
			{
				this._recoveredType0155Array0275 = new GClass387[this._recoveredType02000278.GetNumber0631_1097()];
				for (int i = 0; i < this._recoveredType02000278.GetNumber0631_1097(); i++)
				{
					this._recoveredType0155Array0275[i] = new GClass387();
				}
				this.dictionary2 = new Dictionary<int, GClass387>();
				this.dictionary3 = new Dictionary<int, WeakReference>();
				this.value3 = new object();
				this.number5 = this._recoveredType02000278.GetNumber0632_1099();
				this.valueArray = new object[this._recoveredType02000278.GetNumber0633_1101()];
				this.flag2 = true;
			}
		}
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x0007356C File Offset: 0x0007176C
	public void Method0781(GClass387 gclass387_0)
	{
		this.Method0780();
		object obj = this.value2;
		lock (obj)
		{
			GClass387 gclass;
			if (this.dictionary2.TryGetValue(gclass387_0.number, out gclass) && gclass != null)
			{
				gclass.dateTime = gclass387_0.dateTime;
			}
			else
			{
				int num = 0;
				DateTime dateTime = this._recoveredType0155Array0275[0].dateTime;
				for (int i = 1; i < this._recoveredType02000278.GetNumber0631_1097(); i++)
				{
					if (this._recoveredType0155Array0275[i].dateTime < dateTime)
					{
						num = i;
					}
				}
				gclass = this._recoveredType0155Array0275[num];
				if (gclass.byteArray == null)
				{
					gclass.byteArray = new byte[this._recoveredType02000278.GetNumber0629_1093()];
				}
				else
				{
					this.dictionary2[gclass.number] = null;
				}
				this.Method0784(gclass387_0, gclass);
				this.dictionary2[gclass.number] = gclass;
				if (this.dictionary2.Count > this._recoveredType02000278.GetNumber0631_1097() * 2)
				{
					this.Method0782();
				}
			}
		}
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x00073690 File Offset: 0x00071890
	private void Method0782()
	{
		Dictionary<int, GClass387> dictionary = this.dictionary2;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, GClass387> keyValuePair in dictionary)
		{
			if (keyValuePair.Value == null)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (int key in list)
		{
			dictionary.Remove(key);
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x00073740 File Offset: 0x00071940
	public bool Method0783(int int_0, ref GClass387 gclass387_0)
	{
		if (!this.flag2)
		{
			return false;
		}
		object obj = this.value2;
		lock (obj)
		{
			GClass387 gclass;
			if (this.dictionary2.TryGetValue(int_0, out gclass) && gclass != null)
			{
				this.Method0784(gclass, gclass387_0);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x000737AC File Offset: 0x000719AC
	private void Method0784(GClass387 gclass387_0, GClass387 gclass387_1)
	{
		gclass387_0.dateTime = DateTime.UtcNow;
		gclass387_1.number = gclass387_0.number;
		gclass387_1.number2 = gclass387_0.number2;
		gclass387_1.dateTime = gclass387_0.dateTime;
		Buffer.BlockCopy(gclass387_0.byteArray, 0, gclass387_1.byteArray, 0, this._recoveredType02000278.GetNumber0629_1093());
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x00073808 File Offset: 0x00071A08
	private void Method0785(object object_0)
	{
		for (int i = 0; i < this.valueArray.Length; i++)
		{
			if (this.valueArray[i] == object_0)
			{
				return;
			}
		}
		this.valueArray[this.number6] = object_0;
		this.number6++;
		if (this.number6 == this.valueArray.Length)
		{
			this.number6 = 0;
		}
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x0007386C File Offset: 0x00071A6C
	private void Method0786()
	{
		if (this.dictionary3.Count < this.number5)
		{
			return;
		}
		Dictionary<int, WeakReference> dictionary = new Dictionary<int, WeakReference>();
		foreach (KeyValuePair<int, WeakReference> keyValuePair in this.dictionary3)
		{
			if (keyValuePair.Value.IsAlive)
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}
		this.dictionary3 = dictionary;
		this.number5 = Math.Max(dictionary.Count * 2, 10);
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x00073914 File Offset: 0x00071B14
	public void Method0787(int int_0, byte[] byte_0, int int_1, int int_2, bool bool_0)
	{
		this.Method0780();
		object obj = this.value3;
		lock (obj)
		{
			WeakReference weakReference;
			GClass382.GClass383 gclass;
			if (this.dictionary3.TryGetValue(int_0, out weakReference))
			{
				gclass = (weakReference.Target as GClass382.GClass383);
				if (gclass != null)
				{
					if (gclass.byteArray2.Length < int_2)
					{
						gclass.Method0779(byte_0, int_1, int_2, bool_0);
						goto IL_74;
					}
					goto IL_74;
				}
			}
			this.Method0786();
			gclass = new GClass382.GClass383(byte_0, int_1, int_2, bool_0);
			this.dictionary3[int_0] = new WeakReference(gclass);
			IL_74:
			this.Method0785(gclass);
		}
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x000739B8 File Offset: 0x00071BB8
	public bool Method0788(int int_0, byte[] byte_0, int int_1, int int_2, out int int_3)
	{
		int_3 = 0;
		if (!this.flag2)
		{
			return false;
		}
		object obj = this.value3;
		bool result;
		lock (obj)
		{
			WeakReference weakReference;
			if (!this.dictionary3.TryGetValue(int_0, out weakReference))
			{
				result = false;
			}
			else
			{
				GClass382.GClass383 gclass = weakReference.Target as GClass382.GClass383;
				if (gclass == null)
				{
					result = false;
				}
				else
				{
					int num = gclass.byteArray2.Length;
					int_3 = int_2;
					if (num < int_2)
					{
						if (!gclass.flag2)
						{
							return false;
						}
						int_3 = num;
					}
					Buffer.BlockCopy(gclass.byteArray2, 0, byte_0, int_1, int_3);
					this.Method0785(gclass);
					result = true;
				}
			}
		}
		return result;
	}

	// Token: 0x040009A4 RID: 2468
	private readonly object value2 = new object();

	// Token: 0x040009A5 RID: 2469
	private GClass387[] _recoveredType0155Array0275;

	// Token: 0x040009A6 RID: 2470
	private Dictionary<int, GClass387> dictionary2;

	// Token: 0x040009A7 RID: 2471
	private volatile bool flag2;

	// Token: 0x040009A8 RID: 2472
	private GClass389 _recoveredType02000278;

	// Token: 0x040009A9 RID: 2473
	private Dictionary<int, WeakReference> dictionary3;

	// Token: 0x040009AA RID: 2474
	private object value3;

	// Token: 0x040009AB RID: 2475
	private int number5;

	// Token: 0x040009AC RID: 2476
	private object[] valueArray;

	// Token: 0x040009AD RID: 2477
	private int number6;

	// Token: 0x020002A6 RID: 678
	public sealed class GClass383
	{
		// Token: 0x0600148C RID: 5260 RVA: 0x00006D4B File Offset: 0x00004F4B
		public GClass383()
		{
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00013213 File Offset: 0x00011413
		public GClass383(byte[] byte_0, int int_0, int int_1, bool bool_0)
		{
			this.Method0779(byte_0, int_0, int_1, bool_0);
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00013226 File Offset: 0x00011426
		public void Method0779(byte[] byte_0, int int_0, int int_1, bool bool_0)
		{
			this.byteArray2 = new byte[int_1];
			Buffer.BlockCopy(byte_0, int_0, this.byteArray2, 0, int_1);
			this.flag2 = bool_0;
		}

		// Token: 0x040009AE RID: 2478
		public byte[] byteArray2;

		// Token: 0x040009AF RID: 2479
		public bool flag2;
	}
}
