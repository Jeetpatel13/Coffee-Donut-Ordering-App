namespace GLA_5
{
    partial class CoffeeControls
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboSize = new ComboBox();
            numCream = new NumericUpDown();
            numSugar = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            WhippedCream = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)numCream).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSugar).BeginInit();
            SuspendLayout();
            // 
            // cboSize
            // 
            cboSize.FormattingEnabled = true;
            cboSize.Location = new Point(75, 6);
            cboSize.Name = "cboSize";
            cboSize.Size = new Size(179, 40);
            cboSize.TabIndex = 0;
            // 
            // numCream
            // 
            numCream.Location = new Point(373, 6);
            numCream.Name = "numCream";
            numCream.Size = new Size(92, 39);
            numCream.TabIndex = 1;
            // 
            // numSugar
            // 
            numSugar.Location = new Point(582, 6);
            numSugar.Name = "numSugar";
            numSugar.Size = new Size(92, 39);
            numSugar.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 7);
            label1.Name = "label1";
            label1.Size = new Size(69, 32);
            label1.TabIndex = 3;
            label1.Text = "Size :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(273, 7);
            label2.Name = "label2";
            label2.Size = new Size(95, 32);
            label2.TabIndex = 4;
            label2.Text = "Cream :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(489, 7);
            label3.Name = "label3";
            label3.Size = new Size(87, 32);
            label3.TabIndex = 5;
            label3.Text = "Sugar :";
            // 
            // WhippedCream
            // 
            WhippedCream.AutoSize = true;
            WhippedCream.Location = new Point(705, 7);
            WhippedCream.Name = "WhippedCream";
            WhippedCream.Size = new Size(215, 36);
            WhippedCream.TabIndex = 6;
            WhippedCream.Text = "Whipped cream";
            WhippedCream.UseVisualStyleBackColor = true;
            // 
            // CoffeeControls
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(WhippedCream);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numSugar);
            Controls.Add(numCream);
            Controls.Add(cboSize);
            Name = "CoffeeControls";
            Size = new Size(932, 49);
            ((System.ComponentModel.ISupportInitialize)numCream).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSugar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboSize;
        private NumericUpDown numCream;
        private NumericUpDown numSugar;
        private Label label1;
        private Label label2;
        private Label label3;
        private CheckBox WhippedCream;
    }
}
