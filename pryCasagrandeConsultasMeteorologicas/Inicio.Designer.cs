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
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Río Cuarto");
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
            this.lblProvinciaSeleccionada = new System.Windows.Forms.ToolStripStatusLabel();
            this.treeViewUbicaciones = new System.Windows.Forms.TreeView();
            this.dateFecha = new System.Windows.Forms.DateTimePicker();
            this.listTemperaturas = new System.Windows.Forms.ListView();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.Temperaturas = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblProvinciaSeleccionada});
            this.statusStrip1.Location = new System.Drawing.Point(0, 424);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 13, 0);
            this.statusStrip1.Size = new System.Drawing.Size(763, 26);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblProvinciaSeleccionada
            // 
            this.lblProvinciaSeleccionada.Name = "lblProvinciaSeleccionada";
            this.lblProvinciaSeleccionada.Size = new System.Drawing.Size(15, 20);
            this.lblProvinciaSeleccionada.Text = "-";
            // 
            // treeViewUbicaciones
            // 
            this.treeViewUbicaciones.BackColor = System.Drawing.Color.LightYellow;
            this.treeViewUbicaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeViewUbicaciones.Location = new System.Drawing.Point(48, 119);
            this.treeViewUbicaciones.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewUbicaciones.Name = "treeViewUbicaciones";
            treeNode1.Name = "Capital";
            treeNode1.Text = "Capital";
            treeNode2.Name = "CarlosPaz";
            treeNode2.Text = "Carlos Paz";
            treeNode3.Name = "SanFrancisco";
            treeNode3.Text = "San Francisco";
            treeNode4.Name = "RioCuarto";
            treeNode4.Text = "Río Cuarto";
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
            this.treeViewUbicaciones.Size = new System.Drawing.Size(215, 269);
            this.treeViewUbicaciones.TabIndex = 1;
            this.treeViewUbicaciones.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewUbicaciones_AfterSelect_1);
            // 
            // dateFecha
            // 
            this.dateFecha.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateFecha.Location = new System.Drawing.Point(133, 41);
            this.dateFecha.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateFecha.MaxDate = new System.DateTime(2025, 10, 19, 0, 0, 0, 0);
            this.dateFecha.MinDate = new System.DateTime(2025, 10, 9, 0, 0, 0, 0);
            this.dateFecha.Name = "dateFecha";
            this.dateFecha.Size = new System.Drawing.Size(160, 27);
            this.dateFecha.TabIndex = 2;
            this.dateFecha.Value = new System.DateTime(2025, 10, 9, 0, 0, 0, 0);
            // 
            // listTemperaturas
            // 
            this.listTemperaturas.BackColor = System.Drawing.Color.LightYellow;
            this.listTemperaturas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listTemperaturas.HideSelection = false;
            this.listTemperaturas.Location = new System.Drawing.Point(301, 119);
            this.listTemperaturas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listTemperaturas.Name = "listTemperaturas";
            this.listTemperaturas.Size = new System.Drawing.Size(436, 210);
            this.listTemperaturas.TabIndex = 3;
            this.listTemperaturas.UseCompatibleStateImageBehavior = false;
            this.listTemperaturas.View = System.Windows.Forms.View.Tile;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(43, 41);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(72, 25);
            this.lblFecha.TabIndex = 4;
            this.lblFecha.Text = "Fecha";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.Location = new System.Drawing.Point(43, 91);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(130, 25);
            this.lblUbicacion.TabIndex = 5;
            this.lblUbicacion.Text = "Ubicaciones";
            // 
            // Temperaturas
            // 
            this.Temperaturas.AutoSize = true;
            this.Temperaturas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Temperaturas.Location = new System.Drawing.Point(296, 91);
            this.Temperaturas.Name = "Temperaturas";
            this.Temperaturas.Size = new System.Drawing.Size(146, 25);
            this.Temperaturas.TabIndex = 6;
            this.Temperaturas.Text = "Temperaturas";
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(763, 450);
            this.Controls.Add(this.Temperaturas);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.listTemperaturas);
            this.Controls.Add(this.dateFecha);
            this.Controls.Add(this.treeViewUbicaciones);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Inicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meteorología";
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
    }
}

