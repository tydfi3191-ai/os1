using System;
using System.Runtime.InteropServices;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000B23 RID: 2851
public struct GStruct141 : IEquatable<GStruct141>
{
	// Token: 0x06004F0A RID: 20234 RVA: 0x00037157 File Offset: 0x00035357
	public bool Equals(GStruct141 other)
	{
		return this.Position.Equals(other.Position) && this.TexturePosition.Equals(other.TexturePosition) && this.Colour.Equals(other.Colour);
	}

	// Token: 0x06004F0B RID: 20235 RVA: 0x001FA930 File Offset: 0x001F8B30
	public static void Bind()
	{
		GClass1425.smethod_0(3);
		GL.VertexAttribPointer(0, 3, 5126, false, GStruct141.Stride, GStruct141.intptr_0);
		GL.VertexAttribPointer(1, 4, 5121, true, GStruct141.Stride, GStruct141.intptr_1);
		GL.VertexAttribPointer(2, 2, 5126, false, GStruct141.Stride, GStruct141.intptr_2);
	}

	// Token: 0x04003B05 RID: 15109
	public GStruct85 Position;

	// Token: 0x04003B06 RID: 15110
	public GStruct88 Colour;

	// Token: 0x04003B07 RID: 15111
	public GStruct84 TexturePosition;

	// Token: 0x04003B08 RID: 15112
	private static readonly IntPtr intptr_0 = Marshal.OffsetOf(typeof(GStruct141), "Position");

	// Token: 0x04003B09 RID: 15113
	private static readonly IntPtr intptr_1 = Marshal.OffsetOf(typeof(GStruct141), "Colour");

	// Token: 0x04003B0A RID: 15114
	private static readonly IntPtr intptr_2 = Marshal.OffsetOf(typeof(GStruct141), "TexturePosition");

	// Token: 0x04003B0B RID: 15115
	public static readonly int Stride = BlittableValueType.StrideOf<GStruct141>(default(GStruct141));
}
