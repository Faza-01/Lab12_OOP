namespace OOP_lab12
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
            txtPosada = new TextBox();
            txtFio = new TextBox();
            txtDate = new TextBox();
            txtReason = new TextBox();
            btnCreate = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtPosada
            // 
            txtPosada.Location = new Point(24, 48);
            txtPosada.Name = "txtPosada";
            txtPosada.Size = new Size(100, 23);
            txtPosada.TabIndex = 1;
            // 
            // txtFio
            // 
            txtFio.Location = new Point(24, 19);
            txtFio.Name = "txtFio";
            txtFio.Size = new Size(100, 23);
            txtFio.TabIndex = 2;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(24, 77);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(100, 23);
            txtDate.TabIndex = 3;
            // 
            // txtReason
            // 
            txtReason.Location = new Point(24, 106);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(100, 23);
            txtReason.TabIndex = 4;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(24, 148);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(159, 23);
            btnCreate.TabIndex = 5;
            btnCreate.Text = "Створити наказ";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(522, 19);
            label1.Name = "label1";
            label1.Size = new Size(26, 15);
            label1.TabIndex = 6;
            label1.Text = "ПІБ";
           
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(522, 106);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 7;
            label2.Text = "Причина";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(522, 48);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 8;
            label3.Text = "Посада";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(522, 77);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 9;
            label4.Text = "Дата";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCreate);
            Controls.Add(txtReason);
            Controls.Add(txtDate);
            Controls.Add(txtFio);
            Controls.Add(txtPosada);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPosada;
        private TextBox txtFio;
        private TextBox txtDate;
        private TextBox txtReason;
        private Button btnCreate;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
