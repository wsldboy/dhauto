namespace 大话助手
{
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            label_剩余时间 = new Label();
            groupBox_功能选择 = new GroupBox();
            button_日志 = new Button();
            checkBox_宝宝血法 = new CheckBox();
            checkBox_角色血法 = new CheckBox();
            checkBox_自动进队 = new CheckBox();
            checkBox_医宝宝 = new CheckBox();
            checkBox_修装备 = new CheckBox();
            checkBox_副本同意 = new CheckBox();
            checkBox_自动领双 = new CheckBox();
            checkBox_自动归队 = new CheckBox();
            checkBox_无限自动 = new CheckBox();
            groupBox_功能选择.SuspendLayout();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            listView1.GridLines = true;
            listView1.Location = new Point(13, 15);
            listView1.Name = "listView1";
            listView1.Size = new Size(624, 196);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "序号";
            columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "ID";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 250;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "角色血";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 80;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "角色蓝";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 80;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "宝宝血";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 80;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "宝宝蓝";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 80;
            // 
            // label_剩余时间
            // 
            label_剩余时间.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label_剩余时间.Location = new Point(102, 226);
            label_剩余时间.Name = "label_剩余时间";
            label_剩余时间.Size = new Size(445, 37);
            label_剩余时间.TabIndex = 1;
            label_剩余时间.Text = "登录后解锁功能";
            label_剩余时间.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox_功能选择
            // 
            groupBox_功能选择.Controls.Add(button_日志);
            groupBox_功能选择.Controls.Add(checkBox_宝宝血法);
            groupBox_功能选择.Controls.Add(checkBox_角色血法);
            groupBox_功能选择.Controls.Add(checkBox_自动进队);
            groupBox_功能选择.Controls.Add(checkBox_医宝宝);
            groupBox_功能选择.Controls.Add(checkBox_修装备);
            groupBox_功能选择.Controls.Add(checkBox_副本同意);
            groupBox_功能选择.Controls.Add(checkBox_自动领双);
            groupBox_功能选择.Controls.Add(checkBox_自动归队);
            groupBox_功能选择.Controls.Add(checkBox_无限自动);
            groupBox_功能选择.Location = new Point(9, 266);
            groupBox_功能选择.Name = "groupBox_功能选择";
            groupBox_功能选择.Size = new Size(628, 168);
            groupBox_功能选择.TabIndex = 2;
            groupBox_功能选择.TabStop = false;
            groupBox_功能选择.Text = "功能选择";
            // 
            // button_日志
            // 
            button_日志.Location = new Point(514, 45);
            button_日志.Name = "button_日志";
            button_日志.Size = new Size(81, 34);
            button_日志.TabIndex = 9;
            button_日志.Text = "日志>>";
            button_日志.UseVisualStyleBackColor = true;
            // 
            // checkBox_宝宝血法
            // 
            checkBox_宝宝血法.AutoSize = true;
            checkBox_宝宝血法.Location = new Point(506, 111);
            checkBox_宝宝血法.Name = "checkBox_宝宝血法";
            checkBox_宝宝血法.Size = new Size(108, 28);
            checkBox_宝宝血法.TabIndex = 8;
            checkBox_宝宝血法.Text = "宝宝血法";
            checkBox_宝宝血法.UseVisualStyleBackColor = true;
            // 
            // checkBox_角色血法
            // 
            checkBox_角色血法.AutoSize = true;
            checkBox_角色血法.Location = new Point(385, 111);
            checkBox_角色血法.Name = "checkBox_角色血法";
            checkBox_角色血法.Size = new Size(108, 28);
            checkBox_角色血法.TabIndex = 7;
            checkBox_角色血法.Text = "角色血法";
            checkBox_角色血法.UseVisualStyleBackColor = true;
            // 
            // checkBox_自动进队
            // 
            checkBox_自动进队.AutoSize = true;
            checkBox_自动进队.Location = new Point(264, 111);
            checkBox_自动进队.Name = "checkBox_自动进队";
            checkBox_自动进队.Size = new Size(108, 28);
            checkBox_自动进队.TabIndex = 6;
            checkBox_自动进队.Text = "自动进队";
            checkBox_自动进队.UseVisualStyleBackColor = true;
            // 
            // checkBox_医宝宝
            // 
            checkBox_医宝宝.AutoSize = true;
            checkBox_医宝宝.Location = new Point(143, 111);
            checkBox_医宝宝.Name = "checkBox_医宝宝";
            checkBox_医宝宝.Size = new Size(90, 28);
            checkBox_医宝宝.TabIndex = 5;
            checkBox_医宝宝.Text = "医宝宝";
            checkBox_医宝宝.UseVisualStyleBackColor = true;
            // 
            // checkBox_修装备
            // 
            checkBox_修装备.AutoSize = true;
            checkBox_修装备.Location = new Point(22, 111);
            checkBox_修装备.Name = "checkBox_修装备";
            checkBox_修装备.Size = new Size(90, 28);
            checkBox_修装备.TabIndex = 4;
            checkBox_修装备.Text = "修装备";
            checkBox_修装备.UseVisualStyleBackColor = true;
            // 
            // checkBox_副本同意
            // 
            checkBox_副本同意.AutoSize = true;
            checkBox_副本同意.Location = new Point(385, 49);
            checkBox_副本同意.Name = "checkBox_副本同意";
            checkBox_副本同意.Size = new Size(108, 28);
            checkBox_副本同意.TabIndex = 3;
            checkBox_副本同意.Text = "副本同意";
            checkBox_副本同意.UseVisualStyleBackColor = true;
            // 
            // checkBox_自动领双
            // 
            checkBox_自动领双.AutoSize = true;
            checkBox_自动领双.Location = new Point(264, 49);
            checkBox_自动领双.Name = "checkBox_自动领双";
            checkBox_自动领双.Size = new Size(108, 28);
            checkBox_自动领双.TabIndex = 2;
            checkBox_自动领双.Text = "自动领双";
            checkBox_自动领双.UseVisualStyleBackColor = true;
            // 
            // checkBox_自动归队
            // 
            checkBox_自动归队.AutoSize = true;
            checkBox_自动归队.Location = new Point(143, 49);
            checkBox_自动归队.Name = "checkBox_自动归队";
            checkBox_自动归队.Size = new Size(108, 28);
            checkBox_自动归队.TabIndex = 1;
            checkBox_自动归队.Text = "自动归队";
            checkBox_自动归队.UseVisualStyleBackColor = true;
            // 
            // checkBox_无限自动
            // 
            checkBox_无限自动.AutoSize = true;
            checkBox_无限自动.Location = new Point(22, 49);
            checkBox_无限自动.Name = "checkBox_无限自动";
            checkBox_无限自动.Size = new Size(108, 28);
            checkBox_无限自动.TabIndex = 0;
            checkBox_无限自动.Text = "无限自动";
            checkBox_无限自动.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(649, 739);
            Controls.Add(label_剩余时间);
            Controls.Add(groupBox_功能选择);
            Controls.Add(listView1);
            Name = "Form1";
            Text = "大话助手-v1.0";
            groupBox_功能选择.ResumeLayout(false);
            groupBox_功能选择.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Label label_剩余时间;
        private GroupBox groupBox_功能选择;
        private CheckBox checkBox_宝宝血法;
        private CheckBox checkBox_角色血法;
        private CheckBox checkBox_自动进队;
        private CheckBox checkBox_医宝宝;
        private CheckBox checkBox_修装备;
        private CheckBox checkBox_副本同意;
        private CheckBox checkBox_自动领双;
        private CheckBox checkBox_自动归队;
        private CheckBox checkBox_无限自动;
        private Button button_日志;
    }
}
