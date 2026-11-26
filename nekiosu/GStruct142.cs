using System;
using System.Runtime.InteropServices;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000B24 RID: 2852
public struct GStruct142 : IEquatable<GStruct142>
{
	// Token: 0x06004F0D RID: 20237 RVA: 0x001FA9F4 File Offset: 0x001F8BF4
	public bool Equals(GStruct142 other)
	{
		return this.Position.Equals(other.Position) && this.TexturePosition.Equals(other.TexturePosition) && this.Colour.Equals(other.Colour) && this.Time.Equals(other.Time);
	}

	// Token: 0x06004F0E RID: 20238 RVA: 0x001FAA50 File Offset: 0x001F8C50
	public static void Bind()
	{
		GClass1425.smethod_0(4);
		GL.VertexAttribPointer(0, 2, 5126, false, GStruct142.Stride, GStruct142.intptr_0);
		GL.VertexAttribPointer(1, 4, 5121, true, GStruct142.Stride, GStruct142.intptr_1);
		GL.VertexAttribPointer(2, 2, 5126, false, GStruct142.Stride, GStruct142.intptr_2);
		GL.VertexAttribPointer(3, 1, 5126, false, GStruct142.Stride, GStruct142.intptr_3);
	}

	// Token: 0x04003B0C RID: 15116
	public GStruct84 Position;

	// Token: 0x04003B0D RID: 15117
	public GStruct88 Colour;

	// Token: 0x04003B0E RID: 15118
	public GStruct84 TexturePosition;

	// Token: 0x04003B0F RID: 15119
	public float Time;

	// Token: 0x04003B10 RID: 15120
	private static readonly IntPtr intptr_0 = Marshal.OffsetOf(typeof(GStruct142), "Position");

	// Token: 0x04003B11 RID: 15121
	private static readonly IntPtr intptr_1 = Marshal.OffsetOf(typeof(GStruct142), "Colour");

	// Token: 0x04003B12 RID: 15122
	private static readonly IntPtr intptr_2 = Marshal.OffsetOf(typeof(GStruct142), "TexturePosition");

	// Token: 0x04003B13 RID: 15123
	private static readonly IntPtr intptr_3 = Marshal.OffsetOf(typeof(GStruct142), "Time");

	// Token: 0x04003B14 RID: 15124
	public static readonly int Stride = BlittableValueType.StrideOf<GStruct142>(default(GStruct142));
}
