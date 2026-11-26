using System;
using System.Runtime.InteropServices;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000B25 RID: 2853
public struct GStruct143 : IEquatable<GStruct143>
{
	// Token: 0x06004F10 RID: 20240 RVA: 0x00037192 File Offset: 0x00035392
	public bool Equals(GStruct143 other)
	{
		return this.Position.Equals(other.Position);
	}

	// Token: 0x06004F11 RID: 20241 RVA: 0x000371A5 File Offset: 0x000353A5
	public static void Bind()
	{
		GClass1425.smethod_0(1);
		GL.VertexAttribPointer(0, 2, 5126, false, GStruct143.Stride, GStruct143.intptr_0);
	}

	// Token: 0x04003B15 RID: 15125
	public GStruct84 Position;

	// Token: 0x04003B16 RID: 15126
	private static readonly IntPtr intptr_0 = Marshal.OffsetOf(typeof(GStruct143), "Position");

	// Token: 0x04003B17 RID: 15127
	public static readonly int Stride = BlittableValueType.StrideOf<GStruct143>(default(GStruct143));
}
