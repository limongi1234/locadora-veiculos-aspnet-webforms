using System;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.Hosting;

namespace Locadora
{
    /// <summary>
    /// Cria o banco Access (App_Data/banco.mdb) com a estrutura e dados fictícios
    /// na primeira execução, para que o projeto rode sem precisar do Microsoft Access.
    /// </summary>
    public static class BancoDeDados
    {
        private static readonly string[] Comandos =
        {
            "CREATE TABLE Marca (id INTEGER PRIMARY KEY, Descricao TEXT(50))",
            "CREATE TABLE Veiculos (Placa TEXT(8) PRIMARY KEY, Modelo TEXT(50), Ano INTEGER, [Fabricação] INTEGER, id_marca INTEGER, Motor TEXT(20))",
            "CREATE TABLE Dados (CPF DOUBLE PRIMARY KEY, Nome TEXT(100), [Endereço] TEXT(150), Telefone TEXT(20), RG TEXT(20), Email TEXT(100), TempodeEmprestimo INTEGER)",
            "CREATE TABLE Locacao (numero INTEGER PRIMARY KEY, [data] DATETIME, dataDevolucao DATETIME, id_cliente DOUBLE)",
            "CREATE TABLE item_locacao (numero INTEGER, placa TEXT(8))",
            "CREATE TABLE Usuarios (Usuarioid INTEGER PRIMARY KEY, Login TEXT(50), Senha TEXT(50))",

            // Dados fictícios
            "INSERT INTO Marca (id, Descricao) VALUES (1, 'Fiat')",
            "INSERT INTO Marca (id, Descricao) VALUES (2, 'Volkswagen')",
            "INSERT INTO Marca (id, Descricao) VALUES (3, 'Chevrolet')",
            "INSERT INTO Veiculos (Placa, Modelo, Ano, [Fabricação], id_marca, Motor) VALUES ('ABC1234', 'Uno', 2012, 2011, 1, '1.0')",
            "INSERT INTO Veiculos (Placa, Modelo, Ano, [Fabricação], id_marca, Motor) VALUES ('DEF5678', 'Gol', 2012, 2012, 2, '1.6')",
            "INSERT INTO Veiculos (Placa, Modelo, Ano, [Fabricação], id_marca, Motor) VALUES ('GHI9012', 'Onix', 2013, 2012, 3, '1.4')",
            "INSERT INTO Dados (CPF, Nome, [Endereço], Telefone, RG, Email, TempodeEmprestimo) VALUES (11122233344, 'Cliente Exemplo', 'Rua Fictícia, 100', '(21) 0000-0000', '000000000', 'cliente@exemplo.com', 7)",
            "INSERT INTO Usuarios (Usuarioid, Login, Senha) VALUES (1, 'ADMIN', 'admin')"
        };

        public static void CriarSeNaoExistir()
        {
            string caminho = HostingEnvironment.MapPath("~/App_Data/banco.mdb");
            if (File.Exists(caminho))
                return;

            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            string stringConexao = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + caminho + ";";

            // Cria o arquivo .mdb vazio usando o ADOX (componente do Windows)
            Type tipoCatalogo = Type.GetTypeFromProgID("ADOX.Catalog");
            object catalogo = Activator.CreateInstance(tipoCatalogo);
            try
            {
                tipoCatalogo.InvokeMember("Create", BindingFlags.InvokeMethod, null, catalogo, new object[] { stringConexao });
                object conexaoAdo = tipoCatalogo.InvokeMember("ActiveConnection", BindingFlags.GetProperty, null, catalogo, null);
                if (conexaoAdo != null)
                {
                    conexaoAdo.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, conexaoAdo, null);
                    Marshal.FinalReleaseComObject(conexaoAdo);
                }
            }
            finally
            {
                Marshal.FinalReleaseComObject(catalogo);
            }

            using (OleDbConnection conexao = new OleDbConnection(stringConexao))
            {
                conexao.Open();
                foreach (string sql in Comandos)
                {
                    using (OleDbCommand comando = new OleDbCommand(sql, conexao))
                    {
                        comando.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
