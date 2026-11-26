using System;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics;

// Token: 0x02000BEF RID: 3055
public sealed class GClass1560
{
	// Token: 0x0600536B RID: 21355 RVA: 0x0020F4D8 File Offset: 0x0020D6D8
	public GInterface37 method_0(GraphicsMode graphicsMode_0, Control control_0, GraphicsContextFlags graphicsContextFlags_0)
	{
		if (graphicsMode_0 == null)
		{
			throw new ArgumentNullException("mode");
		}
		if (control_0 == null)
		{
			throw new ArgumentNullException("control");
		}
		if (Configuration.RunningOnSdl2)
		{
			return new GClass396(graphicsMode_0, control_0);
		}
		if (Configuration.RunningOnWindows)
		{
			return new GClass391(graphicsMode_0, control_0, graphicsContextFlags_0);
		}
		if (Configuration.RunningOnMacOS)
		{
			return new GClass1564(graphicsMode_0, control_0);
		}
		if (!Configuration.RunningOnX11)
		{
			throw new PlatformNotSupportedException();
		}
		return new GClass395(graphicsMode_0, control_0);
	}
}
