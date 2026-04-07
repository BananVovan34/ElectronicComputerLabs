namespace ElectronicComputerLabs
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
            groupBox1 = new GroupBox();
            labelModel = new Label();
            labelManufacturer = new Label();
            groupBox2 = new GroupBox();
            labelFrequency = new Label();
            labelCores = new Label();
            labelCPUName = new Label();
            groupBox3 = new GroupBox();
            labelTotalRAM = new Label();
            listBoxRAM = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelModel);
            groupBox1.Controls.Add(labelManufacturer);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(303, 62);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Материнская плата";
            // 
            // labelModel
            // 
            labelModel.AutoSize = true;
            labelModel.Location = new Point(6, 34);
            labelModel.Name = "labelModel";
            labelModel.Size = new Size(66, 15);
            labelModel.TabIndex = 1;
            labelModel.Text = "labelModel";
            // 
            // labelManufacturer
            // 
            labelManufacturer.AutoSize = true;
            labelManufacturer.Location = new Point(6, 19);
            labelManufacturer.Name = "labelManufacturer";
            labelManufacturer.Size = new Size(104, 15);
            labelManufacturer.TabIndex = 0;
            labelManufacturer.Text = "labelManufacturer";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(labelFrequency);
            groupBox2.Controls.Add(labelCores);
            groupBox2.Controls.Add(labelCPUName);
            groupBox2.Location = new Point(12, 80);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(303, 100);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Процессор";
            // 
            // labelFrequency
            // 
            labelFrequency.AutoSize = true;
            labelFrequency.Location = new Point(6, 49);
            labelFrequency.Name = "labelFrequency";
            labelFrequency.Size = new Size(87, 15);
            labelFrequency.TabIndex = 2;
            labelFrequency.Text = "labelFrequency";
            // 
            // labelCores
            // 
            labelCores.AutoSize = true;
            labelCores.Location = new Point(6, 34);
            labelCores.Name = "labelCores";
            labelCores.Size = new Size(62, 15);
            labelCores.TabIndex = 1;
            labelCores.Text = "labelCores";
            // 
            // labelCPUName
            // 
            labelCPUName.AutoSize = true;
            labelCPUName.Location = new Point(6, 19);
            labelCPUName.Name = "labelCPUName";
            labelCPUName.Size = new Size(87, 15);
            labelCPUName.TabIndex = 0;
            labelCPUName.Text = "labelCPUName";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(labelTotalRAM);
            groupBox3.Controls.Add(listBoxRAM);
            groupBox3.Location = new Point(12, 186);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(303, 172);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Оперативная память";
            // 
            // labelTotalRAM
            // 
            labelTotalRAM.AutoSize = true;
            labelTotalRAM.Location = new Point(6, 19);
            labelTotalRAM.Name = "labelTotalRAM";
            labelTotalRAM.Size = new Size(83, 15);
            labelTotalRAM.TabIndex = 4;
            labelTotalRAM.Text = "labelTotalRAM";
            // 
            // listBoxRAM
            // 
            listBoxRAM.AutoSize = true;
            listBoxRAM.Location = new Point(6, 34);
            listBoxRAM.Name = "listBoxRAM";
            listBoxRAM.Size = new Size(68, 15);
            listBoxRAM.TabIndex = 3;
            listBoxRAM.Text = "listBoxRAM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(342, 450);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label labelModel;
        private Label labelManufacturer;
        private GroupBox groupBox2;
        private Label labelFrequency;
        private Label labelCores;
        private Label labelCPUName;
        private GroupBox groupBox3;
        private Label labelTotalRAM;
        private Label listBoxRAM;
    }
}
