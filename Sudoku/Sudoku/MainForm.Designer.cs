namespace Sudoku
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnCreate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.rbtnLevel1 = new System.Windows.Forms.RadioButton();
            this.rbtnLevel2 = new System.Windows.Forms.RadioButton();
            this.rbtnLevel3 = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txbModelCounter = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txbFileName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbStatus = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCreate.ForeColor = System.Drawing.Color.Blue;
            this.btnCreate.Location = new System.Drawing.Point(140, 284);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(197, 41);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "生成";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(55, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "选择难度：";
            // 
            // rbtnLevel1
            // 
            this.rbtnLevel1.AutoSize = true;
            this.rbtnLevel1.BackColor = System.Drawing.Color.Transparent;
            this.rbtnLevel1.Checked = true;
            this.rbtnLevel1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbtnLevel1.ForeColor = System.Drawing.Color.Lime;
            this.rbtnLevel1.Location = new System.Drawing.Point(24, 26);
            this.rbtnLevel1.Name = "rbtnLevel1";
            this.rbtnLevel1.Size = new System.Drawing.Size(164, 16);
            this.rbtnLevel1.TabIndex = 4;
            this.rbtnLevel1.TabStop = true;
            this.rbtnLevel1.Text = "初级 （32 - 39 个空）";
            this.rbtnLevel1.UseVisualStyleBackColor = false;
            // 
            // rbtnLevel2
            // 
            this.rbtnLevel2.AutoSize = true;
            this.rbtnLevel2.BackColor = System.Drawing.Color.Transparent;
            this.rbtnLevel2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbtnLevel2.Location = new System.Drawing.Point(24, 59);
            this.rbtnLevel2.Name = "rbtnLevel2";
            this.rbtnLevel2.Size = new System.Drawing.Size(164, 16);
            this.rbtnLevel2.TabIndex = 4;
            this.rbtnLevel2.Text = "中级 （40 - 49 个空）";
            this.rbtnLevel2.UseVisualStyleBackColor = false;
            // 
            // rbtnLevel3
            // 
            this.rbtnLevel3.AutoSize = true;
            this.rbtnLevel3.BackColor = System.Drawing.Color.Transparent;
            this.rbtnLevel3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbtnLevel3.ForeColor = System.Drawing.Color.Fuchsia;
            this.rbtnLevel3.Location = new System.Drawing.Point(24, 90);
            this.rbtnLevel3.Name = "rbtnLevel3";
            this.rbtnLevel3.Size = new System.Drawing.Size(164, 16);
            this.rbtnLevel3.TabIndex = 4;
            this.rbtnLevel3.Text = "高级 （50 - 59 个空）";
            this.rbtnLevel3.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(55, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "题目数量：";
            // 
            // txbModelCounter
            // 
            this.txbModelCounter.BackColor = System.Drawing.Color.White;
            this.txbModelCounter.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txbModelCounter.Location = new System.Drawing.Point(140, 187);
            this.txbModelCounter.Name = "txbModelCounter";
            this.txbModelCounter.Size = new System.Drawing.Size(100, 23);
            this.txbModelCounter.TabIndex = 5;
            this.txbModelCounter.Text = "1";
            this.txbModelCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(27, 229);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "选择保存目录：";
            // 
            // txbFileName
            // 
            this.txbFileName.BackColor = System.Drawing.Color.White;
            this.txbFileName.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txbFileName.Location = new System.Drawing.Point(140, 229);
            this.txbFileName.Name = "txbFileName";
            this.txbFileName.Size = new System.Drawing.Size(164, 23);
            this.txbFileName.TabIndex = 5;
            this.txbFileName.Text = "D:\\\\JiuGongGe.CSV";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.Firebrick;
            this.label4.Location = new System.Drawing.Point(11, 363);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(326, 19);
            this.label4.TabIndex = 2;
            this.label4.Text = "注意：每个题目计算需要5分钟左右，请耐心等待。";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.rbtnLevel1);
            this.panel1.Controls.Add(this.rbtnLevel2);
            this.panel1.Controls.Add(this.rbtnLevel3);
            this.panel1.Location = new System.Drawing.Point(149, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 140);
            this.panel1.TabIndex = 6;
            // 
            // lbStatus
            // 
            this.lbStatus.AutoSize = true;
            this.lbStatus.BackColor = System.Drawing.Color.Transparent;
            this.lbStatus.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbStatus.ForeColor = System.Drawing.Color.DarkOrchid;
            this.lbStatus.Location = new System.Drawing.Point(281, 191);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(0, 19);
            this.lbStatus.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(494, 396);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txbFileName);
            this.Controls.Add(this.txbModelCounter);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCreate);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "九宫格数独题目生成器";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbtnLevel1;
        private System.Windows.Forms.RadioButton rbtnLevel2;
        private System.Windows.Forms.RadioButton rbtnLevel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txbModelCounter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txbFileName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbStatus;
    }
}