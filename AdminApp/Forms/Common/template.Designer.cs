namespace AdminApp.Forms.Common
{
    partial class template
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
            this.menuTransaction = new System.Windows.Forms.Timer(this.components);
            this.sidebarTransaction = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // menuTransaction
            // 
            this.menuTransaction.Interval = 10;
            // 
            // sidebarTransaction
            // 
            this.sidebarTransaction.Interval = 10;
            // 
            // template
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1239, 620);
            this.Name = "template";
            this.Text = "template";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer menuTransaction;
        private System.Windows.Forms.Timer sidebarTransaction;
    }
}