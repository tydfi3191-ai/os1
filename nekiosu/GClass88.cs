using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x020000E4 RID: 228
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
public sealed class GClass88 : GClass86, GInterface5
{
	// Token: 0x1700004F RID: 79
	// (get) Token: 0x06000625 RID: 1573 RVA: 0x000099CB File Offset: 0x00007BCB
	// (set) Token: 0x06000626 RID: 1574 RVA: 0x000099D3 File Offset: 0x00007BD3
	[GAttribute17(2)]
	public GClass129 RecoveredType04919177
	{
		[GAttribute18(2)]
		get
		{
			return this._recoveredType04919176;
		}
		[GAttribute18(2)]
		set
		{
			this._recoveredType04919176 = value;
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x06000627 RID: 1575 RVA: 0x000099DC File Offset: 0x00007BDC
	// (set) Token: 0x06000628 RID: 1576 RVA: 0x000099E4 File Offset: 0x00007BE4
	[GAttribute17(2)]
	public GInterface18<char> RecoveredType18549178
	{
		[GAttribute18(2)]
		get
		{
			return this._recoveredType18549175;
		}
		[GAttribute18(2)]
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._recoveredType18549175 = value;
		}
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x000099FB File Offset: 0x00007BFB
	public GClass88(TextReader textReader_0)
	{
		if (textReader_0 == null)
		{
			throw new ArgumentNullException("#=zsocv_UA=");
		}
		this.textReader2 = textReader_0;
		this.number7 = 1;
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x00009A1F File Offset: 0x00007C1F
	private void Method11512()
	{
		if (this._recoveredType07129173.Method4043())
		{
			this._recoveredType07129173 = new GStruct30(this._recoveredType18549175, 1024);
		}
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x00009A44 File Offset: 0x00007C44
	private void Method11513(bool bool_0)
	{
		if (bool_0 && this.charArray3[this.number5] == '\n')
		{
			this.number5++;
		}
		this.Method11514(this.number5);
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x00009A74 File Offset: 0x00007C74
	private void Method11514(int int_0)
	{
		this.number7++;
		this.number6 = int_0;
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x00009A8B File Offset: 0x00007C8B
	private void Method11515(char char_0, GEnum52 genum52_0)
	{
		this.number5++;
		this.Method11518();
		this.Method11543(char_0);
		this.Method11516(char_0, genum52_0);
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x000498A4 File Offset: 0x00047AA4
	private void Method11516(char char_0, GEnum52 genum52_0)
	{
		base.Method2834(true);
		switch (genum52_0)
		{
		case (GEnum52)1:
		case (GEnum52)5:
		case (GEnum52)9:
			return;
		case (GEnum52)3:
		{
			Guid guid;
			byte[] object_ = (this._recoveredType21659174.GetNumber9360_11933() == 0) ? GClass131.GetItemArray2540_3182<byte>() : ((this._recoveredType21659174.GetNumber9360_11933() != 36 || !GClass111.Method1508(this._recoveredType21659174.ToString(), out guid)) ? Convert.FromBase64CharArray(this._recoveredType21659174.GetCharArray9358_11931(), this._recoveredType21659174.GetNumber9359_11932(), this._recoveredType21659174.GetNumber9360_11933()) : guid.ToByteArray());
			base.SetToken(GEnum108.Bytes, object_, false);
			return;
		}
		case (GEnum52)4:
		{
			string object_2 = this._recoveredType21659174.ToString();
			base.SetToken(GEnum108.String, object_2, false);
			this.charValue3 = char_0;
			return;
		}
		}
		if (this.dateParseHandling2 != (GEnum15)0)
		{
			int num;
			if (genum52_0 != (GEnum52)6)
			{
				if (genum52_0 != (GEnum52)7)
				{
					num = (int)this.dateParseHandling2;
				}
				else
				{
					num = 2;
				}
			}
			else
			{
				num = 1;
			}
			DateTimeOffset dateTimeOffset;
			if (num == 1)
			{
				DateTime dateTime;
				if (GClass125.Method2121(this._recoveredType21659174, base.GetDateTimeZoneHandling(), base.GetDateFormatString(), base.Culture, out dateTime))
				{
					base.SetToken(GEnum108.Date, dateTime, false);
					return;
				}
			}
			else if (GClass125.Method2123(this._recoveredType21659174, base.GetDateFormatString(), base.Culture, out dateTimeOffset))
			{
				base.SetToken(GEnum108.Date, dateTimeOffset, false);
				return;
			}
		}
		base.SetToken(GEnum108.String, this._recoveredType21659174.ToString(), false);
		this.charValue3 = char_0;
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x00009AB0 File Offset: 0x00007CB0
	private static void Method11517(char[] char_0, int int_0, char[] char_1, int int_1, int int_2)
	{
		Buffer.BlockCopy(char_0, int_0 * 2, char_1, int_1 * 2, int_2 * 2);
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x00049A2C File Offset: 0x00047C2C
	private void Method11518()
	{
		int num = this.charArray3.Length;
		if ((double)(num - this.number5) <= (double)num * 0.1 || num >= 1073741823)
		{
			int num2 = this.number4 - this.number5;
			if (num2 > 0)
			{
				GClass88.Method11517(this.charArray3, this.number5, this.charArray3, 0, num2);
			}
			this.number6 -= this.number5;
			this.number5 = 0;
			this.number4 = num2;
			this.charArray3[this.number4] = '\0';
		}
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x00009AC3 File Offset: 0x00007CC3
	private int Method11519(bool bool_0)
	{
		return this.Method11519(bool_0, 0);
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x00049ABC File Offset: 0x00047CBC
	private void Method11520(bool bool_0, int int_0)
	{
		if (this.number4 + int_0 < this.charArray3.Length - 1)
		{
			return;
		}
		if (bool_0)
		{
			int num = this.charArray3.Length * 2;
			int int_ = Math.Max((num < 0) ? int.MaxValue : num, this.number4 + int_0 + 1);
			char[] char_ = GClass202.Method9987(this._recoveredType18549175, int_);
			GClass88.Method11517(this.charArray3, 0, char_, 0, this.charArray3.Length);
			GClass202.Method9988(this._recoveredType18549175, this.charArray3);
			this.charArray3 = char_;
			return;
		}
		int num2 = this.number4 - this.number5;
		if (num2 + int_0 + 1 >= this.charArray3.Length)
		{
			char[] char_2 = GClass202.Method9987(this._recoveredType18549175, num2 + int_0 + 1);
			if (num2 > 0)
			{
				GClass88.Method11517(this.charArray3, this.number5, char_2, 0, num2);
			}
			GClass202.Method9988(this._recoveredType18549175, this.charArray3);
			this.charArray3 = char_2;
		}
		else if (num2 > 0)
		{
			GClass88.Method11517(this.charArray3, this.number5, this.charArray3, 0, num2);
		}
		this.number6 -= this.number5;
		this.number5 = 0;
		this.number4 = num2;
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x00049BE8 File Offset: 0x00047DE8
	private int Method11519(bool bool_0, int int_0)
	{
		if (this.flag3)
		{
			return 0;
		}
		this.Method11520(bool_0, int_0);
		int count = this.charArray3.Length - this.number4 - 1;
		int num = this.textReader2.Read(this.charArray3, this.number4, count);
		this.number4 += num;
		if (num == 0)
		{
			this.flag3 = true;
		}
		this.charArray3[this.number4] = '\0';
		return num;
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x00009ACD File Offset: 0x00007CCD
	private bool Method11522(int int_0, bool bool_0)
	{
		return this.number5 + int_0 < this.number4 || this.Method11523(int_0, bool_0);
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x00049C5C File Offset: 0x00047E5C
	private bool Method11523(int int_0, bool bool_0)
	{
		if (this.flag3)
		{
			return false;
		}
		int num = this.number5 + int_0 - this.number4 + 1;
		int num2 = 0;
		do
		{
			int num3 = this.Method11519(bool_0, num - num2);
			if (num3 == 0)
			{
				break;
			}
			num2 += num3;
		}
		while (num2 < num);
		return num2 >= num;
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x00049CA8 File Offset: 0x00047EA8
	public override bool Read()
	{
		this.Method11542();
		for (;;)
		{
			switch (this.readerState)
			{
			case GClass86.GEnum22.Start:
			case GClass86.GEnum22.Property:
			case GClass86.GEnum22.ArrayStart:
			case GClass86.GEnum22.Array:
			case GClass86.GEnum22.ConstructorStart:
			case GClass86.GEnum22.Constructor:
				goto IL_5D;
			case GClass86.GEnum22.ObjectStart:
			case GClass86.GEnum22.Object:
				goto IL_54;
			case GClass86.GEnum22.PostValue:
				if (!this.Method11551(false))
				{
					continue;
				}
				return true;
			case GClass86.GEnum22.Finished:
				goto IL_85;
			}
			break;
		}
		goto IL_64;
		IL_54:
		return this.Method11552();
		IL_5D:
		return this.Method11557();
		IL_64:
		throw GException2.Method12886(this, "Unexpected state: {0}.".Method6825(CultureInfo.InvariantCulture, base.GetReaderState()));
		IL_85:
		if (!this.Method11522(0, false))
		{
			base.SetToken(GEnum108.None);
			return false;
		}
		this.Method11560();
		if (this.flag3)
		{
			base.SetToken(GEnum108.None);
			return false;
		}
		if (this.charArray3[this.number5] == '/')
		{
			this.Method11566(true);
			return true;
		}
		throw GException2.Method12886(this, "Additional text encountered after finished reading JSON content: {0}.".Method6825(CultureInfo.InvariantCulture, this.charArray3[this.number5]));
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x00009AE9 File Offset: 0x00007CE9
	public override int? ReadAsInt32()
	{
		return (int?)this.Method11534((GEnum52)1);
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00009AF7 File Offset: 0x00007CF7
	public override DateTime? ReadAsDateTime()
	{
		return (DateTime?)this.Method11529((GEnum52)6);
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x00009B05 File Offset: 0x00007D05
	[GAttribute18(2)]
	public override string ReadAsString()
	{
		return (string)this.Method11529((GEnum52)4);
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x00049DA8 File Offset: 0x00047FA8
	[GAttribute18(2)]
	public override byte[] ReadAsBytes()
	{
		this.Method11542();
		bool flag = false;
		switch (this.readerState)
		{
		case GClass86.GEnum22.Start:
		case GClass86.GEnum22.Property:
		case GClass86.GEnum22.ArrayStart:
		case GClass86.GEnum22.Array:
		case GClass86.GEnum22.ConstructorStart:
		case GClass86.GEnum22.Constructor:
			break;
		case GClass86.GEnum22.Complete:
		case GClass86.GEnum22.ObjectStart:
		case GClass86.GEnum22.Object:
		case GClass86.GEnum22.Closed:
		case GClass86.GEnum22.Error:
			goto IL_222;
		case GClass86.GEnum22.PostValue:
			if (this.Method11551(true))
			{
				return null;
			}
			break;
		case GClass86.GEnum22.Finished:
			this.Method11540();
			return null;
		default:
			goto IL_222;
		}
		char c;
		do
		{
			c = this.charArray3[this.number5];
			if (c <= '\'')
			{
				if (c <= '\r')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
							this.Method11558();
							continue;
						case '\v':
						case '\f':
							goto IL_A1;
						case '\r':
							this.Method11559(false);
							continue;
						default:
							goto IL_A1;
						}
					}
					else
					{
						if (this.Method11541())
						{
							goto Block_13;
						}
						continue;
					}
				}
				else if (c != ' ')
				{
					if (c != '"' && c != '\'')
					{
						goto IL_A1;
					}
					goto IL_165;
				}
				this.number5++;
				continue;
			}
			if (c <= '[')
			{
				if (c == ',')
				{
					this.Method11533();
					continue;
				}
				if (c == '/')
				{
					this.Method11566(false);
					continue;
				}
				if (c == '[')
				{
					goto IL_1B9;
				}
			}
			else
			{
				if (c == ']')
				{
					goto IL_1E5;
				}
				if (c == 'n')
				{
					goto IL_1DD;
				}
				if (c == '{')
				{
					this.number5++;
					base.SetToken(GEnum108.StartObject);
					base.Method2829();
					flag = true;
					continue;
				}
			}
			IL_A1:
			this.number5++;
		}
		while (char.IsWhiteSpace(c));
		throw this.Method11531(c);
		Block_13:
		base.SetToken(GEnum108.None, null, false);
		return null;
		IL_165:
		this.Method11515(c, (GEnum52)3);
		byte[] array = (byte[])this.GetValue();
		if (flag)
		{
			base.Method2827();
			if (this.GetTokenType() != GEnum108.EndObject)
			{
				throw GException2.Method12886(this, "Error reading bytes. Unexpected token: {0}.".Method6825(CultureInfo.InvariantCulture, this.GetTokenType()));
			}
			base.SetToken(GEnum108.Bytes, array, false);
		}
		return array;
		IL_1B9:
		this.number5++;
		base.SetToken(GEnum108.StartArray);
		return base.Method2815();
		IL_1DD:
		this.Method11539();
		return null;
		IL_1E5:
		this.number5++;
		if (this.readerState != GClass86.GEnum22.Array && this.readerState != GClass86.GEnum22.ArrayStart)
		{
			if (this.readerState != GClass86.GEnum22.PostValue)
			{
				throw this.Method11531(c);
			}
		}
		base.SetToken(GEnum108.EndArray);
		return null;
		IL_222:
		throw GException2.Method12886(this, "Unexpected state: {0}.".Method6825(CultureInfo.InvariantCulture, base.GetReaderState()));
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x0004A000 File Offset: 0x00048200
	[GAttribute18(2)]
	private object Method11529(GEnum52 genum52_0)
	{
		this.Method11542();
		switch (this.readerState)
		{
		case GClass86.GEnum22.Start:
		case GClass86.GEnum22.Property:
		case GClass86.GEnum22.ArrayStart:
		case GClass86.GEnum22.Array:
		case GClass86.GEnum22.ConstructorStart:
		case GClass86.GEnum22.Constructor:
			break;
		case GClass86.GEnum22.Complete:
		case GClass86.GEnum22.ObjectStart:
		case GClass86.GEnum22.Object:
		case GClass86.GEnum22.Closed:
		case GClass86.GEnum22.Error:
			goto IL_2D1;
		case GClass86.GEnum22.PostValue:
			if (this.Method11551(true))
			{
				return null;
			}
			break;
		case GClass86.GEnum22.Finished:
			this.Method11540();
			return null;
		default:
			goto IL_2D1;
		}
		char c;
		do
		{
			c = this.charArray3[this.number5];
			if (c <= 'I')
			{
				if (c <= '\r')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
							this.Method11558();
							continue;
						case '\v':
						case '\f':
							goto IL_89;
						case '\r':
							this.Method11559(false);
							continue;
						default:
							goto IL_89;
						}
					}
					else
					{
						if (this.Method11541())
						{
							goto Block_12;
						}
						continue;
					}
				}
				else
				{
					switch (c)
					{
					case ' ':
						break;
					case '!':
					case '#':
					case '$':
					case '%':
					case '&':
					case '(':
					case ')':
					case '*':
					case '+':
						goto IL_89;
					case '"':
					case '\'':
						goto IL_1BD;
					case ',':
						this.Method11533();
						continue;
					case '-':
						goto IL_1CD;
					case '.':
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
						goto IL_200;
					case '/':
						this.Method11566(false);
						continue;
					default:
						if (c != 'I')
						{
							goto IL_89;
						}
						goto IL_1B5;
					}
				}
				this.number5++;
				continue;
			}
			if (c <= ']')
			{
				if (c == 'N')
				{
					goto IL_265;
				}
				if (c == ']')
				{
					goto IL_228;
				}
			}
			else
			{
				if (c == 'f')
				{
					goto IL_27D;
				}
				if (c == 'n')
				{
					goto IL_275;
				}
				if (c == 't')
				{
					goto IL_27D;
				}
			}
			IL_89:
			this.number5++;
		}
		while (char.IsWhiteSpace(c));
		throw this.Method11531(c);
		Block_12:
		base.SetToken(GEnum108.None, null, false);
		return null;
		IL_1B5:
		return this.Method11578(genum52_0);
		IL_1BD:
		this.Method11515(c, genum52_0);
		return this.Method11530(genum52_0);
		IL_1CD:
		if (this.Method11522(1, true) && this.charArray3[this.number5 + 1] == 'I')
		{
			return this.Method11576(genum52_0);
		}
		this.Method11562(genum52_0);
		return this.GetValue();
		IL_200:
		if (genum52_0 != (GEnum52)4)
		{
			this.number5++;
			throw this.Method11531(c);
		}
		this.Method11562((GEnum52)4);
		return this.GetValue();
		IL_228:
		this.number5++;
		if (this.readerState != GClass86.GEnum22.Array && this.readerState != GClass86.GEnum22.ArrayStart)
		{
			if (this.readerState != GClass86.GEnum22.PostValue)
			{
				throw this.Method11531(c);
			}
		}
		base.SetToken(GEnum108.EndArray);
		return null;
		IL_265:
		return this.Method11580(genum52_0);
		IL_275:
		this.Method11539();
		return null;
		IL_27D:
		if (genum52_0 != (GEnum52)4)
		{
			this.number5++;
			throw this.Method11531(c);
		}
		string text = (c == 't') ? GClass67.trueText : GClass67.falseText;
		if (!this.Method11570(text))
		{
			throw this.Method11531(this.charArray3[this.number5]);
		}
		base.SetToken(GEnum108.String, text);
		return text;
		IL_2D1:
		throw GException2.Method12886(this, "Unexpected state: {0}.".Method6825(CultureInfo.InvariantCulture, base.GetReaderState()));
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x0004A308 File Offset: 0x00048508
	[GAttribute18(2)]
	private object Method11530(GEnum52 genum52_0)
	{
		switch (genum52_0)
		{
		case (GEnum52)3:
		case (GEnum52)4:
			return this.GetValue();
		case (GEnum52)6:
		{
			object value = this.GetValue();
			if (value is DateTime)
			{
				DateTime dateTime = (DateTime)value;
				return dateTime;
			}
			return base.Method2824((string)this.GetValue());
		}
		case (GEnum52)7:
		{
			object value = this.GetValue();
			if (value is DateTimeOffset)
			{
				DateTimeOffset dateTimeOffset = (DateTimeOffset)value;
				return dateTimeOffset;
			}
			return base.Method2826((string)this.GetValue());
		}
		}
		throw new ArgumentOutOfRangeException("readType");
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x00009B13 File Offset: 0x00007D13
	private GException2 Method11531(char char_0)
	{
		return GException2.Method12886(this, "Unexpected character encountered while parsing value: {0}.".Method6825(CultureInfo.InvariantCulture, char_0));
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x0004A3AC File Offset: 0x000485AC
	public override bool? ReadAsBoolean()
	{
		this.Method11542();
		switch (this.readerState)
		{
		case GClass86.GEnum22.Start:
		case GClass86.GEnum22.Property:
		case GClass86.GEnum22.ArrayStart:
		case GClass86.GEnum22.Array:
		case GClass86.GEnum22.ConstructorStart:
		case GClass86.GEnum22.Constructor:
			break;
		case GClass86.GEnum22.Complete:
		case GClass86.GEnum22.ObjectStart:
		case GClass86.GEnum22.Object:
		case GClass86.GEnum22.Closed:
		case GClass86.GEnum22.Error:
			goto IL_2CF;
		case GClass86.GEnum22.PostValue:
			if (this.Method11551(true))
			{
				return null;
			}
			break;
		case GClass86.GEnum22.Finished:
			this.Method11540();
			return null;
		default:
			goto IL_2CF;
		}
		char c;
		do
		{
			c = this.charArray3[this.number5];
			if (c <= '9')
			{
				if (c != '\0')
				{
					switch (c)
					{
					case '\t':
						break;
					case '\n':
						this.Method11558();
						continue;
					case '\v':
					case '\f':
						goto IL_89;
					case '\r':
						this.Method11559(false);
						continue;
					default:
						switch (c)
						{
						case ' ':
							break;
						case '!':
						case '#':
						case '$':
						case '%':
						case '&':
						case '(':
						case ')':
						case '*':
						case '+':
							goto IL_89;
						case '"':
						case '\'':
							goto IL_198;
						case ',':
							this.Method11533();
							continue;
						case '-':
						case '.':
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
							goto IL_1B8;
						case '/':
							this.Method11566(false);
							continue;
						default:
							goto IL_89;
						}
						break;
					}
					this.number5++;
					continue;
				}
				if (!this.Method11541())
				{
					continue;
				}
				goto IL_212;
			}
			else if (c <= 'f')
			{
				if (c == ']')
				{
					goto IL_225;
				}
				if (c == 'f')
				{
					goto IL_272;
				}
			}
			else
			{
				if (c == 'n')
				{
					goto IL_2BF;
				}
				if (c == 't')
				{
					goto IL_272;
				}
			}
			IL_89:
			this.number5++;
		}
		while (char.IsWhiteSpace(c));
		throw this.Method11531(c);
		IL_198:
		this.Method11515(c, (GEnum52)0);
		return base.Method2820(this._recoveredType21659174.ToString());
		IL_1B8:
		this.Method11562((GEnum52)0);
		object value = this.GetValue();
		bool flag;
		if (value is BigInteger)
		{
			BigInteger left = (BigInteger)value;
			flag = (left != 0L);
		}
		else
		{
			flag = Convert.ToBoolean(this.GetValue(), CultureInfo.InvariantCulture);
		}
		bool flag2 = flag;
		base.SetToken(GEnum108.Boolean, flag2, false);
		return new bool?(flag2);
		IL_212:
		base.SetToken(GEnum108.None, null, false);
		return null;
		IL_225:
		this.number5++;
		if (this.readerState != GClass86.GEnum22.Array && this.readerState != GClass86.GEnum22.ArrayStart)
		{
			if (this.readerState != GClass86.GEnum22.PostValue)
			{
				throw this.Method11531(c);
			}
		}
		base.SetToken(GEnum108.EndArray);
		return null;
		IL_272:
		bool flag3;
		string string_ = (flag3 = (c == 't')) ? GClass67.trueText : GClass67.falseText;
		if (!this.Method11570(string_))
		{
			throw this.Method11531(this.charArray3[this.number5]);
		}
		base.SetToken(GEnum108.Boolean, GClass133.Method3206(flag3));
		return new bool?(flag3);
		IL_2BF:
		this.Method11539();
		return null;
		IL_2CF:
		throw GException2.Method12886(this, "Unexpected state: {0}.".Method6825(CultureInfo.InvariantCulture, base.GetReaderState()));
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x00009B30 File Offset: 0x00007D30
	private void Method11533()
	{
		this.number5++;
		if (this.readerState != GClass86.GEnum22.PostValue)
		{
			base.SetToken(GEnum108.Undefined);
			GException2 gexception = this.Method11531(',');
			this.number5--;
			throw gexception;
		}
		base.Method2837();
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x0004A6B8 File Offset: 0x000488B8
	[GAttribute18(2)]
	private object Method11534(GEnum52 genum52_0)
	{
		this.Method11542();
		switch (this.readerState)
		{
		case GClass86.GEnum22.Start:
		case GClass86.GEnum22.Property:
		case GClass86.GEnum22.ArrayStart:
		case GClass86.GEnum22.Array:
		case GClass86.GEnum22.ConstructorStart:
		case GClass86.GEnum22.Constructor:
			break;
		case GClass86.GEnum22.Complete:
		case GClass86.GEnum22.ObjectStart:
		case GClass86.GEnum22.Object:
		case GClass86.GEnum22.Closed:
		case GClass86.GEnum22.Error:
			goto IL_246;
		case GClass86.GEnum22.PostValue:
			if (this.Method11551(true))
			{
				return null;
			}
			break;
		case GClass86.GEnum22.Finished:
			this.Method11540();
			return null;
		default:
			goto IL_246;
		}
		char c;
		do
		{
			c = this.charArray3[this.number5];
			if (c <= '9')
			{
				if (c != '\0')
				{
					switch (c)
					{
					case '\t':
						break;
					case '\n':
						this.Method11558();
						continue;
					case '\v':
					case '\f':
						goto IL_81;
					case '\r':
						this.Method11559(false);
						continue;
					default:
						switch (c)
						{
						case ' ':
							break;
						case '!':
						case '#':
						case '$':
						case '%':
						case '&':
						case '(':
						case ')':
						case '*':
						case '+':
							goto IL_81;
						case '"':
						case '\'':
							goto IL_18D;
						case ',':
							this.Method11533();
							continue;
						case '-':
							goto IL_19D;
						case '.':
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
							goto IL_1D0;
						case '/':
							this.Method11566(false);
							continue;
						default:
							goto IL_81;
						}
						break;
					}
					this.number5++;
					continue;
				}
				if (!this.Method11541())
				{
					continue;
				}
				goto IL_1DE;
			}
			else if (c <= 'N')
			{
				if (c == 'I')
				{
					goto IL_1F1;
				}
				if (c == 'N')
				{
					goto IL_1E9;
				}
			}
			else
			{
				if (c == ']')
				{
					goto IL_209;
				}
				if (c == 'n')
				{
					goto IL_201;
				}
			}
			IL_81:
			this.number5++;
		}
		while (char.IsWhiteSpace(c));
		throw this.Method11531(c);
		IL_18D:
		this.Method11515(c, genum52_0);
		return this.Method11535(genum52_0);
		IL_19D:
		if (this.Method11522(1, true) && this.charArray3[this.number5 + 1] == 'I')
		{
			return this.Method11576(genum52_0);
		}
		this.Method11562(genum52_0);
		return this.GetValue();
		IL_1D0:
		this.Method11562(genum52_0);
		return this.GetValue();
		IL_1DE:
		base.SetToken(GEnum108.None, null, false);
		return null;
		IL_1E9:
		return this.Method11580(genum52_0);
		IL_1F1:
		return this.Method11578(genum52_0);
		IL_201:
		this.Method11539();
		return null;
		IL_209:
		this.number5++;
		if (this.readerState != GClass86.GEnum22.Array && this.readerState != GClass86.GEnum22.ArrayStart)
		{
			if (this.readerState != GClass86.GEnum22.PostValue)
			{
				throw this.Method11531(c);
			}
		}
		base.SetToken(GEnum108.EndArray);
		return null;
		IL_246:
		throw GException2.Method12886(this, "Unexpected state: {0}.".Method6825(CultureInfo.InvariantCulture, base.GetReaderState()));
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0004A934 File Offset: 0x00048B34
	[GAttribute18(2)]
	private object Method11535(GEnum52 genum52_0)
	{
		object result;
		if (genum52_0 != (GEnum52)1)
		{
			if (genum52_0 != (GEnum52)5)
			{
				if (genum52_0 != (GEnum52)8)
				{
					throw new ArgumentOutOfRangeException("readType");
				}
				result = base.Method2818(this._recoveredType21659174.ToString());
			}
			else
			{
				result = base.Method2822(this._recoveredType21659174.ToString());
			}
		}
		else
		{
			result = base.Method2812(this._recoveredType21659174.ToString());
		}
		return result;
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x00009B6E File Offset: 0x00007D6E
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		return (DateTimeOffset?)this.Method11529((GEnum52)7);
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x00009B7C File Offset: 0x00007D7C
	public override decimal? ReadAsDecimal()
	{
		return (decimal?)this.Method11534((GEnum52)5);
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x00009B8A File Offset: 0x00007D8A
	public override double? ReadAsDouble()
	{
		return (double?)this.Method11534((GEnum52)8);
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x0004A9B4 File Offset: 0x00048BB4
	private void Method11539()
	{
		if (!this.Method11522(1, true))
		{
			this.number5 = this.number4;
			throw base.Method2828();
		}
		if (this.charArray3[this.number5 + 1] == 'u')
		{
			this.Method11573();
			return;
		}
		this.number5 += 2;
		throw this.Method11531(this.charArray3[this.number5 - 1]);
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x0004AA20 File Offset: 0x00048C20
	private void Method11540()
	{
		if (this.Method11522(0, false))
		{
			this.Method11560();
			if (this.flag3)
			{
				return;
			}
			if (this.charArray3[this.number5] != '/')
			{
				throw GException2.Method12886(this, "Additional text encountered after finished reading JSON content: {0}.".Method6825(CultureInfo.InvariantCulture, this.charArray3[this.number5]));
			}
			this.Method11566(false);
		}
		base.SetToken(GEnum108.None);
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x00009B98 File Offset: 0x00007D98
	private bool Method11541()
	{
		if (this.number4 == this.number5)
		{
			if (this.Method11519(false) == 0)
			{
				this.flag3 = true;
				return true;
			}
		}
		else
		{
			this.number5++;
		}
		return false;
	}

	// Token: 0x06000648 RID: 1608 RVA: 0x00009BC9 File Offset: 0x00007DC9
	private void Method11542()
	{
		if (this.charArray3 == null)
		{
			this.charArray3 = GClass202.Method9987(this._recoveredType18549175, 1024);
			this.charArray3[0] = '\0';
		}
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x0004AA90 File Offset: 0x00048C90
	private void Method11543(char char_0)
	{
		int num = this.number5;
		int int_ = this.number5;
		int num2 = this.number5;
		this._recoveredType07129173.SetNumber3143_4042(0);
		char c2;
		for (;;)
		{
			char c = this.charArray3[num++];
			if (c <= '\r')
			{
				if (c != '\0')
				{
					if (c != '\n')
					{
						if (c == '\r')
						{
							this.number5 = num - 1;
							this.Method11559(true);
							num = this.number5;
						}
					}
					else
					{
						this.number5 = num - 1;
						this.Method11558();
						num = this.number5;
					}
				}
				else if (this.number4 == num - 1)
				{
					num--;
					if (this.Method11519(true) == 0)
					{
						goto IL_289;
					}
				}
			}
			else if (c != '"' && c != '\'')
			{
				if (c == '\\')
				{
					this.number5 = num;
					if (!this.Method11522(0, true))
					{
						goto IL_2AC;
					}
					int int_2 = num - 1;
					c2 = this.charArray3[num];
					num++;
					char c3;
					if (c2 <= '\\')
					{
						if (c2 <= '\'')
						{
							if (c2 != '"' && c2 != '\'')
							{
								break;
							}
						}
						else if (c2 != '/')
						{
							if (c2 != '\\')
							{
								break;
							}
							c3 = '\\';
							goto IL_1F3;
						}
						c3 = c2;
					}
					else if (c2 <= 'f')
					{
						if (c2 != 'b')
						{
							if (c2 != 'f')
							{
								break;
							}
							c3 = '\f';
						}
						else
						{
							c3 = '\b';
						}
					}
					else
					{
						if (c2 != 'n')
						{
							switch (c2)
							{
							case 'r':
								c3 = '\r';
								goto IL_1F3;
							case 't':
								c3 = '\t';
								goto IL_1F3;
							case 'u':
								this.number5 = num;
								c3 = this.Method11547();
								if (GClass164.Method6840(c3))
								{
									c3 = '�';
								}
								else if (GClass164.Method6839(c3))
								{
									bool flag;
									do
									{
										flag = false;
										if (this.Method11522(2, true) && this.charArray3[this.number5] == '\\' && this.charArray3[this.number5 + 1] == 'u')
										{
											char char_ = c3;
											this.number5 += 2;
											c3 = this.Method11547();
											if (!GClass164.Method6840(c3))
											{
												if (GClass164.Method6839(c3))
												{
													char_ = '�';
													flag = true;
												}
												else
												{
													char_ = '�';
												}
											}
											this.Method11512();
											this.Method11545(char_, num2, int_2);
											num2 = this.number5;
										}
										else
										{
											c3 = '�';
										}
									}
									while (flag);
								}
								num = this.number5;
								goto IL_1F3;
							}
							break;
						}
						c3 = '\n';
					}
					IL_1F3:
					this.Method11512();
					this.Method11545(c3, num2, int_2);
					num2 = num;
				}
			}
			else if (this.charArray3[num - 1] == char_0)
			{
				goto Block_24;
			}
		}
		goto IL_2C8;
		Block_24:
		this.Method11544(num - 1, int_, num2);
		return;
		IL_289:
		this.number5 = num;
		throw GException2.Method12886(this, "Unterminated string. Expected delimiter: {0}.".Method6825(CultureInfo.InvariantCulture, char_0));
		IL_2AC:
		throw GException2.Method12886(this, "Unterminated string. Expected delimiter: {0}.".Method6825(CultureInfo.InvariantCulture, char_0));
		IL_2C8:
		this.number5 = num;
		throw GException2.Method12886(this, "Bad JSON escape sequence: {0}.".Method6825(CultureInfo.InvariantCulture, "\\" + c2.ToString()));
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x0004ADA0 File Offset: 0x00048FA0
	private void Method11544(int int_0, int int_1, int int_2)
	{
		if (int_1 == int_2)
		{
			this._recoveredType21659174 = new GStruct33(this.charArray3, int_1, int_0 - int_1);
		}
		else
		{
			this.Method11512();
			if (int_0 > int_2)
			{
				this._recoveredType07129173.Method4044(this._recoveredType18549175, this.charArray3, int_2, int_0 - int_2);
			}
			this._recoveredType21659174 = new GStruct33(this._recoveredType07129173.GetCharArray3142_4049(), 0, this._recoveredType07129173.GetNumber3143_4041());
		}
		this.number5 = int_0 + 1;
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x00009BF2 File Offset: 0x00007DF2
	private void Method11545(char char_0, int int_0, int int_1)
	{
		if (int_1 > int_0)
		{
			this._recoveredType07129173.Method4044(this._recoveredType18549175, this.charArray3, int_0, int_1 - int_0);
		}
		this._recoveredType07129173.Method4044(this._recoveredType18549175, char_0);
	}

	// Token: 0x0600064C RID: 1612 RVA: 0x0004AE18 File Offset: 0x00049018
	private char Method11546(bool bool_0)
	{
		if (!bool_0)
		{
			throw GException2.Method12886(this, "Unexpected end while parsing Unicode escape sequence.");
		}
		int value;
		if (!GClass111.Method1509(this.charArray3, this.number5, this.number5 + 4, out value))
		{
			throw GException2.Method12886(this, "Invalid Unicode escape sequence: \\u{0}.".Method6825(CultureInfo.InvariantCulture, new string(this.charArray3, this.number5, 4)));
		}
		char result = Convert.ToChar(value);
		this.number5 += 4;
		return result;
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x00009C25 File Offset: 0x00007E25
	private char Method11547()
	{
		return this.Method11546(this.Method11522(4, true));
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x0004AE90 File Offset: 0x00049090
	private void Method11548()
	{
		int num = this.number5;
		for (;;)
		{
			char c = this.charArray3[num];
			if (c == '\0')
			{
				this.number5 = num;
				if (this.number4 != num)
				{
					return;
				}
				if (this.Method11519(true) == 0)
				{
					break;
				}
			}
			else
			{
				if (this.Method11549(c, num))
				{
					return;
				}
				num++;
			}
		}
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0004AEE0 File Offset: 0x000490E0
	private bool Method11549(char char_0, int int_0)
	{
		if (char_0 <= 'X')
		{
			switch (char_0)
			{
			case '+':
			case '-':
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
				return false;
			case ',':
			case '/':
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
				break;
			default:
				if (char_0 == 'X')
				{
					return false;
				}
				break;
			}
		}
		else
		{
			switch (char_0)
			{
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
				return false;
			default:
				if (char_0 == 'x')
				{
					return false;
				}
				break;
			}
		}
		this.number5 = int_0;
		if (!char.IsWhiteSpace(char_0) && char_0 != ',' && char_0 != '}' && char_0 != ']' && char_0 != ')')
		{
			if (char_0 != '/')
			{
				throw GException2.Method12886(this, "Unexpected character encountered while parsing number: {0}.".Method6825(CultureInfo.InvariantCulture, char_0));
			}
		}
		return true;
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x00009C35 File Offset: 0x00007E35
	private void Method11550()
	{
		this._recoveredType07129173.SetNumber3143_4042(0);
		this._recoveredType21659174 = default(GStruct33);
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0004AFE8 File Offset: 0x000491E8
	private bool Method11551(bool bool_0)
	{
		char c;
		for (;;)
		{
			c = this.charArray3[this.number5];
			if (c <= ')')
			{
				if (c <= '\r')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
							this.Method11558();
							continue;
						case '\v':
						case '\f':
							goto IL_49;
						case '\r':
							this.Method11559(false);
							continue;
						default:
							goto IL_49;
						}
					}
					else
					{
						if (this.number4 != this.number5)
						{
							this.number5++;
							continue;
						}
						if (this.Method11519(false) == 0)
						{
							goto Block_11;
						}
						continue;
					}
				}
				else if (c != ' ')
				{
					if (c != ')')
					{
						goto IL_49;
					}
					goto IL_FD;
				}
				this.number5++;
				continue;
			}
			if (c <= '/')
			{
				if (c == ',')
				{
					goto IL_117;
				}
				if (c == '/')
				{
					this.Method11566(!bool_0);
					if (!bool_0)
					{
						break;
					}
					continue;
				}
			}
			else
			{
				if (c == ']')
				{
					goto IL_179;
				}
				if (c == '}')
				{
					goto IL_161;
				}
			}
			IL_49:
			if (!char.IsWhiteSpace(c))
			{
				goto IL_12D;
			}
			this.number5++;
		}
		return true;
		Block_11:
		this.readerState = GClass86.GEnum22.Finished;
		return false;
		IL_FD:
		this.number5++;
		base.SetToken(GEnum108.EndConstructor);
		return true;
		IL_117:
		this.number5++;
		base.Method2837();
		return false;
		IL_12D:
		if (base.GetSupportMultipleContent() && this.GetDepth() == 0)
		{
			base.Method2837();
			return false;
		}
		throw GException2.Method12886(this, "After parsing a value an unexpected character was encountered: {0}.".Method6825(CultureInfo.InvariantCulture, c));
		IL_161:
		this.number5++;
		base.SetToken(GEnum108.EndObject);
		return true;
		IL_179:
		this.number5++;
		base.SetToken(GEnum108.EndArray);
		return true;
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x0004B188 File Offset: 0x00049388
	private bool Method11552()
	{
		for (;;)
		{
			char c = this.charArray3[this.number5];
			if (c > '\r')
			{
				if (c == ' ')
				{
					goto IL_43;
				}
				if (c == '/')
				{
					goto IL_D9;
				}
				if (c == '}')
				{
					goto IL_C1;
				}
			}
			else if (c != '\0')
			{
				switch (c)
				{
				case '\t':
					goto IL_43;
				case '\n':
					this.Method11558();
					continue;
				case '\r':
					this.Method11559(false);
					continue;
				}
			}
			else
			{
				if (this.number4 != this.number5)
				{
					this.number5++;
					continue;
				}
				if (this.Method11519(false) == 0)
				{
					break;
				}
				continue;
			}
			if (char.IsWhiteSpace(c))
			{
				this.number5++;
				continue;
			}
			goto IL_BA;
			IL_43:
			this.number5++;
		}
		return false;
		IL_BA:
		return this.Method11553();
		IL_C1:
		base.SetToken(GEnum108.EndObject);
		this.number5++;
		return true;
		IL_D9:
		this.Method11566(true);
		return true;
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0004B278 File Offset: 0x00049478
	private bool Method11553()
	{
		char c = this.charArray3[this.number5];
		char c2;
		if (c != '"')
		{
			if (c != '\'')
			{
				if (!this.Method11554(c))
				{
					throw GException2.Method12886(this, "Invalid property identifier character: {0}.".Method6825(CultureInfo.InvariantCulture, this.charArray3[this.number5]));
				}
				c2 = '\0';
				this.Method11518();
				this.Method11555();
				goto IL_78;
			}
		}
		this.number5++;
		c2 = c;
		this.Method11518();
		this.Method11543(c2);
		IL_78:
		string text;
		if (this.RecoveredType04919177 != null)
		{
			text = this.RecoveredType04919177.Method7974(this._recoveredType21659174.GetCharArray9358_11931(), this._recoveredType21659174.GetNumber9359_11932(), this._recoveredType21659174.GetNumber9360_11933());
			if (text == null)
			{
				text = this._recoveredType21659174.ToString();
			}
		}
		else
		{
			text = this._recoveredType21659174.ToString();
		}
		this.Method11560();
		if (this.charArray3[this.number5] != ':')
		{
			throw GException2.Method12886(this, "Invalid character after parsing property name. Expected ':' but got: {0}.".Method6825(CultureInfo.InvariantCulture, this.charArray3[this.number5]));
		}
		this.number5++;
		base.SetToken(GEnum108.PropertyName, text);
		this.charValue3 = c2;
		this.Method11550();
		return true;
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x00009C4F File Offset: 0x00007E4F
	private bool Method11554(char char_0)
	{
		return char.IsLetterOrDigit(char_0) || char_0 == '_' || char_0 == '$';
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x0004B3C0 File Offset: 0x000495C0
	private void Method11555()
	{
		int num = this.number5;
		for (;;)
		{
			char c = this.charArray3[this.number5];
			if (c == '\0')
			{
				if (this.number4 != this.number5)
				{
					goto Block_2;
				}
				if (this.Method11519(true) == 0)
				{
					goto IL_5C;
				}
			}
			else if (this.Method11556(c, num))
			{
				break;
			}
		}
		return;
		Block_2:
		this._recoveredType21659174 = new GStruct33(this.charArray3, num, this.number5 - num);
		return;
		IL_5C:
		throw GException2.Method12886(this, "Unexpected end while parsing unquoted property name.");
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x0004B438 File Offset: 0x00049638
	private bool Method11556(char char_0, int int_0)
	{
		if (this.Method11554(char_0))
		{
			this.number5++;
			return false;
		}
		if (!char.IsWhiteSpace(char_0))
		{
			if (char_0 != ':')
			{
				throw GException2.Method12886(this, "Invalid JavaScript property identifier character: {0}.".Method6825(CultureInfo.InvariantCulture, char_0));
			}
		}
		this._recoveredType21659174 = new GStruct33(this.charArray3, int_0, this.number5 - int_0);
		return true;
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x0004B4A4 File Offset: 0x000496A4
	private bool Method11557()
	{
		char c;
		for (;;)
		{
			c = this.charArray3[this.number5];
			if (c > 'N')
			{
				if (c <= 'f')
				{
					if (c == '[')
					{
						goto IL_1E5;
					}
					if (c == ']')
					{
						goto IL_1CD;
					}
					if (c == 'f')
					{
						goto IL_1C5;
					}
				}
				else if (c <= 't')
				{
					if (c == 'n')
					{
						goto IL_204;
					}
					if (c == 't')
					{
						goto IL_1FC;
					}
				}
				else
				{
					if (c == 'u')
					{
						goto IL_29D;
					}
					if (c == '{')
					{
						goto IL_286;
					}
				}
			}
			else if (c <= ' ')
			{
				if (c != '\0')
				{
					switch (c)
					{
					case '\t':
						break;
					case '\n':
						this.Method11558();
						continue;
					case '\v':
					case '\f':
						goto IL_59;
					case '\r':
						this.Method11559(false);
						continue;
					default:
						if (c != ' ')
						{
							goto IL_59;
						}
						break;
					}
					this.number5++;
					continue;
				}
				if (this.number4 != this.number5)
				{
					this.number5++;
					continue;
				}
				if (this.Method11519(false) == 0)
				{
					break;
				}
				continue;
			}
			else if (c <= '/')
			{
				if (c == '"')
				{
					goto IL_1A7;
				}
				switch (c)
				{
				case '\'':
					goto IL_1A7;
				case ')':
					goto IL_14C;
				case ',':
					goto IL_164;
				case '-':
					goto IL_16E;
				case '/':
					goto IL_19E;
				}
			}
			else
			{
				if (c == 'I')
				{
					goto IL_1BB;
				}
				if (c == 'N')
				{
					goto IL_1B1;
				}
			}
			IL_59:
			if (!char.IsWhiteSpace(c))
			{
				goto IL_261;
			}
			this.number5++;
		}
		return false;
		IL_14C:
		this.number5++;
		base.SetToken(GEnum108.EndConstructor);
		return true;
		IL_164:
		base.SetToken(GEnum108.Undefined);
		return true;
		IL_16E:
		if (this.Method11522(1, true) && this.charArray3[this.number5 + 1] == 'I')
		{
			this.Method11576((GEnum52)0);
		}
		else
		{
			this.Method11562((GEnum52)0);
		}
		return true;
		IL_19E:
		this.Method11566(true);
		return true;
		IL_1A7:
		this.Method11515(c, (GEnum52)0);
		return true;
		IL_1B1:
		this.Method11580((GEnum52)0);
		return true;
		IL_1BB:
		this.Method11578((GEnum52)0);
		return true;
		IL_1C5:
		this.Method11575();
		return true;
		IL_1CD:
		this.number5++;
		base.SetToken(GEnum108.EndArray);
		return true;
		IL_1E5:
		this.number5++;
		base.SetToken(GEnum108.StartArray);
		return true;
		IL_1FC:
		this.Method11572();
		return true;
		IL_204:
		if (this.Method11522(1, true))
		{
			char c2 = this.charArray3[this.number5 + 1];
			if (c2 != 'e')
			{
				if (c2 != 'u')
				{
					throw this.Method11531(this.charArray3[this.number5]);
				}
				this.Method11573();
			}
			else
			{
				this.Method11561();
			}
			return true;
		}
		this.number5++;
		throw base.Method2828();
		IL_261:
		if (!char.IsNumber(c) && c != '-')
		{
			if (c != '.')
			{
				throw this.Method11531(c);
			}
		}
		this.Method11562((GEnum52)0);
		return true;
		IL_286:
		this.number5++;
		base.SetToken(GEnum108.StartObject);
		return true;
		IL_29D:
		this.Method11574();
		return true;
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x00009C65 File Offset: 0x00007E65
	private void Method11558()
	{
		this.number5++;
		this.Method11514(this.number5);
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x00009C81 File Offset: 0x00007E81
	private void Method11559(bool bool_0)
	{
		this.number5++;
		this.Method11513(this.Method11522(1, bool_0));
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0004B758 File Offset: 0x00049958
	private void Method11560()
	{
		for (;;)
		{
			char c = this.charArray3[this.number5];
			if (c > '\n')
			{
				if (c == '\r')
				{
					this.Method11559(false);
					continue;
				}
				if (c != ' ')
				{
					goto IL_1D;
				}
			}
			else if (c != '\0')
			{
				if (c != '\n')
				{
					goto IL_1D;
				}
				this.Method11558();
				continue;
			}
			else
			{
				if (this.number4 != this.number5)
				{
					this.number5++;
					continue;
				}
				if (this.Method11519(false) == 0)
				{
					break;
				}
				continue;
			}
			IL_25:
			this.number5++;
			continue;
			IL_1D:
			if (char.IsWhiteSpace(c))
			{
				goto IL_25;
			}
			return;
		}
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x0004B7E0 File Offset: 0x000499E0
	private void Method11561()
	{
		if (!this.Method11570("new"))
		{
			throw GException2.Method12886(this, "Unexpected content while parsing JSON.");
		}
		this.Method11560();
		int num = this.number5;
		char c;
		for (;;)
		{
			c = this.charArray3[this.number5];
			if (c == '\0')
			{
				if (this.number4 != this.number5)
				{
					goto IL_6D;
				}
				if (this.Method11519(true) == 0)
				{
					break;
				}
			}
			else
			{
				if (!char.IsLetterOrDigit(c))
				{
					goto IL_84;
				}
				this.number5++;
			}
		}
		throw GException2.Method12886(this, "Unexpected end while parsing constructor.");
		IL_6D:
		int num2 = this.number5;
		this.number5++;
		goto IL_F4;
		IL_84:
		if (c != '\n')
		{
			if (c == '\r')
			{
				num2 = this.number5;
				this.Method11559(true);
			}
			else if (char.IsWhiteSpace(c))
			{
				num2 = this.number5;
				this.number5++;
			}
			else
			{
				if (c != '(')
				{
					throw GException2.Method12886(this, "Unexpected character while parsing constructor: {0}.".Method6825(CultureInfo.InvariantCulture, c));
				}
				num2 = this.number5;
			}
		}
		else
		{
			num2 = this.number5;
			this.Method11558();
		}
		IL_F4:
		this._recoveredType21659174 = new GStruct33(this.charArray3, num, num2 - num);
		string object_ = this._recoveredType21659174.ToString();
		this.Method11560();
		if (this.charArray3[this.number5] != '(')
		{
			throw GException2.Method12886(this, "Unexpected character while parsing constructor: {0}.".Method6825(CultureInfo.InvariantCulture, this.charArray3[this.number5]));
		}
		this.number5++;
		this.Method11550();
		base.SetToken(GEnum108.StartConstructor, object_);
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0004B970 File Offset: 0x00049B70
	private void Method11562(GEnum52 genum52_0)
	{
		this.Method11518();
		char char_ = this.charArray3[this.number5];
		int int_ = this.number5;
		this.Method11548();
		this.Method11563(genum52_0, char_, int_);
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0004B9A8 File Offset: 0x00049BA8
	private void Method11563(GEnum52 genum52_0, char char_0, int int_0)
	{
		base.Method2834(true);
		this._recoveredType21659174 = new GStruct33(this.charArray3, int_0, this.number5 - int_0);
		bool flag = char.IsDigit(char_0) && this._recoveredType21659174.GetNumber9360_11933() == 1;
		bool flag2 = char_0 == '0' && this._recoveredType21659174.GetNumber9360_11933() > 1 && this._recoveredType21659174.GetCharArray9358_11931()[this._recoveredType21659174.GetNumber9359_11932() + 1] != '.' && this._recoveredType21659174.GetCharArray9358_11931()[this._recoveredType21659174.GetNumber9359_11932() + 1] != 'e' && this._recoveredType21659174.GetCharArray9358_11931()[this._recoveredType21659174.GetNumber9359_11932() + 1] != 'E';
		object object_;
		GEnum108 genum108_;
		switch (genum52_0)
		{
		case (GEnum52)0:
		case (GEnum52)2:
		{
			if (flag)
			{
				object_ = GClass133.Method3206((long)((ulong)char_0 - 48UL));
				genum108_ = GEnum108.Integer;
				goto IL_620;
			}
			if (flag2)
			{
				string text = this._recoveredType21659174.ToString();
				try
				{
					object_ = GClass133.Method3206(text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text, 16) : Convert.ToInt64(text, 8));
				}
				catch (Exception exception_)
				{
					throw this.Method11564("Input string '{0}' is not a valid number.".Method6825(CultureInfo.InvariantCulture, text), exception_);
				}
				genum108_ = GEnum108.Integer;
				goto IL_620;
			}
			long long_;
			GEnum37 genum = GClass111.Method1506(this._recoveredType21659174.GetCharArray9358_11931(), this._recoveredType21659174.GetNumber9359_11932(), this._recoveredType21659174.GetNumber9360_11933(), out long_);
			if (genum == (GEnum37)1)
			{
				object_ = GClass133.Method3206(long_);
				genum108_ = GEnum108.Integer;
				goto IL_620;
			}
			if (genum != (GEnum37)2)
			{
				if (this.floatParseHandling2 == (GEnum19)1)
				{
					decimal decimal_;
					if (GClass111.Method1507(this._recoveredType21659174.GetCharArray9358_11931(), this._recoveredType21659174.GetNumber9359_11932(), this._recoveredType21659174.GetNumber9360_11933(), out decimal_) != (GEnum37)1)
					{
						throw this.Method11564("Input string '{0}' is not a valid decimal.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
					}
					object_ = GClass133.Method3206(decimal_);
				}
				else
				{
					double double_;
					if (!double.TryParse(this._recoveredType21659174.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double_))
					{
						throw this.Method11564("Input string '{0}' is not a valid number.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
					}
					object_ = GClass133.Method3206(double_);
				}
				genum108_ = GEnum108.Float;
				goto IL_620;
			}
			string text2 = this._recoveredType21659174.ToString();
			if (text2.Length > 380)
			{
				throw this.Method11564("JSON integer {0} is too large to parse.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
			}
			object_ = GClass88.Method11565(text2, CultureInfo.InvariantCulture);
			genum108_ = GEnum108.Integer;
			goto IL_620;
		}
		case (GEnum52)1:
			if (flag)
			{
				object_ = GClass133.Method3206((int)(char_0 - '0'));
			}
			else
			{
				if (flag2)
				{
					string text3 = this._recoveredType21659174.ToString();
					try
					{
						object_ = GClass133.Method3206(text3.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt32(text3, 16) : Convert.ToInt32(text3, 8));
						goto IL_1D8;
					}
					catch (Exception exception_2)
					{
						throw this.Method11564("Input string '{0}' is not a valid integer.".Method6825(CultureInfo.InvariantCulture, text3), exception_2);
					}
				}
				int int_;
				GEnum37 genum = GClass111.Method1505(this._recoveredType21659174.GetCharArray9358_11931(), this._recoveredType21659174.GetNumber9359_11932(), this._recoveredType21659174.GetNumber9360_11933(), out int_);
				if (genum != (GEnum37)1)
				{
					if (genum == (GEnum37)2)
					{
						throw this.Method11564("JSON integer {0} is too large or small for an Int32.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
					}
					throw this.Method11564("Input string '{0}' is not a valid integer.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
				}
				else
				{
					object_ = GClass133.Method3206(int_);
				}
			}
			IL_1D8:
			genum108_ = GEnum108.Integer;
			goto IL_620;
		case (GEnum52)4:
		{
			string text4 = this._recoveredType21659174.ToString();
			if (flag2)
			{
				try
				{
					if (text4.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
					{
						Convert.ToInt64(text4, 16);
					}
					else
					{
						Convert.ToInt64(text4, 8);
					}
					goto IL_455;
				}
				catch (Exception exception_3)
				{
					throw this.Method11564("Input string '{0}' is not a valid number.".Method6825(CultureInfo.InvariantCulture, text4), exception_3);
				}
			}
			double num;
			if (!double.TryParse(text4, NumberStyles.Float, CultureInfo.InvariantCulture, out num))
			{
				throw this.Method11564("Input string '{0}' is not a valid number.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
			}
			IL_455:
			genum108_ = GEnum108.String;
			object_ = text4;
			goto IL_620;
		}
		case (GEnum52)5:
			if (flag)
			{
				object_ = GClass133.Method3206(char_0 - 48m);
			}
			else
			{
				if (flag2)
				{
					string text5 = this._recoveredType21659174.ToString();
					try
					{
						object_ = GClass133.Method3206(Convert.ToDecimal(text5.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text5, 16) : Convert.ToInt64(text5, 8)));
						goto IL_53C;
					}
					catch (Exception exception_4)
					{
						throw this.Method11564("Input string '{0}' is not a valid decimal.".Method6825(CultureInfo.InvariantCulture, text5), exception_4);
					}
				}
				decimal decimal_2;
				if (GClass111.Method1507(this._recoveredType21659174.GetCharArray9358_11931(), this._recoveredType21659174.GetNumber9359_11932(), this._recoveredType21659174.GetNumber9360_11933(), out decimal_2) != (GEnum37)1)
				{
					throw this.Method11564("Input string '{0}' is not a valid decimal.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
				}
				object_ = GClass133.Method3206(decimal_2);
			}
			IL_53C:
			genum108_ = GEnum108.Float;
			goto IL_620;
		case (GEnum52)8:
			if (flag)
			{
				object_ = GClass133.Method3206((double)char_0 - 48.0);
			}
			else
			{
				if (flag2)
				{
					string text6 = this._recoveredType21659174.ToString();
					try
					{
						object_ = GClass133.Method3206(Convert.ToDouble(text6.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text6, 16) : Convert.ToInt64(text6, 8)));
						goto IL_61E;
					}
					catch (Exception exception_5)
					{
						throw this.Method11564("Input string '{0}' is not a valid double.".Method6825(CultureInfo.InvariantCulture, text6), exception_5);
					}
				}
				double double_2;
				if (!double.TryParse(this._recoveredType21659174.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double_2))
				{
					throw this.Method11564("Input string '{0}' is not a valid double.".Method6825(CultureInfo.InvariantCulture, this._recoveredType21659174.ToString()), null);
				}
				object_ = GClass133.Method3206(double_2);
			}
			IL_61E:
			genum108_ = GEnum108.Float;
			goto IL_620;
		}
		throw GException2.Method12886(this, "Cannot read number value as type.");
		IL_620:
		this.Method11550();
		base.SetToken(genum108_, object_, false);
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x00009C9F File Offset: 0x00007E9F
	private GException2 Method11564(string string_0, [GAttribute17(2)] Exception exception_0)
	{
		base.SetToken(GEnum108.Undefined, null, false);
		return GException2.Method12886(this, string_0, exception_0);
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x00009CB3 File Offset: 0x00007EB3
	private static object Method11565(string string_0, CultureInfo cultureInfo_0)
	{
		return BigInteger.Parse(string_0, cultureInfo_0);
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x0004C024 File Offset: 0x0004A224
	private void Method11566(bool bool_0)
	{
		this.number5++;
		if (!this.Method11522(1, false))
		{
			throw GException2.Method12886(this, "Unexpected end while parsing comment.");
		}
		bool flag;
		if (this.charArray3[this.number5] == '*')
		{
			flag = false;
		}
		else
		{
			if (this.charArray3[this.number5] != '/')
			{
				throw GException2.Method12886(this, "Error parsing comment. Expected: *, got {0}.".Method6825(CultureInfo.InvariantCulture, this.charArray3[this.number5]));
			}
			flag = true;
		}
		this.number5++;
		int int_ = this.number5;
		for (;;)
		{
			char c = this.charArray3[this.number5];
			if (c <= '\n')
			{
				if (c != '\0')
				{
					if (c == '\n')
					{
						if (!flag)
						{
							this.Method11558();
							continue;
						}
						goto IL_13C;
					}
				}
				else
				{
					if (this.number4 != this.number5)
					{
						this.number5++;
						continue;
					}
					if (this.Method11519(true) == 0)
					{
						goto Block_13;
					}
					continue;
				}
			}
			else if (c != '\r')
			{
				if (c == '*')
				{
					this.number5++;
					if (!flag && this.Method11522(0, true) && this.charArray3[this.number5] == '/')
					{
						break;
					}
					continue;
				}
			}
			else
			{
				if (!flag)
				{
					this.Method11559(true);
					continue;
				}
				goto IL_188;
			}
			this.number5++;
		}
		this.Method11567(bool_0, int_, this.number5 - 1);
		this.number5++;
		return;
		Block_13:
		if (!flag)
		{
			throw GException2.Method12886(this, "Unexpected end while parsing comment.");
		}
		this.Method11567(bool_0, int_, this.number5);
		return;
		IL_13C:
		this.Method11567(bool_0, int_, this.number5);
		return;
		IL_188:
		this.Method11567(bool_0, int_, this.number5);
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x00009CC1 File Offset: 0x00007EC1
	private void Method11567(bool bool_0, int int_0, int int_1)
	{
		if (bool_0)
		{
			base.SetToken(GEnum108.Comment, new string(this.charArray3, int_0, int_1 - int_0));
		}
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x00009CDC File Offset: 0x00007EDC
	private bool Method11568(string string_0)
	{
		return this.Method11568(this.Method11522(string_0.Length - 1, true), string_0);
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x0004C1C8 File Offset: 0x0004A3C8
	private bool Method11568(bool bool_0, string string_0)
	{
		if (!bool_0)
		{
			this.number5 = this.number4;
			throw base.Method2828();
		}
		for (int i = 0; i < string_0.Length; i++)
		{
			if (this.charArray3[this.number5 + i] != string_0[i])
			{
				this.number5 += i;
				return false;
			}
		}
		this.number5 += string_0.Length;
		return true;
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x00009CF4 File Offset: 0x00007EF4
	private bool Method11570(string string_0)
	{
		return this.Method11568(string_0) && (!this.Method11522(0, false) || this.Method11571(this.charArray3[this.number5]) || this.charArray3[this.number5] == '\0');
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x0004C23C File Offset: 0x0004A43C
	private bool Method11571(char char_0)
	{
		if (char_0 <= ')')
		{
			switch (char_0)
			{
			case '\t':
			case '\n':
			case '\r':
				break;
			case '\v':
			case '\f':
				goto IL_8C;
			default:
				if (char_0 != ' ')
				{
					if (char_0 != ')')
					{
						goto IL_8C;
					}
					if (base.GetReaderState() == GClass86.GEnum22.Constructor || base.GetReaderState() == GClass86.GEnum22.ConstructorStart)
					{
						return true;
					}
					return false;
				}
				break;
			}
			return true;
		}
		if (char_0 <= '/')
		{
			if (char_0 != ',')
			{
				if (char_0 != '/')
				{
					goto IL_8C;
				}
				if (!this.Method11522(1, false))
				{
					return false;
				}
				char c = this.charArray3[this.number5 + 1];
				return c == '*' || c == '/';
			}
		}
		else if (char_0 != ']')
		{
			if (char_0 != '}')
			{
				goto IL_8C;
			}
		}
		return true;
		IL_8C:
		if (char.IsWhiteSpace(char_0))
		{
			return true;
		}
		return false;
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x00009D34 File Offset: 0x00007F34
	private void Method11572()
	{
		if (!this.Method11570(GClass67.trueText))
		{
			throw GException2.Method12886(this, "Error parsing boolean value.");
		}
		base.SetToken(GEnum108.Boolean, GClass133.value);
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x00009D5C File Offset: 0x00007F5C
	private void Method11573()
	{
		if (!this.Method11570(GClass67.nullText))
		{
			throw GException2.Method12886(this, "Error parsing null value.");
		}
		base.SetToken(GEnum108.Null);
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x00009D7F File Offset: 0x00007F7F
	private void Method11574()
	{
		if (!this.Method11570(GClass67.undefinedText))
		{
			throw GException2.Method12886(this, "Error parsing undefined value.");
		}
		base.SetToken(GEnum108.Undefined);
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x00009DA2 File Offset: 0x00007FA2
	private void Method11575()
	{
		if (!this.Method11570(GClass67.falseText))
		{
			throw GException2.Method12886(this, "Error parsing boolean value.");
		}
		base.SetToken(GEnum108.Boolean, GClass133.value2);
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x00009DCA File Offset: 0x00007FCA
	private object Method11576(GEnum52 genum52_0)
	{
		return this.Method11576(genum52_0, this.Method11570(GClass67.negativeInfinityText));
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0004C2E4 File Offset: 0x0004A4E4
	private object Method11576(GEnum52 genum52_0, bool bool_0)
	{
		if (bool_0)
		{
			if (genum52_0 != (GEnum52)0)
			{
				if (genum52_0 == (GEnum52)4)
				{
					base.SetToken(GEnum108.String, GClass67.negativeInfinityText);
					return GClass67.negativeInfinityText;
				}
				if (genum52_0 != (GEnum52)8)
				{
					goto IL_2B;
				}
			}
			if (this.floatParseHandling2 == (GEnum19)0)
			{
				base.SetToken(GEnum108.Float, GClass133.value25);
				return double.NegativeInfinity;
			}
			IL_2B:
			throw GException2.Method12886(this, "Cannot read -Infinity value.");
		}
		throw GException2.Method12886(this, "Error parsing -Infinity value.");
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x00009DDE File Offset: 0x00007FDE
	private object Method11578(GEnum52 genum52_0)
	{
		return this.Method11578(genum52_0, this.Method11570(GClass67.positiveInfinityText));
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x0004C350 File Offset: 0x0004A550
	private object Method11578(GEnum52 genum52_0, bool bool_0)
	{
		if (bool_0)
		{
			if (genum52_0 != (GEnum52)0)
			{
				if (genum52_0 == (GEnum52)4)
				{
					base.SetToken(GEnum108.String, GClass67.positiveInfinityText);
					return GClass67.positiveInfinityText;
				}
				if (genum52_0 != (GEnum52)8)
				{
					goto IL_2B;
				}
			}
			if (this.floatParseHandling2 == (GEnum19)0)
			{
				base.SetToken(GEnum108.Float, GClass133.value24);
				return double.PositiveInfinity;
			}
			IL_2B:
			throw GException2.Method12886(this, "Cannot read Infinity value.");
		}
		throw GException2.Method12886(this, "Error parsing Infinity value.");
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x00009DF2 File Offset: 0x00007FF2
	private object Method11580(GEnum52 genum52_0)
	{
		return this.Method11580(genum52_0, this.Method11570(GClass67.nanText));
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x0004C3BC File Offset: 0x0004A5BC
	private object Method11580(GEnum52 genum52_0, bool bool_0)
	{
		if (bool_0)
		{
			if (genum52_0 != (GEnum52)0)
			{
				if (genum52_0 == (GEnum52)4)
				{
					base.SetToken(GEnum108.String, GClass67.nanText);
					return GClass67.nanText;
				}
				if (genum52_0 != (GEnum52)8)
				{
					goto IL_2B;
				}
			}
			if (this.floatParseHandling2 == (GEnum19)0)
			{
				base.SetToken(GEnum108.Float, GClass133.value23);
				return double.NaN;
			}
			IL_2B:
			throw GException2.Method12886(this, "Cannot read NaN value.");
		}
		throw GException2.Method12886(this, "Error parsing NaN value.");
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x0004C428 File Offset: 0x0004A628
	public override void Close()
	{
		base.Close();
		if (this.charArray3 != null)
		{
			GClass202.Method9988(this._recoveredType18549175, this.charArray3);
			this.charArray3 = null;
		}
		if (base.GetCloseInput())
		{
			TextReader textReader = this.textReader2;
			if (textReader != null)
			{
				textReader.Close();
			}
		}
		this._recoveredType07129173.Method4046(this._recoveredType18549175);
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x00009E06 File Offset: 0x00008006
	public bool HasLineInfo()
	{
		return true;
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x00009E09 File Offset: 0x00008009
	public int GetLineNumber()
	{
		if (base.GetReaderState() == GClass86.GEnum22.Start && this.GetLinePosition() == 0 && this.GetTokenType() != GEnum108.Comment)
		{
			return 0;
		}
		return this.number7;
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x00009E2C File Offset: 0x0000802C
	public int GetLinePosition()
	{
		return this.number5 - this.number6;
	}

	// Token: 0x0400046B RID: 1131
	private readonly TextReader textReader2;

	// Token: 0x0400046C RID: 1132
	[GAttribute17(2)]
	private char[] charArray3;

	// Token: 0x0400046D RID: 1133
	private int number4;

	// Token: 0x0400046E RID: 1134
	private int number5;

	// Token: 0x0400046F RID: 1135
	private int number6;

	// Token: 0x04000470 RID: 1136
	private int number7;

	// Token: 0x04000471 RID: 1137
	private bool flag3;

	// Token: 0x04000472 RID: 1138
	private GStruct30 _recoveredType07129173;

	// Token: 0x04000473 RID: 1139
	private GStruct33 _recoveredType21659174;

	// Token: 0x04000474 RID: 1140
	[GAttribute17(2)]
	private GInterface18<char> _recoveredType18549175;

	// Token: 0x04000475 RID: 1141
	[GAttribute17(2)]
	private GClass129 _recoveredType04919176;
}
