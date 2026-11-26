using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

// Token: 0x0200096C RID: 2412
public class TextInputControl : UserControl
{
	// Token: 0x170002DB RID: 731
	// (get) Token: 0x060043F1 RID: 17393 RVA: 0x000309E4 File Offset: 0x0002EBE4
	// (set) Token: 0x060043F2 RID: 17394 RVA: 0x000309F1 File Offset: 0x0002EBF1
	public override string Text
	{
		get
		{
			return this.TextBox.Text;
		}
		set
		{
			this.TextBox.Text = value;
			if (this.TextBox.Text.Length >= 1)
			{
				this.TextBox.SelectionStart = this.TextBox.Text.Length;
			}
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x060043F3 RID: 17395 RVA: 0x00030A2D File Offset: 0x0002EC2D
	public override bool Focused
	{
		get
		{
			return base.Focused || this.TextBox.Focused;
		}
	}

	// Token: 0x060043F4 RID: 17396 RVA: 0x001BA360 File Offset: 0x001B8560
	internal TextInputControl(GClass1414 gclass1414_1)
	{
		this.InitializeComponent();
		this.gclass1414_0 = gclass1414_1;
		this.TextBox.Font = new Font(GClass1417.smethod_12((GEnum272)0), gclass1414_1.gclass1367_0.method_64() * 1.14f);
		this.method_1();
		this.TextBox.ReadOnly = true;
		this.TextBox.KeyDown += this.TextBox_KeyDown;
		this.TextBox.KeyUp += this.TextBox_KeyUp;
		this.TextBox.method_1(delegate(string string_1)
		{
			if (this.gdelegate129_0 != null)
			{
				this.gdelegate129_0(string_1);
			}
		});
		this.TextBox.method_2(new GDelegate128(this.method_0));
	}

	// Token: 0x060043F5 RID: 17397 RVA: 0x00030A44 File Offset: 0x0002EC44
	private void method_0(bool bool_1)
	{
		if (bool_1)
		{
			if (this.gdelegate130_1 != null)
			{
				this.gdelegate130_1();
				return;
			}
		}
		else if (this.gdelegate130_0 != null)
		{
			this.gdelegate130_0();
		}
	}

	// Token: 0x060043F6 RID: 17398 RVA: 0x001BA418 File Offset: 0x001B8618
	internal void method_1()
	{
		float num = this.gclass1414_0.gclass1367_0.gstruct84_9.X * GClass1187.gclass1433_0.method_2();
		base.Size = new Size((int)num, 0);
		base.Location = new Point((int)(this.gclass1414_0.gclass1367_0.method_26().X * GClass1187.gclass1433_0.method_2()), (int)(this.gclass1414_0.gclass1367_0.method_26().Y * GClass1187.gclass1433_0.method_2()) + 5000);
	}

	// Token: 0x060043F7 RID: 17399 RVA: 0x00030A70 File Offset: 0x0002EC70
	internal bool method_2()
	{
		return !this.TextBox.ReadOnly;
	}

	// Token: 0x060043F8 RID: 17400 RVA: 0x00030A80 File Offset: 0x0002EC80
	internal void method_3(bool bool_1)
	{
		if (!this.TextBox.IsDisposed)
		{
			this.TextBox.ReadOnly = !bool_1;
			if (bool_1)
			{
				GClass1328.smethod_29(this);
				return;
			}
			GClass1328.smethod_30(this);
		}
	}

	// Token: 0x060043F9 RID: 17401 RVA: 0x001BA4A8 File Offset: 0x001B86A8
	private void TextBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Alt && !e.Control)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode <= Keys.O)
			{
				if (keyCode - Keys.D <= 2 || keyCode == Keys.H || keyCode == Keys.O)
				{
					return;
				}
			}
			else
			{
				if (keyCode == Keys.T || keyCode - Keys.V <= 1)
				{
					return;
				}
				if (keyCode == Keys.F4)
				{
					return;
				}
			}
			e.SuppressKeyPress = true;
			return;
		}
		if (!this.method_2())
		{
			return;
		}
		if (this.keyEventHandler_0 != null)
		{
			this.keyEventHandler_0(sender, e);
		}
		if (e.Control && e.Alt && e.KeyValue >= 48 && e.KeyValue <= 57)
		{
			return;
		}
		if (e.Control && e.KeyCode == Keys.Back)
		{
			if (this.Text.Length > 0 && this.TextBox.SelectionLength == 0)
			{
				int num = Math.Max(0, this.TextBox.SelectionStart);
				int num2 = num;
				while (num2 > 0 && char.IsWhiteSpace(this.Text[num2 - 1]))
				{
					num2--;
				}
				while (num2 > 0 && !char.IsWhiteSpace(this.Text[num2 - 1]))
				{
					num2--;
				}
				this.Text = this.Text.Remove(num2, num - num2);
				this.TextBox.SelectionStart = num2;
				this.gclass1414_0.UpdateCaret();
			}
			e.SuppressKeyPress = true;
			return;
		}
		if (e.Control && !e.Alt && e.KeyCode == Keys.O)
		{
			e.SuppressKeyPress = true;
			return;
		}
		if (e.Shift && e.KeyCode == Keys.Delete)
		{
			e.SuppressKeyPress = true;
			return;
		}
		if (e.KeyCode != Keys.Left)
		{
			if (e.KeyCode != Keys.Right)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode <= Keys.Up)
				{
					if (keyCode == Keys.Return || keyCode == Keys.Escape || keyCode == Keys.Up)
					{
						goto IL_294;
					}
				}
				else if (keyCode <= Keys.F5)
				{
					if (keyCode == Keys.Down || keyCode == Keys.F5)
					{
						goto IL_294;
					}
				}
				else
				{
					if (keyCode == Keys.F10)
					{
						goto IL_294;
					}
					if (keyCode == Keys.F12)
					{
						goto IL_294;
					}
				}
				keyCode = e.KeyCode;
				if (keyCode != Keys.Back)
				{
					if (keyCode - Keys.ShiftKey <= 1)
					{
						return;
					}
					if (keyCode != Keys.Delete)
					{
						if (this.method_2())
						{
							if (DateTime.Now.Month == 4 && DateTime.Now.Day == 1)
							{
								GClass1519.smethod_23(string.Format("key-smash-{0}", GClass1545.smethod_1(1, 5)), 100, (GEnum199)3, false);
								return;
							}
							GClass1519.smethod_25(new string[]
							{
								string.Format("key-press-{0}", GClass1545.smethod_1(1, 5)),
								"key-press"
							});
						}
						return;
					}
				}
				GClass1519.smethod_23("key-delete", 100, (GEnum199)3, false);
				return;
				IL_294:
				e.SuppressKeyPress = true;
				return;
			}
		}
		if (this.bool_0)
		{
			e.SuppressKeyPress = true;
			return;
		}
		GClass1519.smethod_23("key-movement", 100, (GEnum199)3, false);
	}

	// Token: 0x060043FA RID: 17402 RVA: 0x00030AAE File Offset: 0x0002ECAE
	private void TextBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (this.gdelegate130_2 != null)
		{
			this.gdelegate130_2();
		}
	}

	// Token: 0x060043FB RID: 17403 RVA: 0x001BA770 File Offset: 0x001B8970
	internal void method_4(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x060043FC RID: 17404 RVA: 0x001BA7A8 File Offset: 0x001B89A8
	internal void method_5(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x060043FD RID: 17405 RVA: 0x001BA7E0 File Offset: 0x001B89E0
	internal void method_6(GDelegate129 gdelegate129_1)
	{
		GDelegate129 gdelegate = this.gdelegate129_0;
		GDelegate129 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate129 value = (GDelegate129)Delegate.Combine(gdelegate2, gdelegate129_1);
			gdelegate = Interlocked.CompareExchange<GDelegate129>(ref this.gdelegate129_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x001BA818 File Offset: 0x001B8A18
	internal void method_7(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060043FF RID: 17407 RVA: 0x001BA850 File Offset: 0x001B8A50
	internal void method_8(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = this.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004400 RID: 17408 RVA: 0x001BA888 File Offset: 0x001B8A88
	internal void method_9(GDelegate130 gdelegate130_3)
	{
		GDelegate130 gdelegate = this.gdelegate130_2;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_3);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004401 RID: 17409 RVA: 0x00030AC3 File Offset: 0x0002ECC3
	private void TextBox_Leave(object sender, EventArgs e)
	{
		GClass1328.smethod_31(true);
	}

	// Token: 0x06004402 RID: 17410 RVA: 0x001BA8C0 File Offset: 0x001B8AC0
	protected override void OnGotFocus(EventArgs e)
	{
		this.TextBox.Focus();
		if (this.TextBox.Text.Length >= 1)
		{
			this.TextBox.SelectionStart = this.TextBox.Text.Length;
		}
		base.OnGotFocus(e);
	}

	// Token: 0x06004403 RID: 17411 RVA: 0x001BA910 File Offset: 0x001B8B10
	private void TextBox_TextChanged(object sender, EventArgs e)
	{
		if (this.method_2() && !(this.TextBox.Text == this.string_0))
		{
			EventHandler eventHandler = this.eventHandler_0;
			if (eventHandler != null)
			{
				eventHandler(null, null);
			}
			this.string_0 = this.TextBox.Text;
		}
	}

	// Token: 0x06004404 RID: 17412 RVA: 0x001BA964 File Offset: 0x001B8B64
	public void method_10(KeyEventHandler keyEventHandler_1)
	{
		KeyEventHandler keyEventHandler = this.keyEventHandler_0;
		KeyEventHandler keyEventHandler2;
		do
		{
			keyEventHandler2 = keyEventHandler;
			KeyEventHandler value = (KeyEventHandler)Delegate.Combine(keyEventHandler2, keyEventHandler_1);
			keyEventHandler = Interlocked.CompareExchange<KeyEventHandler>(ref this.keyEventHandler_0, value, keyEventHandler2);
		}
		while (keyEventHandler != keyEventHandler2);
	}

	// Token: 0x06004405 RID: 17413 RVA: 0x001BA99C File Offset: 0x001B8B9C
	public void method_11(KeyEventHandler keyEventHandler_1)
	{
		KeyEventHandler keyEventHandler = this.keyEventHandler_0;
		KeyEventHandler keyEventHandler2;
		do
		{
			keyEventHandler2 = keyEventHandler;
			KeyEventHandler value = (KeyEventHandler)Delegate.Remove(keyEventHandler2, keyEventHandler_1);
			keyEventHandler = Interlocked.CompareExchange<KeyEventHandler>(ref this.keyEventHandler_0, value, keyEventHandler2);
		}
		while (keyEventHandler != keyEventHandler2);
	}

	// Token: 0x06004406 RID: 17414 RVA: 0x00030ACC File Offset: 0x0002ECCC
	protected override void Dispose(bool disposing)
	{
		GClass1328.smethod_30(this);
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06004407 RID: 17415 RVA: 0x001BA9D4 File Offset: 0x001B8BD4
	private void InitializeComponent()
	{
		this.TextBox = new GClass1255();
		base.SuspendLayout();
		this.TextBox.BorderStyle = BorderStyle.None;
		this.TextBox.CausesValidation = false;
		this.TextBox.Cursor = Cursors.Arrow;
		this.TextBox.Dock = DockStyle.Fill;
		this.TextBox.HideSelection = false;
		this.TextBox.Location = new Point(0, 0);
		this.TextBox.Name = "TextBox";
		this.TextBox.Size = new Size(227, 20);
		this.TextBox.TabIndex = 0;
		this.TextBox.TabStop = false;
		this.TextBox.WordWrap = false;
		this.TextBox.TextChanged += this.TextBox_TextChanged;
		this.TextBox.Leave += this.TextBox_Leave;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.CausesValidation = false;
		base.Controls.Add(this.TextBox);
		base.Location = new Point(0, 0);
		base.Name = "TextInputControl";
		base.Size = new Size(227, 20);
		base.PreviewKeyDown += delegate(object sender, PreviewKeyDownEventArgs e)
		{
			if (e.KeyData == Keys.Tab)
			{
				e.IsInputKey = false;
			}
		};
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040031D6 RID: 12758
	private EventHandler eventHandler_0;

	// Token: 0x040031D7 RID: 12759
	private GDelegate129 gdelegate129_0;

	// Token: 0x040031D8 RID: 12760
	private GDelegate130 gdelegate130_0;

	// Token: 0x040031D9 RID: 12761
	private GDelegate130 gdelegate130_1;

	// Token: 0x040031DA RID: 12762
	private GDelegate130 gdelegate130_2;

	// Token: 0x040031DB RID: 12763
	private string string_0;

	// Token: 0x040031DC RID: 12764
	private KeyEventHandler keyEventHandler_0;

	// Token: 0x040031DD RID: 12765
	internal GClass1414 gclass1414_0;

	// Token: 0x040031DE RID: 12766
	internal bool bool_0;

	// Token: 0x040031DF RID: 12767
	private IContainer icontainer_0;

	// Token: 0x040031E0 RID: 12768
	internal GClass1255 TextBox;
}
