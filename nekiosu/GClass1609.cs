using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using OpenTK.Graphics.ES20;
using osu_ui;

// Token: 0x02000C68 RID: 3176
public sealed class GClass1609 : IDisposable
{
	// Token: 0x060054C7 RID: 21703 RVA: 0x00213D9C File Offset: 0x00211F9C
	internal GClass1609(string string_1, byte[] byte_0, ShaderType shaderType_1)
	{
		this.string_0 = string_1;
		this.shaderType_0 = shaderType_1;
		this.list_0.Add(this.method_0(byte_0));
		this.list_0.RemoveAll((string string_0) => string.IsNullOrEmpty(string_0));
		if (this.list_0.Count != 0)
		{
			this.bool_0 = true;
		}
	}

	// Token: 0x060054C8 RID: 21704 RVA: 0x00213E3C File Offset: 0x0021203C
	private string method_0(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			return null;
		}
		MemoryStream memoryStream = new MemoryStream(byte_0);
		string result;
		try
		{
			StreamReader streamReader = new StreamReader(memoryStream);
			try
			{
				string text = string.Empty;
				while (streamReader.Peek() != -1)
				{
					string text2 = streamReader.ReadLine();
					Match match = this.regex_0.Match(text2);
					if (match.Success)
					{
						string text3 = match.Groups[1].Value.Trim();
						this.list_0.Add(this.method_0(ResourcesStore.ResourceManager.GetObject(text3.Replace('.', '_')) as byte[]));
					}
					else
					{
						text = text + "\n" + text2;
					}
				}
				result = text;
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x060054C9 RID: 21705 RVA: 0x00213F10 File Offset: 0x00212110
	internal bool method_1()
	{
		if (!this.bool_0)
		{
			return false;
		}
		if (this.int_0 == -1)
		{
			this.int_0 = GL.CreateShader(this.shaderType_0);
		}
		int[] array = new int[this.list_0.Count];
		for (int i = 0; i < this.list_0.Count; i++)
		{
			array[i] = this.list_0[i].Length;
		}
		GL.ShaderSource(this, this.list_0.Count, this.list_0.ToArray(), array);
		GL.CompileShader(this);
		int num = 0;
		GL.GetShader(this, 35713, ref num);
		this.bool_1 = (num == 1);
		GL.GetShaderInfoLog(this);
		if (!this.bool_1)
		{
			this.method_2(true);
		}
		return this.bool_1;
	}

	// Token: 0x060054CA RID: 21706 RVA: 0x0003A26C File Offset: 0x0003846C
	public static implicit operator int(GClass1609 gclass1609_0)
	{
		return gclass1609_0.int_0;
	}

	// Token: 0x060054CB RID: 21707 RVA: 0x0003A274 File Offset: 0x00038474
	public void Dispose()
	{
		this.method_2(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x0003A283 File Offset: 0x00038483
	protected void method_2(bool bool_2)
	{
		if (bool_2 && this.int_0 != -1)
		{
			GL.DeleteShader(this);
			this.bool_1 = false;
			this.int_0 = -1;
		}
	}

	// Token: 0x04004312 RID: 17170
	internal StringBuilder stringBuilder_0 = new StringBuilder();

	// Token: 0x04004313 RID: 17171
	internal string string_0;

	// Token: 0x04004314 RID: 17172
	internal bool bool_0;

	// Token: 0x04004315 RID: 17173
	internal bool bool_1;

	// Token: 0x04004316 RID: 17174
	internal ShaderType shaderType_0;

	// Token: 0x04004317 RID: 17175
	private int int_0 = -1;

	// Token: 0x04004318 RID: 17176
	private List<string> list_0 = new List<string>();

	// Token: 0x04004319 RID: 17177
	private Regex regex_0 = new Regex("^\\s*#\\s*include\\s+[\"<](.*)[\">]");

	// Token: 0x02000C69 RID: 3177
	[Serializable]
	public sealed class GClass1610
	{
		// Token: 0x0400431A RID: 17178
		public static readonly GClass1609.GClass1610 instance = new GClass1609.GClass1610();

		// Token: 0x0400431B RID: 17179
		public static Predicate<string> predicate;
	}
}
