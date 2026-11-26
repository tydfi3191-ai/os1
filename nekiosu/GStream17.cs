using System;
using System.IO;
using System.Threading;

// Token: 0x0200043C RID: 1084
public sealed class GStream17 : FileStream
{
	// Token: 0x060021C7 RID: 8647 RVA: 0x000B5A50 File Offset: 0x000B3C50
	public GStream17(string string_1) : base(string_1 + "." + DateTime.Now.Ticks.ToString(), FileMode.Create)
	{
		this.string_0 = string_1;
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x060021C8 RID: 8648 RVA: 0x0001B0CB File Offset: 0x000192CB
	// (set) Token: 0x060021C9 RID: 8649 RVA: 0x0001B0D3 File Offset: 0x000192D3
	internal bool Committed { get; private set; }

	// Token: 0x060021CA RID: 8650 RVA: 0x0001B0DC File Offset: 0x000192DC
	private string method_0()
	{
		return base.Name;
	}

	// Token: 0x060021CB RID: 8651 RVA: 0x0001B0E4 File Offset: 0x000192E4
	internal void method_1()
	{
		this.bool_0 = true;
	}

	// Token: 0x060021CC RID: 8652 RVA: 0x000B5A8C File Offset: 0x000B3C8C
	protected override void Dispose(bool disposing)
	{
		if (this.bool_1)
		{
			return;
		}
		this.bool_1 = true;
		if (!this.bool_0 && disposing)
		{
			try
			{
				this.Flush(true);
			}
			catch (Exception)
			{
			}
		}
		base.Dispose(disposing);
		object obj = GStream17.object_0;
		lock (obj)
		{
			if (File.Exists(this.method_0()))
			{
				if (!this.bool_0)
				{
					string text = GClass605.smethod_30(this.string_0);
					try
					{
						Directory.CreateDirectory(Path.GetDirectoryName(text));
					}
					catch
					{
					}
					int num = 1;
					for (;;)
					{
						try
						{
							if (File.Exists(this.string_0))
							{
								File.Replace(this.method_0(), this.string_0, text, true);
							}
							else
							{
								File.Move(this.method_0(), this.string_0);
							}
							this.Committed = true;
							break;
						}
						catch (Exception ex)
						{
							if (num >= 3 || (!(ex is IOException) && !(ex is UnauthorizedAccessException)))
							{
								GClass1479.smethod_3(ex, "file write issue", GEnum206.Runtime);
								if (File.Exists(this.string_0))
								{
									GClass605.smethod_19(this.method_0());
								}
								break;
							}
							Thread.Sleep(100);
						}
						num++;
					}
				}
				else
				{
					GClass605.smethod_19(this.method_0());
				}
			}
		}
	}

	// Token: 0x04001729 RID: 5929
	private static object object_0 = new object();

	// Token: 0x0400172A RID: 5930
	private bool bool_0;

	// Token: 0x0400172B RID: 5931
	private string string_0;

	// Token: 0x0400172C RID: 5932
	private bool bool_1;
}
