using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;

// Token: 0x0200008E RID: 142
[ComVisible(false)]
public sealed class GClass42 : GInterface4
{
	// Token: 0x060002F0 RID: 752 RVA: 0x000411FC File Offset: 0x0003F3FC
	public GClass42(Stream stream_0)
	{
		if (!stream_0.CanSeek)
		{
			byte[] array = new byte[256];
			int num = 0;
			int num2;
			do
			{
				if (array.Length < num + 256)
				{
					byte[] array2 = new byte[array.Length * 2];
					Array.Copy(array, array2, array.Length);
					array = array2;
				}
				num2 = stream_0.Read(array, num, 256);
				num += num2;
			}
			while (num2 != 0);
			this.stream2 = new MemoryStream(array);
			return;
		}
		this.stream2 = stream_0;
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00041288 File Offset: 0x0003F488
	private void Method2218()
	{
		if (this.number4 != -1L)
		{
			if (this.number4 > this.stream2.Length)
			{
				this.stream2.SetLength(this.number4);
			}
			this.stream2.Position = this.number4;
			this.number4 = -1L;
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00007563 File Offset: 0x00005763
	public GInterface4 Clone()
	{
		GClass42.Method2225();
		return null;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0000756B File Offset: 0x0000576B
	public void Commit(int int_0)
	{
		this.stream2.Flush();
		this.Method2218();
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x000412EC File Offset: 0x0003F4EC
	[UIPermission(SecurityAction.Demand, Window = UIPermissionWindow.AllWindows)]
	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public long CopyTo(GInterface4 ginterface4_0, long long_0, long[] long_1)
	{
		int num = 4096;
		IntPtr intPtr = Marshal.AllocHGlobal(4096);
		if (intPtr == IntPtr.Zero)
		{
			throw new OutOfMemoryException();
		}
		long num2 = 0L;
		try
		{
			while (num2 < long_0)
			{
				int num3 = num;
				if (num2 + (long)num3 > long_0)
				{
					num3 = (int)(long_0 - num2);
				}
				int num4 = this.Read(intPtr, num3);
				if (num4 == 0)
				{
					break;
				}
				if (ginterface4_0.Write(intPtr, num4) != num4)
				{
					throw GClass42.Method2222("Wrote an incorrect number of bytes");
				}
				num2 += (long)num4;
			}
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		if (long_1 != null && long_1.Length != 0)
		{
			long_1[0] = num2;
		}
		return num2;
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0000757E File Offset: 0x0000577E
	protected static ExternalException Method2222(string string_0)
	{
		throw new ExternalException(string_0, -2147467259);
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0000758B File Offset: 0x0000578B
	public Stream GetStream1554_2223()
	{
		return this.stream2;
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00006E54 File Offset: 0x00005054
	public void LockRegion(long long_0, long long_1, int int_0)
	{
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x00006E54 File Offset: 0x00005054
	protected static void Method2225()
	{
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00041390 File Offset: 0x0003F590
	public int Read(IntPtr intptr_0, int int_0)
	{
		byte[] array = new byte[int_0];
		int result = this.Method22262(array, int_0);
		Marshal.Copy(array, 0, intptr_0, int_0);
		return result;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00007593 File Offset: 0x00005793
	public int Method22262(byte[] byte_0, int int_0)
	{
		this.Method2218();
		return this.stream2.Read(byte_0, 0, int_0);
	}

	// Token: 0x060002FB RID: 763 RVA: 0x000075A9 File Offset: 0x000057A9
	public void Revert()
	{
		GClass42.Method2225();
	}

	// Token: 0x060002FC RID: 764 RVA: 0x000413B8 File Offset: 0x0003F5B8
	public long Seek(long long_0, int int_0)
	{
		long position = this.number4;
		if (this.number4 == -1L)
		{
			position = this.stream2.Position;
		}
		long length = this.stream2.Length;
		switch (int_0)
		{
		case 0:
			if (long_0 > length)
			{
				this.number4 = long_0;
			}
			else
			{
				this.stream2.Position = long_0;
				this.number4 = -1L;
			}
			break;
		case 1:
			if (long_0 + position > length)
			{
				this.number4 = long_0 + position;
			}
			else
			{
				this.stream2.Position = position + long_0;
				this.number4 = -1L;
			}
			break;
		case 2:
			if (long_0 > 0L)
			{
				this.number4 = length + long_0;
			}
			else
			{
				this.stream2.Position = length + long_0;
				this.number4 = -1L;
			}
			break;
		}
		if (this.number4 != -1L)
		{
			return this.number4;
		}
		return this.stream2.Position;
	}

	// Token: 0x060002FD RID: 765 RVA: 0x000075B0 File Offset: 0x000057B0
	public void SetSize(long long_0)
	{
		this.stream2.SetLength(long_0);
	}

	// Token: 0x060002FE RID: 766 RVA: 0x000075BE File Offset: 0x000057BE
	public void Stat(IntPtr intptr_0, int int_0)
	{
		Marshal.StructureToPtr(new GClass42.GClass43
		{
			number2 = this.stream2.Length
		}, intptr_0, true);
	}

	// Token: 0x060002FF RID: 767 RVA: 0x00006E54 File Offset: 0x00005054
	public void UnlockRegion(long long_0, long long_1, int int_0)
	{
	}

	// Token: 0x06000300 RID: 768 RVA: 0x000414C0 File Offset: 0x0003F6C0
	public int Write(IntPtr intptr_0, int int_0)
	{
		byte[] array = new byte[int_0];
		Marshal.Copy(intptr_0, array, 0, int_0);
		return this.Method22332(array, int_0);
	}

	// Token: 0x06000301 RID: 769 RVA: 0x000075DD File Offset: 0x000057DD
	public int Method22332(byte[] byte_0, int int_0)
	{
		this.Method2218();
		this.stream2.Write(byte_0, 0, int_0);
		return int_0;
	}

	// Token: 0x04000347 RID: 839
	protected Stream stream2;

	// Token: 0x04000348 RID: 840
	private long number4 = -1L;

	// Token: 0x0200008F RID: 143
	[StructLayout(LayoutKind.Sequential)]
	public sealed class GClass43
	{
		// Token: 0x04000349 RID: 841
		public IntPtr intPtr = IntPtr.Zero;

		// Token: 0x0400034A RID: 842
		public int number;

		// Token: 0x0400034B RID: 843
		[MarshalAs(UnmanagedType.I8)]
		public long number2;

		// Token: 0x0400034C RID: 844
		[MarshalAs(UnmanagedType.I8)]
		public long number3;

		// Token: 0x0400034D RID: 845
		[MarshalAs(UnmanagedType.I8)]
		public long number4;

		// Token: 0x0400034E RID: 846
		[MarshalAs(UnmanagedType.I8)]
		public long number5;

		// Token: 0x0400034F RID: 847
		[MarshalAs(UnmanagedType.I4)]
		public int number6;

		// Token: 0x04000350 RID: 848
		[MarshalAs(UnmanagedType.I4)]
		public int number7;

		// Token: 0x04000351 RID: 849
		public int number8;

		// Token: 0x04000352 RID: 850
		[MarshalAs(UnmanagedType.I2)]
		public short intValue;

		// Token: 0x04000353 RID: 851
		[MarshalAs(UnmanagedType.I2)]
		public short intValue2;

		// Token: 0x04000354 RID: 852
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue;

		// Token: 0x04000355 RID: 853
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue2;

		// Token: 0x04000356 RID: 854
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue3;

		// Token: 0x04000357 RID: 855
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue4;

		// Token: 0x04000358 RID: 856
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue5;

		// Token: 0x04000359 RID: 857
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue6;

		// Token: 0x0400035A RID: 858
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue7;

		// Token: 0x0400035B RID: 859
		[MarshalAs(UnmanagedType.U1)]
		public byte byteValue8;

		// Token: 0x0400035C RID: 860
		[MarshalAs(UnmanagedType.I4)]
		public int number9;

		// Token: 0x0400035D RID: 861
		[MarshalAs(UnmanagedType.I4)]
		public int number10;
	}
}
