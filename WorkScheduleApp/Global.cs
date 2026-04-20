using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public static class Global
    {
        public static List<Employee> Employees = new List<Employee>();
        public static string AdminLogin;
        public static string AdminPassword;
        public static bool IsDarkMode;
        private static string MySqlConnectionString = "Server=217.60.25.214;Database=barontnt;Uid=barontnt;Pwd=wefmjiwfhbdwy8iegfb82bdf;";

        public static void InitializeData()
        {
            try
            {
                if (IsInternetAvailable())
                {
                    LoadFromMySQL();
                }
                else
                {
                    LoadFromLocalCSV();
                }
            }
            catch
            {
                LoadFromLocalCSV();
            }
        }

        private static bool IsInternetAvailable()
        {
            try
            {
                using (var client = new System.Net.WebClient())
                using (client.OpenRead("https://mail.ru"))
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static void LoadFromMySQL()
        {
            try
            {
                using (var connection = new MySqlConnection(MySqlConnectionString))
                {
                    connection.Open();
                    using (var cmd = new MySqlCommand("SELECT * FROM employees", connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        Employees.Clear();
                        while (reader.Read())
                        {
                            var emp = new Employee(
                                reader["name"].ToString(),
                                Color.FromArgb(
                                    Convert.ToInt32(reader["Lcolor_r"]),
                                    Convert.ToInt32(reader["Lcolor_g"]),
                                    Convert.ToInt32(reader["Lcolor_b"])
                                ), 
                                Color.FromArgb(
                                    Convert.ToInt32(reader["Dcolor_r"]),
                                    Convert.ToInt32(reader["Dcolor_g"]),
                                    Convert.ToInt32(reader["Dcolor_b"])
                                ),
                                DateTime.Parse(reader["start_date"].ToString())
                            );
                            emp.Vacations = LoadEmployeeVacations(connection, emp.Name);
                            emp.SwapDates = LoadEmployeeSwaps(connection, emp.Name);

                            Employees.Add(emp);
                        }
                    }
                    using (var cmd = new MySqlCommand("SELECT * FROM settings WHERE id = 1", connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            AdminLogin = reader["admin_login"].ToString();
                            AdminPassword = reader["admin_password"].ToString();
                        }
                    }
                    SaveEmployees(Path.Combine(Application.StartupPath, "employees.csv"));
                    SaveSettings(Path.Combine(Application.StartupPath, "settings.txt"));
                }
            }
            catch
            {
                LoadFromLocalCSV();
            }
        }

        private static List<DateTime> LoadEmployeeVacations(MySqlConnection connection, string employeeName)
        {
            var vacations = new List<DateTime>();
            using (var cmd = new MySqlCommand("SELECT vacation_date FROM employee_vacations WHERE employee_name = @name", connection))
            {
                cmd.Parameters.AddWithValue("@name", employeeName);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        vacations.Add(DateTime.Parse(reader["vacation_date"].ToString()));
                    }
                }
            }
            return vacations;
        }

        private static Dictionary<DateTime, Employee> LoadEmployeeSwaps(MySqlConnection connection, string employeeName)
        {
            var swaps = new Dictionary<DateTime, Employee>();
            using (var cmd = new MySqlCommand("SELECT swap_date, swap_with FROM employee_swaps WHERE employee_name = @name", connection))
            {
                cmd.Parameters.AddWithValue("@name", employeeName);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var swapDate = DateTime.Parse(reader["swap_date"].ToString());
                        var swapWithName = reader["swap_with"].ToString();
                        var swapWith = Employees.FirstOrDefault(e => e.Name == swapWithName);
                        if (swapWith != null)
                        {
                            swaps[swapDate] = swapWith;
                        }
                    }
                }
            }
            return swaps;
        }

        private static void LoadFromLocalCSV()
        {
            string employeesPath = Path.Combine(Application.StartupPath, "employees.csv");
            string settingsPath = Path.Combine(Application.StartupPath, "settings.txt");

            if (File.Exists(employeesPath))
            {
                LoadEmployees(employeesPath);
            }
            else
            {
                InitializeEmployees();
            }

            if (File.Exists(settingsPath))
            {
                LoadSettings(settingsPath);
            }
        }
        public static void UpdateDatabaseFromAdmin()
        {
            try
            {
                if (!IsInternetAvailable())
                {
                    MessageBox.Show("Нет подключения к интернету. Невозможно обновить базу данных.",
                                  "Ошибка сети", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = new MySqlConnection(MySqlConnectionString))
                {
                    connection.Open();

                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            new MySqlCommand("DELETE FROM employees", connection, transaction).ExecuteNonQuery();
                            new MySqlCommand("DELETE FROM employee_vacations", connection, transaction).ExecuteNonQuery();
                            new MySqlCommand("DELETE FROM employee_swaps", connection, transaction).ExecuteNonQuery();

                            foreach (var emp in Employees)
                            {

                                var empCmd = new MySqlCommand(
                                    "INSERT INTO employees (name_,Lcolor_r,Lcolor_g,Lcolor_b,Dcolor_r,Dcolor_g,Dcolor_b,start_date) " +
                                    "VALUES (@name,@Lr,@Lg,@Lb,@Dr,@Dg,@Db,@start)", connection);
                                empCmd.Parameters.AddWithValue("@name", emp.Name);
                                empCmd.Parameters.AddWithValue("@Lr", emp.LightColor.R);
                                empCmd.Parameters.AddWithValue("@Lg", emp.LightColor.G);
                                empCmd.Parameters.AddWithValue("@Lb", emp.LightColor.B);
                                empCmd.Parameters.AddWithValue("@Dr", emp.DarkColor.R);
                                empCmd.Parameters.AddWithValue("@Dg", emp.DarkColor.G);
                                empCmd.Parameters.AddWithValue("@Db", emp.DarkColor.B);
                                empCmd.Parameters.AddWithValue("@start", emp.StartDate.ToString("yyyy-MM-dd"));
                                empCmd.ExecuteNonQuery();
                                var empId = new MySqlCommand("SELECT employees.id FROM employees WHERE name_ = @name_", connection);
                                empId.Parameters.AddWithValue("@name_", emp.Name);
                                int empID = (int)empId.ExecuteScalar();

                                foreach (var vac in emp.Vacations)
                                {
                                    var vacCmd = new MySqlCommand(
                                        "INSERT INTO employee_vacations (employee_id, vacation_date) " +
                                        "VALUES (@employee_id, @date)", connection, transaction);
                                    vacCmd.Parameters.AddWithValue("@employee_id", empID);
                                    vacCmd.Parameters.AddWithValue("@date", vac.ToString("yyyy-MM-dd"));
                                    vacCmd.ExecuteNonQuery();
                                }

                                foreach (var swap in emp.SwapDates)
                                {
                                    var swapCmd = new MySqlCommand(
                                        "INSERT INTO employee_swaps (employee_id, swap_date, swap_with) " +
                                        "VALUES (@employee_id, @date, @with)", connection, transaction);

                                    swapCmd.Parameters.AddWithValue("@employee_id", empID);
                                    swapCmd.Parameters.AddWithValue("@date", swap.Key.ToString("yyyy-MM-dd"));
                                    swapCmd.Parameters.AddWithValue("@with", swap.Value.Name);
                                    swapCmd.ExecuteNonQuery();
                                }
                            }

                            var settingsCmd = new MySqlCommand(
                                "REPLACE INTO settings (id, admin_login, admin_password, is_dark_mode) " +
                                "VALUES (1, @login, @pass, @dark)", connection, transaction);

                            settingsCmd.Parameters.AddWithValue("@login", AdminLogin);
                            settingsCmd.Parameters.AddWithValue("@pass", AdminPassword);
                            settingsCmd.Parameters.AddWithValue("@dark", IsDarkMode);
                            settingsCmd.ExecuteNonQuery();

                            transaction.Commit();

                            SaveEmployees(Path.Combine(Application.StartupPath, "employees.csv"));
                            SaveSettings(Path.Combine(Application.StartupPath, "settings.txt"));

                            MessageBox.Show("База данных успешно обновлена!",
                                          "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (MySqlException mysqlEx)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Ошибка базы данных: {mysqlEx.Message}\n" +
                                          $"Код ошибки: {mysqlEx.Number}",
                                          "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Ошибка при обновлении базы данных: {ex.Message}",
                                          "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Не удалось подключиться к базе данных: {ex.Message}",
                              "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void LoadAndInitializeEmployees(string path)
        {
            LoadEmployees(path);
            if (Employees.Count == 0)
            {
                InitializeEmployees();
            }
        }
        public static void InitializeEmployees()
        {
                Employees = new List<Employee>
                {
                    new Employee("Голубкова Л.И.", Color.LightBlue, Color.Navy, new DateTime(2024, 1, 3)),
                    new Employee("Ивлякова О.В.", Color.Orange, Color.Peru, new DateTime(2024, 1, 1)),
                    new Employee("Кладикова У.В.", Color.LightGreen, Color.DarkGreen, new DateTime(2024, 1, 2)),
                    new Employee("Саватеева А.М.", Color.IndianRed, Color.Maroon, new DateTime(2024, 1, 4)),
                    new Employee("Челышев К. Р.", Color.Lavender, Color.Indigo, new DateTime(2024, 1, 5))
                }; 
        }
        public static int GetWorkingDaysInMonth(Employee emp, DateTime month)
        {
            int workingDays = 0;
            DateTime start = new DateTime(month.Year, month.Month, 1);
            DateTime end = start.AddMonths(1).AddDays(-1);
            for (DateTime d = start; d <= end; d = d.AddDays(1))
            {
                if (emp.IsWorking(d)) workingDays++;
            }
            return workingDays;
        }
        public static void SaveEmployees(string path)
        {
            using (StreamWriter sw = new StreamWriter(path, append: false, encoding: new UTF8Encoding(true)))
            {
                sw.WriteLine("Name,LColorR,LColorG,LColorB,DColorR,DColorG,DColorB,StartDate,Vacations,Swaps");
                foreach (var emp in Employees)
                {
                    var vacationsStr = string.Join(";", emp.Vacations.Select(d => d.ToString("yyyy-MM-dd")));
                    var swapsStr = string.Join(";", emp.SwapDates.Select(kvp => $"{kvp.Key:yyyy-MM-dd}:{kvp.Value.Name}"));
                    sw.WriteLine($"{emp.Name},{emp.LightColor.R},{emp.LightColor.G},{emp.LightColor.B},{emp.DarkColor.R},{emp.DarkColor.G},{emp.DarkColor.B},{emp.StartDate:yyyy-MM-dd},{vacationsStr},{swapsStr}");
                }
            }
        }
        public static void LoadEmployees(string path)
        {
            if (!File.Exists(path)) return;
            Employees.Clear();
            using (StreamReader sr = new StreamReader(path, encoding: new UTF8Encoding(true)))
            {
                string header = sr.ReadLine();
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length < 7) continue;
                    string name = parts[0];
                    int Lr = int.TryParse(parts[1], out int Ltr) ? Ltr : 255;
                    int Lg = int.TryParse(parts[2], out int Ltg) ? Ltg : 0;
                    int Lb = int.TryParse(parts[3], out int Ltb) ? Ltb : 0;
                    int Dr = int.TryParse(parts[4], out int Dtr) ? Dtr : 255;
                    int Dg = int.TryParse(parts[5], out int Dtg) ? Dtg : 0;
                    int Db = int.TryParse(parts[6], out int Dtb) ? Dtb : 0;
                    DateTime start = DateTime.TryParse(parts[7], out DateTime ts) ? ts : DateTime.Now;
                    List<DateTime> vacations = parts[8].Split(';').Where(p => !string.IsNullOrEmpty(p) && DateTime.TryParse(p, out _)).Select(p => DateTime.Parse(p)).ToList();
                    Dictionary<DateTime, Employee> swaps = new Dictionary<DateTime, Employee>();
                    string swapsPart = parts[9];
                    if (!string.IsNullOrEmpty(swapsPart))
                    {
                        var swapPairs = swapsPart.Split(';');
                        foreach (var pair in swapPairs)
                        {
                            var kvp = pair.Split(':');
                            if (kvp.Length == 2 && DateTime.TryParse(kvp[0], out DateTime swapDate))
                            {
                                swaps[swapDate] = null;
                            }
                        }
                    }
                    Color Lcolor = Color.FromArgb(Lr, Lg, Lb);
                    Color Dcolor = Color.FromArgb(Dr, Dg, Db);
                    Employee emp = new Employee(name, Lcolor, Dcolor, start);
                    emp.Vacations = vacations;
                    emp.SwapDates = swaps;
                    Employees.Add(emp);
                }
                foreach (var emp in Employees)
                {
                    foreach (var kvp in emp.SwapDates.ToList())
                    {
                        Employee swapWith = Employees.FirstOrDefault(e => e.Name == kvp.Value?.Name);
                        if (swapWith == null) emp.SwapDates.Remove(kvp.Key);
                        else emp.SwapDates[kvp.Key] = swapWith;
                    }
                }
            }
        }
        public static void SaveSettings(string path)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine(AdminLogin);
                sw.WriteLine(AdminPassword);
                sw.WriteLine(IsDarkMode);
            }
        }
        public static void LoadSettings(string path)
        {
            if (!File.Exists(path)) return;
            using (StreamReader sr = new StreamReader(path))
            {
                AdminLogin = sr.ReadLine();
                AdminPassword = sr.ReadLine();
                IsDarkMode = bool.TryParse(sr.ReadLine(), out bool isDark);
                IsDarkMode = isDark;
            }
        }
    }
}