namespace pryCasagrandeConsultasMeteorologicas
{
    partial class Inicio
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
            System.Windows.Forms.TreeNode treeNode92 = new System.Windows.Forms.TreeNode("Capital");
            System.Windows.Forms.TreeNode treeNode93 = new System.Windows.Forms.TreeNode("Carlos Paz");
            System.Windows.Forms.TreeNode treeNode94 = new System.Windows.Forms.TreeNode("San Francisco");
            System.Windows.Forms.TreeNode treeNode95 = new System.Windows.Forms.TreeNode("Rio Cuarto");
            System.Windows.Forms.TreeNode treeNode96 = new System.Windows.Forms.TreeNode("Córdoba", new System.Windows.Forms.TreeNode[] {
            treeNode92,
            treeNode93,
            treeNode94,
            treeNode95});
            System.Windows.Forms.TreeNode treeNode97 = new System.Windows.Forms.TreeNode("Capital");
            System.Windows.Forms.TreeNode treeNode98 = new System.Windows.Forms.TreeNode("Monteros");
            System.Windows.Forms.TreeNode treeNode99 = new System.Windows.Forms.TreeNode("Tafí del Valle");
            System.Windows.Forms.TreeNode treeNode100 = new System.Windows.Forms.TreeNode("Tucumán", new System.Windows.Forms.TreeNode[] {
            treeNode97,
            treeNode98,
            treeNode99});
            System.Windows.Forms.TreeNode treeNode101 = new System.Windows.Forms.TreeNode("Salta");
            System.Windows.Forms.TreeNode treeNode102 = new System.Windows.Forms.TreeNode("La Pampa");
            System.Windows.Forms.TreeNode treeNode103 = new System.Windows.Forms.TreeNode("Mendoza");
            System.Windows.Forms.TreeNode treeNode104 = new System.Windows.Forms.TreeNode("Provincias", new System.Windows.Forms.TreeNode[] {
            treeNode96,
            treeNode100,
            treeNode101,
            treeNode102,
            treeNode103});
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.treeViewUbicaciones = new System.Windows.Forms.TreeView();
            this.dateFecha = new System.Windows.Forms.DateTimePicker();
            this.listTemperaturas = new System.Windows.Forms.ListView();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.Temperaturas = new System.Windows.Forms.Label();
            this.btnConsultar = new System.Windows.Forms.Button();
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
            // treeViewUbicaciones
            // 
            this.treeViewUbicaciones.Location = new System.Drawing.Point(43, 119);
            this.treeViewUbicaciones.Name = "treeViewUbicaciones";
            treeNode92.Name = "Capital";
            treeNode92.Text = "Capital";
            treeNode93.Name = "CarlosPaz";
            treeNode93.Text = "Carlos Paz";
            treeNode94.Name = "SanFrancisco";
            treeNode94.Text = "San Francisco";
            treeNode95.Name = "RioCuarto";
            treeNode95.Text = "Rio Cuarto";
            treeNode96.Name = "Córdoba";
            treeNode96.Text = "Córdoba";
            treeNode97.Name = "Capital";
            treeNode97.Text = "Capital";
            treeNode98.Name = "Monteros";
            treeNode98.Text = "Monteros";
            treeNode99.Name = "TafidelValle";
            treeNode99.Text = "Tafí del Valle";
            treeNode100.Name = "Tucuman";
            treeNode100.Text = "Tucumán";
            treeNode101.Name = "Salta";
            treeNode101.Text = "Salta";
            treeNode102.Name = "LaPampa";
            treeNode102.Text = "La Pampa";
            treeNode103.Name = "Mendoza";
            treeNode103.Text = "Mendoza";
            treeNode104.Name = "Provincias";
            treeNode104.Text = "Provincias";
            this.treeViewUbicaciones.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode104});
            this.treeViewUbicaciones.Size = new System.Drawing.Size(187, 269);
            this.treeViewUbicaciones.TabIndex = 1;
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
            // listTemperaturas
            // 
            this.listTemperaturas.HideSelection = false;
            this.listTemperaturas.Location = new System.Drawing.Point(280, 119);
            this.listTemperaturas.Name = "listTemperaturas";
            this.listTemperaturas.Size = new System.Drawing.Size(455, 210);
            this.listTemperaturas.TabIndex = 3;
            this.listTemperaturas.UseCompatibleStateImageBehavior = false;
            this.listTemperaturas.View = System.Windows.Forms.View.Tile;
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
            this.Temperaturas.Location = new System.Drawing.Point(277, 91);
            this.Temperaturas.Name = "Temperaturas";
            this.Temperaturas.Size = new System.Drawing.Size(125, 20);
            this.Temperaturas.TabIndex = 6;
            this.Temperaturas.Text = "Temperaturas";
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.GreenYellow;
            this.btnConsultar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.Location = new System.Drawing.Point(589, 22);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(122, 63);
            this.btnConsultar.TabIndex = 7;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(747, 450);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.Temperaturas);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.listTemperaturas);
            this.Controls.Add(this.dateFecha);
            this.Controls.Add(this.treeViewUbicaciones);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Inicio";
            this.Text = "Inicio";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.TreeView treeViewUbicaciones;
        private System.Windows.Forms.DateTimePicker dateFecha;
        private System.Windows.Forms.ListView listTemperaturas;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.Label Temperaturas;
        private System.Windows.Forms.Button btnConsultar;
    }
}

