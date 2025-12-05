namespace _20251205_1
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
            txtId = new TextBox();
            txtPw = new TextBox();
            btnLogin = new Button();
            btnLoad = new Button();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(33, 62);
            txtId.Multiline = true;
            txtId.Name = "txtId";
            txtId.Size = new Size(226, 38);
            txtId.TabIndex = 0;
            // 
            // txtPw
            // 
            txtPw.Location = new Point(33, 127);
            txtPw.Multiline = true;
            txtPw.Name = "txtPw";
            txtPw.Size = new Size(226, 38);
            txtPw.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(300, 62);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(134, 103);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(33, 200);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(138, 43);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "파일 열기";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoad);
            Controls.Add(btnLogin);
            Controls.Add(txtPw);
            Controls.Add(txtId);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtPw;
        private Button btnLogin;
        private Button btnLoad;
    }
}
