using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

// Token: 0x020002F9 RID: 761
[ComVisible(false)]
public abstract class GClass420 : SymmetricAlgorithm
{
	// Token: 0x060016E0 RID: 5856 RVA: 0x0007A418 File Offset: 0x00078618
	public static byte[] Method7523(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=z5L0SEnY=");
		}
		if (byte_0.Length == 0)
		{
			throw new ArgumentException("Length is zero", "#=z5L0SEnY=");
		}
		uint[] array = new uint[]
		{
			305419896U,
			591751049U,
			878082192U
		};
		for (int i = 0; i < byte_0.Length; i++)
		{
			array[0] = GClass422.Method8131(array[0], byte_0[i]);
			array[1] = array[1] + (uint)((byte)array[0]);
			array[1] = array[1] * 134775813U + 1U;
			array[2] = GClass422.Method8131(array[2], (byte)(array[1] >> 24));
		}
		return new byte[]
		{
			(byte)array[0],
			(byte)(array[0] >> 8),
			(byte)(array[0] >> 16),
			(byte)(array[0] >> 24),
			(byte)array[1],
			(byte)(array[1] >> 8),
			(byte)(array[1] >> 16),
			(byte)(array[1] >> 24),
			(byte)array[2],
			(byte)(array[2] >> 8),
			(byte)(array[2] >> 16),
			(byte)(array[2] >> 24)
		};
	}
}
