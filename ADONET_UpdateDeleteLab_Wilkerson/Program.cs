////// See https://aka.ms/new-console-template for more information
////Console.WriteLine("Hello, World!");




//using System;
//using ADONET_UpdateDeleteLab.Repositories;

//namespace ADONET_UpdateDeleteLab
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.Title = "ADO.NET Update, Delete & Transactions Lab";

//            // Configuration
//            string connectionString = GetConnectionString();
//            var repository = new OrderRepository(connectionString);

//            // Display menu
//            bool continueRunning = true;

//            while (continueRunning)
//            {
//                Console.Clear();
//                DisplayMenu();

//                Console.Write("\nSelect an option (1-4): ");
//                string choice = Console.ReadLine();

//                switch (choice)
//                {
//                    case "1":
//                        TestUpdateOrder(repository);
//                        break;

//                    case "2":
//                        TestDeleteOrderItem(repository);
//                        break;

//                    case "3":
//                        TestTransaction(repository);
//                        break;

//                    case "4":
//                        continueRunning = false;
//                        Console.WriteLine("\nExiting application...");
//                        break;

//                    default:
//                        Console.WriteLine("\nInvalid option. Press any key to try again.");
//                        Console.ReadKey();
//                        break;
//                }

//                if (continueRunning)
//                {
//                    Console.WriteLine("\nPress any key to return to menu...");
//                    Console.ReadKey();
//                }
//            }
//        }

//        static void DisplayMenu()
//        {
//            Console.WriteLine("=========================================");
//            Console.WriteLine("   ADO.NET UPDATE, DELETE & TRANSACTIONS");
//            Console.WriteLine("=========================================");
//            Console.WriteLine("\n1. UPDATE - Change Order Status");
//            Console.WriteLine("2. DELETE - Remove Order Item");
//            Console.WriteLine("3. TRANSACTION - Process Refund");
//            Console.WriteLine("4. Exit");
//            Console.WriteLine("=========================================");
//        }

//        static string GetConnectionString()
//        {
//            // For development - you can modify this as needed
//            return @"Server=localhost\SQLEXPRESS;Database=OrderDB;Integrated Security=True;TrustServerCertificate=True";

//            // Alternative for SQL Server authentication:
//            // return @"Server=localhost;Database=OrderDB;User Id=sa;Password=yourpassword;";
//        }

//        static void TestUpdateOrder(OrderRepository repository)
//        {
//            Console.WriteLine("\n=== TEST UPDATE OPERATION ===");
//            Console.Write("Enter Order ID to update: ");
//            int orderId = int.Parse(Console.ReadLine());

//            repository.DisplayOrderDetails(orderId);

//            Console.Write("\nEnter new status (Pending/Processing/Shipped): ");
//            string newStatus = Console.ReadLine();

//            Console.Write("Enter shipped date (YYYY-MM-DD) or press Enter for none: ");
//            string dateInput = Console.ReadLine();

//            DateTime? shippedDate = null;
//            if (!string.IsNullOrEmpty(dateInput))
//            {
//                shippedDate = DateTime.Parse(dateInput);
//            }

//            bool success = repository.UpdateOrderStatus(orderId, newStatus, shippedDate);
//            Console.WriteLine($"\nUPDATE Result: {(success ? "✅ SUCCESS" : "❌ FAILED")}");

//            if (success)
//            {
//                Console.WriteLine("\nUpdated Order Details:");
//                repository.DisplayOrderDetails(orderId);
//            }
//        }

//        static void TestDeleteOrderItem(OrderRepository repository)
//        {
//            Console.WriteLine("\n=== TEST DELETE OPERATION ===");
//            Console.Write("Enter Order Item ID to delete: ");
//            int itemId = int.Parse(Console.ReadLine());

//            Console.Write("Enter Order ID (for verification): ");
//            int orderId = int.Parse(Console.ReadLine());

//            repository.DisplayOrderDetails(orderId);

//            Console.Write("\nAre you sure you want to delete this item? (y/n): ");
//            string confirm = Console.ReadLine().ToLower();

//            if (confirm == "y")
//            {
//                bool success = repository.DeleteOrderItem(itemId);
//                Console.WriteLine($"\nDELETE Result: {(success ? "✅ SUCCESS" : "❌ FAILED")}");

//                if (success)
//                {
//                    Console.WriteLine("\nUpdated Order Details:");
//                    repository.DisplayOrderDetails(orderId);
//                }
//            }
//            else
//            {
//                Console.WriteLine("\nDelete operation cancelled.");
//            }
//        }

//        static void TestTransaction(OrderRepository repository)
//        {
//            Console.WriteLine("\n=== TEST TRANSACTION OPERATION ===");
//            Console.Write("Enter Order ID for refund: ");
//            int orderId = int.Parse(Console.ReadLine());

//            Console.Write("Enter Order Item ID to refund: ");
//            int itemId = int.Parse(Console.ReadLine());

//            Console.Write("Enter refund reason: ");
//            string reason = Console.ReadLine();

//            Console.WriteLine("\n⚠️  Starting Transaction...");
//            Console.WriteLine("Transaction steps:");
//            Console.WriteLine("  1. Delete the specified order item");
//            Console.WriteLine("  2. Recalculate order total");
//            Console.WriteLine("  3. Commit or Rollback");

//            Console.Write("\nProceed with transaction? (y/n): ");
//            string confirm = Console.ReadLine().ToLower();

//            if (confirm == "y")
//            {
//                Console.WriteLine("\nCurrent order state:");
//                repository.DisplayOrderDetails(orderId);

//                bool success = repository.ProcessOrderRefund(orderId, itemId, reason);
//                Console.WriteLine($"\nTRANSACTION Result: {(success ? "✅ COMMITTED" : "❌ ROLLED BACK")}");

//                if (success)
//                {
//                    Console.WriteLine("\nFinal order state:");
//                    repository.DisplayOrderDetails(orderId);
//                }
//            }
//            else
//            {
//                Console.WriteLine("\nTransaction cancelled.");
//            }
//        }
//    }
//}


using System;
using System.Data.SqlClient;
using ADONET_UpdateDeleteLab.Repositories;

namespace ADONET_UpdateDeleteLab
{
    class Program
    {
        static void Main()
        {
            Console.Title = "ADO.NET Lab - Connected to Your SQL Server";

            // DIRECT CONNECTION TO YOUR SERVER
            string connectionString = @"Server=DESKTOP-4CA94NS\JCW2025HOMEPCSQL;Database=OrderDB;Integrated Security=True;TrustServerCertificate=True";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("================================================");
            Console.WriteLine("  CONNECTING TO YOUR SQL SERVER:");
            Console.WriteLine($"  Instance: DESKTOP-4CA94NS\\JCW2025HOMEPCSQL");
            Console.WriteLine("================================================");
            Console.ResetColor();
            Console.WriteLine();

            // Test connection first
            if (!TestDatabaseConnection(connectionString))
            {
                Console.WriteLine("\n⚠️  Cannot continue without database connection.");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }

            // Initialize repository
            var repository = new OrderRepository(connectionString);

            // Run the main menu
            RunMainMenu(repository);
        }

        static bool TestDatabaseConnection(string connectionString)
        {
            Console.WriteLine("🔍 Testing database connection...");

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine("✅ Connected to SQL Server successfully!");

                    // Check if database exists
                    using (var command = new SqlCommand(
                        "IF DB_ID('OrderDB') IS NOT NULL SELECT 'Database exists' ELSE SELECT 'Database not found'",
                        connection))
                    {
                        string result = command.ExecuteScalar().ToString();
                        Console.WriteLine($"📊 Status: {result}");

                        if (result == "Database not found")
                        {
                            Console.WriteLine("\n🛠️  Creating database and tables...");
                            CreateDatabase(connection);
                        }
                    }

                    return true;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"❌ SQL Server Error: {sqlEx.Message}");

                // Provide specific troubleshooting
                if (sqlEx.Number == 53 || sqlEx.Number == 40)
                {
                    Console.WriteLine("\n🔧 TROUBLESHOOTING:");
                    Console.WriteLine("1. Make sure SQL Server is running:");
                    Console.WriteLine("   - Press Windows + R, type 'services.msc'");
                    Console.WriteLine("   - Find 'SQL Server (JCW2025HOMEPCSQL)'");
                    Console.WriteLine("   - Make sure it's 'Started'");
                    Console.WriteLine("\n2. Try these alternative connection strings:");
                    Console.WriteLine("   Server=DESKTOP-4CA94NS\\JCW2025HOMEPCSQL;Database=master;Integrated Security=True");
                    Console.WriteLine("   Server=.;Database=master;Integrated Security=True");
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                return false;
            }
        }

        static void CreateDatabase(SqlConnection connection)
        {
            string[] setupQueries =
            {
                // Create database if it doesn't exist
                @"IF DB_ID('OrderDB') IS NULL 
                  CREATE DATABASE OrderDB;",
                
                // Use the database
                @"USE OrderDB;",
                
                // Create Orders table
                @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
                  CREATE TABLE Orders (
                      OrderID INT PRIMARY KEY IDENTITY(1001,1),
                      CustomerID INT NOT NULL,
                      OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
                      TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
                      Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
                      ShippedDate DATETIME NULL
                  );",
                
                // Create OrderItems table
                @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderItems')
                  CREATE TABLE OrderItems (
                      OrderItemID INT PRIMARY KEY IDENTITY(5001,1),
                      OrderID INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderID),
                      ProductID INT NOT NULL,
                      ProductName NVARCHAR(100) NOT NULL,
                      Quantity INT NOT NULL,
                      UnitPrice DECIMAL(10,2) NOT NULL,
                      Subtotal AS (Quantity * UnitPrice)
                  );",
                
                // Insert sample data if empty
                @"IF NOT EXISTS (SELECT 1 FROM Orders)
                  BEGIN
                      INSERT INTO Orders (CustomerID, Status, TotalAmount) 
                      VALUES (1, 'Processing', 500.00),
                             (2, 'Pending', 750.50);
                      
                      INSERT INTO OrderItems (OrderID, ProductID, ProductName, Quantity, UnitPrice)
                      VALUES (1001, 101, 'Laptop', 1, 450.00),
                             (1001, 102, 'Mouse', 2, 25.00),
                             (1002, 103, 'Keyboard', 1, 75.50),
                             (1002, 104, 'Monitor', 1, 675.00);
                      
                      -- Update totals
                      UPDATE o
                      SET TotalAmount = (SELECT SUM(Quantity * UnitPrice) 
                                         FROM OrderItems oi 
                                         WHERE oi.OrderID = o.OrderID)
                      FROM Orders o;
                      
                      PRINT 'Sample data inserted successfully!';
                  END"
            };

            try
            {
                foreach (var query in setupQueries)
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("✅ Database and tables created successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Note: Some operations may have failed: {ex.Message}");
            }
        }

        static void RunMainMenu(OrderRepository repository)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                DisplayMenu();

                Console.Write("\nSelect option (1-5): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestUpdateOperation(repository);
                        break;
                    case "2":
                        TestDeleteOperation(repository);
                        break;
                    case "3":
                        TestTransactionOperation(repository);
                        break;
                    case "4":
                        ViewDatabaseStatus();
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine("\nExiting... Thank you!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Try again.");
                        break;
                }

                if (running && choice != "5")
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================");
            Console.WriteLine("  ADO.NET UPDATE, DELETE & TRANSACTIONS");
            Console.WriteLine("=========================================");
            Console.ResetColor();
            Console.WriteLine("\nConnected to: DESKTOP-4CA94NS\\JCW2025HOMEPCSQL");
            Console.WriteLine("Database: OrderDB");
            Console.WriteLine("\n1. UPDATE Order Status");
            Console.WriteLine("2. DELETE Order Item");
            Console.WriteLine("3. TRANSACTION Process Refund");
            Console.WriteLine("4. View Database Status");
            Console.WriteLine("5. Exit");
            Console.WriteLine("\n=========================================");
        }

        static void TestUpdateOperation(OrderRepository repository)
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE ORDER STATUS ===\n");

            Console.WriteLine("Sample Order IDs: 1001, 1002");
            Console.Write("Enter Order ID to update: ");
            int orderId = int.Parse(Console.ReadLine());

            repository.DisplayOrderDetails(orderId);

            Console.Write("\nEnter new status: ");
            string newStatus = Console.ReadLine();

            Console.Write("Shipped date (YYYY-MM-DD or Enter for NULL): ");
            string dateInput = Console.ReadLine();

            DateTime? shippedDate = null;
            if (!string.IsNullOrEmpty(dateInput))
                shippedDate = DateTime.Parse(dateInput);

            Console.WriteLine("\nExecuting UPDATE...");
            bool success = repository.UpdateOrderStatus(orderId, newStatus, shippedDate);

            Console.WriteLine($"\nResult: {(success ? "✅ SUCCESS" : "❌ FAILED")}");

            if (success)
            {
                Console.WriteLine("\nUpdated Order:");
                repository.DisplayOrderDetails(orderId);
            }
        }

        static void TestDeleteOperation(OrderRepository repository)
        {
            Console.Clear();
            Console.WriteLine("=== DELETE ORDER ITEM ===\n");

            Console.WriteLine("Sample Order IDs: 1001, 1002");
            Console.Write("Enter Order ID: ");
            int orderId = int.Parse(Console.ReadLine());

            Console.WriteLine("Sample Item IDs: 5001-5004");
            Console.Write("Enter OrderItem ID to delete: ");
            int itemId = int.Parse(Console.ReadLine());

            Console.WriteLine("\nCurrent order:");
            repository.DisplayOrderDetails(orderId);

            Console.Write($"\n⚠️  Confirm delete item #{itemId}? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                Console.WriteLine("\nExecuting DELETE...");
                bool success = repository.DeleteOrderItem(itemId);
                Console.WriteLine($"\nResult: {(success ? "✅ SUCCESS" : "❌ FAILED")}");

                if (success)
                {
                    Console.WriteLine("\nUpdated order:");
                    repository.DisplayOrderDetails(orderId);
                }
            }
            else
            {
                Console.WriteLine("\nDelete cancelled.");
            }
        }

        static void TestTransactionOperation(OrderRepository repository)
        {
            Console.Clear();
            Console.WriteLine("=== TRANSACTION: PROCESS REFUND ===\n");

            Console.WriteLine("Sample Order ID: 1001");
            Console.Write("Enter Order ID: ");
            int orderId = int.Parse(Console.ReadLine());

            Console.WriteLine("Sample Item IDs: 5001, 5002");
            Console.Write("Enter OrderItem ID to refund: ");
            int itemId = int.Parse(Console.ReadLine());

            Console.Write("Refund reason: ");
            string reason = Console.ReadLine();

            Console.WriteLine("\n⚠️  Starting transaction...");
            Console.WriteLine("This will:");
            Console.WriteLine("1. Delete the order item");
            Console.WriteLine("2. Update the order total");
            Console.WriteLine("3. Commit both or rollback both");

            Console.Write("\nProceed? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                Console.WriteLine("\nExecuting TRANSACTION...");
                bool success = repository.ProcessOrderRefund(orderId, itemId, reason);
                Console.WriteLine($"\nResult: {(success ? "✅ TRANSACTION COMMITTED" : "❌ TRANSACTION ROLLED BACK")}");
            }
            else
            {
                Console.WriteLine("\nTransaction cancelled.");
            }
        }

        static void ViewDatabaseStatus()
        {
            string connectionString = @"Server=DESKTOP-4CA94NS\JCW2025HOMEPCSQL;Database=OrderDB;Integrated Security=True;TrustServerCertificate=True";

            Console.Clear();
            Console.WriteLine("=== DATABASE STATUS ===\n");

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Count orders
                    using (var cmd1 = new SqlCommand("SELECT COUNT(*) FROM Orders", connection))
                    {
                        int orderCount = (int)cmd1.ExecuteScalar();
                        Console.WriteLine($"📦 Total Orders: {orderCount}");
                    }

                    // Count order items
                    using (var cmd2 = new SqlCommand("SELECT COUNT(*) FROM OrderItems", connection))
                    {
                        int itemCount = (int)cmd2.ExecuteScalar();
                        Console.WriteLine($"📝 Total Order Items: {itemCount}");
                    }

                    // List orders
                    Console.WriteLine("\n📋 Order List:");
                    Console.WriteLine(new string('-', 50));
                    using (var cmd3 = new SqlCommand("SELECT OrderID, Status, TotalAmount FROM Orders ORDER BY OrderID", connection))
                    using (var reader = cmd3.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Order #{reader["OrderID"]}: {reader["Status"]} - ${reader["TotalAmount"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }
    }
}