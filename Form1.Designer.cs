namespace GLA_5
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
            components = new System.ComponentModel.Container();
            btnCoffee = new Button();
            btnDonut = new Button();
            ControlDisplay = new FlowLayoutPanel();
            timer1 = new System.Windows.Forms.Timer(components);
            orderDisplay = new DisplayOrder();
            SuspendLayout();
            // 
            // btnCoffee
            // 
            btnCoffee.Location = new Point(24, 30);
            btnCoffee.Name = "btnCoffee";
            btnCoffee.Size = new Size(190, 46);
            btnCoffee.TabIndex = 1;
            btnCoffee.Text = "Add Coffee";
            btnCoffee.UseVisualStyleBackColor = true;
            btnCoffee.Click += btnCoffee_Click;
            // 
            // btnDonut
            // 
            btnDonut.Location = new Point(226, 30);
            btnDonut.Name = "btnDonut";
            btnDonut.Size = new Size(190, 46);
            btnDonut.TabIndex = 2;
            btnDonut.Text = "Add Donuts";
            btnDonut.UseVisualStyleBackColor = true;
            btnDonut.Click += btnDonut_Click;
            // 
            // ControlDisplay
            // 
            ControlDisplay.FlowDirection = FlowDirection.TopDown;
            ControlDisplay.Location = new Point(24, 105);
            ControlDisplay.Name = "ControlDisplay";
            ControlDisplay.Size = new Size(976, 679);
            ControlDisplay.TabIndex = 4;
            ControlDisplay.WrapContents = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += tmrDisplay;
            // 
            // orderDisplay
            // 
            orderDisplay.BackColor = Color.White;
            orderDisplay.Location = new Point(1006, 105);
            orderDisplay.Name = "orderDisplay";
            orderDisplay.Size = new Size(511, 679);
            orderDisplay.TabIndex = 6;
            orderDisplay.Text = "displayOrder1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1543, 825);
            Controls.Add(orderDisplay);
            Controls.Add(ControlDisplay);
            Controls.Add(btnDonut);
            Controls.Add(btnCoffee);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion
        private Button btnCoffee;
        private Button btnDonut;
        private FlowLayoutPanel ControlDisplay;
        private System.Windows.Forms.Timer timer1;
        private DisplayOrder orderDisplay;
    }
}
