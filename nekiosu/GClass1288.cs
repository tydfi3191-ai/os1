using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

// Token: 0x02000989 RID: 2441
[ComVisible(false)]
public sealed class GClass1288 : BinaryReader
{
	// Token: 0x0600448D RID: 17549 RVA: 0x000310C1 File Offset: 0x0002F2C1
	public GClass1288(Stream stream_1) : base(stream_1, Encoding.UTF8)
	{
		this.stream_0 = stream_1;
	}

	// Token: 0x0600448E RID: 17550 RVA: 0x000310D6 File Offset: 0x0002F2D6
	public override string ReadString()
	{
		if (this.ReadByte() == 0)
		{
			return null;
		}
		return base.ReadString();
	}

	// Token: 0x0600448F RID: 17551 RVA: 0x001BE434 File Offset: 0x001BC634
	public byte[] method_0()
	{
		int num = this.ReadInt32();
		if (num > 0)
		{
			return this.ReadBytes(num);
		}
		if (num < 0)
		{
			return null;
		}
		return new byte[0];
	}

	// Token: 0x06004490 RID: 17552 RVA: 0x001BE460 File Offset: 0x001BC660
	public char[] method_1()
	{
		int num = this.ReadInt32();
		if (num > 0)
		{
			return this.ReadChars(num);
		}
		if (num < 0)
		{
			return null;
		}
		return new char[0];
	}

	// Token: 0x06004491 RID: 17553 RVA: 0x000310E8 File Offset: 0x0002F2E8
	public DateTime method_2()
	{
		long num = this.ReadInt64();
		if (num < 0L)
		{
			throw new AbandonedMutexException("oops");
		}
		return new DateTime(num, DateTimeKind.Utc);
	}

	// Token: 0x06004492 RID: 17554 RVA: 0x001BE48C File Offset: 0x001BC68C
	public IList<T> method_3<T>(bool bool_0) where T : GInterface53, new()
	{
		int num = this.ReadInt32();
		if (num < 0)
		{
			return null;
		}
		IList<T> list = new List<T>(num);
		GClass1288 gclass1288_ = new GClass1288(this.BaseStream);
		int i = 0;
		while (i < num)
		{
			T item = Activator.CreateInstance<T>();
			try
			{
				item.ReadFrom(gclass1288_);
			}
			catch (Exception)
			{
				if (!bool_0)
				{
					throw;
				}
				goto IL_4B;
			}
			goto IL_43;
			IL_4B:
			i++;
			continue;
			IL_43:
			list.Add(item);
			goto IL_4B;
		}
		return list;
	}

	// Token: 0x06004493 RID: 17555 RVA: 0x001BE500 File Offset: 0x001BC700
	public IDictionary<T, U> method_4<T, U>()
	{
		int num = this.ReadInt32();
		if (num < 0)
		{
			return null;
		}
		IDictionary<T, U> dictionary = new Dictionary<T, U>();
		for (int i = 0; i < num; i++)
		{
			dictionary[(T)((object)this.method_5())] = (U)((object)this.method_5());
		}
		return dictionary;
	}

	// Token: 0x06004494 RID: 17556 RVA: 0x001BE54C File Offset: 0x001BC74C
	public object method_5()
	{
		object result;
		switch (this.ReadByte())
		{
		case 1:
			result = this.ReadBoolean();
			break;
		case 2:
			result = this.ReadByte();
			break;
		case 3:
			result = this.ReadUInt16();
			break;
		case 4:
			result = this.ReadUInt32();
			break;
		case 5:
			result = this.ReadUInt64();
			break;
		case 6:
			result = this.ReadSByte();
			break;
		case 7:
			result = this.ReadInt16();
			break;
		case 8:
			result = this.ReadInt32();
			break;
		case 9:
			result = this.ReadInt64();
			break;
		case 10:
			result = this.ReadChar();
			break;
		case 11:
			result = base.ReadString();
			break;
		case 12:
			result = this.ReadSingle();
			break;
		case 13:
			result = this.ReadDouble();
			break;
		case 14:
			result = this.ReadDecimal();
			break;
		case 15:
			result = this.method_2();
			break;
		case 16:
			result = this.method_0();
			break;
		case 17:
			result = this.method_1();
			break;
		case 18:
			throw new InvalidDataException("Deserialization of arbitrary type is not supported.");
		default:
			result = null;
			break;
		}
		return result;
	}

	// Token: 0x0400327A RID: 12922
	private Stream stream_0;
}
