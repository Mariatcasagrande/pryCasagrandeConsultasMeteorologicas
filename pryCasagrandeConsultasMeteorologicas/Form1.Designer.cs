namespace pryCasagrandeConsultasMeteorologicas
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Capital");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Carlos Paz");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("San Francisco");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Rio Cuarto");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Córdoba", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4});
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Capital");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Monteros");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Tafí del Valle");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Tucumán", new System.Windows.Forms.TreeNode[] {
            treeNode6,
            treeNode7,
            treeNode8});
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Salta");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("La Pampa");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Mendoza");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Provincias", new System.Windows.Forms.TreeNode[] {
            treeNode5,
            treeNode9,
            treeNode10,
            treeNode11,
            treeNode12});
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.dateFecha = new System.Windows.Forms.DateTimePicker();
            this.listView1 = new System.Windows.Forms.ListView();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.Temperaturas = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(747, 22);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(43, 119);
            this.treeView1.Name = "treeView1";
            treeNode1.Name = "Capital";
            treeNode1.Text = "Capital";
            treeNode2.Name = "CarlosPaz";
            treeNode2.Text = "Carlos Paz";
            treeNode3.Name = "SanFrancisco";
            treeNode3.Text = "San Francisco";
            treeNode4.Name = "RioCuarto";
            treeNode4.Text = "Rio Cuarto";
            treeNode5.Name = "Córdoba";
            treeNode5.Text = "Córdoba";
            treeNode6.Name = "Capital";
            treeNode6.Text = "Capital";
            treeNode7.Name = "Monteros";
            treeNode7.Text = "Monteros";
            treeNode8.Name = "TafidelValle";
            treeNode8.Text = "Tafí del Valle";
            treeNode9.Name = "Tucuman";
            treeNode9.Text = "Tucumán";
            treeNode10.Name = "Salta";
            treeNode10.Text = "Salta";
            treeNode11.Name = "LaPampa";
            treeNode11.Text = "La Pampa";
            treeNode12.Name = "Mendoza";
            treeNode12.Text = "Mendoza";
            treeNode13.Name = "Provincias";
            treeNode13.Text = "Provincias";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode13});
            this.treeView1.Size = new System.Drawing.Size(187, 269);
            this.treeView1.TabIndex = 1;
            // 
            // dateFecha
            // 
            this.dateFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateFecha.Location = new System.Drawing.Point(151, 41);
            this.dateFecha.MaxDate = new System.DateTime(2025, 10, 19, 0, 0, 0, 0);
            this.dateFecha.MinDate = new System.DateTime(2025, 10, 9, 0, 0, 0, 0);
            this.dateFecha.Name = "dateFecha";
            this.dateFecha.Size = new System.Drawing.Size(111, 22);
            this.dateFecha.TabIndex = 2;
            this.dateFecha.Value = new System.DateTime(2025, 10, 9, 0, 0, 0, 0);
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(339, 119);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(300, 159);
            this.listView1.TabIndex = 3;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(43, 41);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(60, 20);
            this.lblFecha.TabIndex = 4;
            this.lblFecha.Text = "Fecha";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.Location = new System.Drawing.Point(43, 91);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(112, 20);
            this.lblUbicacion.TabIndex = 5;
            this.lblUbicacion.Text = "Ubicaciones";
            // 
            // Temperaturas
            // 
            this.Temperaturas.AutoSize = true;
            this.Temperaturas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Temperaturas.Location = new System.Drawing.Point(336, 91);
            this.Temperaturas.Name = "Temperaturas";
            this.Temperaturas.Size = new System.Drawing.Size(125, 20);
            this.Temperaturas.TabIndex = 6;
            this.Temperaturas.Text = "Temperaturas";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(747, 450);
            this.Controls.Add(this.Temperaturas);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.dateFecha);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.DateTimePicker dateFecha;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.Label Temperaturas;
    }
}

