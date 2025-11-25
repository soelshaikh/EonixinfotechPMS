using Eonixinfotech_Practical.Models;
using Microsoft.Data.SqlClient;
using System.Collections;
using System.Data;

namespace Eonixinfotech_Practical.Services
{
    public class ProductService : IProductService
    {
        private readonly string _connection;

        public ProductService(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }

        public static class Fields
        {
            public const string Id = "@Id";
            public const string ProductNo = "@ProductNo";
            public const string ProductName = "@ProductName";
            public const string CostPrice = "@CostPrice";
            public const string Qty = "@Qty";

            public const string Result = "@Result";
            public const string Message = "@Message";
            public const string NewId = "@NewId";
        }

        private async Task<DataTable> ExecuteReader(string sp, Hashtable prms)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connection))
            using (var cmd = new SqlCommand(sp, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (prms != null)
                {
                    foreach (DictionaryEntry d in prms)
                    {
                        if (d.Value is SqlParameter p)
                            cmd.Parameters.Add(p);
                        else
                            cmd.Parameters.AddWithValue(d.Key.ToString(), d.Value ?? DBNull.Value);
                    }
                }

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }

        private async Task<Dictionary<string, object>> ExecuteNonQuery(string sp, Hashtable prms)
        {
            var outputs = new Dictionary<string, object>();

            using (var conn = new SqlConnection(_connection))
            using (var cmd = new SqlCommand(sp, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                foreach (DictionaryEntry d in prms)
                {
                    cmd.Parameters.Add(d.Value is SqlParameter p
                        ? p
                        : new SqlParameter(d.Key.ToString(), d.Value ?? DBNull.Value));
                }

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                foreach (SqlParameter p in cmd.Parameters)
                {
                    if (p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput)
                        outputs[p.ParameterName] = p.Value;
                }
            }

            return outputs;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var dt = await ExecuteReader("P_GET_Products", null);
            var list = new List<Product>();

            foreach (DataRow r in dt.Rows)
            {
                list.Add(MapProduct(r));
            }

            return list;
        }

        public async Task<Product> GetProductByIdAsync(Guid id)
        {
            var prms = new Hashtable
            {
                [Fields.Id] = id
            };

            var dt = await ExecuteReader("P_GET_Product", prms);
            if (dt.Rows.Count == 0)
                return null;

            return MapProduct(dt.Rows[0]);
        }

        public async Task<(bool Success, string Message)> CreateProductAsync(Product p)
        {
            var prms = new Hashtable
            {
                [Fields.Id] = new SqlParameter(Fields.Id, SqlDbType.UniqueIdentifier) { Value = DBNull.Value },
                [Fields.ProductNo] = p.ProductNo,
                [Fields.ProductName] = p.ProductName,
                [Fields.CostPrice] = p.CostPrice,
                [Fields.Qty] = p.Qty,

                [Fields.Result] = new SqlParameter(Fields.Result, SqlDbType.Int) { Direction = ParameterDirection.Output },
                [Fields.Message] = new SqlParameter(Fields.Message, SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output },
            };

            var output = await ExecuteNonQuery("P_AU_Product", prms);

            bool success = Convert.ToInt32(output[Fields.Result]) == 1;
            string message = output[Fields.Message]?.ToString();

            return (success, message);
        }

        public async Task<(bool Success, string Message)> UpdateProductAsync(Product p)
        {
            var prms = new Hashtable
            {
                [Fields.Id] = p.Id,
                [Fields.ProductNo] = p.ProductNo,
                [Fields.ProductName] = p.ProductName,
                [Fields.CostPrice] = p.CostPrice,
                [Fields.Qty] = p.Qty,

                [Fields.Result] = new SqlParameter(Fields.Result, SqlDbType.Int) { Direction = ParameterDirection.Output },
                [Fields.Message] = new SqlParameter(Fields.Message, SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output }
            };

            var output = await ExecuteNonQuery("P_AU_Product", prms);

            bool success = Convert.ToInt32(output[Fields.Result]) == 1;
            string message = output[Fields.Message]?.ToString();

            return (success, message);
        }

        public async Task<(bool Success, string Message)> DeleteProductAsync(Guid id)
        {
            var prms = new Hashtable
            {
                [Fields.Id] = id,
                [Fields.Result] = new SqlParameter(Fields.Result, SqlDbType.Int) { Direction = ParameterDirection.Output },
                [Fields.Message] = new SqlParameter(Fields.Message, SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output }
            };

            var output = await ExecuteNonQuery("P_D_Product", prms);

            bool success = Convert.ToInt32(output[Fields.Result]) == 1;
            string message = output[Fields.Message]?.ToString();

            return (success, message);
        }

        public async Task<ProductStats> GetProductStatsAsync()
        {
            var dt = await ExecuteReader("P_GET_ProductStats", null);

            if (dt.Rows.Count == 0)
                return null;

            DataRow r = dt.Rows[0];

            return new ProductStats
            {
                TotalProducts = Convert.ToInt32(r[0]),
                TotalQty = r.IsNull(1) ? null : (int?)Convert.ToInt32(r[1]),
                TotalCostValue = r.IsNull(2) ? null : (decimal?)Convert.ToDecimal(r[2]),
                TotalSalesValue = r.IsNull(3) ? null : (decimal?)Convert.ToDecimal(r[3]),
                AvgCostPrice = r.IsNull(4) ? null : (decimal?)Convert.ToDecimal(r[4]),
                AvgSalesPrice = r.IsNull(5) ? null : (decimal?)Convert.ToDecimal(r[5]),
                MaxSalesPrice = r.IsNull(6) ? null : (decimal?)Convert.ToDecimal(r[6]),
                MinCostPrice = r.IsNull(7) ? null : (decimal?)Convert.ToDecimal(r[7])
            };
        }

        private Product MapProduct(DataRow r)
        {
            var p = new Product
            {
                Id = r.Field<Guid>("Id"),
                ProductNo = r.Field<int>("ProductNo"),
                ProductName = r.Field<string>("ProductName"),
                CostPrice = r.Field<decimal>("CostPrice"),
                Qty = r.Field<int>("Qty")
            };

            p.SetSalesPrice(r.Field<decimal>("SalesPrice"));

            return p;
        }
    }
}