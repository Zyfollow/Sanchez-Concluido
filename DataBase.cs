using System;
using System.Data.SQLite;

namespace SanchezPronto
{
    public class Database
    {
        private SQLiteConnection connection;

        // Construtor que inicializa a conexão com o banco
        public Database()
        {
            string connectionString = "Data Source=products.db;Version=3;";
            connection = new SQLiteConnection(connectionString);
            connection.Open();  // Abre a conexão com o banco de dados
        }

        // Criação da tabela de produtos (se não existir)
        public void CreateTable()
        {
            string createTableQuery = "CREATE TABLE IF NOT EXISTS Products (Id INTEGER PRIMARY KEY, Name TEXT, Price REAL, Category TEXT, IsActive BOOLEAN)";
            using (var command = new SQLiteCommand(createTableQuery, connection))
            {
                command.ExecuteNonQuery();  // Executa o comando de criação da tabela
            }
        }

        // Inserir um produto no banco
        public void InsertProduct(Product product)
        {
            string insertQuery = "INSERT INTO Products (Name, Price, Category, IsActive) VALUES (@name, @price, @category, @isActive)";
            using (var command = new SQLiteCommand(insertQuery, connection))
            {
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@price", product.Price);
                command.Parameters.AddWithValue("@category", product.Category);
                command.Parameters.AddWithValue("@isActive", product.IsActive);
                command.ExecuteNonQuery();  // Executa o comando de inserção
            }
        }

        // Atualizar o status (ativo/inativo) de um produto
        public void UpdateProductStatus(int productId, bool isActive)
        {
            string updateQuery = "UPDATE Products SET IsActive = @isActive WHERE Id = @id";
            using (var command = new SQLiteCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@isActive", isActive);
                command.Parameters.AddWithValue("@id", productId);
                command.ExecuteNonQuery();  // Executa o comando de atualização
            }
        }

        // Obter todos os produtos ativos
        public SQLiteDataReader GetActiveProducts()
        {
            string selectQuery = "SELECT * FROM Products WHERE IsActive = 1";  // Busca apenas produtos ativos
            var command = new SQLiteCommand(selectQuery, connection);
            return command.ExecuteReader();  // Retorna o leitor de dados
        }

        // Obter todos os produtos inativos
        public SQLiteDataReader GetInactiveProducts()
        {
            string selectQuery = "SELECT * FROM Products WHERE IsActive = 0";  // Busca apenas produtos inativos
            var command = new SQLiteCommand(selectQuery, connection);
            return command.ExecuteReader();  // Retorna o leitor de dados
        }

        // Fechar a conexão com o banco
        public void CloseConnection()
        {
            connection.Close();
        }
    }
}
