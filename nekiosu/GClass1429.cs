using System;
using System.Reflection;
using OpenTK.Graphics;
using OpenTK.Graphics.ES20;

// Token: 0x02000AE3 RID: 2787
public abstract class GClass1429<TItem> : IDisposable where TItem : struct, IEquatable<TItem>
{
	// Token: 0x06004DB0 RID: 19888 RVA: 0x0003625B File Offset: 0x0003445B
	public GClass1429(int int_3, BufferUsageHint bufferUsageHint_1)
	{
		this.bufferUsageHint_0 = bufferUsageHint_1;
		GControl1.smethod_9(GraphicsContext.CurrentContext);
		GL.GenBuffers(1, ref this.int_0);
		this.int_1 = GControl1.BufferContextGeneration;
		this.method_1(int_3);
	}

	// Token: 0x06004DB1 RID: 19889 RVA: 0x001F47EC File Offset: 0x001F29EC
	~GClass1429()
	{
		this.method_0(false);
	}

	// Token: 0x06004DB2 RID: 19890 RVA: 0x00036292 File Offset: 0x00034492
	public void Dispose()
	{
		this.method_0(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004DB3 RID: 19891 RVA: 0x001F481C File Offset: 0x001F2A1C
	protected void method_0(bool bool_1)
	{
		if (this.bool_0)
		{
			return;
		}
		this.bool_0 = true;
		int buffer = this.int_0;
		int generation = this.int_1;
		this.int_0 = 0;
		if (GClass1187.gclass621_0 != null)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				GControl1.smethod_11(buffer, generation);
			}, false);
		}
	}

	// Token: 0x06004DB4 RID: 19892 RVA: 0x001F4880 File Offset: 0x001F2A80
	public void method_1(int int_3)
	{
		if (this.bool_0)
		{
			throw new ObjectDisposedException(base.GetType().Name);
		}
		TItem[] array = this.gparam_0;
		this.gparam_0 = new TItem[int_3];
		if (array != null)
		{
			int num = 0;
			while (num < array.Length && num < this.gparam_0.Length)
			{
				this.gparam_0[num] = array[num];
				num++;
			}
		}
		this.method_2();
		if (GControl1.smethod_19(34962, this.int_0))
		{
			GClass1429<TItem>.action_0();
		}
		GL.BufferData(34962, (IntPtr)(this.gparam_0.Length * GClass1429<TItem>.int_2), IntPtr.Zero, this.bufferUsageHint_0);
	}

	// Token: 0x06004DB5 RID: 19893 RVA: 0x000362A1 File Offset: 0x000344A1
	public virtual void BindVertexBuffer(bool bool_1)
	{
		if (this.bool_0)
		{
			throw new ObjectDisposedException(base.GetType().Name);
		}
		this.method_2();
		if (GControl1.smethod_19(34962, this.int_0))
		{
			GClass1429<TItem>.action_0();
		}
	}

	// Token: 0x06004DB6 RID: 19894 RVA: 0x001F4934 File Offset: 0x001F2B34
	private void method_2()
	{
		if (this.int_1 == GControl1.BufferContextGeneration)
		{
			return;
		}
		GL.GenBuffers(1, ref this.int_0);
		this.int_1 = GControl1.BufferContextGeneration;
		GControl1.smethod_19(34962, this.int_0);
		GClass1429<TItem>.action_0();
		GL.BufferData<TItem>(34962, (IntPtr)(this.gparam_0.Length * GClass1429<TItem>.int_2), this.gparam_0, this.bufferUsageHint_0);
	}

	// Token: 0x06004DB7 RID: 19895 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void UnbindVertexBuffer()
	{
	}

	// Token: 0x06004DB8 RID: 19896 RVA: 0x0000BCE6 File Offset: 0x00009EE6
	protected virtual int GetIndexCount(int int_3)
	{
		return int_3;
	}

	// Token: 0x06004DB9 RID: 19897 RVA: 0x0000BCE6 File Offset: 0x00009EE6
	protected virtual int GetIndexOffset(int int_3)
	{
		return int_3;
	}

	// Token: 0x06004DBA RID: 19898
	protected abstract BeginMode GetBeginMode8401_10799();

	// Token: 0x06004DBB RID: 19899 RVA: 0x000362DE File Offset: 0x000344DE
	public void method_3()
	{
		this.method_4(0, this.gparam_0.Length);
	}

	// Token: 0x06004DBC RID: 19900 RVA: 0x001F49AC File Offset: 0x001F2BAC
	public void method_4(int int_3, int int_4)
	{
		if (int_3 < 0 || int_4 < int_3 || int_4 > this.gparam_0.Length)
		{
			throw new ArgumentOutOfRangeException("endIndex");
		}
		this.BindVertexBuffer(true);
		int int_5 = int_4 - int_3;
		GL.DrawElements(this.GetBeginMode8401_10799(), this.GetIndexCount(int_5), 5123, this.GetIndexOffset(int_3) * 2);
		this.UnbindVertexBuffer();
	}

	// Token: 0x06004DBD RID: 19901 RVA: 0x000362EF File Offset: 0x000344EF
	public void method_5()
	{
		this.method_6(0, this.gparam_0.Length);
	}

	// Token: 0x06004DBE RID: 19902 RVA: 0x001F4A08 File Offset: 0x001F2C08
	public void method_6(int int_3, int int_4)
	{
		if (int_3 < 0 || int_4 < int_3 || int_4 > this.gparam_0.Length)
		{
			throw new ArgumentOutOfRangeException("endIndex");
		}
		if (int_3 == int_4)
		{
			return;
		}
		this.BindVertexBuffer(false);
		int num = int_4 - int_3;
		GL.BufferSubData<TItem>(34962, (IntPtr)(int_3 * GClass1429<TItem>.int_2), (IntPtr)(num * GClass1429<TItem>.int_2), ref this.gparam_0[int_3]);
		this.UnbindVertexBuffer();
	}

	// Token: 0x040039F0 RID: 14832
	internal TItem[] gparam_0;

	// Token: 0x040039F1 RID: 14833
	private int int_0;

	// Token: 0x040039F2 RID: 14834
	private int int_1;

	// Token: 0x040039F3 RID: 14835
	private BufferUsageHint bufferUsageHint_0;

	// Token: 0x040039F4 RID: 14836
	private static readonly int int_2 = (int)typeof(TItem).GetField("Stride", BindingFlags.Static | BindingFlags.Public).GetValue(null);

	// Token: 0x040039F5 RID: 14837
	private static readonly Action action_0 = (Action)Delegate.CreateDelegate(typeof(Action), null, typeof(TItem).GetMethod("Bind", BindingFlags.Static | BindingFlags.Public));

	// Token: 0x040039F6 RID: 14838
	protected bool bool_0;
}
