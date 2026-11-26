using System;

// Token: 0x02000124 RID: 292
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass133
{
	// Token: 0x06000A7B RID: 2683 RVA: 0x0000CE96 File Offset: 0x0000B096
	internal static object Method3206(bool bool_0)
	{
		if (!bool_0)
		{
			return GClass133.value2;
		}
		return GClass133.value;
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x0005A854 File Offset: 0x00058A54
	internal static object Method3206(int int_0)
	{
		object result;
		switch (int_0)
		{
		case -1:
			result = GClass133.value3;
			break;
		case 0:
			result = GClass133.value4;
			break;
		case 1:
			result = GClass133.value5;
			break;
		case 2:
			result = GClass133.value6;
			break;
		case 3:
			result = GClass133.value7;
			break;
		case 4:
			result = GClass133.value8;
			break;
		case 5:
			result = GClass133.value9;
			break;
		case 6:
			result = GClass133.value10;
			break;
		case 7:
			result = GClass133.value11;
			break;
		case 8:
			result = GClass133.value12;
			break;
		default:
			result = int_0;
			break;
		}
		return result;
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x0005A8EC File Offset: 0x00058AEC
	internal static object Method3206(long long_0)
	{
		long num = long_0 - -1L;
		if (num <= 9L)
		{
			long num2 = num;
			if (num2 <= 9L)
			{
				switch ((uint)num2)
				{
				case 0U:
					return GClass133.value13;
				case 1U:
					return GClass133.value14;
				case 2U:
					return GClass133.value15;
				case 3U:
					return GClass133.value16;
				case 4U:
					return GClass133.value17;
				case 5U:
					return GClass133.value18;
				case 6U:
					return GClass133.value19;
				case 7U:
					return GClass133.value20;
				case 8U:
					return GClass133.value21;
				case 9U:
					return GClass133.value22;
				}
			}
		}
		return long_0;
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x0000CEA6 File Offset: 0x0000B0A6
	internal static object Method3206(decimal decimal_0)
	{
		return decimal_0;
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x0005A994 File Offset: 0x00058B94
	internal static object Method3206(double double_0)
	{
		if (double_0 == 0.0)
		{
			if (!double.IsNegativeInfinity(1.0 / double_0))
			{
				return GClass133.value26;
			}
			return GClass133.value27;
		}
		else if (double.IsInfinity(double_0))
		{
			if (!double.IsPositiveInfinity(double_0))
			{
				return GClass133.value25;
			}
			return GClass133.value24;
		}
		else
		{
			if (double.IsNaN(double_0))
			{
				return GClass133.value23;
			}
			return double_0;
		}
	}

	// Token: 0x04000522 RID: 1314
	internal static readonly object value = true;

	// Token: 0x04000523 RID: 1315
	internal static readonly object value2 = false;

	// Token: 0x04000524 RID: 1316
	internal static readonly object value3 = -1;

	// Token: 0x04000525 RID: 1317
	internal static readonly object value4 = 0;

	// Token: 0x04000526 RID: 1318
	internal static readonly object value5 = 1;

	// Token: 0x04000527 RID: 1319
	internal static readonly object value6 = 2;

	// Token: 0x04000528 RID: 1320
	internal static readonly object value7 = 3;

	// Token: 0x04000529 RID: 1321
	internal static readonly object value8 = 4;

	// Token: 0x0400052A RID: 1322
	internal static readonly object value9 = 5;

	// Token: 0x0400052B RID: 1323
	internal static readonly object value10 = 6;

	// Token: 0x0400052C RID: 1324
	internal static readonly object value11 = 7;

	// Token: 0x0400052D RID: 1325
	internal static readonly object value12 = 8;

	// Token: 0x0400052E RID: 1326
	internal static readonly object value13 = -1L;

	// Token: 0x0400052F RID: 1327
	internal static readonly object value14 = 0L;

	// Token: 0x04000530 RID: 1328
	internal static readonly object value15 = 1L;

	// Token: 0x04000531 RID: 1329
	internal static readonly object value16 = 2L;

	// Token: 0x04000532 RID: 1330
	internal static readonly object value17 = 3L;

	// Token: 0x04000533 RID: 1331
	internal static readonly object value18 = 4L;

	// Token: 0x04000534 RID: 1332
	internal static readonly object value19 = 5L;

	// Token: 0x04000535 RID: 1333
	internal static readonly object value20 = 6L;

	// Token: 0x04000536 RID: 1334
	internal static readonly object value21 = 7L;

	// Token: 0x04000537 RID: 1335
	internal static readonly object value22 = 8L;

	// Token: 0x04000538 RID: 1336
	internal static readonly object value23 = double.NaN;

	// Token: 0x04000539 RID: 1337
	internal static readonly object value24 = double.PositiveInfinity;

	// Token: 0x0400053A RID: 1338
	internal static readonly object value25 = double.NegativeInfinity;

	// Token: 0x0400053B RID: 1339
	internal static readonly object value26 = 0.0;

	// Token: 0x0400053C RID: 1340
	internal static readonly object value27 = --0.0;
}
