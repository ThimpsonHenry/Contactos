namespace Contactos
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
            btnBuscarNumero = new Button();
            btnActualizarNumero = new Button();
            btnEliminarNumero = new Button();
            btnRegistrarNumero = new Button();
            dataGridView1 = new DataGridView();
            txtContacto = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnBuscarNumero
            // 
            btnBuscarNumero.Location = new Point(459, 155);
            btnBuscarNumero.Name = "btnBuscarNumero";
            btnBuscarNumero.Size = new Size(134, 52);
            btnBuscarNumero.TabIndex = 0;
            btnBuscarNumero.Text = "Buscar Número";
            btnBuscarNumero.UseVisualStyleBackColor = true;
            // 
            // btnActualizarNumero
            // 
            btnActualizarNumero.Location = new Point(459, 216);
            btnActualizarNumero.Name = "btnActualizarNumero";
            btnActualizarNumero.Size = new Size(134, 52);
            btnActualizarNumero.TabIndex = 1;
            btnActualizarNumero.Text = "Actualizar Número";
            btnActualizarNumero.UseVisualStyleBackColor = true;
            // 
            // btnEliminarNumero
            // 
            btnEliminarNumero.Location = new Point(459, 289);
            btnEliminarNumero.Name = "btnEliminarNumero";
            btnEliminarNumero.Size = new Size(134, 52);
            btnEliminarNumero.TabIndex = 2;
            btnEliminarNumero.Text = "Eliminar Número";
            btnEliminarNumero.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarNumero
            // 
            btnRegistrarNumero.Location = new Point(459, 86);
            btnRegistrarNumero.Name = "btnRegistrarNumero";
            btnRegistrarNumero.Size = new Size(134, 52);
            btnRegistrarNumero.TabIndex = 3;
            btnRegistrarNumero.Text = "Registrar Número";
            btnRegistrarNumero.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(81, 86);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(361, 255);
            dataGridView1.TabIndex = 4;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(288, 38);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(189, 27);
            txtContacto.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 38);
            label1.Name = "label1";
            label1.Size = new Size(201, 20);
            label1.TabIndex = 6;
            label1.Text = "Ingrese Número de contacto:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 374);
            Controls.Add(label1);
            Controls.Add(txtContacto);
            Controls.Add(dataGridView1);
            Controls.Add(btnRegistrarNumero);
            Controls.Add(btnEliminarNumero);
            Controls.Add(btnActualizarNumero);
            Controls.Add(btnBuscarNumero);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscarNumero;
        private Button btnActualizarNumero;
        private Button btnEliminarNumero;
        private Button btnRegistrarNumero;
        private DataGridView dataGridView1;
        private TextBox txtContacto;
        private Label label1;
    }
}
