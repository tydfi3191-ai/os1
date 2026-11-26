using System;
using System.Runtime.InteropServices;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000B1F RID: 2847
public struct GStruct139 : IEquatable<GStruct139>
{
	// Token: 0x06004EFE RID: 20222 RVA: 0x001FA63C File Offset: 0x001F883C
	public bool Equals(GStruct139 other)
	{
		return this.Position.Equals(other.Position) && this.TexturePosition.Equals(other.TexturePosition) && this.Colour.Equals(other.Colour) && this.Time.Equals(other.Time) && this.Direction.Equals(other.Direction);
	}

	// Token: 0x06004EFF RID: 20223 RVA: 0x001FA6A8 File Offset: 0x001F88A8
	public static void Bind()
	{
		GClass1425.smethod_0(5);
		GL.VertexAttribPointer(0, 2, 5126, false, GStruct139.Stride, GStruct139.intptr_0);
		GL.VertexAttribPointer(1, 4, 5121, true, GStruct139.Stride, GStruct139.intptr_1);
		GL.VertexAttribPointer(2, 2, 5126, false, GStruct139.Stride, GStruct139.intptr_2);
		GL.VertexAttribPointer(3, 1, 5126, false, GStruct139.Stride, GStruct139.intptr_3);
		GL.VertexAttribPointer(4, 2, 5126, false, GStruct139.Stride, GStruct139.intptr_4);
	}

	// Token: 0x04003AEF RID: 15087
	public GStruct84 Position;

	// Token: 0x04003AF0 RID: 15088
	public GStruct88 Colour;

	// Token: 0x04003AF1 RID: 15089
	public GStruct84 TexturePosition;

	// Token: 0x04003AF2 RID: 15090
	public float Time;

	// Token: 0x04003AF3 RID: 15091
	public GStruct84 Direction;

	// Token: 0x04003AF4 RID: 15092
	private static readonly IntPtr intptr_0 = Marshal.OffsetOf(typeof(GStruct139), "Position");

	// Token: 0x04003AF5 RID: 15093
	private static readonly IntPtr intptr_1 = Marshal.OffsetOf(typeof(GStruct139), "Colour");

	// Token: 0x04003AF6 RID: 15094
	private static readonly IntPtr intptr_2 = Marshal.OffsetOf(typeof(GStruct139), "TexturePosition");

	// Token: 0x04003AF7 RID: 15095
	private static readonly IntPtr intptr_3 = Marshal.OffsetOf(typeof(GStruct139), "Time");

	// Token: 0x04003AF8 RID: 15096
	private static readonly IntPtr intptr_4 = Marshal.OffsetOf(typeof(GStruct139), "Direction");

	// Token: 0x04003AF9 RID: 15097
	public static readonly int Stride = BlittableValueType.StrideOf<GStruct139>(default(GStruct139));
}
