using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

// Token: 0x02000B11 RID: 2833
public sealed class GClass1371 : GClass1366
{
	// Token: 0x06004EB2 RID: 20146 RVA: 0x001F90CC File Offset: 0x001F72CC
	internal GClass1371(string string_3, string string_4, int int_13, GStruct84 gstruct84_9, float float_10) : base(null, gstruct84_9, float_10, true, GStruct88.White)
	{
		if (string.IsNullOrEmpty(string_4) && !string.IsNullOrEmpty(string_3))
		{
			string text = GClass1279.smethod_0();
			string text2 = "dynamic_sprite_";
			byte[] array = GClass1547.utf8Encoding_0.GetBytes(string_3);
			string str = text2;
			string path = text;
			MD5 md5_ = GClass1547.md5_0;
			string text3;
			lock (md5_)
			{
				try
				{
					array = GClass1547.md5_0.ComputeHash(array);
					goto IL_7C;
				}
				catch (Exception)
				{
					text3 = "fail";
				}
			}
			string text4 = text3;
			goto IL_C9;
			IL_7C:
			char[] array2 = new char[array.Length * 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
			}
			text4 = new string(array2);
			IL_C9:
			string str2 = text4;
			string_4 = Path.Combine(path, str + str2);
		}
		this.string_2 = string_4;
		this.string_1 = string_3;
		this.int_8 = int_13;
		this.bool_6 = true;
		if (string_3 == null)
		{
			this.genum203_0 = (GEnum203)4;
		}
	}

	// Token: 0x06004EB3 RID: 20147 RVA: 0x00036D23 File Offset: 0x00034F23
	internal string method_51()
	{
		return this.string_1;
	}

	// Token: 0x06004EB4 RID: 20148 RVA: 0x001F91F8 File Offset: 0x001F73F8
	internal void method_52(string string_3)
	{
		if (this.string_1 != string_3)
		{
			if (this.gclass1380_0 != null)
			{
				this.gclass1380_0.Dispose();
				this.gclass1380_0 = null;
			}
			this.string_1 = string_3;
			this.genum203_0 = (GEnum203)0;
		}
		if (string.IsNullOrEmpty(this.string_1))
		{
			this.genum203_0 = (GEnum203)4;
		}
	}

	// Token: 0x06004EB5 RID: 20149 RVA: 0x00036D2B File Offset: 0x00034F2B
	internal string method_53()
	{
		return this.string_2;
	}

	// Token: 0x06004EB6 RID: 20150 RVA: 0x00036D33 File Offset: 0x00034F33
	internal void method_54(string string_3)
	{
		if (this.string_2 != string_3)
		{
			this.string_2 = string_3;
			this.genum203_0 = (GEnum203)0;
		}
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x00036D51 File Offset: 0x00034F51
	internal override void ReleaseResources(bool bool_18)
	{
		GClass1390.smethod_0(this);
		base.ReleaseResources(bool_18);
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x001F9250 File Offset: 0x001F7450
	internal override GClass1380 GetTexture()
	{
		if (this.genum203_0 == (GEnum203)0)
		{
			if (string.IsNullOrEmpty(this.string_1))
			{
				return null;
			}
			if (this.int_9 > 0 && GClass1187.int_2 - this.int_9 < 200)
			{
				this.int_10 += GClass1187.int_2 - this.int_9;
			}
			else
			{
				this.int_10 = 0;
			}
			this.int_9 = GClass1187.int_2;
			if (this.int_10 < this.int_8)
			{
				return null;
			}
			if (this.gclass1380_0 != null)
			{
				this.gclass1380_0.Dispose();
			}
			this.gclass1299_0 = GClass1371.list_4.Find(new Predicate<GClass1299>(this.method_57));
			if (this.gclass1299_0 != null)
			{
				return null;
			}
			if (!File.Exists(this.method_53()))
			{
				this.genum203_0 = (GEnum203)1;
				this.gclass1299_0 = new GClass1299(this.method_53(), this.method_51());
				this.gclass1299_0.method_8(new GClass1298.GDelegate105(this.method_58));
				this.gclass1299_0.Start();
				List<GClass1299> obj = GClass1371.list_4;
				lock (obj)
				{
					GClass1371.list_4.Add(this.gclass1299_0);
					goto IL_12C;
				}
			}
			this.genum203_0 = (GEnum203)3;
		}
		IL_12C:
		if (this.genum203_0 == (GEnum203)3)
		{
			this.genum203_0 = (GEnum203)2;
			GClass1380 result;
			try
			{
				if (this.int_11 > 0 && this.int_12 > 0)
				{
					GClass1294.smethod_1(this.method_53(), this.int_11, this.int_12);
				}
				this.SetTexture(GClass1380.smethod_3(this.method_53(), null));
				if (this.GetTexture() != null)
				{
					if (!this.bool_17)
					{
						base.GetTexture().bool_1 = true;
					}
					GClass1390.smethod_1(this, !this.bool_17);
					if (this.float_9 != 0f)
					{
						this.float_2 = this.float_9 / (float)Math.Max(this.int_7, this.int_6);
					}
					if (this.float_3 == 1f && this.list_0.Count == 0)
					{
						this.gstruct88_1 = new GStruct88(this.gstruct88_1.R, this.gstruct88_1.G, this.gstruct88_1.B, 0);
						base.method_14(200);
					}
					this.method_56();
					goto IL_266;
				}
				try
				{
					File.Delete(this.method_53());
				}
				catch
				{
				}
				this.genum203_0 = (GEnum203)4;
				result = null;
			}
			catch
			{
				try
				{
					File.Delete(this.method_53());
				}
				catch
				{
				}
				this.genum203_0 = (GEnum203)4;
				goto IL_266;
			}
			return result;
		}
		IL_266:
		return base.GetTexture();
	}

	// Token: 0x06004EB9 RID: 20153 RVA: 0x00036D61 File Offset: 0x00034F61
	internal override void SetTexture(GClass1380 gclass1380_1)
	{
		base.SetTexture(gclass1380_1);
	}

	// Token: 0x06004EBA RID: 20154 RVA: 0x001F9530 File Offset: 0x001F7730
	internal void method_55(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = this.gdelegate130_2;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004EBB RID: 20155 RVA: 0x00036D6A File Offset: 0x00034F6A
	private void method_56()
	{
		GDelegate130 gdelegate = this.gdelegate130_2;
		if (gdelegate != null)
		{
			gdelegate();
		}
		this.gdelegate130_2 = null;
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x001F9568 File Offset: 0x001F7768
	public override void Dispose()
	{
		if (this.gclass1299_0 != null)
		{
			this.gclass1299_0.method_17();
			List<GClass1299> obj = GClass1371.list_4;
			lock (obj)
			{
				GClass1371.list_4.Remove(this.gclass1299_0);
			}
			this.genum203_0 = (GEnum203)0;
		}
	}

	// Token: 0x06004EBD RID: 20157 RVA: 0x00036D84 File Offset: 0x00034F84
	private bool method_57(GClass1299 gclass1299_1)
	{
		return gclass1299_1 != null && gclass1299_1.filePath == this.string_2 && gclass1299_1.method_0() == this.string_1;
	}

	// Token: 0x06004EBE RID: 20158 RVA: 0x001F95CC File Offset: 0x001F77CC
	private void method_58(GClass1298 gclass1298_0, Exception exception_0)
	{
		this.genum203_0 = (GEnum203)3;
		List<GClass1299> obj = GClass1371.list_4;
		lock (obj)
		{
			GClass1371.list_4.Remove(this.gclass1299_0);
		}
		this.gclass1299_0 = null;
	}

	// Token: 0x04003AAD RID: 15021
	internal int int_8;

	// Token: 0x04003AAE RID: 15022
	private string string_1;

	// Token: 0x04003AAF RID: 15023
	private string string_2;

	// Token: 0x04003AB0 RID: 15024
	private int int_9;

	// Token: 0x04003AB1 RID: 15025
	private int int_10;

	// Token: 0x04003AB2 RID: 15026
	internal float float_9;

	// Token: 0x04003AB3 RID: 15027
	internal int int_11;

	// Token: 0x04003AB4 RID: 15028
	internal int int_12;

	// Token: 0x04003AB5 RID: 15029
	public bool bool_17;

	// Token: 0x04003AB6 RID: 15030
	private GClass1299 gclass1299_0;

	// Token: 0x04003AB7 RID: 15031
	private static List<GClass1299> list_4 = new List<GClass1299>();

	// Token: 0x04003AB8 RID: 15032
	private GDelegate130 gdelegate130_2;
}
