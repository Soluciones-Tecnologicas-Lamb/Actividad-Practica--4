namespace Multi_soluciones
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
            menuStrip1 = new MenuStrip();
            registroDePersonalToolStripMenuItem = new ToolStripMenuItem();
            conversorDeDivisasToolStripMenuItem = new ToolStripMenuItem();
            serieFibonacciToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            Identity_building = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { registroDePersonalToolStripMenuItem, conversorDeDivisasToolStripMenuItem, serieFibonacciToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // registroDePersonalToolStripMenuItem
            // 
            registroDePersonalToolStripMenuItem.Name = "registroDePersonalToolStripMenuItem";
            registroDePersonalToolStripMenuItem.Size = new Size(126, 20);
            registroDePersonalToolStripMenuItem.Text = "Registro de Personal";
            registroDePersonalToolStripMenuItem.Click += registroDePersonalToolStripMenuItem_Click;
            // 
            // conversorDeDivisasToolStripMenuItem
            // 
            conversorDeDivisasToolStripMenuItem.Name = "conversorDeDivisasToolStripMenuItem";
            conversorDeDivisasToolStripMenuItem.Size = new Size(128, 20);
            conversorDeDivisasToolStripMenuItem.Text = "Conversor de Divisas";
            conversorDeDivisasToolStripMenuItem.Click += conversorDeDivisasToolStripMenuItem_Click;
            // 
            // serieFibonacciToolStripMenuItem
            // 
            serieFibonacciToolStripMenuItem.Name = "serieFibonacciToolStripMenuItem";
            serieFibonacciToolStripMenuItem.Size = new Size(98, 20);
            serieFibonacciToolStripMenuItem.Text = "Serie Fibonacci";
            serieFibonacciToolStripMenuItem.Click += serieFibonacciToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { Identity_building });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // Identity_building
            // 
            Identity_building.Name = "Identity_building";
            Identity_building.Size = new Size(96, 17);
            Identity_building.Text = "Identity_building";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Multi-Servicios";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem registroDePersonalToolStripMenuItem;
        private ToolStripMenuItem conversorDeDivisasToolStripMenuItem;
        private ToolStripMenuItem serieFibonacciToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel Identity_building;
    }
}
