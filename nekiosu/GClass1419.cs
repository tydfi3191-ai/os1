using System;
using System.Collections.Generic;
using OpenTK.Graphics.ES20;

// Token: 0x02000ADD RID: 2781
public abstract class GClass1419 : IDisposable
{
	// Token: 0x06004D79 RID: 19833 RVA: 0x001F3508 File Offset: 0x001F1708
	~GClass1419()
	{
		this.DisposeCore(false);
	}

	// Token: 0x06004D7A RID: 19834 RVA: 0x0003612C File Offset: 0x0003432C
	protected virtual void DisposeCore(bool bool_2)
	{
		this.bool_1 = true;
	}

	// Token: 0x06004D7B RID: 19835 RVA: 0x00036135 File Offset: 0x00034335
	public void Dispose()
	{
		if (!this.bool_1)
		{
			GC.SuppressFinalize(this);
			this.DisposeCore(true);
		}
	}

	// Token: 0x06004D7C RID: 19836
	public abstract bool HasContent();

	// Token: 0x06004D7D RID: 19837
	public abstract int GetTextureId();

	// Token: 0x06004D7E RID: 19838
	public abstract int GetHeight_10756();

	// Token: 0x06004D7F RID: 19839
	public abstract void SetHeight_10757(int int_0);

	// Token: 0x06004D80 RID: 19840
	public abstract int GetWidth_10758();

	// Token: 0x06004D81 RID: 19841
	public abstract void SetWidth_10759(int int_0);

	// Token: 0x06004D82 RID: 19842
	public abstract void Draw(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct88 gstruct88_0, GStruct84 gstruct84_2, float float_0, GStruct83? nullable_0, GClass1426<GStruct140> gclass1426_0);

	// Token: 0x06004D83 RID: 19843
	public abstract bool TryBind();

	// Token: 0x06004D84 RID: 19844
	public abstract bool FlushPendingUpload();

	// Token: 0x06004D85 RID: 19845
	public abstract void UploadPixels(byte[] byte_0, int int_0, PixelFormat pixelFormat_0);

	// Token: 0x06004D86 RID: 19846 RVA: 0x001F3538 File Offset: 0x001F1738
	internal static int smethod_0(int int_0)
	{
		if (GControl1.version_0.Major >= 2)
		{
			return int_0;
		}
		int num = 1;
		while (num < int_0 && num * 2 <= GControl1.int_2)
		{
			num *= 2;
		}
		return num;
	}

	// Token: 0x06004D87 RID: 19847 RVA: 0x001F356C File Offset: 0x001F176C
	internal void method_0()
	{
		if (this.bool_1)
		{
			return;
		}
		Queue<GClass1419> obj = GClass1419.queue_0;
		lock (obj)
		{
			GClass1419.queue_0.Enqueue(this);
		}
	}

	// Token: 0x06004D88 RID: 19848 RVA: 0x001F35BC File Offset: 0x001F17BC
	internal static void smethod_1()
	{
		Queue<GClass1419> obj = GClass1419.queue_0;
		lock (obj)
		{
			while (GClass1419.queue_0.Count > 0 && !GClass1419.queue_0.Dequeue().FlushPendingUpload())
			{
			}
		}
	}

	// Token: 0x06004D89 RID: 19849 RVA: 0x001F3618 File Offset: 0x001F1818
	private static byte[] smethod_2(int int_0)
	{
		byte[] array = null;
		if (GClass1419.stack_0.Count > 0)
		{
			array = GClass1419.stack_0.Pop();
		}
		if (array == null || array.Length < int_0)
		{
			array = new byte[int_0];
		}
		if (GClass1419.hashSet_0.Count < 10)
		{
			GClass1419.hashSet_0.Add(array);
		}
		return array;
	}

	// Token: 0x06004D8A RID: 19850 RVA: 0x0003614C File Offset: 0x0003434C
	private static void smethod_3(byte[] byte_0)
	{
		if (GClass1419.hashSet_0.Remove(byte_0))
		{
			GClass1419.stack_0.Push(byte_0);
		}
	}

	// Token: 0x06004D8B RID: 19851 RVA: 0x001F366C File Offset: 0x001F186C
	internal static byte[] smethod_4(int int_0)
	{
		Stack<byte[]> obj = GClass1419.stack_0;
		byte[] result;
		lock (obj)
		{
			result = GClass1419.smethod_2(int_0);
		}
		return result;
	}

	// Token: 0x06004D8C RID: 19852 RVA: 0x001F36B0 File Offset: 0x001F18B0
	internal static void smethod_5(byte[] byte_0)
	{
		Stack<byte[]> obj = GClass1419.stack_0;
		lock (obj)
		{
			GClass1419.smethod_3(byte_0);
		}
	}

	// Token: 0x040039BE RID: 14782
	public bool bool_0;

	// Token: 0x040039BF RID: 14783
	public TextureWrapMode textureWrapMode_0 = 33071;

	// Token: 0x040039C0 RID: 14784
	protected bool bool_1;

	// Token: 0x040039C1 RID: 14785
	private static Queue<GClass1419> queue_0 = new Queue<GClass1419>();

	// Token: 0x040039C2 RID: 14786
	private static Stack<byte[]> stack_0 = new Stack<byte[]>();

	// Token: 0x040039C3 RID: 14787
	private static HashSet<byte[]> hashSet_0 = new HashSet<byte[]>();
}
