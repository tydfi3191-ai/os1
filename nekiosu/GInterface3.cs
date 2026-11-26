using System;
using System.Security.Cryptography;

// Token: 0x0200002B RID: 43
public interface GInterface3
{
	// Token: 0x060000F7 RID: 247
	int GetInputBlockSize();

	// Token: 0x060000F8 RID: 248
	int GetOutputBlockSize();

	// Token: 0x060000F9 RID: 249
	int TransformBlock(byte[] byte_0, int int_0, int int_1, byte[] byte_1, int int_2, RandomNumberGenerator randomNumberGenerator_0);
}
