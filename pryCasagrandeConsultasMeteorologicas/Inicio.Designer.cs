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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.treeViewUbicaciones = new System.Windows.Forms.TreeView();
            this.dateFecha = new System.Windows.Forms.DateTimePicker();
            this.listTemperaturas = new System.Windows.Forms.ListView();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.Temperaturas = new System.Windows.Forms.Label();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.lblProvinciaSeleccionada = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblProvinciaSeleccionada});
            this.statusStrip1.Location = new System.Drawing.Point(0, 344);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
            this.statusStrip1.Size = new System.Drawing.Size(560, 22);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // treeViewUbicaciones
            // 
            this.treeViewUbicaciones.Location = new System.Drawing.Point(32, 97);
            this.treeViewUbicaciones.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.treeViewUbicaciones.Name = "treeViewUbicaciones";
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
            this.treeViewUbicaciones.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode13});
            this.treeViewUbicaciones.Size = new System.Drawing.Size(141, 219);
            this.treeViewUbicaciones.TabIndex = 1;
            // 
            // dateFecha
            // 
            this.dateFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateFecha.Location = new System.Drawing.Point(113, 33);
            this.dateFecha.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateFecha.MaxDate = new System.DateTime(2025, 10, 19, 0, 0, 0, 0);
            this.dateFecha.MinDate = new System.DateTime(2025, 10, 9, 0, 0, 0, 0);
            this.dateFecha.Name = "dateFecha";
            this.dateFecha.Size = new System.Drawing.Size(84, 20);
            this.dateFecha.TabIndex = 2;
            this.dateFecha.Value = new System.DateTime(2025, 10, 9, 0, 0, 0, 0);
            // 
            // listTemperaturas
            // 
            this.listTemperaturas.HideSelection = false;
            this.listTemperaturas.Location = new System.Drawing.Point(210, 97);
            this.listTemperaturas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.listTemperaturas.Name = "listTemperaturas";
            this.listTemperaturas.Size = new System.Drawing.Size(342, 171);
            this.listTemperaturas.TabIndex = 3;
            this.listTemperaturas.UseCompatibleStateImageBehavior = false;
            this.listTemperaturas.View = System.Windows.Forms.View.Tile;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(32, 33);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(52, 17);
            this.lblFecha.TabIndex = 4;
            this.lblFecha.Text = "Fecha";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.Location = new System.Drawing.Point(32, 74);
            this.lblUbicacion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(96, 17);
            this.lblUbicacion.TabIndex = 5;
            this.lblUbicacion.Text = "Ubicaciones";
            // 
            // Temperaturas
            // 
            this.Temperaturas.AutoSize = true;
            this.Temperaturas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Temperaturas.Location = new System.Drawing.Point(208, 74);
            this.Temperaturas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Temperaturas.Name = "Temperaturas";
            this.Temperaturas.Size = new System.Drawing.Size(109, 17);
            this.Temperaturas.TabIndex = 6;
            this.Temperaturas.Text = "Temperaturas";
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.GreenYellow;
            this.btnConsultar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.Location = new System.Drawing.Point(442, 18);
            this.btnConsultar.Margin = new System.Windows.Forms.Padding(2);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(92, 51);
            this.btnConsultar.TabIndex = 7;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // lblProvinciaSeleccionada
            // 
            this.lblProvinciaSeleccionada.Name = "lblProvinciaSeleccionada";
            this.lblProvinciaSeleccionada.Size = new System.Drawing.Size(12, 17);
            this.lblProvinciaSeleccionada.Text = "-";
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 366);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.Temperaturas);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.listTemperaturas);
            this.Controls.Add(this.dateFecha);
            this.Controls.Add(this.treeViewUbicaciones);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Inicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meteorología";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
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
        private System.Windows.Forms.ToolStripStatusLabel lblProvinciaSeleccionada;
        private System.Windows.Forms.Button btnConsultar;
    }
}

