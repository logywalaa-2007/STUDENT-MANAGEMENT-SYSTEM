namespace StudentManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            this.txtNAME = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageCredit = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtMath1 = new System.Windows.Forms.Label();
            this.txtDiscrete = new System.Windows.Forms.Label();
            this.txtPhys = new System.Windows.Forms.Label();
            this.txtIntro = new System.Windows.Forms.Label();
            this.txtEng = new System.Windows.Forms.Label();
            this.txtLogic = new System.Windows.Forms.Label();
            this.txtProg = new System.Windows.Forms.Label();
            this.tabPageGeneral = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.txtGenPhys = new System.Windows.Forms.TextBox();
            this.txtGenProg = new System.Windows.Forms.TextBox();
            this.txtGenMath = new System.Windows.Forms.TextBox();
            this.txtGenIT = new System.Windows.Forms.TextBox();
            this.txtGenIS = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtGradeProgC = new System.Windows.Forms.TextBox();
            this.txtGradeMathC = new System.Windows.Forms.TextBox();
            this.txtGradeDiscreteC = new System.Windows.Forms.TextBox();
            this.txtGradePhysC = new System.Windows.Forms.TextBox();
            this.txtGradeIntroC = new System.Windows.Forms.TextBox();
            this.txtGradeEngC = new System.Windows.Forms.TextBox();
            this.txtGradeLogicC = new System.Windows.Forms.TextBox();
            this.txtGradePhys = new System.Windows.Forms.TextBox();
            this.txtGradeProg = new System.Windows.Forms.TextBox();
            this.txtGradeDiscrete = new System.Windows.Forms.TextBox();
            this.txtGradeIT = new System.Windows.Forms.TextBox();
            this.txtGradeIS = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageCredit.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabPageGeneral.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtNAME
            // 
            this.txtNAME.Location = new System.Drawing.Point(142, 28);
            this.txtNAME.Name = "txtNAME";
            this.txtNAME.Size = new System.Drawing.Size(122, 22);
            this.txtNAME.TabIndex = 0;
            this.txtNAME.TextChanged += new System.EventHandler(this.txtNAME_TextChanged);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(142, 81);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(122, 22);
            this.txtID.TabIndex = 1;
            // 
            // comboBox1
            // 
            this.comboBox1.AllowDrop = true;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "General",
            "Credit"});
            this.comboBox1.Location = new System.Drawing.Point(43, 151);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(138, 26);
            this.comboBox1.TabIndex = 2;
            this.comboBox1.Text = "Status";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageCredit);
            this.tabControl1.Controls.Add(this.tabPageGeneral);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(427, 48);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(456, 390);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPageCredit
            // 
            this.tabPageCredit.Controls.Add(this.tableLayoutPanel1);
            this.tabPageCredit.Location = new System.Drawing.Point(4, 31);
            this.tabPageCredit.Name = "tabPageCredit";
            this.tabPageCredit.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCredit.Size = new System.Drawing.Size(448, 355);
            this.tabPageCredit.TabIndex = 0;
            this.tabPageCredit.Text = "Credit";
            this.tabPageCredit.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.txtMath1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtDiscrete, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtPhys, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtIntro, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtEng, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.txtLogic, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.txtProg, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtGradeProgC, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtGradeMathC, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtGradeDiscreteC, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtGradePhysC, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtGradeIntroC, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtGradeEngC, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.txtGradeLogicC, 1, 6);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(437, 352);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // txtMath1
            // 
            this.txtMath1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtMath1.AutoSize = true;
            this.txtMath1.Location = new System.Drawing.Point(74, 64);
            this.txtMath1.Name = "txtMath1";
            this.txtMath1.Size = new System.Drawing.Size(70, 22);
            this.txtMath1.TabIndex = 1;
            this.txtMath1.Text = "Math 1";
            // 
            // txtDiscrete
            // 
            this.txtDiscrete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtDiscrete.AutoSize = true;
            this.txtDiscrete.Location = new System.Drawing.Point(42, 114);
            this.txtDiscrete.Name = "txtDiscrete";
            this.txtDiscrete.Size = new System.Drawing.Size(133, 22);
            this.txtDiscrete.TabIndex = 2;
            this.txtDiscrete.Text = "Discrete Math";
            // 
            // txtPhys
            // 
            this.txtPhys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPhys.AutoSize = true;
            this.txtPhys.Location = new System.Drawing.Point(69, 164);
            this.txtPhys.Name = "txtPhys";
            this.txtPhys.Size = new System.Drawing.Size(79, 22);
            this.txtPhys.TabIndex = 3;
            this.txtPhys.Text = "Physics";
            // 
            // txtIntro
            // 
            this.txtIntro.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtIntro.AutoSize = true;
            this.txtIntro.Location = new System.Drawing.Point(21, 214);
            this.txtIntro.Name = "txtIntro";
            this.txtIntro.Size = new System.Drawing.Size(175, 22);
            this.txtIntro.TabIndex = 4;
            this.txtIntro.Text = "Intro to Computers";
            // 
            // txtEng
            // 
            this.txtEng.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtEng.AutoSize = true;
            this.txtEng.Location = new System.Drawing.Point(71, 264);
            this.txtEng.Name = "txtEng";
            this.txtEng.Size = new System.Drawing.Size(76, 22);
            this.txtEng.TabIndex = 5;
            this.txtEng.Text = "English";
            // 
            // txtLogic
            // 
            this.txtLogic.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtLogic.AutoSize = true;
            this.txtLogic.Location = new System.Drawing.Point(46, 315);
            this.txtLogic.Name = "txtLogic";
            this.txtLogic.Size = new System.Drawing.Size(126, 22);
            this.txtLogic.TabIndex = 6;
            this.txtLogic.Text = "Logic Design";
            // 
            // txtProg
            // 
            this.txtProg.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtProg.AutoSize = true;
            this.txtProg.Location = new System.Drawing.Point(45, 14);
            this.txtProg.Name = "txtProg";
            this.txtProg.Size = new System.Drawing.Size(127, 22);
            this.txtProg.TabIndex = 0;
            this.txtProg.Text = "Programming";
            this.txtProg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPageGeneral
            // 
            this.tabPageGeneral.Controls.Add(this.tableLayoutPanel2);
            this.tabPageGeneral.Location = new System.Drawing.Point(4, 31);
            this.tabPageGeneral.Name = "tabPageGeneral";
            this.tabPageGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGeneral.Size = new System.Drawing.Size(448, 355);
            this.tabPageGeneral.TabIndex = 1;
            this.tabPageGeneral.Text = "General";
            this.tabPageGeneral.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.txtGenPhys, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtGenProg, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtGenMath, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.txtGradePhys, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtGradeProg, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtGradeDiscrete, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.txtGradeIT, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtGradeIS, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.txtGenIT, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtGenIS, 0, 4);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(439, 355);
            this.tableLayoutPanel2.TabIndex = 4;
            this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel2_Paint);
            // 
            // txtGenPhys
            // 
            this.txtGenPhys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGenPhys.Location = new System.Drawing.Point(59, 21);
            this.txtGenPhys.Name = "txtGenPhys";
            this.txtGenPhys.Size = new System.Drawing.Size(100, 28);
            this.txtGenPhys.TabIndex = 0;
            this.txtGenPhys.Text = "Physics";
            // 
            // txtGenProg
            // 
            this.txtGenProg.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGenProg.Location = new System.Drawing.Point(45, 92);
            this.txtGenProg.Name = "txtGenProg";
            this.txtGenProg.Size = new System.Drawing.Size(129, 28);
            this.txtGenProg.TabIndex = 1;
            this.txtGenProg.Text = "Programming";
            // 
            // txtGenMath
            // 
            this.txtGenMath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGenMath.Location = new System.Drawing.Point(39, 163);
            this.txtGenMath.Name = "txtGenMath";
            this.txtGenMath.Size = new System.Drawing.Size(141, 28);
            this.txtGenMath.TabIndex = 2;
            this.txtGenMath.Text = "Discrete Math";
            // 
            // txtGenIT
            // 
            this.txtGenIT.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGenIT.Location = new System.Drawing.Point(33, 221);
            this.txtGenIT.Multiline = true;
            this.txtGenIT.Name = "txtGenIT";
            this.txtGenIT.Size = new System.Drawing.Size(153, 54);
            this.txtGenIT.TabIndex = 3;
            this.txtGenIT.Text = "Information technology";
            // 
            // txtGenIS
            // 
            this.txtGenIS.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGenIS.Location = new System.Drawing.Point(37, 288);
            this.txtGenIS.Multiline = true;
            this.txtGenIS.Name = "txtGenIS";
            this.txtGenIS.Size = new System.Drawing.Size(144, 62);
            this.txtGenIS.TabIndex = 4;
            this.txtGenIS.Text = "Information systems";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(815, 483);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 30);
            this.button1.TabIndex = 4;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 18);
            this.label1.TabIndex = 5;
            this.label1.Text = "Student Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 18);
            this.label2.TabIndex = 6;
            this.label2.Text = "Student ID";
            // 
            // txtGradeProgC
            // 
            this.txtGradeProgC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeProgC.Location = new System.Drawing.Point(277, 11);
            this.txtGradeProgC.Name = "txtGradeProgC";
            this.txtGradeProgC.Size = new System.Drawing.Size(100, 28);
            this.txtGradeProgC.TabIndex = 7;
            // 
            // txtGradeMathC
            // 
            this.txtGradeMathC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeMathC.Location = new System.Drawing.Point(277, 61);
            this.txtGradeMathC.Name = "txtGradeMathC";
            this.txtGradeMathC.Size = new System.Drawing.Size(100, 28);
            this.txtGradeMathC.TabIndex = 8;
            // 
            // txtGradeDiscreteC
            // 
            this.txtGradeDiscreteC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeDiscreteC.Location = new System.Drawing.Point(277, 111);
            this.txtGradeDiscreteC.Name = "txtGradeDiscreteC";
            this.txtGradeDiscreteC.Size = new System.Drawing.Size(100, 28);
            this.txtGradeDiscreteC.TabIndex = 9;
            // 
            // txtGradePhysC
            // 
            this.txtGradePhysC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradePhysC.Location = new System.Drawing.Point(277, 161);
            this.txtGradePhysC.Name = "txtGradePhysC";
            this.txtGradePhysC.Size = new System.Drawing.Size(100, 28);
            this.txtGradePhysC.TabIndex = 10;
            // 
            // txtGradeIntroC
            // 
            this.txtGradeIntroC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeIntroC.Location = new System.Drawing.Point(277, 211);
            this.txtGradeIntroC.Name = "txtGradeIntroC";
            this.txtGradeIntroC.Size = new System.Drawing.Size(100, 28);
            this.txtGradeIntroC.TabIndex = 11;
            // 
            // txtGradeEngC
            // 
            this.txtGradeEngC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeEngC.Location = new System.Drawing.Point(277, 261);
            this.txtGradeEngC.Name = "txtGradeEngC";
            this.txtGradeEngC.Size = new System.Drawing.Size(100, 28);
            this.txtGradeEngC.TabIndex = 12;
            // 
            // txtGradeLogicC
            // 
            this.txtGradeLogicC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeLogicC.Location = new System.Drawing.Point(277, 312);
            this.txtGradeLogicC.Name = "txtGradeLogicC";
            this.txtGradeLogicC.Size = new System.Drawing.Size(100, 28);
            this.txtGradeLogicC.TabIndex = 13;
            // 
            // txtGradePhys
            // 
            this.txtGradePhys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradePhys.Location = new System.Drawing.Point(279, 21);
            this.txtGradePhys.Name = "txtGradePhys";
            this.txtGradePhys.Size = new System.Drawing.Size(100, 28);
            this.txtGradePhys.TabIndex = 5;
            // 
            // txtGradeProg
            // 
            this.txtGradeProg.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeProg.Location = new System.Drawing.Point(279, 92);
            this.txtGradeProg.Name = "txtGradeProg";
            this.txtGradeProg.Size = new System.Drawing.Size(100, 28);
            this.txtGradeProg.TabIndex = 6;
            // 
            // txtGradeDiscrete
            // 
            this.txtGradeDiscrete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeDiscrete.Location = new System.Drawing.Point(279, 163);
            this.txtGradeDiscrete.Name = "txtGradeDiscrete";
            this.txtGradeDiscrete.Size = new System.Drawing.Size(100, 28);
            this.txtGradeDiscrete.TabIndex = 7;
            // 
            // txtGradeIT
            // 
            this.txtGradeIT.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeIT.Location = new System.Drawing.Point(279, 234);
            this.txtGradeIT.Name = "txtGradeIT";
            this.txtGradeIT.Size = new System.Drawing.Size(100, 28);
            this.txtGradeIT.TabIndex = 8;
            // 
            // txtGradeIS
            // 
            this.txtGradeIS.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGradeIS.Location = new System.Drawing.Point(279, 305);
            this.txtGradeIS.Name = "txtGradeIS";
            this.txtGradeIS.Size = new System.Drawing.Size(100, 28);
            this.txtGradeIS.TabIndex = 9;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(43, 474);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(174, 39);
            this.button2.TabIndex = 7;
            this.button2.Text = "Exit";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(935, 535);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.txtNAME);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.tabControl1.ResumeLayout(false);
            this.tabPageCredit.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tabPageGeneral.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNAME;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageCredit;
        private System.Windows.Forms.TabPage tabPageGeneral;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label txtProg;
        private System.Windows.Forms.Label txtMath1;
        private System.Windows.Forms.Label txtDiscrete;
        private System.Windows.Forms.Label txtPhys;
        private System.Windows.Forms.Label txtIntro;
        private System.Windows.Forms.Label txtEng;
        private System.Windows.Forms.Label txtLogic;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TextBox txtGenPhys;
        private System.Windows.Forms.TextBox txtGenProg;
        private System.Windows.Forms.TextBox txtGenMath;
        private System.Windows.Forms.TextBox txtGenIT;
        private System.Windows.Forms.TextBox txtGenIS;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtGradeProgC;
        private System.Windows.Forms.TextBox txtGradeMathC;
        private System.Windows.Forms.TextBox txtGradeDiscreteC;
        private System.Windows.Forms.TextBox txtGradePhysC;
        private System.Windows.Forms.TextBox txtGradeIntroC;
        private System.Windows.Forms.TextBox txtGradeEngC;
        private System.Windows.Forms.TextBox txtGradeLogicC;
        private System.Windows.Forms.TextBox txtGradePhys;
        private System.Windows.Forms.TextBox txtGradeProg;
        private System.Windows.Forms.TextBox txtGradeDiscrete;
        private System.Windows.Forms.TextBox txtGradeIT;
        private System.Windows.Forms.TextBox txtGradeIS;
        private System.Windows.Forms.Button button2;
    }
}