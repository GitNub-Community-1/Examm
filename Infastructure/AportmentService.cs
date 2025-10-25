using System.Data;
using Domain;
using Npgsql;

namespace Infastructure;

public class AportmentService
{
    string conn = "Host=localhost;Port=5432;Database=examm;Username=postgres;Password=maradona@$$34;";
    public NpgsqlConnection GetConnect()
    {
        return new NpgsqlConnection(conn);
    }
    public void CreateTable()
    {
        using var conn = GetConnect();
        conn.Open();
        string query = "create table if not exists aportment(id serial primary key, area numeric(10,2), floor int,bedrooms int,price decimal,num int,description varchar)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }
    public void AddAport(Aportment aportment)
    {
        using var conn = GetConnect();
        conn.Open();
        string query = "insert into aportment(area,floor,bedrooms,price,num,description) " +
        "values (@area, @floor, @bedrooms, @price, @num, @description)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("area", aportment.Area);
        cmd.Parameters.AddWithValue("floor", aportment.Floor);
        cmd.Parameters.AddWithValue("bedrooms", aportment.Bedrooms);
        cmd.Parameters.AddWithValue("price", aportment.Price);
        cmd.Parameters.AddWithValue("num", aportment.Num);
        cmd.Parameters.AddWithValue("description", aportment.desc);
        cmd.ExecuteNonQuery();
    }
    public List<Aportment> ShowByArea(decimal area)
    {
        List<Aportment> apr = new List<Aportment>();
        using var conn = GetConnect();
        conn.Open();
        if (area < 48)
        {
            string query = $"select * from aportment where area < 48";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Aportment ap = new Aportment();
                ap.Id = reader.GetInt32(0);
                ap.Area = reader.GetDecimal(1);
                ap.Floor = reader.GetInt32(2);
                ap.Bedrooms = reader.GetInt32(3);
                ap.Price = reader.GetDecimal(4);
                ap.Num = reader.GetInt32(5);
                ap.desc = reader.GetString(6);
                apr.Add(ap);
            }
        }
        else if (area >= 48 && area <= 60)
        {
            string query = $"select * from aportment where area between 48 and 60";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Aportment ap = new Aportment();
                ap.Id = reader.GetInt32(0);
                ap.Area = reader.GetDecimal(1);
                ap.Floor = reader.GetInt32(2);
                ap.Bedrooms = reader.GetInt32(3);
                ap.Price = reader.GetDecimal(4);
                ap.Num = reader.GetInt32(5);
                ap.desc = reader.GetString(6);
                apr.Add(ap);
            }
        }
        else if (area >= 61 && area <= 70)
        {
            string query = $"select * from aportment where area between 61 and 70";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Aportment ap = new Aportment();
                ap.Id = reader.GetInt32(0);
                ap.Area = reader.GetDecimal(1);
                ap.Floor = reader.GetInt32(2);
                ap.Bedrooms = reader.GetInt32(3);
                ap.Price = reader.GetDecimal(4);
                ap.Num = reader.GetInt32(5);
                ap.desc = reader.GetString(6);
                apr.Add(ap);
            }
        }
        else if (area > 70)
        {
            string query = $"select * from aportment where area>70";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Aportment ap = new Aportment();
                ap.Id = reader.GetInt32(0);
                ap.Area = reader.GetDecimal(1);
                ap.Floor = reader.GetInt32(2);
                ap.Bedrooms = reader.GetInt32(3);
                ap.Price = reader.GetDecimal(4);
                ap.Num = reader.GetInt32(5);
                ap.desc = reader.GetString(6);
                apr.Add(ap);
            }
        }
        return apr;
    }
    public void UpdateByNum(int num)
    {
        System.Console.WriteLine($"Please past new price for aportment where num is {num}");
        decimal a = decimal.Parse(Console.ReadLine());
        using var conn = GetConnect();
        conn.Open();
        string query = $"update aportment set price = @newPrice where num = @num";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("newPrice", a);
        cmd.Parameters.AddWithValue("num", num);
        cmd.ExecuteNonQuery();
    }
    public void DeleteByNum(int num)
    {
        using var conn = GetConnect();
        conn.Open();
        string query = $"delete from aportment where num = @num";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("num", num);
        cmd.ExecuteNonQuery();
    }
    public void ShowAll()
    {
        using var conn = GetConnect();
        conn.Open();
        string query = "SELECT * FROM aportment";
        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        DataTable dt = ds.Tables[0];
        Console.WriteLine("ID: | AREA: | FLOOR: | BEDROOMS: | PRICE: | NUM: | DESC:");
        Console.WriteLine("--------------------------------------------------");
        foreach (DataRow row in dt.Rows)
        {
            Console.WriteLine($"{row["id"]} | {row["area"]} | {row["floor"]} | {row["bedrooms"]} | {row["price"]}$ | {row["num"]} | {row["description"]}");
        }
    }
}