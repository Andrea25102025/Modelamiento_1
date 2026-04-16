using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Modelamiento_1
{
    public partial class Form1 : Form
    {
        dnGeneral db = new dnGeneral();

        Products p;
        public Form1()
        {
            InitializeComponent();
            p= new Products();
            db.conectar();
            db.Buscar(dataProducts);
        
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_Insert_Click(object sender, EventArgs e)
        {
            p.Id=Convert.ToInt32(txt_id.Text);
            p.Name=txt_Name.Text;
            p.Price = Convert.ToDouble(txt_Price.Text);
            p.Amount= Convert.ToInt32(txt_Amount.Text);
            int resultado=db.Agregar(p);
            
            if (resultado >= 0)
            {

                MessageBox.Show("Datos Guardados", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.db.Buscar(this.dataProducts);
            }
            else {
                MessageBox.Show("Error al guardar los datos", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dataProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_id.Text = dataProducts.CurrentRow.Cells[0].Value.ToString();
            txt_Name.Text = dataProducts.CurrentRow.Cells[1].Value.ToString();
            txt_Price.Text = dataProducts.CurrentRow.Cells[3].Value.ToString();
            txt_Amount.Text = dataProducts.CurrentRow.Cells[4].Value.ToString();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            p.Id = Convert.ToInt32(txt_id.Text);
            p.Name = txt_Name.Text;
            p.Price = Convert.ToDouble(txt_Price.Text);
            p.Amount = Convert.ToInt32(txt_Amount.Text);
            int resultado = db.Actualizar(p);

            if (resultado > 0)
            {
                MessageBox.Show("Los datos del producto se actualizaron", "Datos Actualizados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                db.Buscar(dataProducts);
            }
            else

            {
                MessageBox.Show("No se pudo actualizar", "Error al Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }



        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Esta Seguro que desea eliminar el producto Actual", "Estas Seguro ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (db.Eliminar(Convert.ToInt32(txt_id.Text)) > 0)
                {

                    MessageBox.Show("Producto Eliminado Correctamente!", "Producto Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el producto", "Producto No Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

            }
            else
                MessageBox.Show("Se cancelo la eliminacion", "Eliminacion Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}

