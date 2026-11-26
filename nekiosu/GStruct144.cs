using System;
using System.Runtime.InteropServices;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000B26 RID: 2854
public struct GStruct144 : IEquatable<GStruct144>
{
	// Token: 0x06004F13 RID: 20243 RVA: 0x000371C4 File Offset: 0x000353C4
	public bool Equals(GStruct144 other)
	{
		return this.Position.Equals(other.Position) && this.Colour.Equals(other.Colour);
	}

	// Token: 0x06004F14 RID: 20244 RVA: 0x000371EC File Offset: 0x000353EC
	public static void Bind()
	{
		GClass1425.smethod_0(2);
		GL.VertexAttribPointer(0, 2, 5126, false, GStruct144.Stride, GStruct144.intptr_0);
		GL.VertexAttribPointer(1, 4, 5121, true, GStruct144.Stride, GStruct144.intptr_1);
	}

	// Token: 0x04003B18 RID: 15128
	public GStruct84 Position;

	// Token: 0x04003B19 RID: 15129
	public GStruct88 Colour;

	// Token: 0x04003B1A RID: 15130
	private static readonly IntPtr intptr_0 = Marshal.OffsetOf(typeof(GStruct144), "Position");

	// Token: 0x04003B1B RID: 15131
	private static readonly IntPtr intptr_1 = Marshal.OffsetOf(typeof(GStruct144), "Colour");

	// Token: 0x04003B1C RID: 15132
	public static readonly int Stride = BlittableValueType.StrideOf<GStruct144>(default(GStruct144));
}
