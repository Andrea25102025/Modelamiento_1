using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace Modelamiento_1
{
    internal class dnGeneral
    {

        public MySqlConnection conectar()
        {
            // Asegúrate de usar "dbmodsoft" como confirmaste antes
            MySqlConnection conectar = new MySqlConnection("server=127.0.0.1; database=dbmodsoft; Uid=root; pwd=;");
            try
            {
                conectar.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar...");
            }
            return conectar;
        }
        public int Agregar(Products p)
        {
            try
            {
                int retorno = 0;

                MySqlCommand comando = new MySqlCommand(String.Format("INSERT INTO tbl_products (id, name, price, amount) VALUES ({0},'{1}',{2}, {3})",
                    p.Id, p.Name, p.Price, p.Amount), this.conectar());
                retorno = comando.ExecuteNonQuery();

                return retorno;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        public void Buscar(DataGridView grilla)
        {
            //List<Docente> miLista = new List<Docente>();
            if (grilla.Rows.Count >= 0)
            {
                grilla.Rows.Clear();
            }
            try
            {

                MySqlCommand _comando = new MySqlCommand(String.Format("SELECT * FROM tbl_products "), this.conectar());
                MySqlDataReader _reader = _comando.ExecuteReader();
                while (_reader.Read())
                {
                    Products p = new Products();
                    p.Id = _reader.GetInt32(0);
                    p.Name = _reader.GetString(1);
                    p.Price = _reader.GetDouble(2);
                    p.Amount = _reader.GetInt32(3);
                    string[] rows = new string[]
                                    {
                        Convert.ToString(p.Id),
                    p.Name,
                    Convert.ToString(p.Price),
                    Convert.ToString(p.Amount),
                    Convert.ToString(p.CalculatePrice()),
                    Convert.ToString(p.CalculateIva()),
                    Convert.ToString(p.CalculatePriceFinal())
                    }
                    ;
                    grilla.Rows.Add(rows);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error al listar los datos de la DB");
            }
        }
        public int Actualizar(Products p)
        {
            int retorno = 0;
            MySqlConnection conexion = this.conectar();
            MySqlCommand comando = new MySqlCommand(string.Format("Update tbl_products set name = '{0}', price ='{1}', amount = '{2} where Id = {3}", p.Name, p.Price, p.Amount, p.Id), conexion);
            retorno = comando.ExecuteNonQuery();
            conexion.Close();
            return retorno;
        }
        public int Eliminar(int Id)
        {
            int retorno = 0;
            MySqlConnection conexion = this.conectar();
            MySqlCommand comando = new MySqlCommand(string.Format("Delete From tbl_products where Id ={0}",Id), conexion);

            retorno = comando.ExecuteNonQuery();
            conexion.Close();
            return retorno;
        }
    }
}
