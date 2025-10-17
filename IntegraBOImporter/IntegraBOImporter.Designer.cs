namespace IntegraBOImporter
{
    partial class IntegraBOImporter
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
            button1 = new Button();
            openFileDialog1 = new OpenFileDialog();
            groupBox1 = new GroupBox();
            textboxServer = new TextBox();
            label2 = new Label();
            textboxDB = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(390, 48);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Importuj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textboxServer);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textboxDB);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(357, 89);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Integra DB";
            // 
            // textboxServer
            // 
            textboxServer.Location = new Point(54, 21);
            textboxServer.Name = "textboxServer";
            textboxServer.Size = new Size(289, 23);
            textboxServer.TabIndex = 3;
            textboxServer.Text = "DT23-7040\\INTEGRA2019";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 53);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 2;
            label2.Text = "Baza";
            // 
            // textboxDB
            // 
            textboxDB.Location = new Point(54, 50);
            textboxDB.Name = "textboxDB";
            textboxDB.Size = new Size(289, 23);
            textboxDB.TabIndex = 1;
            textboxDB.Text = "integra_fraikin";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 24);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Serwer";
            // 
            // IntegraBOImporter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 115);
            Controls.Add(groupBox1);
            Controls.Add(button1);
            Name = "IntegraBOImporter";
            Text = "IntegraBOImporter";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private OpenFileDialog openFileDialog1;
        private GroupBox groupBox1;
        private TextBox textboxDB;
        private Label label1;
        private TextBox textboxServer;
        private Label label2;
    }
}
