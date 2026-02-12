namespace RefugioAnimFormsU1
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
            textNombre = new TextBox();
            numEdad = new NumericUpDown();
            ComboEspecie = new ComboBox();
            btnRegistrar = new Button();
            listAnimales = new ListBox();
            txtCualEspecie = new TextBox();
            label1 = new Label();
            toolTip1 = new ToolTip(components);
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)numEdad).BeginInit();
            SuspendLayout();
            // 
            // textNombre
            // 
            textNombre.Location = new Point(86, 50);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(125, 27);
            textNombre.TabIndex = 0;
            toolTip1.SetToolTip(textNombre, "Escribe el nombre del animal.");
            // 
            // numEdad
            // 
            numEdad.Location = new Point(86, 119);
            numEdad.Name = "numEdad";
            numEdad.Size = new Size(125, 27);
            numEdad.TabIndex = 1;
            toolTip1.SetToolTip(numEdad, "Defina la edad del animal en años.");
            // 
            // ComboEspecie
            // 
            ComboEspecie.FormattingEnabled = true;
            ComboEspecie.Location = new Point(86, 194);
            ComboEspecie.Name = "ComboEspecie";
            ComboEspecie.Size = new Size(125, 28);
            ComboEspecie.TabIndex = 2;
            toolTip1.SetToolTip(ComboEspecie, "Seleccione la especie de su animal.");
            ComboEspecie.SelectedIndexChanged += ComboEspecie_SelectedIndexChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(86, 290);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(594, 29);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            toolTip1.SetToolTip(btnRegistrar, "Haga click para registrar al animal en el sistema.");
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // listAnimales
            // 
            listAnimales.FormattingEnabled = true;
            listAnimales.Location = new Point(322, 78);
            listAnimales.Name = "listAnimales";
            listAnimales.Size = new Size(358, 144);
            listAnimales.TabIndex = 4;
            toolTip1.SetToolTip(listAnimales, "Aquí se agendan los animales registrados.");
            listAnimales.SelectedIndexChanged += listAnimales_SelectedIndexChanged;
            // 
            // txtCualEspecie
            // 
            txtCualEspecie.BackColor = Color.White;
            txtCualEspecie.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCualEspecie.Location = new Point(85, 228);
            txtCualEspecie.Name = "txtCualEspecie";
            txtCualEspecie.Size = new Size(125, 27);
            txtCualEspecie.TabIndex = 5;
            toolTip1.SetToolTip(txtCualEspecie, "Escriba que especie es el animal.");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 26);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 6;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 26);
            label2.Name = "label2";
            label2.Size = new Size(138, 20);
            label2.TabIndex = 7;
            label2.Text = "Nombre del animal";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 96);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 8;
            label3.Text = "Edad del animal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 171);
            label4.Name = "label4";
            label4.Size = new Size(133, 20);
            label4.TabIndex = 9;
            label4.Text = "Especie del animal";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(322, 50);
            label5.Name = "label5";
            label5.Size = new Size(163, 20);
            label5.TabIndex = 10;
            label5.Text = "Animales en el sistema:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCualEspecie);
            Controls.Add(listAnimales);
            Controls.Add(btnRegistrar);
            Controls.Add(ComboEspecie);
            Controls.Add(numEdad);
            Controls.Add(textNombre);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numEdad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textNombre;
        private NumericUpDown numEdad;
        private ComboBox ComboEspecie;
        private Button btnRegistrar;
        private ListBox listAnimales;
        private TextBox txtCualEspecie;
        private Label label1;
        private ToolTip toolTip1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
