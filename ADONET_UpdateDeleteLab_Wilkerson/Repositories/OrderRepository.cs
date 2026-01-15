////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace ADONET_UpdateDeleteLab_Wilkerson.Repositories
////{
////    internal class OrderRepository
////    {
////    }
////}



//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Transactions;
//using ADONET_UpdateDeleteLab.Models;

//namespace ADONET_UpdateDeleteLab.Repositories
//{
//    public class OrderRepository
//    {
//        private readonly string _connectionString;

//        public OrderRepository(string connectionString)
//        {
//            _connectionString = connectionString;
//        }

//        private SqlConnection CreateConnection()
//        {
//            return new SqlConnection(_connectionString);
//        }

//        // UPDATE Method for Orders
//        public bool UpdateOrderStatus(int orderId, string newStatus, DateTime? shippedDate = null)
//        {
//            const string query = @"
//                UPDATE dbo.Orders 
//                SET Status = @Status, 
//                    ShippedDate = @ShippedDate
//                WHERE OrderID = @OrderID";

//            try
//            {
//                using (var connection = CreateConnection())
//                using (var command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@OrderID", orderId);
//                    command.Parameters.AddWithValue("@Status", newStatus);

//                    if (shippedDate.HasValue)
//                        command.Parameters.AddWithValue("@ShippedDate", shippedDate.Value);
//                    else
//                        command.Parameters.AddWithValue("@ShippedDate", DBNull.Value);

//                    connection.Open();
//                    int rowsAffected = command.ExecuteNonQuery();
//                    return rowsAffected > 0;
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error updating order: {ex.Message}");
//                return false;
//            }
//        }

//        // DELETE Method for OrderItems
//        public bool DeleteOrderItem(int orderItemId)
//        {
//            const string query = @"
//                DELETE FROM dbo.OrderItems 
//                WHERE OrderItemID = @OrderItemID";

//            try
//            {
//                using (var connection = CreateConnection())
//                using (var command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@OrderItemID", orderItemId);
//                    connection.Open();
//                    int rowsAffected = command.ExecuteNonQuery();
//                    return rowsAffected > 0;
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error deleting order item: {ex.Message}");
//                return false;
//            }
//        }

//        // TRANSACTION Method
//        public bool ProcessOrderRefund(int orderId, int orderItemIdToRemove, string refundReason)
//        {
//            using (var scope = new TransactionScope())
//            {
//                try
//                {
//                    using (var connection = CreateConnection())
//                    {
//                        connection.Open();

//                        // 1. Delete order item
//                        const string deleteQuery = @"
//                            DELETE FROM dbo.OrderItems 
//                            WHERE OrderItemID = @OrderItemID 
//                            AND OrderID = @OrderID";

//                        using (var deleteCommand = new SqlCommand(deleteQuery, connection))
//                        {
//                            deleteCommand.Parameters.AddWithValue("@OrderItemID", orderItemIdToRemove);
//                            deleteCommand.Parameters.AddWithValue("@OrderID", orderId);
//                            int itemsDeleted = deleteCommand.ExecuteNonQuery();

//                            if (itemsDeleted == 0)
//                            {
//                                throw new Exception("Order item not found");
//                            }
//                        }

//                        // 2. Update order total
//                        const string updateQuery = @"
//                            UPDATE dbo.Orders 
//                            SET TotalAmount = (
//                                SELECT ISNULL(SUM(Quantity * UnitPrice), 0)
//                                FROM dbo.OrderItems 
//                                WHERE OrderID = @OrderID
//                            )
//                            WHERE OrderID = @OrderID";

//                        using (var updateCommand = new SqlCommand(updateQuery, connection))
//                        {
//                            updateCommand.Parameters.AddWithValue("@OrderID", orderId);
//                            updateCommand.ExecuteNonQuery();
//                        }

//                        scope.Complete();
//                        Console.WriteLine($"✓ Refund processed for order {orderId}");
//                        return true;
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"✗ Transaction failed: {ex.Message}");
//                    return false;
//                }
//            }
//        }

//        // Helper method to display order details
//        public void DisplayOrderDetails(int orderId)
//        {
//            const string query = @"
//                SELECT o.OrderID, o.Status, o.TotalAmount,
//                       oi.OrderItemID, oi.ProductName, oi.Quantity, oi.UnitPrice
//                FROM dbo.Orders o
//                LEFT JOIN dbo.OrderItems oi ON o.OrderID = oi.OrderID
//                WHERE o.OrderID = @OrderID";

//            try
//            {
//                using (var connection = CreateConnection())
//                using (var command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@OrderID", orderId);
//                    connection.Open();

//                    using (var reader = command.ExecuteReader())
//                    {
//                        Console.WriteLine($"\n📋 Order Details for Order #{orderId}:");
//                        Console.WriteLine(new string('-', 50));

//                        bool hasRows = false;
//                        while (reader.Read())
//                        {
//                            hasRows = true;
//                            if (reader["OrderItemID"] != DBNull.Value)
//                            {
//                                Console.WriteLine($"   Product: {reader["ProductName"]}");
//                                Console.WriteLine($"   Quantity: {reader["Quantity"]} @ ${reader["UnitPrice"]}");
//                            }
//                            else
//                            {
//                                Console.WriteLine($"   Status: {reader["Status"]}");
//                                Console.WriteLine($"   Total: ${reader["TotalAmount"]}");
//                            }
//                        }

//                        if (!hasRows)
//                            Console.WriteLine("   No order found with this ID");
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error displaying order: {ex.Message}");
//            }
//        }
//    }
//}










using System;
using System.Data.SqlClient;
using System.Transactions;

namespace ADONET_UpdateDeleteLab.Repositories
{
    public class OrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool UpdateOrderStatus(int orderId, string newStatus, DateTime? shippedDate = null)
        {
            Console.WriteLine($"\n💾 Executing UPDATE on Order #{orderId}");
            Console.WriteLine($"   Connection: {_connectionString}");

            string query = @"
                UPDATE Orders 
                SET Status = @Status, 
                    ShippedDate = @ShippedDate
                WHERE OrderID = @OrderID";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);
                    command.Parameters.AddWithValue("@Status", newStatus);

                    if (shippedDate.HasValue)
                        command.Parameters.AddWithValue("@ShippedDate", shippedDate.Value);
                    else
                        command.Parameters.AddWithValue("@ShippedDate", DBNull.Value);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    Console.WriteLine($"   ✅ Rows updated: {rowsAffected}");
                    return rowsAffected > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"   ❌ SQL Error #{sqlEx.Number}: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteOrderItem(int orderItemId)
        {
            Console.WriteLine($"\n🗑️  Executing DELETE on OrderItem #{orderItemId}");

            string query = "DELETE FROM OrderItems WHERE OrderItemID = @OrderItemID";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderItemID", orderItemId);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    Console.WriteLine($"   ✅ Rows deleted: {rowsAffected}");
                    return rowsAffected > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"   ❌ SQL Error #{sqlEx.Number}: {sqlEx.Message}");
                return false;
            }
        }

        public bool ProcessOrderRefund(int orderId, int orderItemIdToRemove, string refundReason)
        {
            Console.WriteLine($"\n💳 Starting TRANSACTION for Order #{orderId}");
            Console.WriteLine("   Steps:");
            Console.WriteLine("   1. Begin Transaction");
            Console.WriteLine($"   2. Delete Item #{orderItemIdToRemove}");
            Console.WriteLine($"   3. Update Order #{orderId} total");
            Console.WriteLine("   4. Commit or Rollback");

            using (var scope = new TransactionScope())
            {
                try
                {
                    using (var connection = new SqlConnection(_connectionString))
                    {
                        connection.Open();

                        // 1. Delete item
                        string deleteQuery = @"
                            DELETE FROM OrderItems 
                            WHERE OrderItemID = @OrderItemID 
                            AND OrderID = @OrderID";

                        using (var deleteCmd = new SqlCommand(deleteQuery, connection))
                        {
                            deleteCmd.Parameters.AddWithValue("@OrderItemID", orderItemIdToRemove);
                            deleteCmd.Parameters.AddWithValue("@OrderID", orderId);
                            int deleted = deleteCmd.ExecuteNonQuery();
                            Console.WriteLine($"   ✅ Deleted {deleted} item(s)");

                            if (deleted == 0)
                                throw new Exception("Item not found - rolling back");
                        }

                        // 2. Update total
                        string updateQuery = @"
                            UPDATE Orders 
                            SET TotalAmount = (
                                SELECT ISNULL(SUM(Quantity * UnitPrice), 0)
                                FROM OrderItems 
                                WHERE OrderID = @OrderID
                            )
                            WHERE OrderID = @OrderID";

                        using (var updateCmd = new SqlCommand(updateQuery, connection))
                        {
                            updateCmd.Parameters.AddWithValue("@OrderID", orderId);
                            int updated = updateCmd.ExecuteNonQuery();
                            Console.WriteLine($"   ✅ Updated {updated} order(s)");
                        }

                        scope.Complete();
                        Console.WriteLine("   ✅ Transaction COMMITTED successfully");
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ Transaction failed: {ex.Message}");
                    Console.WriteLine("   🔄 Rolling back all changes...");
                    return false;
                }
            }
        }

        public void DisplayOrderDetails(int orderId)
        {
            Console.WriteLine($"\n🔍 Fetching details for Order #{orderId}...");

            string query = @"
                SELECT o.OrderID, o.Status, o.TotalAmount, o.OrderDate,
                       oi.OrderItemID, oi.ProductName, oi.Quantity, oi.UnitPrice
                FROM Orders o
                LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                WHERE o.OrderID = @OrderID";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        bool hasData = false;

                        while (reader.Read())
                        {
                            if (!hasData)
                            {
                                Console.WriteLine($"\n📋 Order #{reader["OrderID"]}");
                                Console.WriteLine($"   Status: {reader["Status"]}");
                                Console.WriteLine($"   Total: ${reader["TotalAmount"]}");
                                Console.WriteLine($"   Date: {((DateTime)reader["OrderDate"]).ToShortDateString()}");
                                Console.WriteLine("\n   📦 Items:");
                                hasData = true;
                            }

                            if (reader["OrderItemID"] != DBNull.Value)
                            {
                                Console.WriteLine($"     • {reader["ProductName"]} " +
                                                  $"(Qty: {reader["Quantity"]} @ ${reader["UnitPrice"]})");
                            }
                        }

                        if (!hasData)
                            Console.WriteLine($"   ❌ Order #{orderId} not found");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Error loading order: {ex.Message}");
            }
        }
    }
}