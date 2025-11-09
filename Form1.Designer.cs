namespace Subtitle_Fixer
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btn_choose_srt = new System.Windows.Forms.Button();
            this.txt_choosed_file = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_fixsrt = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ch_box_save_original = new System.Windows.Forms.CheckBox();
            this.pic_logo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_choose_srt
            // 
            this.btn_choose_srt.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_choose_srt.Location = new System.Drawing.Point(16, 167);
            this.btn_choose_srt.Name = "btn_choose_srt";
            this.btn_choose_srt.Size = new System.Drawing.Size(141, 72);
            this.btn_choose_srt.TabIndex = 0;
            this.btn_choose_srt.Text = "Избери файла \r\nза субтитрите";
            this.btn_choose_srt.UseVisualStyleBackColor = true;
            this.btn_choose_srt.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_choosed_file
            // 
            this.txt_choosed_file.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_choosed_file.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_choosed_file.Location = new System.Drawing.Point(12, 56);
            this.txt_choosed_file.Multiline = true;
            this.txt_choosed_file.Name = "txt_choosed_file";
            this.txt_choosed_file.ReadOnly = true;
            this.txt_choosed_file.Size = new System.Drawing.Size(644, 56);
            this.txt_choosed_file.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Избран файл се намира:\r\n";
            // 
            // btn_fixsrt
            // 
            this.btn_fixsrt.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_fixsrt.Location = new System.Drawing.Point(515, 186);
            this.btn_fixsrt.Name = "btn_fixsrt";
            this.btn_fixsrt.Size = new System.Drawing.Size(141, 35);
            this.btn_fixsrt.TabIndex = 3;
            this.btn_fixsrt.Text = "Поправи файла";
            this.btn_fixsrt.UseVisualStyleBackColor = true;
            this.btn_fixsrt.Click += new System.EventHandler(this.btn_fixsrt_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // ch_box_save_original
            // 
            this.ch_box_save_original.AutoSize = true;
            this.ch_box_save_original.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ch_box_save_original.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ch_box_save_original.Location = new System.Drawing.Point(12, 128);
            this.ch_box_save_original.Name = "ch_box_save_original";
            this.ch_box_save_original.Size = new System.Drawing.Size(408, 22);
            this.ch_box_save_original.TabIndex = 4;
            this.ch_box_save_original.Text = "Запази копие на оригиналния субтитри файл";
            this.ch_box_save_original.UseVisualStyleBackColor = false;
            // 
            // pic_logo
            // 
            this.pic_logo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_logo.BackgroundImage")));
            this.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_logo.InitialImage = ((System.Drawing.Image)(resources.GetObject("pic_logo.InitialImage")));
            this.pic_logo.Location = new System.Drawing.Point(284, 156);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(113, 95);
            this.pic_logo.TabIndex = 5;
            this.pic_logo.TabStop = false;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(674, 274);
            this.Controls.Add(this.pic_logo);
            this.Controls.Add(this.ch_box_save_original);
            this.Controls.Add(this.btn_fixsrt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_choosed_file);
            this.Controls.Add(this.btn_choose_srt);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Конвертор за субтитри";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_choose_srt;
        private System.Windows.Forms.TextBox txt_choosed_file;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_fixsrt;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.CheckBox ch_box_save_original;
        private System.Windows.Forms.PictureBox pic_logo;
    }
}

