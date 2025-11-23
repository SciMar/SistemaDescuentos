namespace Productos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBoxProductName = new System.Windows.Forms.TextBox();
            this.textBoxIngresarPrecio = new System.Windows.Forms.TextBox();
            this.productType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCalcularDescuento = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(53, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre del Producto";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(53, 184);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ingresar Precio";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(316, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Bienvenidos a mi tienda";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtBoxProductName
            // 
            this.txtBoxProductName.Location = new System.Drawing.Point(55, 118);
            this.txtBoxProductName.Name = "txtBoxProductName";
            this.txtBoxProductName.Size = new System.Drawing.Size(100, 22);
            this.txtBoxProductName.TabIndex = 3;
            this.txtBoxProductName.TextChanged += new System.EventHandler(this.txtBoxProductName_TextChanged);
            // 
            // textBoxIngresarPrecio
            // 
            this.textBoxIngresarPrecio.Location = new System.Drawing.Point(56, 203);
            this.textBoxIngresarPrecio.Name = "textBoxIngresarPrecio";
            this.textBoxIngresarPrecio.Size = new System.Drawing.Size(100, 22);
            this.textBoxIngresarPrecio.TabIndex = 4;
            // 
            // productType
            // 
            this.productType.AutoCompleteCustomSource.AddRange(new string[] {
            "Tecnología",
            "Alimentos",
            "General"});
            this.productType.FormattingEnabled = true;
            this.productType.Items.AddRange(new object[] {
            "Tecnología",
            "Alimento"});
            this.productType.Location = new System.Drawing.Point(56, 305);
            this.productType.Name = "productType";
            this.productType.Size = new System.Drawing.Size(121, 24);
            this.productType.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(53, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(189, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Seleccione el tipo de producto";
            // 
            // btnCalcularDescuento
            // 
            this.btnCalcularDescuento.Location = new System.Drawing.Point(55, 347);
            this.btnCalcularDescuento.Name = "btnCalcularDescuento";
            this.btnCalcularDescuento.Size = new System.Drawing.Size(165, 23);
            this.btnCalcularDescuento.TabIndex = 9;
            this.btnCalcularDescuento.Text = "Calcular descuento";
            this.btnCalcularDescuento.UseVisualStyleBackColor = true;
            this.btnCalcularDescuento.Click += new System.EventHandler(this.btnCalcularDescuento_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCalcularDescuento);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.productType);
            this.Controls.Add(this.textBoxIngresarPrecio);
            this.Controls.Add(this.txtBoxProductName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void newTxtBoxProductName_TextChanged(object sender, System.EventArgs e)
        {
            throw new System.NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBoxProductName;
        private System.Windows.Forms.TextBox textBoxIngresarPrecio;
        private System.Windows.Forms.ComboBox productType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCalcularDescuento;
    }
}

