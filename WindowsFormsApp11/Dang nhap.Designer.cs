namespace WindowsFormsApp11
{
    partial class Dangnhap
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_Tendangnhap = new System.Windows.Forms.TextBox();
            this.textBox_Matkhau = new System.Windows.Forms.TextBox();
            this.button_Dangnhap = new System.Windows.Forms.Button();
            this.button_Huy = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(95, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên đăng nhập";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(95, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mật khẩu";
            // 
            // textBox_Tendangnhap
            // 
            this.textBox_Tendangnhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Tendangnhap.Location = new System.Drawing.Point(278, 107);
            this.textBox_Tendangnhap.Name = "textBox_Tendangnhap";
            this.textBox_Tendangnhap.Size = new System.Drawing.Size(203, 27);
            this.textBox_Tendangnhap.TabIndex = 2;
            // 
            // textBox_Matkhau
            // 
            this.textBox_Matkhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Matkhau.Location = new System.Drawing.Point(278, 173);
            this.textBox_Matkhau.Name = "textBox_Matkhau";
            this.textBox_Matkhau.Size = new System.Drawing.Size(203, 27);
            this.textBox_Matkhau.TabIndex = 3;
            this.textBox_Matkhau.UseSystemPasswordChar = true;
            // 
            // button_Dangnhap
            // 
            this.button_Dangnhap.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_Dangnhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Dangnhap.Location = new System.Drawing.Point(99, 265);
            this.button_Dangnhap.Name = "button_Dangnhap";
            this.button_Dangnhap.Size = new System.Drawing.Size(119, 31);
            this.button_Dangnhap.TabIndex = 4;
            this.button_Dangnhap.Text = "Đăng nhập";
            this.button_Dangnhap.UseVisualStyleBackColor = false;
            this.button_Dangnhap.Click += new System.EventHandler(this.button_Dangnhap_Click);
            // 
            // button_Huy
            // 
            this.button_Huy.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_Huy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button_Huy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Huy.Location = new System.Drawing.Point(406, 265);
            this.button_Huy.Name = "button_Huy";
            this.button_Huy.Size = new System.Drawing.Size(75, 31);
            this.button_Huy.TabIndex = 5;
            this.button_Huy.Text = "Hủy";
            this.button_Huy.UseVisualStyleBackColor = false;
            this.button_Huy.Click += new System.EventHandler(this.button_Huy_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(626, 74);
            this.panel1.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(202, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(234, 29);
            this.label3.TabIndex = 0;
            this.label3.Text = "QUẢN LÝ THƯ VIỆN";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // Dangnhap
            // 
            this.AcceptButton = this.button_Dangnhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.CancelButton = this.button_Huy;
            this.ClientSize = new System.Drawing.Size(627, 356);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button_Huy);
            this.Controls.Add(this.button_Dangnhap);
            this.Controls.Add(this.textBox_Matkhau);
            this.Controls.Add(this.textBox_Tendangnhap);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Dangnhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập";
            this.Load += new System.EventHandler(this.Dangnhap_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_Tendangnhap;
        private System.Windows.Forms.TextBox textBox_Matkhau;
        private System.Windows.Forms.Button button_Dangnhap;
        private System.Windows.Forms.Button button_Huy;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
    }
}

