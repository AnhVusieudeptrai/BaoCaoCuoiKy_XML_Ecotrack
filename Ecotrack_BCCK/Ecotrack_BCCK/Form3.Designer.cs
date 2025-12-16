namespace Ecotrack_BCCK
{
    partial class User_HD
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tabThamGia = new System.Windows.Forms.TabControl();
            this.tabTG = new System.Windows.Forms.TabPage();
            this.flowHD = new System.Windows.Forms.FlowLayoutPanel();
            this.tabTK = new System.Windows.Forms.TabPage();
            this.btnXuatBaoCao = new System.Windows.Forms.Button();
            this.flowTK = new System.Windows.Forms.FlowLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTenNguoiDung = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabThamGia.SuspendLayout();
            this.tabTG.SuspendLayout();
            this.tabTK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Ecotrack_BCCK.Properties.Resources.Screenshot_2025_12_11_131606;
            this.pictureBox1.Location = new System.Drawing.Point(498, 37);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(363, 86);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // tabThamGia
            // 
            this.tabThamGia.Controls.Add(this.tabTG);
            this.tabThamGia.Controls.Add(this.tabTK);
            this.tabThamGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabThamGia.Location = new System.Drawing.Point(18, 189);
            this.tabThamGia.Name = "tabThamGia";
            this.tabThamGia.SelectedIndex = 0;
            this.tabThamGia.Size = new System.Drawing.Size(1273, 767);
            this.tabThamGia.TabIndex = 3;
            // 
            // tabTG
            // 
            this.tabTG.Controls.Add(this.flowHD);
            this.tabTG.Location = new System.Drawing.Point(4, 38);
            this.tabTG.Name = "tabTG";
            this.tabTG.Padding = new System.Windows.Forms.Padding(3);
            this.tabTG.Size = new System.Drawing.Size(1265, 725);
            this.tabTG.TabIndex = 0;
            this.tabTG.Text = "Tham gia hoạt động";
            this.tabTG.UseVisualStyleBackColor = true;
            // 
            // flowHD
            // 
            this.flowHD.AutoScroll = true;
            this.flowHD.Location = new System.Drawing.Point(5, 18);
            this.flowHD.Margin = new System.Windows.Forms.Padding(0);
            this.flowHD.Name = "flowHD";
            this.flowHD.Size = new System.Drawing.Size(1245, 630);
            this.flowHD.TabIndex = 0;
            // 
            // tabTK
            // 
            this.tabTK.Controls.Add(this.btnXuatBaoCao);
            this.tabTK.Controls.Add(this.flowTK);
            this.tabTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabTK.Location = new System.Drawing.Point(4, 38);
            this.tabTK.Name = "tabTK";
            this.tabTK.Padding = new System.Windows.Forms.Padding(3);
            this.tabTK.Size = new System.Drawing.Size(1265, 725);
            this.tabTK.TabIndex = 1;
            this.tabTK.Text = "Lịch sử  tham gia";
            this.tabTK.UseVisualStyleBackColor = true;
            // 
            // btnXuatBaoCao
            // 
            this.btnXuatBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnXuatBaoCao.Location = new System.Drawing.Point(1041, 661);
            this.btnXuatBaoCao.Name = "btnXuatBaoCao";
            this.btnXuatBaoCao.Size = new System.Drawing.Size(203, 49);
            this.btnXuatBaoCao.TabIndex = 16;
            this.btnXuatBaoCao.Text = "Xuất báo cáo";
            this.btnXuatBaoCao.UseVisualStyleBackColor = false;
            this.btnXuatBaoCao.Click += new System.EventHandler(this.btnXuatBaoCao_Click);
            // 
            // flowTK
            // 
            this.flowTK.AutoScroll = true;
            this.flowTK.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTK.Location = new System.Drawing.Point(10, 17);
            this.flowTK.Margin = new System.Windows.Forms.Padding(0);
            this.flowTK.Name = "flowTK";
            this.flowTK.Size = new System.Drawing.Size(1245, 630);
            this.flowTK.TabIndex = 1;
            this.flowTK.WrapContents = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(1133, 115);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(158, 49);
            this.button1.TabIndex = 15;
            this.button1.Text = "Đăng xuất";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(106, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 32);
            this.label1.TabIndex = 16;
            this.label1.Text = "Xin chào!";
            // 
            // lblTenNguoiDung
            // 
            this.lblTenNguoiDung.AutoSize = true;
            this.lblTenNguoiDung.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenNguoiDung.Location = new System.Drawing.Point(106, 91);
            this.lblTenNguoiDung.Name = "lblTenNguoiDung";
            this.lblTenNguoiDung.Size = new System.Drawing.Size(92, 32);
            this.lblTenNguoiDung.TabIndex = 17;
            this.lblTenNguoiDung.Text = "label2";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Ecotrack_BCCK.Properties.Resources.account;
            this.pictureBox2.Location = new System.Drawing.Point(13, 41);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(61, 58);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 18;
            this.pictureBox2.TabStop = false;
            // 
            // User_HD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Ecotrack_BCCK.Properties.Resources._7960a171de290a163f293b6a3c3a33e6;
            this.ClientSize = new System.Drawing.Size(1303, 968);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.lblTenNguoiDung);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabThamGia);
            this.Controls.Add(this.pictureBox1);
            this.Name = "User_HD";
            this.Text = "User_HD";
            this.Load += new System.EventHandler(this.User_HD_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabThamGia.ResumeLayout(false);
            this.tabTG.ResumeLayout(false);
            this.tabTK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tabThamGia;
        private System.Windows.Forms.TabPage tabTG;
        private System.Windows.Forms.FlowLayoutPanel flowHD;
        private System.Windows.Forms.TabPage tabTK;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.FlowLayoutPanel flowTK;
        private System.Windows.Forms.Button btnXuatBaoCao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTenNguoiDung;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}