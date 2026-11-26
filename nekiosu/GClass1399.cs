using System;
using System.Collections.Generic;
using System.Text;
using OpenTK.Graphics.ES20;

// Token: 0x02000ABE RID: 2750
public sealed class GClass1399 : IDisposable
{
	// Token: 0x06004C4D RID: 19533 RVA: 0x00035565 File Offset: 0x00033765
	internal GClass1399(string string_1)
	{
		this.string_0 = string_1;
		this.gclass608_0 = new GClass608(this);
	}

	// Token: 0x06004C4E RID: 19534 RVA: 0x00035592 File Offset: 0x00033792
	internal GClass1399(string string_1, List<GClass1609> list_1) : this(string_1)
	{
		this.method_1(list_1);
	}

	// Token: 0x06004C4F RID: 19535 RVA: 0x001EB05C File Offset: 0x001E925C
	~GClass1399()
	{
		GClass1187.gclass621_0.Schedule(delegate()
		{
			this.method_0(false);
		}, false);
	}

	// Token: 0x06004C50 RID: 19536 RVA: 0x000355A2 File Offset: 0x000337A2
	public void Dispose()
	{
		this.method_0(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004C51 RID: 19537 RVA: 0x000355B1 File Offset: 0x000337B1
	protected void method_0(bool bool_2)
	{
		if (this.bool_0)
		{
			this.method_3();
			GL.DeleteProgram(this);
			this.bool_0 = false;
			this.int_0 = -1;
			GClass1399.list_0.Remove(this);
		}
	}

	// Token: 0x06004C52 RID: 19538 RVA: 0x001EB09C File Offset: 0x001E929C
	internal void method_1(List<GClass1609> list_1)
	{
		list_1.RemoveAll(new Predicate<GClass1609>(GClass1399.GClass1400.instance.method_0));
		this.gclass608_0.method_3();
		this.stringBuilder_0.Clear();
		if (this.int_0 != -1)
		{
			this.method_0(true);
		}
		if (list_1.Count == 0)
		{
			return;
		}
		this.int_0 = GL.CreateProgram();
		for (int i = 0; i < list_1.Count; i++)
		{
			GL.AttachShader(this, list_1[i]);
		}
		GL.BindAttribLocation(this, 0, "m_Position");
		GL.BindAttribLocation(this, 1, "m_Colour");
		GL.BindAttribLocation(this, 2, "m_TexCoord");
		GL.BindAttribLocation(this, 3, "m_Time");
		GL.BindAttribLocation(this, 4, "m_Direction");
		GL.LinkProgram(this);
		int num = 0;
		GL.GetProgram(this, 35714, ref num);
		string programInfoLog = GL.GetProgramInfoLog(this);
		this.stringBuilder_0.AppendLine(string.Format("----------------------{0}", this.string_0));
		this.stringBuilder_0.AppendLine(string.Format("Linked: {0}", num == 1));
		if (num == 0)
		{
			this.stringBuilder_0.AppendLine("Log:");
			this.stringBuilder_0.AppendLine(programInfoLog);
		}
		for (int j = 0; j < list_1.Count; j++)
		{
			GL.DetachShader(this, list_1[j]);
		}
		this.bool_0 = (num == 1);
		if (!this.bool_0)
		{
			return;
		}
		int num2 = 0;
		GL.GetProgram(this, 35718, ref num2);
		for (int k = 0; k < num2; k++)
		{
			int num3 = 0;
			int num4 = 0;
			StringBuilder stringBuilder = new StringBuilder(100);
			ActiveUniformType activeUniformType_;
			GL.GetActiveUniform(this, k, 100, ref num4, ref num3, ref activeUniformType_, stringBuilder);
			this.gclass608_0.method_4(new GClass1611
			{
				string_0 = stringBuilder.ToString(),
				int_0 = GL.GetUniformLocation(this, stringBuilder.ToString()),
				type_0 = GClass1611.smethod_0(activeUniformType_.ToString()),
				activeUniformType_0 = activeUniformType_
			});
		}
		foreach (KeyValuePair<string, object> keyValuePair in GClass1399.dictionary_0)
		{
			if (this.gclass608_0.method_5(keyValuePair.Key))
			{
				this.gclass608_0[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		GClass1399.list_0.Add(this);
	}

	// Token: 0x06004C53 RID: 19539 RVA: 0x001EB360 File Offset: 0x001E9560
	internal void method_2()
	{
		if (!this.bool_1 && this.bool_0)
		{
			GL.UseProgram(this);
			this.int_1 = GClass1399.int_2;
			GClass1399.int_2 = this;
			this.gclass608_0.method_2();
			this.bool_1 = true;
		}
	}

	// Token: 0x06004C54 RID: 19540 RVA: 0x000355E6 File Offset: 0x000337E6
	internal void method_3()
	{
		if (this.bool_1)
		{
			GL.UseProgram(this.int_1);
			GClass1399.int_2 = this.int_1;
			this.bool_1 = false;
		}
	}

	// Token: 0x06004C55 RID: 19541 RVA: 0x001EB3B0 File Offset: 0x001E95B0
	public static void smethod_0(string string_1, object object_0)
	{
		GClass1399.dictionary_0[string_1] = object_0;
		for (int i = 0; i < GClass1399.list_0.Count; i++)
		{
			if (GClass1399.list_0[i].gclass608_0.method_5(string_1))
			{
				GClass1399.list_0[i].gclass608_0[string_1] = object_0;
			}
		}
	}

	// Token: 0x06004C56 RID: 19542 RVA: 0x0003560D File Offset: 0x0003380D
	public static implicit operator int(GClass1399 gclass1399_0)
	{
		return gclass1399_0.int_0;
	}

	// Token: 0x040038C5 RID: 14533
	internal GClass608 gclass608_0;

	// Token: 0x040038C6 RID: 14534
	internal StringBuilder stringBuilder_0 = new StringBuilder();

	// Token: 0x040038C7 RID: 14535
	internal bool bool_0;

	// Token: 0x040038C8 RID: 14536
	internal bool bool_1;

	// Token: 0x040038C9 RID: 14537
	private string string_0;

	// Token: 0x040038CA RID: 14538
	private int int_0 = -1;

	// Token: 0x040038CB RID: 14539
	private int int_1;

	// Token: 0x040038CC RID: 14540
	private static int int_2 = 0;

	// Token: 0x040038CD RID: 14541
	private static List<GClass1399> list_0 = new List<GClass1399>();

	// Token: 0x040038CE RID: 14542
	private static Dictionary<string, object> dictionary_0 = new Dictionary<string, object>();

	// Token: 0x02000ABF RID: 2751
	[Serializable]
	public sealed class GClass1400
	{
		// Token: 0x06004C59 RID: 19545 RVA: 0x0003563A File Offset: 0x0003383A
		internal bool method_0(GClass1609 gclass1609_0)
		{
			return gclass1609_0 == null;
		}

		// Token: 0x040038CF RID: 14543
		public static readonly GClass1399.GClass1400 instance = new GClass1399.GClass1400();

		// Token: 0x040038D0 RID: 14544
		public static Predicate<GClass1609> predicate;
	}
}
