using System;

// Token: 0x02000224 RID: 548
public abstract class GClass298
{
	// Token: 0x0600111A RID: 4378 RVA: 0x00011405 File Offset: 0x0000F605
	public static uint Method8321(uint uint_0)
	{
		uint_0 -= 2U;
		if (uint_0 < 4U)
		{
			return uint_0;
		}
		return 3U;
	}

	// Token: 0x02000225 RID: 549
	public struct GStruct45
	{
		// Token: 0x0600111C RID: 4380 RVA: 0x00011413 File Offset: 0x0000F613
		public void SetNumber6486_8315()
		{
			this.number = 0U;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0001141C File Offset: 0x0000F61C
		public void Method8316()
		{
			if (this.number < 4U)
			{
				this.number = 0U;
				return;
			}
			if (this.number < 10U)
			{
				this.number -= 3U;
				return;
			}
			this.number -= 6U;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00011456 File Offset: 0x0000F656
		public void SetNumber6486_8317()
		{
			this.number = ((this.number < 7U) ? 7U : 10U);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0001146C File Offset: 0x0000F66C
		public void SetNumber6486_8318()
		{
			this.number = ((this.number < 7U) ? 8U : 11U);
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00011482 File Offset: 0x0000F682
		public void SetNumber6486_8319()
		{
			this.number = ((this.number < 7U) ? 9U : 11U);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00011499 File Offset: 0x0000F699
		public bool Method8320()
		{
			return this.number < 7U;
		}

		// Token: 0x04000894 RID: 2196
		public uint number;
	}
}
