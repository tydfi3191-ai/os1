using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000AAE RID: 2734
public sealed class GClass1421 : GClass1419
{
	// Token: 0x06004BD7 RID: 19415 RVA: 0x00035039 File Offset: 0x00033239
	public GClass1421(GStruct83 gstruct83_1, GClass1420 gclass1420_1)
	{
		this.gstruct83_0 = gstruct83_1;
		this.gclass1420_0 = gclass1420_1;
	}

	// Token: 0x06004BD8 RID: 19416 RVA: 0x0003504F File Offset: 0x0003324F
	public override int GetHeight_10756()
	{
		return this.gstruct83_0.Height;
	}

	// Token: 0x06004BD9 RID: 19417 RVA: 0x0003505C File Offset: 0x0003325C
	public override void SetHeight_10757(int int_1)
	{
		this.gstruct83_0.Height = int_1;
	}

	// Token: 0x06004BDA RID: 19418 RVA: 0x0003506A File Offset: 0x0003326A
	public override int GetWidth_10758()
	{
		return this.gstruct83_0.Width;
	}

	// Token: 0x06004BDB RID: 19419 RVA: 0x00035077 File Offset: 0x00033277
	public override void SetWidth_10759(int int_1)
	{
		this.gstruct83_0.Width = int_1;
	}

	// Token: 0x06004BDC RID: 19420 RVA: 0x00035085 File Offset: 0x00033285
	public override bool HasContent()
	{
		return this.gclass1420_0.HasContent() || this.byte_0 != null;
	}

	// Token: 0x06004BDD RID: 19421 RVA: 0x0003509F File Offset: 0x0003329F
	public override int GetTextureId()
	{
		return this.gclass1420_0.GetTextureId();
	}

	// Token: 0x06004BDE RID: 19422 RVA: 0x001E9300 File Offset: 0x001E7500
	public override void UploadPixels(byte[] byte_1, int int_1 = 0, PixelFormat pixelFormat_1 = 6408)
	{
		lock (this)
		{
			this.pixelFormat_0 = pixelFormat_1;
			this.int_0 = int_1;
			this.byte_0 = byte_1;
		}
	}

	// Token: 0x06004BDF RID: 19423 RVA: 0x001E934C File Offset: 0x001E754C
	public override void Draw(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct88 gstruct88_0, GStruct84 gstruct84_2, float float_0, GStruct83? nullable_0, GClass1426<GStruct140> gclass1426_0 = null)
	{
		this.FlushPendingUpload();
		GStruct83 value = this.gstruct83_0;
		if (nullable_0 != null)
		{
			GStruct83 value2 = nullable_0.Value;
			value.X += value2.X;
			value.Y += value2.Y;
			value.Width = Math.Min(value2.Width, this.gstruct83_0.Width);
			value.Height = Math.Min(value2.Height, this.gstruct83_0.Height);
		}
		this.gclass1420_0.Draw(gstruct84_0, gstruct84_1, gstruct88_0, gstruct84_2, float_0, new GStruct83?(value), gclass1426_0);
	}

	// Token: 0x06004BE0 RID: 19424 RVA: 0x001E93F0 File Offset: 0x001E75F0
	public override bool FlushPendingUpload()
	{
		if (this.bool_1)
		{
			return false;
		}
		lock (this)
		{
			if (this.byte_0 != null)
			{
				this.gclass1420_0.method_3(this.byte_0, this.gstruct83_0, this.int_0, this.pixelFormat_0);
				this.gclass1420_0.FlushPendingUpload();
				this.byte_0 = null;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004BE1 RID: 19425 RVA: 0x000350AC File Offset: 0x000332AC
	public override bool TryBind()
	{
		this.FlushPendingUpload();
		return this.gclass1420_0.TryBind();
	}

	// Token: 0x04003879 RID: 14457
	private GClass1420 gclass1420_0;

	// Token: 0x0400387A RID: 14458
	private GStruct83 gstruct83_0;

	// Token: 0x0400387B RID: 14459
	private int int_0;

	// Token: 0x0400387C RID: 14460
	private PixelFormat pixelFormat_0;

	// Token: 0x0400387D RID: 14461
	private byte[] byte_0;
}
