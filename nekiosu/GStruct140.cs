using System;
using System.Runtime.InteropServices;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000B22 RID: 2850
public struct GStruct140 : IEquatable<GStruct140>
{
	// Token: 0x06004F07 RID: 20231 RVA: 0x0003711C File Offset: 0x0003531C
	public bool Equals(GStruct140 other)
	{
		return this.Position.Equals(other.Position) && this.TexturePosition.Equals(other.TexturePosition) && this.Colour.Equals(other.Colour);
	}

	// Token: 0x06004F08 RID: 20232 RVA: 0x001FA86C File Offset: 0x001F8A6C
	public static void Bind()
	{
		GClass1425.smethod_0(3);
		GL.VertexAttribPointer(0, 2, 5126, false, GStruct140.Stride, GStruct140.intptr_0);
		GL.VertexAttribPointer(1, 4, 5121, true, GStruct140.Stride, GStruct140.intptr_1);
		GL.VertexAttribPointer(2, 2, 5126, false, GStruct140.Stride, GStruct140.intptr_2);
	}

	// Token: 0x04003AFE RID: 15102
	public GStruct84 Position;

	// Token: 0x04003AFF RID: 15103
	public GStruct88 Colour;

	// Token: 0x04003B00 RID: 15104
	public GStruct84 TexturePosition;

	// Token: 0x04003B01 RID: 15105
	private static readonly IntPtr intptr_0 = Marshal.OffsetOf(typeof(GStruct140), "Position");

	// Token: 0x04003B02 RID: 15106
	private static readonly IntPtr intptr_1 = Marshal.OffsetOf(typeof(GStruct140), "Colour");

	// Token: 0x04003B03 RID: 15107
	private static readonly IntPtr intptr_2 = Marshal.OffsetOf(typeof(GStruct140), "TexturePosition");

	// Token: 0x04003B04 RID: 15108
	public static readonly int Stride = BlittableValueType.StrideOf<GStruct140>(default(GStruct140));
}
