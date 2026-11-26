using System;
using System.Threading;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Platform;

// Token: 0x020002BC RID: 700
public sealed class GClass392 : GInterface37
{
	// Token: 0x06001509 RID: 5385 RVA: 0x00013660 File Offset: 0x00011860
	public IGraphicsContext CreateContext(int int_0, int int_1, GraphicsContextFlags graphicsContextFlags_0)
	{
		return new GClass392.GClass393();
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x000090C4 File Offset: 0x000072C4
	public bool Method9556()
	{
		return false;
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x00013667 File Offset: 0x00011867
	public IWindowInfo GetWindowInfo()
	{
		return Utilities.CreateDummyWindowInfo();
	}

	// Token: 0x020002BD RID: 701
	public sealed class GClass393 : IDisposable, IGraphicsContext, IGraphicsContextInternal
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0001366E File Offset: 0x0001186E
		public bool IsCurrent
		{
			get
			{
				return this.iWindowInfo2 != null;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x00013679 File Offset: 0x00011879
		public bool IsDisposed
		{
			get
			{
				return this.flag;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x00013681 File Offset: 0x00011881
		// (set) Token: 0x06001510 RID: 5392 RVA: 0x0001368C File Offset: 0x0001188C
		public bool VSync
		{
			get
			{
				return this.SwapInterval != 0;
			}
			set
			{
				this.SwapInterval = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x00013698 File Offset: 0x00011898
		// (set) Token: 0x06001512 RID: 5394 RVA: 0x000136A0 File Offset: 0x000118A0
		public int SwapInterval
		{
			get
			{
				return this.number2;
			}
			set
			{
				this.number2 = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x000136A9 File Offset: 0x000118A9
		public GraphicsMode GraphicsMode
		{
			get
			{
				return GraphicsMode.Default;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x000090C4 File Offset: 0x000072C4
		// (set) Token: 0x06001515 RID: 5397 RVA: 0x00006E54 File Offset: 0x00005054
		public bool ErrorChecking
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x000136B0 File Offset: 0x000118B0
		public ContextHandle Context
		{
			get
			{
				return this.contextHandle;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0001264C File Offset: 0x0001084C
		public IGraphicsContext Implementation
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x00006E54 File Offset: 0x00005054
		public void SwapBuffers()
		{
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x000136B8 File Offset: 0x000118B8
		public void MakeCurrent(IWindowInfo iwindowInfo_0)
		{
			this.iWindowInfo2 = iwindowInfo_0;
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x00006E54 File Offset: 0x00005054
		public void Update(IWindowInfo iwindowInfo_0)
		{
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00006E54 File Offset: 0x00005054
		public void LoadAll()
		{
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x000136C1 File Offset: 0x000118C1
		public void Dispose()
		{
			this.flag = true;
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x000136CA File Offset: 0x000118CA
		public IntPtr GetAddress(IntPtr intptr_0)
		{
			return IntPtr.Zero;
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x000136CA File Offset: 0x000118CA
		public IntPtr GetAddress(string string_0)
		{
			return IntPtr.Zero;
		}

		// Token: 0x040009E8 RID: 2536
		private static int number;

		// Token: 0x040009E9 RID: 2537
		private readonly ContextHandle contextHandle = new ContextHandle(new IntPtr(Interlocked.Increment(ref GClass392.GClass393.number)));

		// Token: 0x040009EA RID: 2538
		private IWindowInfo iWindowInfo2;

		// Token: 0x040009EB RID: 2539
		private bool flag;

		// Token: 0x040009EC RID: 2540
		private int number2;
	}
}
