using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x0200098A RID: 2442
[ComVisible(false)]
public sealed class GClass1289 : BinaryWriter
{
	// Token: 0x06004495 RID: 17557 RVA: 0x0003110D File Offset: 0x0002F30D
	public GClass1289(Stream stream_0) : base(stream_0, Encoding.UTF8)
	{
	}

	// Token: 0x06004496 RID: 17558 RVA: 0x0003111B File Offset: 0x0002F31B
	public override void Write(string value)
	{
		if (value == null)
		{
			this.Write(0);
			return;
		}
		this.Write(11);
		base.Write(value);
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x001BE6B8 File Offset: 0x001BC8B8
	public override void Write(byte[] buffer)
	{
		if (buffer == null)
		{
			this.Write(-1);
			return;
		}
		int num = buffer.Length;
		this.Write(num);
		if (num > 0)
		{
			base.Write(buffer);
		}
	}

	// Token: 0x06004498 RID: 17560 RVA: 0x001BE6E8 File Offset: 0x001BC8E8
	public override void Write(char[] chars)
	{
		if (chars == null)
		{
			this.Write(-1);
			return;
		}
		int num = chars.Length;
		this.Write(num);
		if (num > 0)
		{
			base.Write(chars);
		}
	}

	// Token: 0x06004499 RID: 17561 RVA: 0x001BE718 File Offset: 0x001BC918
	public void method_0(DateTime dateTime_0)
	{
		this.Write(dateTime_0.ToUniversalTime().Ticks);
	}

	// Token: 0x0600449A RID: 17562 RVA: 0x001BE73C File Offset: 0x001BC93C
	public void method_1<T>(List<T> list_0) where T : GInterface53
	{
		if (list_0 == null)
		{
			this.Write(-1);
			return;
		}
		int count = list_0.Count;
		this.Write(count);
		for (int i = 0; i < count; i++)
		{
			T t = list_0[i];
			t.WriteTo(this);
		}
	}

	// Token: 0x0600449B RID: 17563 RVA: 0x001BE784 File Offset: 0x001BC984
	public void method_2<T, U>(IDictionary<T, U> idictionary_0)
	{
		if (idictionary_0 == null)
		{
			this.Write(-1);
			return;
		}
		this.Write(idictionary_0.Count);
		foreach (KeyValuePair<T, U> keyValuePair in idictionary_0)
		{
			this.method_3(keyValuePair.Key);
			this.method_3(keyValuePair.Value);
		}
	}

	// Token: 0x0600449C RID: 17564 RVA: 0x001BE804 File Offset: 0x001BCA04
	public void method_3(object object_0)
	{
		if (object_0 == null)
		{
			this.Write(0);
			return;
		}
		string name = object_0.GetType().Name;
		uint num = GClass467.Method0301(name);
		if (num <= 2386971688U)
		{
			if (num <= 765439473U)
			{
				if (num <= 679076413U)
				{
					if (num != 423635464U)
					{
						if (num == 679076413U)
						{
							if (name == "Char")
							{
								this.Write(10);
								base.Write((char)object_0);
								return;
							}
						}
					}
					else if (name == "SByte")
					{
						this.Write(6);
						this.Write((sbyte)object_0);
						return;
					}
				}
				else if (num != 697196164U)
				{
					if (num == 765439473U)
					{
						if (name == "Int16")
						{
							this.Write(7);
							this.Write((short)object_0);
							return;
						}
					}
				}
				else if (name == "Int64")
				{
					this.Write(9);
					this.Write((long)object_0);
					return;
				}
			}
			else if (num <= 1324880019U)
			{
				if (num != 1323747186U)
				{
					if (num == 1324880019U)
					{
						if (name == "UInt64")
						{
							this.Write(5);
							this.Write((ulong)object_0);
							return;
						}
					}
				}
				else if (name == "UInt16")
				{
					this.Write(3);
					this.Write((ushort)object_0);
					return;
				}
			}
			else if (num != 1615808600U)
			{
				if (num == 2386971688U)
				{
					if (name == "Double")
					{
						this.Write(13);
						this.Write((double)object_0);
						return;
					}
				}
			}
			else if (name == "String")
			{
				this.Write(11);
				base.Write((string)object_0);
				return;
			}
		}
		else if (num <= 2779444460U)
		{
			if (num <= 2642490659U)
			{
				if (num != 2615964816U)
				{
					if (num == 2642490659U)
					{
						if (name == "Byte[]")
						{
							this.Write(16);
							base.Write((byte[])object_0);
							return;
						}
					}
				}
				else if (name == "DateTime")
				{
					this.Write(15);
					this.method_0((DateTime)object_0);
					return;
				}
			}
			else if (num != 2711245919U)
			{
				if (num == 2779444460U)
				{
					if (name == "Decimal")
					{
						this.Write(14);
						this.Write((decimal)object_0);
						return;
					}
				}
			}
			else if (name == "Int32")
			{
				this.Write(8);
				this.Write((int)object_0);
				return;
			}
		}
		else if (num <= 3538687084U)
		{
			if (num != 3409549631U)
			{
				if (num == 3538687084U)
				{
					if (name == "UInt32")
					{
						this.Write(4);
						this.Write((uint)object_0);
						return;
					}
				}
			}
			else if (name == "Byte")
			{
				this.Write(2);
				this.Write((byte)object_0);
				return;
			}
		}
		else if (num != 3585005533U)
		{
			if (num != 3969205087U)
			{
				if (num == 4051133705U)
				{
					if (name == "Single")
					{
						this.Write(12);
						this.Write((float)object_0);
						return;
					}
				}
			}
			else if (name == "Boolean")
			{
				this.Write(1);
				this.Write((bool)object_0);
				return;
			}
		}
		else if (name == "Char[]")
		{
			this.Write(17);
			base.Write((char[])object_0);
			return;
		}
		throw new InvalidDataException("Serialization of arbitrary type is not supported.");
	}

	// Token: 0x0600449D RID: 17565 RVA: 0x00031137 File Offset: 0x0002F337
	public void method_4(byte[] byte_0)
	{
		base.Write(byte_0);
	}

	// Token: 0x0600449E RID: 17566 RVA: 0x001BE6B8 File Offset: 0x001BC8B8
	public void method_5(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			this.Write(-1);
			return;
		}
		int num = byte_0.Length;
		this.Write(num);
		if (num > 0)
		{
			base.Write(byte_0);
		}
	}

	// Token: 0x0600449F RID: 17567 RVA: 0x00031140 File Offset: 0x0002F340
	internal void method_6(string string_0)
	{
		this.method_4(Encoding.UTF8.GetBytes(string_0));
	}
}
