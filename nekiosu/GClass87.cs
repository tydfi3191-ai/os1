using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x020000BD RID: 189
[ComVisible(false)]
public sealed class GClass87 : GClass86
{
	// Token: 0x060004C2 RID: 1218 RVA: 0x000089B6 File Offset: 0x00006BB6
	public GClass87(Stream stream_0) : this(stream_0, false, DateTimeKind.Local)
	{
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x000089C1 File Offset: 0x00006BC1
	public GClass87(BinaryReader binaryReader_0) : this(binaryReader_0, false, DateTimeKind.Local)
	{
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x000089CC File Offset: 0x00006BCC
	public GClass87(Stream stream_0, bool bool_0, DateTimeKind dateTimeKind_0)
	{
		GClass228.Method12216(stream_0, "stream");
		this.binaryReader2 = new BinaryReader(stream_0);
		this.list = new List<GClass87.GClass81>();
		this.flag2 = bool_0;
		this.dateTimeKind2 = dateTimeKind_0;
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00008A04 File Offset: 0x00006C04
	public GClass87(BinaryReader binaryReader_0, bool bool_0, DateTimeKind dateTimeKind_0)
	{
		GClass228.Method12216(binaryReader_0, "reader");
		this.binaryReader2 = binaryReader_0;
		this.list = new List<GClass87.GClass81>();
		this.flag2 = bool_0;
		this.dateTimeKind2 = dateTimeKind_0;
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x00008A37 File Offset: 0x00006C37
	public bool GetFlag1168_1690()
	{
		return this.flag3;
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x00008A3F File Offset: 0x00006C3F
	public void SetFlag1168_1691(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x00008A48 File Offset: 0x00006C48
	public bool GetFlag1167_1692()
	{
		return this.flag2;
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x00008A50 File Offset: 0x00006C50
	public void SetFlag1167_1693(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x00008A59 File Offset: 0x00006C59
	public DateTimeKind GetDateTimeKind1169_1694()
	{
		return this.dateTimeKind2;
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x00008A61 File Offset: 0x00006C61
	public void SetDateTimeKind1169_1695(DateTimeKind dateTimeKind_0)
	{
		this.dateTimeKind2 = dateTimeKind_0;
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x00008A6A File Offset: 0x00006C6A
	private string Method1696()
	{
		this._recoveredType12351164 = this.Method1705();
		return this.Method1707();
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x00044AF0 File Offset: 0x00042CF0
	public override bool Read()
	{
		bool result;
		try
		{
			bool flag;
			switch (this._recoveredType03101165)
			{
			case GClass87.GEnum13.Normal:
				flag = this.Method1701();
				break;
			case GClass87.GEnum13.ReferenceStart:
			case GClass87.GEnum13.ReferenceRef:
			case GClass87.GEnum13.ReferenceId:
				flag = this.Method1700();
				break;
			case GClass87.GEnum13.CodeWScopeStart:
			case GClass87.GEnum13.CodeWScopeCode:
			case GClass87.GEnum13.CodeWScopeScope:
			case GClass87.GEnum13.CodeWScopeScopeObject:
			case GClass87.GEnum13.CodeWScopeScopeEnd:
				flag = this.Method1699();
				break;
			default:
				throw GException2.Method12886(this, "Unexpected state: {0}".Method6825(CultureInfo.InvariantCulture, this._recoveredType03101165));
			}
			if (!flag)
			{
				base.SetToken(GEnum108.None);
				result = false;
			}
			else
			{
				result = true;
			}
		}
		catch (EndOfStreamException)
		{
			base.SetToken(GEnum108.None);
			result = false;
		}
		return result;
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x00008A7E File Offset: 0x00006C7E
	public override void Close()
	{
		base.Close();
		if (base.GetCloseInput())
		{
			BinaryReader binaryReader = this.binaryReader2;
			if (binaryReader == null)
			{
				return;
			}
			binaryReader.Close();
		}
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00044B98 File Offset: 0x00042D98
	private bool Method1699()
	{
		switch (this._recoveredType03101165)
		{
		case GClass87.GEnum13.CodeWScopeStart:
			base.SetToken(GEnum108.PropertyName, "$code");
			this._recoveredType03101165 = GClass87.GEnum13.CodeWScopeCode;
			return true;
		case GClass87.GEnum13.CodeWScopeCode:
			this.Method1714();
			base.SetToken(GEnum108.String, this.Method1708());
			this._recoveredType03101165 = GClass87.GEnum13.CodeWScopeScope;
			return true;
		case GClass87.GEnum13.CodeWScopeScope:
		{
			if (base.GetReaderState() == GClass86.GEnum22.PostValue)
			{
				base.SetToken(GEnum108.PropertyName, "$scope");
				return true;
			}
			base.SetToken(GEnum108.StartObject);
			this._recoveredType03101165 = GClass87.GEnum13.CodeWScopeScopeObject;
			GClass87.GClass81 gclass = new GClass87.GClass81(GEnum39.Object);
			this.Method1703(gclass);
			gclass.number = this.Method1714();
			return true;
		}
		case GClass87.GEnum13.CodeWScopeScopeObject:
		{
			bool flag = this.Method1701();
			if (flag && this.GetTokenType() == GEnum108.EndObject)
			{
				this._recoveredType03101165 = GClass87.GEnum13.CodeWScopeScopeEnd;
			}
			return flag;
		}
		case GClass87.GEnum13.CodeWScopeScopeEnd:
			base.SetToken(GEnum108.EndObject);
			this._recoveredType03101165 = GClass87.GEnum13.Normal;
			return true;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00044C70 File Offset: 0x00042E70
	private bool Method1700()
	{
		GClass86.GEnum22 readerState = base.GetReaderState();
		if (readerState != GClass86.GEnum22.Property)
		{
			if (readerState == GClass86.GEnum22.ObjectStart)
			{
				base.SetToken(GEnum108.PropertyName, "$ref");
				this._recoveredType03101165 = GClass87.GEnum13.ReferenceRef;
				return true;
			}
			if (readerState != GClass86.GEnum22.PostValue)
			{
				throw GException2.Method12886(this, "Unexpected state when reading BSON reference: " + base.GetReaderState().ToString());
			}
			if (this._recoveredType03101165 == GClass87.GEnum13.ReferenceRef)
			{
				base.SetToken(GEnum108.PropertyName, "$id");
				this._recoveredType03101165 = GClass87.GEnum13.ReferenceId;
				return true;
			}
			if (this._recoveredType03101165 == GClass87.GEnum13.ReferenceId)
			{
				base.SetToken(GEnum108.EndObject);
				this._recoveredType03101165 = GClass87.GEnum13.Normal;
				return true;
			}
			throw GException2.Method12886(this, "Unexpected state when reading BSON reference: " + this._recoveredType03101165.ToString());
		}
		else
		{
			if (this._recoveredType03101165 == GClass87.GEnum13.ReferenceRef)
			{
				base.SetToken(GEnum108.String, this.Method1708());
				return true;
			}
			if (this._recoveredType03101165 == GClass87.GEnum13.ReferenceId)
			{
				base.SetToken(GEnum108.Bytes, this.Method1718(12));
				return true;
			}
			throw GException2.Method12886(this, "Unexpected state when reading BSON reference: " + this._recoveredType03101165.ToString());
		}
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00044D84 File Offset: 0x00042F84
	private bool Method1701()
	{
		switch (base.GetReaderState())
		{
		case GClass86.GEnum22.Start:
			goto IL_6D;
		case GClass86.GEnum22.Complete:
		case GClass86.GEnum22.Closed:
			return false;
		case GClass86.GEnum22.Property:
			this.Method1705(this._recoveredType12351164);
			return true;
		case GClass86.GEnum22.ObjectStart:
		case GClass86.GEnum22.ArrayStart:
		case GClass86.GEnum22.PostValue:
		{
			GClass87.GClass81 recoveredType = this._recoveredType03111166;
			if (recoveredType == null)
			{
				if (!base.GetSupportMultipleContent())
				{
					return false;
				}
				goto IL_6D;
			}
			else
			{
				int num = recoveredType.number - 1;
				if (recoveredType.number2 < num)
				{
					if (recoveredType._recoveredType12351153 == GEnum39.Array)
					{
						this.Method1696();
						this.Method1705(this._recoveredType12351164);
						return true;
					}
					base.SetToken(GEnum108.PropertyName, this.Method1696());
					return true;
				}
				else
				{
					if (recoveredType.number2 != num)
					{
						throw GException2.Method12886(this, "Read past end of current container context.");
					}
					if (this.Method1704() != 0)
					{
						throw GException2.Method12886(this, "Unexpected end of object byte value.");
					}
					this.Method1702();
					if (this._recoveredType03111166 != null)
					{
						this.SetNumber1155_1717(recoveredType.number);
					}
					GEnum108 token = (recoveredType._recoveredType12351153 == GEnum39.Object) ? GEnum108.EndObject : GEnum108.EndArray;
					base.SetToken(token);
					return true;
				}
			}
			break;
		}
		case GClass86.GEnum22.ConstructorStart:
		case GClass86.GEnum22.Constructor:
		case GClass86.GEnum22.Error:
		case GClass86.GEnum22.Finished:
			return false;
		}
		throw new ArgumentOutOfRangeException();
		IL_6D:
		GEnum108 token2 = (!this.flag2) ? GEnum108.StartObject : GEnum108.StartArray;
		GEnum39 genum = (!this.flag2) ? GEnum39.Object : GEnum39.Array;
		base.SetToken(token2);
		GClass87.GClass81 gclass = new GClass87.GClass81(genum);
		this.Method1703(gclass);
		gclass.number = this.Method1714();
		return true;
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00044EDC File Offset: 0x000430DC
	private void Method1702()
	{
		this.list.RemoveAt(this.list.Count - 1);
		if (this.list.Count == 0)
		{
			this._recoveredType03111166 = null;
			return;
		}
		this._recoveredType03111166 = this.list[this.list.Count - 1];
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x00008A9E File Offset: 0x00006C9E
	private void Method1703(GClass87.GClass81 gclass81_0)
	{
		this.list.Add(gclass81_0);
		this._recoveredType03111166 = gclass81_0;
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x00008AB3 File Offset: 0x00006CB3
	private byte Method1704()
	{
		this.SetNumber1155_1717(1);
		return this.binaryReader2.ReadByte();
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x00044F34 File Offset: 0x00043134
	private void Method1705(GEnum39 genum39_0)
	{
		switch (genum39_0)
		{
		case GEnum39.Number:
		{
			double num = this.Method1713();
			if (this.floatParseHandling2 == (GEnum19)1)
			{
				base.SetToken(GEnum108.Float, Convert.ToDecimal(num, CultureInfo.InvariantCulture));
				return;
			}
			base.SetToken(GEnum108.Float, num);
			return;
		}
		case GEnum39.String:
		case GEnum39.Symbol:
			base.SetToken(GEnum108.String, this.Method1708());
			return;
		case GEnum39.Object:
		{
			base.SetToken(GEnum108.StartObject);
			GClass87.GClass81 gclass = new GClass87.GClass81(GEnum39.Object);
			this.Method1703(gclass);
			gclass.number = this.Method1714();
			return;
		}
		case GEnum39.Array:
		{
			base.SetToken(GEnum108.StartArray);
			GClass87.GClass81 gclass2 = new GClass87.GClass81(GEnum39.Array);
			this.Method1703(gclass2);
			gclass2.number = this.Method1714();
			return;
		}
		case GEnum39.Binary:
		{
			GEnum34 genum;
			byte[] array = this.Method1706(out genum);
			object object_ = (genum != (GEnum34)4) ? array : new Guid(array);
			base.SetToken(GEnum108.Bytes, object_);
			return;
		}
		case GEnum39.Undefined:
			base.SetToken(GEnum108.Undefined);
			return;
		case GEnum39.Oid:
		{
			byte[] object_2 = this.Method1718(12);
			base.SetToken(GEnum108.Bytes, object_2);
			return;
		}
		case GEnum39.Boolean:
		{
			bool flag = Convert.ToBoolean(this.Method1704());
			base.SetToken(GEnum108.Boolean, flag);
			return;
		}
		case GEnum39.Date:
		{
			DateTime dateTime = GClass125.Method2117(this.Method1715());
			DateTimeKind dateTimeKind1169_ = this.GetDateTimeKind1169_1694();
			DateTime dateTime2;
			if (dateTimeKind1169_ != DateTimeKind.Unspecified)
			{
				if (dateTimeKind1169_ != DateTimeKind.Local)
				{
					dateTime2 = dateTime;
				}
				else
				{
					dateTime2 = dateTime.ToLocalTime();
				}
			}
			else
			{
				dateTime2 = DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);
			}
			base.SetToken(GEnum108.Date, dateTime2);
			return;
		}
		case GEnum39.Null:
			base.SetToken(GEnum108.Null);
			return;
		case GEnum39.Regex:
		{
			string str = this.Method1707();
			string str2 = this.Method1707();
			string object_3 = "/" + str + "/" + str2;
			base.SetToken(GEnum108.String, object_3);
			return;
		}
		case GEnum39.Reference:
			base.SetToken(GEnum108.StartObject);
			this._recoveredType03101165 = GClass87.GEnum13.ReferenceStart;
			return;
		case GEnum39.Code:
			base.SetToken(GEnum108.String, this.Method1708());
			return;
		case GEnum39.CodeWScope:
			base.SetToken(GEnum108.StartObject);
			this._recoveredType03101165 = GClass87.GEnum13.CodeWScopeStart;
			return;
		case GEnum39.Integer:
			base.SetToken(GEnum108.Integer, (long)this.Method1714());
			return;
		case GEnum39.TimeStamp:
		case GEnum39.Long:
			base.SetToken(GEnum108.Integer, this.Method1715());
			return;
		default:
			throw new ArgumentOutOfRangeException("type", "Unexpected BsonType value: " + genum39_0.ToString());
		}
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0004517C File Offset: 0x0004337C
	private byte[] Method1706(out GEnum34 genum34_0)
	{
		int int_ = this.Method1714();
		genum34_0 = (GEnum34)this.Method1704();
		if (genum34_0 == (GEnum34)2 && !this.flag3)
		{
			int_ = this.Method1714();
		}
		return this.Method1718(int_);
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x000451B4 File Offset: 0x000433B4
	private string Method1707()
	{
		this.Method1712();
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		int num4;
		for (;;)
		{
			int num3 = num2;
			byte b;
			while (num3 < 128 && (b = this.binaryReader2.ReadByte()) > 0)
			{
				this.byteArray6[num3++] = b;
			}
			num4 = num3 - num2;
			num += num4;
			if (num3 < 128 && stringBuilder == null)
			{
				break;
			}
			int num5 = this.Method1710(num3 - 1);
			int chars = Encoding.UTF8.GetChars(this.byteArray6, 0, num5 + 1, this.charArray, 0);
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(256);
			}
			stringBuilder.Append(this.charArray, 0, chars);
			if (num5 < num4 - 1)
			{
				num2 = num4 - num5 - 1;
				Array.Copy(this.byteArray6, num5 + 1, this.byteArray6, 0, num2);
			}
			else
			{
				if (num3 < 128)
				{
					goto IL_105;
				}
				num2 = 0;
			}
		}
		int chars2 = Encoding.UTF8.GetChars(this.byteArray6, 0, num4, this.charArray, 0);
		this.SetNumber1155_1717(num + 1);
		return new string(this.charArray, 0, chars2);
		IL_105:
		this.SetNumber1155_1717(num + 1);
		return stringBuilder.ToString();
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x000452D8 File Offset: 0x000434D8
	private string Method1708()
	{
		int num = this.Method1714();
		this.SetNumber1155_1717(num);
		string result = this.Method1709(num - 1);
		this.binaryReader2.ReadByte();
		return result;
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x00045308 File Offset: 0x00043508
	private string Method1709(int int_0)
	{
		if (int_0 == 0)
		{
			return string.Empty;
		}
		this.Method1712();
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		int num3;
		for (;;)
		{
			int count = (int_0 - num > 128 - num2) ? (128 - num2) : (int_0 - num);
			num3 = this.binaryReader2.Read(this.byteArray6, num2, count);
			if (num3 == 0)
			{
				goto IL_E1;
			}
			num += num3;
			num3 += num2;
			if (num3 == int_0)
			{
				break;
			}
			int num4 = this.Method1710(num3 - 1);
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(int_0);
			}
			int chars = Encoding.UTF8.GetChars(this.byteArray6, 0, num4 + 1, this.charArray, 0);
			stringBuilder.Append(this.charArray, 0, chars);
			if (num4 < num3 - 1)
			{
				num2 = num3 - num4 - 1;
				Array.Copy(this.byteArray6, num4 + 1, this.byteArray6, 0, num2);
			}
			else
			{
				num2 = 0;
			}
			if (num >= int_0)
			{
				goto Block_6;
			}
		}
		int chars2 = Encoding.UTF8.GetChars(this.byteArray6, 0, num3, this.charArray, 0);
		return new string(this.charArray, 0, chars2);
		Block_6:
		return stringBuilder.ToString();
		IL_E1:
		throw new EndOfStreamException("Unable to read beyond the end of the stream.");
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x00045434 File Offset: 0x00043634
	private int Method1710(int int_0)
	{
		int i = int_0;
		int num = 0;
		while (i >= 0)
		{
			num = this.Method1711(this.byteArray6[i]);
			if (num == 0)
			{
				i--;
			}
			else
			{
				if (num != 1)
				{
					i--;
				}
				IL_2A:
				if (num == int_0 - i)
				{
					return int_0;
				}
				return i;
			}
		}
		goto IL_2A;
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x00045474 File Offset: 0x00043674
	private int Method1711(byte byte_0)
	{
		if (byte_0 <= GClass87.byteArray2[1])
		{
			return 1;
		}
		if (byte_0 >= GClass87.byteArray3[0] && byte_0 <= GClass87.byteArray3[1])
		{
			return 2;
		}
		if (byte_0 >= GClass87.byteArray4[0] && byte_0 <= GClass87.byteArray4[1])
		{
			return 3;
		}
		if (byte_0 >= GClass87.byteArray5[0] && byte_0 <= GClass87.byteArray5[1])
		{
			return 4;
		}
		return 0;
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x000454D0 File Offset: 0x000436D0
	private void Method1712()
	{
		if (this.byteArray6 == null)
		{
			this.byteArray6 = new byte[128];
		}
		if (this.charArray == null)
		{
			int maxCharCount = Encoding.UTF8.GetMaxCharCount(128);
			this.charArray = new char[maxCharCount];
		}
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x00008AC7 File Offset: 0x00006CC7
	private double Method1713()
	{
		this.SetNumber1155_1717(8);
		return this.binaryReader2.ReadDouble();
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x00008ADB File Offset: 0x00006CDB
	private int Method1714()
	{
		this.SetNumber1155_1717(4);
		return this.binaryReader2.ReadInt32();
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x00008AEF File Offset: 0x00006CEF
	private long Method1715()
	{
		this.SetNumber1155_1717(8);
		return this.binaryReader2.ReadInt64();
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00008B03 File Offset: 0x00006D03
	private GEnum39 Method1705()
	{
		this.SetNumber1155_1717(1);
		return (GEnum39)this.binaryReader2.ReadSByte();
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x00008B17 File Offset: 0x00006D17
	private void SetNumber1155_1717(int int_0)
	{
		this._recoveredType03111166.number2 += int_0;
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00008B2C File Offset: 0x00006D2C
	private byte[] Method1718(int int_0)
	{
		this.SetNumber1155_1717(int_0);
		return this.binaryReader2.ReadBytes(int_0);
	}

	// Token: 0x040003E3 RID: 995
	private static readonly byte[] byteArray2 = new byte[]
	{
		0,
		127
	};

	// Token: 0x040003E4 RID: 996
	private static readonly byte[] byteArray3 = new byte[]
	{
		194,
		223
	};

	// Token: 0x040003E5 RID: 997
	private static readonly byte[] byteArray4 = new byte[]
	{
		224,
		239
	};

	// Token: 0x040003E6 RID: 998
	private static readonly byte[] byteArray5 = new byte[]
	{
		240,
		244
	};

	// Token: 0x040003E7 RID: 999
	private readonly BinaryReader binaryReader2;

	// Token: 0x040003E8 RID: 1000
	private readonly List<GClass87.GClass81> list;

	// Token: 0x040003E9 RID: 1001
	private byte[] byteArray6;

	// Token: 0x040003EA RID: 1002
	private char[] charArray;

	// Token: 0x040003EB RID: 1003
	private GEnum39 _recoveredType12351164;

	// Token: 0x040003EC RID: 1004
	private GClass87.GEnum13 _recoveredType03101165;

	// Token: 0x040003ED RID: 1005
	private GClass87.GClass81 _recoveredType03111166;

	// Token: 0x040003EE RID: 1006
	private bool flag2;

	// Token: 0x040003EF RID: 1007
	private bool flag3;

	// Token: 0x040003F0 RID: 1008
	private DateTimeKind dateTimeKind2;

	// Token: 0x020000BE RID: 190
	public enum GEnum13
	{
		// Token: 0x040003F2 RID: 1010
		Normal,
		// Token: 0x040003F3 RID: 1011
		ReferenceStart,
		// Token: 0x040003F4 RID: 1012
		ReferenceRef,
		// Token: 0x040003F5 RID: 1013
		ReferenceId,
		// Token: 0x040003F6 RID: 1014
		CodeWScopeStart,
		// Token: 0x040003F7 RID: 1015
		CodeWScopeCode,
		// Token: 0x040003F8 RID: 1016
		CodeWScopeScope,
		// Token: 0x040003F9 RID: 1017
		CodeWScopeScopeObject,
		// Token: 0x040003FA RID: 1018
		CodeWScopeScopeEnd
	}

	// Token: 0x020000BF RID: 191
	public sealed class GClass81
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00008B41 File Offset: 0x00006D41
		public GClass81(GEnum39 genum39_0)
		{
			this._recoveredType12351153 = genum39_0;
		}

		// Token: 0x040003FB RID: 1019
		public readonly GEnum39 _recoveredType12351153;

		// Token: 0x040003FC RID: 1020
		public int number;

		// Token: 0x040003FD RID: 1021
		public int number2;
	}
}
