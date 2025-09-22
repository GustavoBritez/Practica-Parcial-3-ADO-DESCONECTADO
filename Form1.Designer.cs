namespace Gestion_Productos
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
            Grilla_Producos = new DataGridView();
            label1 = new Label();
            BTN_AGREGAR = new Button();
            BTN_MODIFICAR = new Button();
            BTN_ELIMINAR = new Button();
            dateTimePicker1 = new DateTimePicker();
            Grilla_Clientes = new DataGridView();
            BTN_AGREGAR_CLIENTE = new Button();
            BTN_ASIGNAR = new Button();
            BTN_ELIMINAR_CLIENTE = new Button();
            Grilla_Carrito = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            Grilla_Productos_PorComprar = new DataGridView();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)Grilla_Producos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Clientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Carrito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Productos_PorComprar).BeginInit();
            SuspendLayout();
            // 
            // Grilla_Producos
            // 
            Grilla_Producos.AllowUserToAddRows = false;
            Grilla_Producos.AllowUserToDeleteRows = false;
            Grilla_Producos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Producos.Location = new Point(5, 58);
            Grilla_Producos.Name = "Grilla_Producos";
            Grilla_Producos.ReadOnly = true;
            Grilla_Producos.Size = new Size(305, 150);
            Grilla_Producos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(164, 40);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 1;
            label1.Text = "Productos";
            // 
            // BTN_AGREGAR
            // 
            BTN_AGREGAR.Location = new Point(5, 214);
            BTN_AGREGAR.Name = "BTN_AGREGAR";
            BTN_AGREGAR.Size = new Size(75, 23);
            BTN_AGREGAR.TabIndex = 2;
            BTN_AGREGAR.Text = "Agregar";
            BTN_AGREGAR.UseVisualStyleBackColor = true;
            BTN_AGREGAR.Click += BTN_AGREGAR_Click;
            // 
            // BTN_MODIFICAR
            // 
            BTN_MODIFICAR.Location = new Point(111, 214);
            BTN_MODIFICAR.Name = "BTN_MODIFICAR";
            BTN_MODIFICAR.Size = new Size(75, 23);
            BTN_MODIFICAR.TabIndex = 3;
            BTN_MODIFICAR.Text = "Modificar";
            BTN_MODIFICAR.UseVisualStyleBackColor = true;
            BTN_MODIFICAR.Click += BTN_MODIFICAR_Click;
            // 
            // BTN_ELIMINAR
            // 
            BTN_ELIMINAR.Location = new Point(235, 214);
            BTN_ELIMINAR.Name = "BTN_ELIMINAR";
            BTN_ELIMINAR.Size = new Size(75, 23);
            BTN_ELIMINAR.TabIndex = 4;
            BTN_ELIMINAR.Text = "Eliminar";
            BTN_ELIMINAR.UseVisualStyleBackColor = true;
            BTN_ELIMINAR.Click += BTN_ELIMINAR_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(38, 12);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 5;
            // 
            // Grilla_Clientes
            // 
            Grilla_Clientes.AllowUserToAddRows = false;
            Grilla_Clientes.AllowUserToDeleteRows = false;
            Grilla_Clientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Clientes.Location = new Point(395, 58);
            Grilla_Clientes.Name = "Grilla_Clientes";
            Grilla_Clientes.ReadOnly = true;
            Grilla_Clientes.Size = new Size(357, 150);
            Grilla_Clientes.TabIndex = 6;
            Grilla_Clientes.RowEnter += Grilla_Clientes_RowEnter;
            // 
            // BTN_AGREGAR_CLIENTE
            // 
            BTN_AGREGAR_CLIENTE.Location = new Point(534, 214);
            BTN_AGREGAR_CLIENTE.Name = "BTN_AGREGAR_CLIENTE";
            BTN_AGREGAR_CLIENTE.Size = new Size(75, 23);
            BTN_AGREGAR_CLIENTE.TabIndex = 7;
            BTN_AGREGAR_CLIENTE.Text = "Agregar";
            BTN_AGREGAR_CLIENTE.UseVisualStyleBackColor = true;
            BTN_AGREGAR_CLIENTE.Click += BTN_AGREGAR_CLIENTE_Click;
            // 
            // BTN_ASIGNAR
            // 
            BTN_ASIGNAR.Location = new Point(314, 121);
            BTN_ASIGNAR.Name = "BTN_ASIGNAR";
            BTN_ASIGNAR.Size = new Size(75, 23);
            BTN_ASIGNAR.TabIndex = 8;
            BTN_ASIGNAR.Text = "Asignar";
            BTN_ASIGNAR.UseVisualStyleBackColor = true;
            BTN_ASIGNAR.Click += BTN_ASIGNAR_Click;
            // 
            // BTN_ELIMINAR_CLIENTE
            // 
            BTN_ELIMINAR_CLIENTE.Location = new Point(395, 214);
            BTN_ELIMINAR_CLIENTE.Name = "BTN_ELIMINAR_CLIENTE";
            BTN_ELIMINAR_CLIENTE.Size = new Size(75, 23);
            BTN_ELIMINAR_CLIENTE.TabIndex = 9;
            BTN_ELIMINAR_CLIENTE.Text = "Eliminar";
            BTN_ELIMINAR_CLIENTE.UseVisualStyleBackColor = true;
            BTN_ELIMINAR_CLIENTE.Click += BTN_ELIMINAR_CLIENTE_Click;
            // 
            // Grilla_Carrito
            // 
            Grilla_Carrito.AllowUserToAddRows = false;
            Grilla_Carrito.AllowUserToDeleteRows = false;
            Grilla_Carrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Carrito.Location = new Point(395, 267);
            Grilla_Carrito.Name = "Grilla_Carrito";
            Grilla_Carrito.ReadOnly = true;
            Grilla_Carrito.Size = new Size(357, 150);
            Grilla_Carrito.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(561, 40);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 11;
            label2.Text = "Clientes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(534, 249);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 12;
            label3.Text = "Carrito";
            // 
            // Grilla_Productos_PorComprar
            // 
            Grilla_Productos_PorComprar.AllowUserToAddRows = false;
            Grilla_Productos_PorComprar.AllowUserToDeleteRows = false;
            Grilla_Productos_PorComprar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Productos_PorComprar.Location = new Point(12, 267);
            Grilla_Productos_PorComprar.Name = "Grilla_Productos_PorComprar";
            Grilla_Productos_PorComprar.ReadOnly = true;
            Grilla_Productos_PorComprar.Size = new Size(226, 150);
            Grilla_Productos_PorComprar.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 249);
            label4.Name = "label4";
            label4.Size = new Size(177, 15);
            label4.TabIndex = 14;
            label4.Text = "Productos que no se compraron";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(Grilla_Productos_PorComprar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Grilla_Carrito);
            Controls.Add(BTN_ELIMINAR_CLIENTE);
            Controls.Add(BTN_ASIGNAR);
            Controls.Add(BTN_AGREGAR_CLIENTE);
            Controls.Add(Grilla_Clientes);
            Controls.Add(dateTimePicker1);
            Controls.Add(BTN_ELIMINAR);
            Controls.Add(BTN_MODIFICAR);
            Controls.Add(BTN_AGREGAR);
            Controls.Add(label1);
            Controls.Add(Grilla_Producos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Grilla_Producos).EndInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Clientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Carrito).EndInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Productos_PorComprar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Grilla_Producos;
        private Label label1;
        private Button BTN_AGREGAR;
        private Button BTN_MODIFICAR;
        private Button BTN_ELIMINAR;
        private DateTimePicker dateTimePicker1;
        private DataGridView Grilla_Clientes;
        private Button BTN_AGREGAR_CLIENTE;
        private Button BTN_ASIGNAR;
        private Button BTN_ELIMINAR_CLIENTE;
        private DataGridView Grilla_Carrito;
        private Label label2;
        private Label label3;
        private DataGridView Grilla_Productos_PorComprar;
        private Label label4;
    }
}
