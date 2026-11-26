using System;
using System.IO;

// Token: 0x020002AF RID: 687
public sealed class GStream0 : Stream
{
	// Token: 0x170000DD RID: 221
	// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00009E06 File Offset: 0x00008006
	public override bool CanRead
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00009E06 File Offset: 0x00008006
	public override bool CanSeek
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x060014D8 RID: 5336 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x060014D9 RID: 5337 RVA: 0x00013461 File Offset: 0x00011661
	public override long Length
	{
		get
		{
			return this.stream2.Length;
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x060014DA RID: 5338 RVA: 0x0001346E File Offset: 0x0001166E
	// (set) Token: 0x060014DB RID: 5339 RVA: 0x0001348A File Offset: 0x0001168A
	public override long Position
	{
		get
		{
			return this.stream2.Position + (long)(this.number3 - this.number4);
		}
		set
		{
			this.Seek(value, SeekOrigin.Begin);
		}
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x00074B2C File Offset: 0x00072D2C
	public GStream0(Stream stream_0, GClass389 gclass389_0 = null, GClass386 gclass386_0 = null, bool bool_0 = false)
	{
		this.stream2 = stream_0;
		this.flag2 = bool_0;
		this._recoveredType01530644 = gclass386_0;
		this._recoveredType02000643 = gclass389_0;
		if (this._recoveredType02000643 == null)
		{
			this._recoveredType02000643 = GClass389.GetRecoveredType02000634_1103();
		}
		if (this._recoveredType02000643.GetNumber0630_1095() == 0)
		{
			throw new ArgumentException("parameters");
		}
		if (this._recoveredType02000643.GetNumber0631_1097() == 0)
		{
			throw new ArgumentException("parameters");
		}
		if (!this.stream2.CanRead)
		{
			throw new ArgumentException("stream");
		}
		if (!this.stream2.CanSeek)
		{
			throw new ArgumentException("stream");
		}
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x00074BD0 File Offset: 0x00072DD0
	private void Method1129()
	{
		if (!this.flag3)
		{
			this._recoveredType0155Array0642 = new GClass387[this._recoveredType02000643.GetNumber0630_1095()];
			for (int i = 0; i < this._recoveredType02000643.GetNumber0630_1095(); i++)
			{
				this._recoveredType0155Array0642[i] = new GClass387();
			}
			if (this._recoveredType01530644 != null)
			{
				this._recoveredType01380645 = this._recoveredType01530644.Method0879(this._recoveredType02000643);
			}
			this.flag3 = true;
		}
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x00074C44 File Offset: 0x00072E44
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && !this.flag2)
			{
				this.stream2.Close();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x00006E76 File Offset: 0x00005076
	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x00006E76 File Offset: 0x00005076
	public override void Write(byte[] array, int offset, int count)
	{
		throw new NotSupportedException();
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x00006E54 File Offset: 0x00005054
	public override void Flush()
	{
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00074C84 File Offset: 0x00072E84
	private int Method1130(byte[] byte_0, int int_0, int int_1)
	{
		int num = this.number4 - this.number3;
		if (num <= 0)
		{
			return 0;
		}
		if (num > int_1)
		{
			num = int_1;
		}
		Buffer.BlockCopy(this.byteArray2, this.number3, byte_0, int_0, num);
		this.number3 += num;
		return num;
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x00074CD0 File Offset: 0x00072ED0
	private void Method1131(int int_0)
	{
		int num = (int)this.stream2.Position;
		if ((long)num >= this.stream2.Length)
		{
			return;
		}
		int num2 = num + int_0;
		foreach (GClass387 gclass in this._recoveredType0155Array0642)
		{
			if (gclass.number <= num && gclass.number2 >= num2)
			{
				this.byteArray2 = gclass.byteArray;
				this.number4 = gclass.number2 - gclass.number;
				this.number3 = num - gclass.number;
				this.stream2.Position = (long)gclass.number2;
				gclass.dateTime = DateTime.UtcNow;
				return;
			}
		}
		int num3 = 0;
		DateTime dateTime = this._recoveredType0155Array0642[0].dateTime;
		for (int j = 1; j < this._recoveredType0155Array0642.Length; j++)
		{
			if (this._recoveredType0155Array0642[j].dateTime < dateTime)
			{
				num3 = j;
			}
		}
		GClass387 gclass2 = this._recoveredType0155Array0642[num3];
		if (gclass2.byteArray == null)
		{
			gclass2.byteArray = new byte[this._recoveredType02000643.GetNumber0629_1093()];
		}
		int num4 = num;
		num = this.Method1132(num);
		if (num < 0)
		{
			num = 0;
		}
		num2 = num + this._recoveredType02000643.GetNumber0629_1093();
		if (this._recoveredType01380645 != null && this._recoveredType01380645.Method0783(num, ref gclass2))
		{
			this.byteArray2 = gclass2.byteArray;
			this.number4 = gclass2.number2 - num;
			this.stream2.Position = (long)gclass2.number2;
			this.number3 = num4 - num;
		}
		else
		{
			gclass2.number = num;
			gclass2.dateTime = DateTime.UtcNow;
			this.byteArray2 = gclass2.byteArray;
			this.stream2.Position = (long)num;
			this.number4 = this.stream2.Read(this.byteArray2, 0, num2 - num);
			this.number3 = num4 - num;
			gclass2.number2 = num + this.number4;
			if (this._recoveredType01380645 != null)
			{
				this._recoveredType01380645.Method0781(gclass2);
				return;
			}
		}
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x00013495 File Offset: 0x00011695
	private int Method1132(int int_0)
	{
		return int_0 - int_0 % this._recoveredType02000643.GetNumber0629_1093();
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00074EDC File Offset: 0x000730DC
	public override int Read(byte[] array, int offset, int count)
	{
		if (array == null)
		{
			throw new ArgumentNullException("#=zMcx_QXg=");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("#=zpN8VQsY=");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("#=zkETy$Ck=");
		}
		if (array.Length - offset < count)
		{
			throw new ArgumentException();
		}
		int int_ = offset;
		int num = this.Method1130(array, offset, count);
		if (num == count)
		{
			return num;
		}
		int num2 = num;
		if (num > 0)
		{
			count -= num;
			offset += num;
		}
		this.number4 = 0;
		this.number3 = 0;
		this.Method1129();
		if (count < this._recoveredType02000643.GetNumber0629_1093())
		{
			this.Method1131(count);
			num = this.Method1130(array, offset, count);
			return num + num2;
		}
		if (this._recoveredType01380645 == null)
		{
			return this.stream2.Read(array, offset, count) + num2;
		}
		int int_2 = (int)this.stream2.Position - num2;
		int num3;
		if (this._recoveredType01380645.Method0788(int_2, array, int_, count + num2, out num3))
		{
			this.stream2.Seek((long)(num3 - num2), SeekOrigin.Current);
			return num3;
		}
		num3 = this.stream2.Read(array, offset, count);
		if (num3 != 0)
		{
			this._recoveredType01380645.Method0787(int_2, array, int_, num3 + num2, num3 < count);
		}
		return num3 + num2;
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00075004 File Offset: 0x00073204
	public override long Seek(long offset, SeekOrigin origin)
	{
		if (this.number4 - this.number3 > 0 && origin == SeekOrigin.Current)
		{
			offset -= (long)(this.number4 - this.number3);
		}
		long position = this.Position;
		long num = this.stream2.Seek(offset, origin);
		this.number3 = (int)(num - (position - (long)this.number3));
		if (0 <= this.number3 && this.number3 < this.number4)
		{
			this.stream2.Seek((long)(this.number4 - this.number3), SeekOrigin.Current);
		}
		else
		{
			this.number4 = 0;
			this.number3 = 0;
		}
		return num;
	}

	// Token: 0x040009CC RID: 2508
	private bool flag2;

	// Token: 0x040009CD RID: 2509
	private Stream stream2;

	// Token: 0x040009CE RID: 2510
	private GClass387[] _recoveredType0155Array0642;

	// Token: 0x040009CF RID: 2511
	private GClass389 _recoveredType02000643;

	// Token: 0x040009D0 RID: 2512
	private GClass386 _recoveredType01530644;

	// Token: 0x040009D1 RID: 2513
	private GClass382 _recoveredType01380645;

	// Token: 0x040009D2 RID: 2514
	private bool flag3;

	// Token: 0x040009D3 RID: 2515
	private byte[] byteArray2;

	// Token: 0x040009D4 RID: 2516
	private int number3;

	// Token: 0x040009D5 RID: 2517
	private int number4;
}
