using System;
using System.Drawing;
using System.Windows.Forms;
using OpenTK.Graphics;
using OpenTK.Platform;
using OpenTK.Platform.MacOS;

// Token: 0x02000BF3 RID: 3059
public sealed class GClass1564 : GInterface37
{
	// Token: 0x06005381 RID: 21377 RVA: 0x00039BFD File Offset: 0x00037DFD
	internal GClass1564(GraphicsMode graphicsMode_1, Control control_1)
	{
		this.graphicsMode_0 = graphicsMode_1;
		this.control_0 = control_1;
		this.iwindowInfo_0 = Utilities.CreateMacOSCarbonWindowInfo(this.control_0.Handle, false, true);
	}

	// Token: 0x06005382 RID: 21378 RVA: 0x0020F6DC File Offset: 0x0020D8DC
	private int method_0()
	{
		return this.control_0.Location.X;
	}

	// Token: 0x06005383 RID: 21379 RVA: 0x0020F6FC File Offset: 0x0020D8FC
	private int method_1()
	{
		if (this.control_0.TopLevelControl != null)
		{
			Point point = this.control_0.PointToScreen(this.control_0.Location);
			Point point2 = this.control_0.TopLevelControl.PointToScreen(Point.Empty);
			int num = point.Y - point2.Y;
			return this.control_0.TopLevelControl.ClientSize.Height - this.control_0.Bottom - num;
		}
		return this.control_0.Location.Y;
	}

	// Token: 0x06005384 RID: 21380 RVA: 0x00039C2B File Offset: 0x00037E2B
	public IGraphicsContext CreateContext(int int_0, int int_1, GraphicsContextFlags graphicsContextFlags_0)
	{
		return new GClass1553(this.graphicsMode_0, this.GetWindowInfo(), GraphicsContext.CurrentContext, new GetInt(this.method_0), new GetInt(this.method_1));
	}

	// Token: 0x06005385 RID: 21381 RVA: 0x00039C5B File Offset: 0x00037E5B
	public bool Method9556()
	{
		this.bool_0 = !this.bool_0;
		return this.bool_0;
	}

	// Token: 0x06005386 RID: 21382 RVA: 0x00039C72 File Offset: 0x00037E72
	public IWindowInfo GetWindowInfo()
	{
		return this.iwindowInfo_0;
	}

	// Token: 0x04003F6B RID: 16235
	private GraphicsMode graphicsMode_0;

	// Token: 0x04003F6C RID: 16236
	private Control control_0;

	// Token: 0x04003F6D RID: 16237
	private IWindowInfo iwindowInfo_0;

	// Token: 0x04003F6E RID: 16238
	private bool bool_0;
}
