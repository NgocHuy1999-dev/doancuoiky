namespace QuanLyBanHang
{
    partial class Form9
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            this.label1 = new System.Windows.Forms.Label();
            this.btnhoantathoadon = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = global::QuanLyBanHang.Properties.Resources.c7dc6656fb6b112a043d0c74b5326084;
            this.label1.Location = new System.Drawing.Point(215, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vui lòng chọn!!";
            // 
            // btnhoantathoadon
            // 
            this.btnhoantathoadon.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnhoantathoadon.BackgroundImage = global::QuanLyBanHang.Properties.Resources.c7dc6656fb6b112a043d0c74b5326084;
            this.btnhoantathoadon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhoantathoadon.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnhoantathoadon.Location = new System.Drawing.Point(167, 161);
            this.btnhoantathoadon.Name = "btnhoantathoadon";
            this.btnhoantathoadon.Size = new System.Drawing.Size(100, 50);
            this.btnhoantathoadon.TabIndex = 1;
            this.btnhoantathoadon.Text = "Hoàn tất";
            this.btnhoantathoadon.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button2.BackgroundImage = global::QuanLyBanHang.Properties.Resources.c7dc6656fb6b112a043d0c74b5326084;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(447, 161);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 50);
            this.button2.TabIndex = 2;
            this.button2.Text = "Quay lại";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QuanLyBanHang.Properties.Resources.c7dc6656fb6b112a043d0c74b5326084;
            this.ClientSize = new System.Drawing.Size(746, 405);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnhoantathoadon);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form9";
            this.Text = "Vui lòng chọn !";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnhoantathoadon;
        private System.Windows.Forms.Button button2;
    }
}