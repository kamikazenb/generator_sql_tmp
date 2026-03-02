namespace generator_sql_tmp_app;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        rtbInput = new System.Windows.Forms.RichTextBox();
        rtbOutput = new System.Windows.Forms.RichTextBox();
        splitContainer1 = new System.Windows.Forms.SplitContainer();
        tableLayoutPanel1.SuspendLayout();
        tableLayoutPanel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
        splitContainer1.Panel1.SuspendLayout();
        splitContainer1.Panel2.SuspendLayout();
        splitContainer1.SuspendLayout();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 1;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
        tableLayoutPanel1.Controls.Add(rtbInput, 0, 0);
        tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.Size = new System.Drawing.Size(754, 368);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // tableLayoutPanel2
        // 
        tableLayoutPanel2.ColumnCount = 3;
        tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
        tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
        tableLayoutPanel2.Controls.Add(button1, 2, 0);
        tableLayoutPanel2.Controls.Add(button2, 1, 0);
        tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel2.Location = new System.Drawing.Point(3, 331);
        tableLayoutPanel2.Name = "tableLayoutPanel2";
        tableLayoutPanel2.RowCount = 1;
        tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel2.Size = new System.Drawing.Size(748, 34);
        tableLayoutPanel2.TabIndex = 0;
        // 
        // button1
        // 
        button1.Dock = System.Windows.Forms.DockStyle.Fill;
        button1.Location = new System.Drawing.Point(666, 3);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(79, 28);
        button1.TabIndex = 0;
        button1.Text = "Convert";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Dock = System.Windows.Forms.DockStyle.Fill;
        button2.Location = new System.Drawing.Point(581, 3);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(79, 28);
        button2.TabIndex = 1;
        button2.Text = "Help";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // rtbInput
        // 
        rtbInput.Dock = System.Windows.Forms.DockStyle.Fill;
        rtbInput.Location = new System.Drawing.Point(3, 3);
        rtbInput.Name = "rtbInput";
        rtbInput.Size = new System.Drawing.Size(748, 322);
        rtbInput.TabIndex = 1;
        rtbInput.Text = "";
        rtbInput.WordWrap = false;
        // 
        // rtbOutput
        // 
        rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
        rtbOutput.Location = new System.Drawing.Point(0, 0);
        rtbOutput.Name = "rtbOutput";
        rtbOutput.ReadOnly = true;
        rtbOutput.Size = new System.Drawing.Size(754, 368);
        rtbOutput.TabIndex = 2;
        rtbOutput.Text = "";
        rtbOutput.WordWrap = false;
        // 
        // splitContainer1
        // 
        splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
        splitContainer1.Location = new System.Drawing.Point(0, 0);
        splitContainer1.Name = "splitContainer1";
        splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
        // 
        // splitContainer1.Panel1
        // 
        splitContainer1.Panel1.Controls.Add(tableLayoutPanel1);
        // 
        // splitContainer1.Panel2
        // 
        splitContainer1.Panel2.Controls.Add(rtbOutput);
        splitContainer1.Size = new System.Drawing.Size(758, 748);
        splitContainer1.SplitterDistance = 372;
        splitContainer1.TabIndex = 1;
        splitContainer1.Text = "splitContainer1";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(758, 748);
        Controls.Add(splitContainer1);
        Icon = ((System.Drawing.Icon)resources.GetObject("$this.Icon"));
        Text = "Generátor SQL ";
        tableLayoutPanel1.ResumeLayout(false);
        tableLayoutPanel2.ResumeLayout(false);
        splitContainer1.Panel1.ResumeLayout(false);
        splitContainer1.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
        splitContainer1.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button2;

    private System.Windows.Forms.SplitContainer splitContainer1;

    private System.Windows.Forms.RichTextBox rtbOutput;

    private System.Windows.Forms.RichTextBox rtbInput;

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

    #endregion
}