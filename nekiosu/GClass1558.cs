using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

// Token: 0x02000BEC RID: 3052
public sealed class GClass1558 : IDisposable, GInterface3
{
	// Token: 0x0600535E RID: 21342 RVA: 0x0020F258 File Offset: 0x0020D458
	public GClass1558(bool bool_3, GClass25 gclass25_1, bool bool_4 = false)
	{
		this.bool_0 = bool_3;
		this.gclass25_0 = gclass25_1;
		this.bool_1 = bool_4;
		this.bool_1 = true;
		int int_ = gclass25_1.GetRecoveredType01460030_115().Method0812();
		this.int_0 = GClass1558.smethod_0(int_, bool_3);
		this.int_1 = GClass1558.smethod_1(int_, bool_3);
	}

	// Token: 0x0600535F RID: 21343 RVA: 0x00039BB5 File Offset: 0x00037DB5
	public bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x06005360 RID: 21344 RVA: 0x00007057 File Offset: 0x00005257
	private static int smethod_0(int int_2, bool bool_3)
	{
		if (!bool_3)
		{
			return (int_2 + 7) / 8;
		}
		return (int_2 - 1) / 8;
	}

	// Token: 0x06005361 RID: 21345 RVA: 0x00007067 File Offset: 0x00005267
	private static int smethod_1(int int_2, bool bool_3)
	{
		if (!bool_3)
		{
			return (int_2 - 1) / 8;
		}
		return (int_2 + 7) / 8;
	}

	// Token: 0x06005362 RID: 21346 RVA: 0x0020F2B8 File Offset: 0x0020D4B8
	public int TransformBlock(byte[] byte_0, int int_2, int int_3, byte[] byte_1, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		this.method_2();
		GClass1558.GClass1559 gclass = this.gclass1559_0;
		int result;
		try
		{
			result = gclass.ginterface3_0.TransformBlock(byte_0, int_2, int_3, byte_1, int_4, randomNumberGenerator_0);
		}
		catch when (endfilter(gclass.bool_0 > false))
		{
			this.method_1();
			gclass = this.gclass1559_0;
			result = gclass.ginterface3_0.TransformBlock(byte_0, int_2, int_3, byte_1, int_4, randomNumberGenerator_0);
		}
		return result;
	}

	// Token: 0x06005363 RID: 21347 RVA: 0x0020F32C File Offset: 0x0020D52C
	private void method_1()
	{
		object obj = this.object_0;
		lock (obj)
		{
			GClass1558.GClass1559 gclass = this.gclass1559_0;
			if (gclass.bool_0)
			{
				try
				{
					IDisposable disposable = gclass.ginterface3_0 as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				catch
				{
				}
				GInterface3 ginterface = this.method_3(this.bool_0, this.gclass25_0);
				if (ginterface == null)
				{
					throw new InvalidOperationException();
				}
				this.gclass1559_0 = new GClass1558.GClass1559
				{
					bool_0 = false,
					ginterface3_0 = ginterface
				};
			}
		}
	}

	// Token: 0x06005364 RID: 21348 RVA: 0x0020F3D8 File Offset: 0x0020D5D8
	private void method_2()
	{
		if (this.bool_2)
		{
			return;
		}
		object obj = this.object_0;
		lock (obj)
		{
			if (!this.bool_2)
			{
				GInterface3 ginterface;
				if (!this.bool_1 && (ginterface = this.method_4(this.bool_0, this.gclass25_0)) != null)
				{
					this.gclass1559_0 = new GClass1558.GClass1559
					{
						bool_0 = true,
						ginterface3_0 = ginterface
					};
				}
				else
				{
					ginterface = this.method_3(this.bool_0, this.gclass25_0);
					if (ginterface == null)
					{
						throw new InvalidOperationException();
					}
					this.gclass1559_0 = new GClass1558.GClass1559
					{
						bool_0 = false,
						ginterface3_0 = ginterface
					};
				}
				this.bool_2 = true;
			}
		}
	}

	// Token: 0x06005365 RID: 21349 RVA: 0x00039BBD File Offset: 0x00037DBD
	protected GInterface3 method_3(bool bool_3, GClass25 gclass25_1)
	{
		return new GClass28(bool_3, gclass25_1);
	}

	// Token: 0x06005366 RID: 21350 RVA: 0x00039BC6 File Offset: 0x00037DC6
	protected GInterface3 method_4(bool bool_3, GClass25 gclass25_1)
	{
		return GClass1556.smethod_0(bool_3, gclass25_1);
	}

	// Token: 0x06005367 RID: 21351 RVA: 0x0020F4A0 File Offset: 0x0020D6A0
	public void Dispose()
	{
		GClass1558.GClass1559 gclass = this.gclass1559_0;
		IDisposable disposable = ((gclass != null) ? gclass.ginterface3_0 : null) as IDisposable;
		if (disposable != null)
		{
			disposable.Dispose();
			this.gclass1559_0 = null;
		}
	}

	// Token: 0x06005368 RID: 21352 RVA: 0x00039BCF File Offset: 0x00037DCF
	[CompilerGenerated]
	public int GetInputBlockSize()
	{
		return this.int_0;
	}

	// Token: 0x06005369 RID: 21353 RVA: 0x00039BD7 File Offset: 0x00037DD7
	[CompilerGenerated]
	public int GetOutputBlockSize()
	{
		return this.int_1;
	}

	// Token: 0x04003F5C RID: 16220
	private readonly GClass25 gclass25_0;

	// Token: 0x04003F5D RID: 16221
	private readonly bool bool_0;

	// Token: 0x04003F5E RID: 16222
	private readonly bool bool_1;

	// Token: 0x04003F5F RID: 16223
	private readonly int int_0;

	// Token: 0x04003F60 RID: 16224
	private readonly int int_1;

	// Token: 0x04003F61 RID: 16225
	private GClass1558.GClass1559 gclass1559_0;

	// Token: 0x04003F62 RID: 16226
	private bool bool_2;

	// Token: 0x04003F63 RID: 16227
	private readonly object object_0 = new object();

	// Token: 0x02000BED RID: 3053
	public sealed class GClass1559
	{
		// Token: 0x04003F64 RID: 16228
		public bool bool_0;

		// Token: 0x04003F65 RID: 16229
		public GInterface3 ginterface3_0;
	}
}
