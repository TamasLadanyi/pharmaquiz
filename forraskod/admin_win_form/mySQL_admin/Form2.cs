using Microsoft.VisualBasic.ApplicationServices;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace mySQL_admin
{
    public partial class Lekerdezes : Form
    {
        // ------------------------------------------------------------------
        // Field mezők
        // ------------------------------------------------------------------

        private string dbConnection;
        private Admin_data? selectedAdmin; // A ? jelöli hogy lehet null érték is!!!!
        private User_data? selectedUser;

        // ------------------------------------------------------------------
        // A konstruktort!
        // ------------------------------------------------------------------

        public Lekerdezes(string connectionString)
        {
            InitializeComponent();
            dbConnection = connectionString; // Eltároljuk a kapott kapcsolatot
            dtp_end_date.MinDate = DateTime.Now.AddDays(1);
            dtp_start_date.MinDate = DateTime.Now;
        }

        // ------------------------------------------------------------------
        //Asinkron task methodok, 
        // ------------------------------------------------------------------

        private async Task LoadAdminAsync()
        {
            var admins = new List<Admin_data>();
            try
            {
                await using var connection = new MySqlConnection(dbConnection);
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();
                command.CommandText = @"Select ROW_NUMBER() OVER (ORDER BY FROM_USER) as Azonosito, FROM_USER, TO_HOST, TO_USER, WITH_ADMIN_OPTION FROM mysql.role_edges;";
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    admins.Add(new Admin_data
                    {
                        Azonosító = reader.GetInt32("Azonosito"),
                        Szerepkör = reader.GetString("FROM_USER"),
                        CsatalakozásiHely = reader.GetString("TO_HOST"),
                        AdminNeve = reader.GetString("TO_USER"),
                        AdminJogosultság = reader.GetString("WITH_ADMIN_OPTION"),
                        AdminPass = "Nem jeleníthető meg" // Alapértelmezett érték, mivel a jelszó nem lekérdezhető
                    });
                }
                dataGW_users.DataSource = admins;
                dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt az adatbázis-kapcsolat során: {ex.Message}",
                                "Adatbázis hiba",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private async Task DeleteAdminAsync()
        {
            if (selectedAdmin == null)
            {
                MessageBox.Show("Kérlek, jelölj ki egy admin felhasználót a törléshez!");
                return;
            }
            else
            {
                var confirmResult = MessageBox.Show($"Biztosan törölni szeretnéd az admin felhasználót: {selectedAdmin.AdminNeve}?",
                                                     "Megerősítés",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        await using var connection = new MySqlConnection(dbConnection);
                        await connection.OpenAsync();
                        await using var command = connection.CreateCommand();
                        // 1. Biztonságos stringgé alakítás (SQL Injection ellen), mivel itt nem tudunk @paramétereket használni
                        string safeUsername = MySqlHelper.EscapeString(selectedAdmin.AdminNeve);
                        string safeHost = MySqlHelper.EscapeString(selectedAdmin.CsatalakozásiHely);
                        // 2. Helyes MySQL DROP USER szintaxis idézőjelekkel ('név'@'host')
                        command.CommandText = $"DROP USER '{safeUsername}'@'{safeHost}';";
                        await command.ExecuteNonQueryAsync();
                        MessageBox.Show($"Sikeresen törölve az admin felhasználó: {selectedAdmin.AdminNeve}");
                        await LoadAdminAsync(); // Frissítjük az admin listát a törlés után
                        selectedAdmin = null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Hiba történt az admin törlése során: {ex.Message}");
                    }
                }
            }

        }

        private async Task AddAdminAsync()
        {
            // 1. Egy objektumot hozunk létre az Insert_admin formból ujAdmin változóval, hogy a felhasználó adatait ebbe az objektumba tudjuk majd elmenteni.
            Insert_admin ujAdmin = new Insert_admin();
            try
            {
                // 2. Ha a felhasználó a Mentés gombot nyomja meg, akkor az Insert_admin form bezáródik és OK-t küld vissza
                if (ujAdmin.ShowDialog() == DialogResult.OK)
                {
                    // az Insert_admin formból visszakapjuk a New_admin objektumot, amely tartalmazza az új admin adatait
                    Admin_data ujAdat = ujAdmin.New_admin;

                    //
                    if (string.IsNullOrWhiteSpace(ujAdat.AdminJogosultság))
                    {
                        await using var connection = new MySqlConnection(dbConnection);
                        await connection.OpenAsync();
                        await using var command = connection.CreateCommand();

                        // 1. Biztonságos stringgé alakítás (SQL Injection ellen), mivel itt nem tudunk @paramétereket használni
                        string Adminname = MySqlHelper.EscapeString(ujAdat.AdminNeve);
                        string safeHost = MySqlHelper.EscapeString(ujAdat.CsatalakozásiHely);
                        string safePass = MySqlHelper.EscapeString(ujAdat.getAdminPass());

                        // 2. Helyes MySQL CREATE USER szintaxis idézőjelekkel ('név'@'host')
                        command.CommandText = $"CREATE USER '{Adminname}'@'{safeHost}' IDENTIFIED BY '{safePass}';";
                        await command.ExecuteNonQueryAsync();
                        //GRANT 'db_admin_role' TO 'admin_TesztElek'@'%' WITH ADMIN OPTION;
                        command.CommandText = $"GRANT 'db_admin_role' TO '{Adminname}'@'{safeHost}';";
                        await command.ExecuteNonQueryAsync();

                        command.CommandText = $"ALTER USER '{Adminname}'@'{safeHost}' DEFAULT ROLE ALL;";
                        await command.ExecuteNonQueryAsync();

                        MessageBox.Show($"Sikeresen admin hozzáadva: {ujAdat.AdminNeve} ('csatlakozhat innen: '{ujAdat.AdminJogosultság})");
                        await LoadAdminAsync();
                    }
                    else if (ujAdat.AdminJogosultság == "WITH ADMIN OPTION")
                    {
                        await using var connection = new MySqlConnection(dbConnection);
                        await connection.OpenAsync();
                        await using var command = connection.CreateCommand();
                        // 1. Biztonságos stringgé alakítás (SQL Injection ellen), mivel itt nem tudunk @paramétereket használni
                        string safeUsername = MySqlHelper.EscapeString(ujAdat.AdminNeve);
                        string safeHost = MySqlHelper.EscapeString(ujAdat.CsatalakozásiHely);
                        string safePass = MySqlHelper.EscapeString(ujAdat.getAdminPass());
                        // 2. Helyes MySQL CREATE USER szintaxis idézőjelekkel ('név'@'host')
                        command.CommandText = $"CREATE USER '{safeUsername}'@'{safeHost}' IDENTIFIED BY '{safePass}';";
                        await command.ExecuteNonQueryAsync();

                        command.CommandText = $"GRANT 'db_admin_role' TO '{safeUsername}'@'{safeHost}' WITH ADMIN OPTION;";
                        await command.ExecuteNonQueryAsync();

                        command.CommandText = $"ALTER USER '{safeUsername}'@'{safeHost}' DEFAULT ROLE ALL;";
                        await command.ExecuteNonQueryAsync();

                        MessageBox.Show($"Sikeresen admin hozzáadva: {ujAdat.AdminNeve} ({ujAdat.AdminJogosultság})");
                        await LoadAdminAsync();
                    }
                }
                else
                {
                    // Ha a piros X-szel zárták be, vagy Mégse gombbal, akkor ide lépünk be.
                    MessageBox.Show("A művelet megszakítva.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt az admin hozzáadása során: {ex.Message}");
            }
        }

        private async Task LoadUsersAsync()
        {
            var users = new List<User_data>();

            try
            {
                await using var connection = new MySqlConnection(dbConnection);
                await connection.OpenAsync();

                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM users;";

                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    // 1. Létrehozzuk a User objektumot és hozzáadjuk a listához
                    users.Add(new User_data
                    {
                        Azonositó = reader.GetInt32("user_id"),
                        Vezetéknév = reader.GetString("last_name"),
                        Keresztnév = reader.GetString("first_name"),
                        Felhasználónév = reader.GetString("username"),
                        Email = reader.GetString("email"),
                        Hitelesített = reader.GetBoolean("is_verified"),
                        Létrehozva = reader.GetDateTime("created_at"),
                        Törölve = reader.GetBoolean("deleted_user")
                    });
                }

                // 2. A feltöltött listát a ciklus UTÁN rendeljük hozzá a DataGridView-hoz
                dataGW_users.DataSource = users;

                // Opcionális: oszlopok automatikus kitöltése a felületen
                dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt az adatbázis-kapcsolat során: {ex.Message}",
                                "Adatbázis hiba",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private async Task DeleteUserAsync()
        {

            if (selectedUser == null)
            {
                MessageBox.Show("Kérlek, jelölj ki egy felhasználót a törléshez!");
                return;
            }

            var confirmResult = MessageBox.Show($"Valóban szeretnéd a {selectedUser.Felhasználónév} törölt státuszt kapjon?",
                                                "Megerősítés",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {

                    await using var connection = new MySqlConnection(dbConnection);
                    await connection.OpenAsync();
                    await using var command = connection.CreateCommand();

                    command.CommandText = @"Update users 
                                            SET deleted_user = 1 
                                            where user_id = @user_id AND deleted_user = 0;";
                    command.Parameters.AddWithValue("@user_id", selectedUser.Azonositó);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    System.Diagnostics.Debug.WriteLine($"Lefutott UPDATE. Visszaadott sorok száma: {rowsAffected}");
                    if (rowsAffected > 0)
                    {
                        await LoadUsersAsync();
                        MessageBox.Show($"{selectedUser.Felhasználónév} törölt státuszt kapott.");
                        selectedUser = null; // Reset the selected user after deletion
                    }
                    else
                    {
                        MessageBox.Show("A felhasználó nem található, vagy az állapota nem változott.");
                    }
                }
                catch (Exception ex)
                {
                    // FIXED: Updated error message text
                    MessageBox.Show($"Hiba történt a felhasználó válaszainak lekérdezése során: {ex.Message}");
                }
            }
        }

        private async Task UnDeleteUserAsync()
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Kérlek, jelölj ki egy felhasználót a visszaállításhoz!");
                return;
            }
            var confirmResult = MessageBox.Show($"Valóban szeretnéd a {selectedUser.Felhasználónév} visszaállítani?",
                                                "Megerősítés",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    await using var connection = new MySqlConnection(dbConnection);
                    await connection.OpenAsync();
                    await using var command = connection.CreateCommand();
                    command.CommandText = @"Update users 
                                            SET deleted_user = 0 
                                            where user_id = @user_id AND deleted_user = 1;";
                    command.Parameters.AddWithValue("@user_id", selectedUser.Azonositó);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    System.Diagnostics.Debug.WriteLine($"Lefutott UPDATE. Visszaadott sorok száma: {rowsAffected}");
                    if (rowsAffected > 0)
                    {
                        await LoadUsersAsync();
                        MessageBox.Show($"{selectedUser.Felhasználónév} visszaállítva.");
                        selectedUser = null; // Reset the selected user after undeletion
                    }
                    else
                    {
                        MessageBox.Show("A felhasználó nem található, vagy az állapota nem változott.");
                    }
                }
                catch (Exception ex)
                {
                    // FIXED: Updated error message text
                    MessageBox.Show($"Hiba történt a felhasználó visszaállítása során: {ex.Message}");
                }
            }
        }

        private async Task QueryUserAnswersAsync()
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Kérlek, jelölj ki egy felhasználót a lekérdezéshez!");
                return;
            }

            var usersAnswers = new List<User_Answer_data>();
            var confirmResult = MessageBox.Show($"Szeretnéd a {selectedUser.Felhasználónév} összed leadott válaszát látni?",
                                             "Megerősítés",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

            if (confirmResult == DialogResult.No)
            {
                try
                {

                    await using var connection = new MySqlConnection(dbConnection);
                    await connection.OpenAsync();
                    await using var command = connection.CreateCommand();

                    // FIXED: Added SELECT clause and cleaned up SQL string concatenation
                    command.CommandText = @"
                SELECT 
                    u.user_id, 
                    u.last_name, 
                    u.first_name, 
                    ua.exam_period_id, 
                    e.start_date, 
                    e.end_date, 
                    q.question_text, 
                    a.answer_text, 
                    a.is_correct, 
                    ua.valid
                FROM user_answers AS ua
                JOIN answers AS a ON ua.answer_id = a.answer_id
                JOIN questions AS q ON a.question_id = q.question_id
                JOIN users AS u ON ua.user_id = u.user_id
                JOIN exam_period AS e ON ua.exam_period_id = e.id
                WHERE ua.user_id = @user_id AND ua.valid = 1;";

                    command.Parameters.AddWithValue("@user_id", selectedUser.Azonositó);

                    await using var reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        usersAnswers.Add(new User_Answer_data
                        {
                            Azonosito = reader.GetInt32("user_id"),
                            Vezeteknev = reader.GetString("last_name"),
                            Keresztnev = reader.GetString("first_name"),
                            Vizsgaperiod = reader.GetInt32("exam_period_id"),
                            VizsgaperiodKezdete = DateOnly.FromDateTime(reader.GetDateTime("start_date")),
                            VizsgaperiodVege = DateOnly.FromDateTime(reader.GetDateTime("end_date")),
                            Kerdes = reader.GetString("question_text"),
                            Valasz = reader.GetString("answer_text"),
                            Helyes = Convert.ToBoolean(reader["is_correct"]),
                            Valid = Convert.ToBoolean(reader["valid"])
                        });
                    }

                    dataGW_users.DataSource = usersAnswers;
                    dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    // FIXED: Updated error message text
                    MessageBox.Show($"Hiba történt a felhasználó válaszainak lekérdezése során: {ex.Message}");
                }
            }
            else
            {
                try
                {

                    await using var connection = new MySqlConnection(dbConnection);
                    await connection.OpenAsync();
                    await using var command = connection.CreateCommand();

                    // FIXED: Added SELECT clause and cleaned up SQL string concatenation
                    command.CommandText = @"
                SELECT 
                    u.user_id, 
                    u.last_name, 
                    u.first_name, 
                    ua.exam_period_id, 
                    e.start_date, 
                    e.end_date, 
                    q.question_text, 
                    a.answer_text, 
                    a.is_correct, 
                    ua.valid
                FROM user_answers AS ua
                JOIN answers AS a ON ua.answer_id = a.answer_id
                JOIN questions AS q ON a.question_id = q.question_id
                JOIN users AS u ON ua.user_id = u.user_id
                JOIN exam_period AS e ON ua.exam_period_id = e.id
                WHERE ua.user_id = @user_id;";

                    command.Parameters.AddWithValue("@user_id", selectedUser.Azonositó);

                    await using var reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        usersAnswers.Add(new User_Answer_data
                        {
                            Azonosito = reader.GetInt32("user_id"),
                            Vezeteknev = reader.GetString("last_name"),
                            Keresztnev = reader.GetString("first_name"),
                            Vizsgaperiod = reader.GetInt32("exam_period_id"),
                            VizsgaperiodKezdete = DateOnly.FromDateTime(reader.GetDateTime("start_date")),
                            VizsgaperiodVege = DateOnly.FromDateTime(reader.GetDateTime("end_date")),
                            Kerdes = reader.GetString("question_text"),
                            Valasz = reader.GetString("answer_text"),
                            Helyes = Convert.ToBoolean(reader["is_correct"]),
                            Valid = Convert.ToBoolean(reader["valid"])
                        });
                    }

                    dataGW_users.DataSource = usersAnswers;
                    dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    // FIXED: Updated error message text
                    MessageBox.Show($"Hiba történt a felhasználó válaszainak lekérdezése során: {ex.Message}");
                }
            }
        }

        private async Task QueryAllQusetionAndAnswers()
        {
            var allQuestionAndAnswers = new List<Question_Answer_Data>();
            try
            {
                await using var connection = new MySqlConnection(dbConnection);
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();
                command.CommandText = @"SELECT q.question_id, q.question_text, a.answer_id, a.answer_text, a.is_correct 
                                FROM questions AS q 
                                JOIN answers AS a ON q.question_id = a.question_id;";
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    allQuestionAndAnswers.Add(new Question_Answer_Data
                    {
                        KérdésAzonosító = reader.GetInt32("question_id"),
                        Kérdés = reader.GetString("question_text"),
                        VálaszAzonosító = reader.GetInt32("answer_id"),
                        Válasz = reader.GetString("answer_text"),
                        Helyes = reader.GetBoolean("is_correct")
                    });
                }
                dataGW_users.DataSource = allQuestionAndAnswers;
                dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt az adatbázis-kapcsolat során: {ex.Message}",
                                "Adatbázis hiba",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private async Task SelectDataAsync()
        {
            // 1. Ellenőrizzük, hogy van-e egyáltalán kijelölt sor
            if (dataGW_users.SelectedRows.Count == 0)
            {
                MessageBox.Show("Kérlek, válassz ki egy sort először!");
                return;
            }

            var selectedRow = dataGW_users.SelectedRows[0];
            var boundItem = selectedRow.DataBoundItem; // Lekérjük a sor mögött álló objektumot

            // ------------------------------------------------------------------
            // A ESET: Ha a kijelölt sor egy Felhasználó (User_data)
            // ------------------------------------------------------------------
            if (boundItem is User_data)
            {
                selectedUser = (User_data)boundItem;// (User_data)boundItem -el típusosítjuk a boundItem-ot User_data típusra
                var usersList = new List<User_data>();  // Létrehozunk egy új listát, hogy a kiválasztott felhasználót ebbe tegyük

                try
                {
                    usersList.Add(new User_data
                    {
                        Azonositó = selectedUser.Azonositó,
                        Vezetéknév = selectedUser.Vezetéknév,
                        Keresztnév = selectedUser.Keresztnév,
                        Felhasználónév = selectedUser.Felhasználónév,
                        Email = selectedUser.Email,
                        Hitelesített = selectedUser.Hitelesített,
                        Létrehozva = selectedUser.Létrehozva,
                        Törölve = selectedUser.Törölve
                    });

                    dataGW_users.DataSource = usersList;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba történt a felhasználó lekérdezése során: {ex.Message}");
                }
            }
            // ------------------------------------------------------------------
            // B ESET: Ha a kijelölt sor egy Admin (Admin_data)
            // ------------------------------------------------------------------
            else if (boundItem is Admin_data)
            {
                selectedAdmin = (Admin_data)boundItem; // Osztály szintű mezőt használjuk
                var adminList = new List<Admin_data>();

                try
                {
                    adminList.Add(new Admin_data
                    {
                        Azonosító = selectedAdmin.Azonosító, // Megtartjuk a felületen lévő sorszámot
                        Szerepkör = selectedAdmin.Szerepkör,
                        CsatalakozásiHely = selectedAdmin.CsatalakozásiHely,
                        AdminNeve = selectedAdmin.AdminNeve,
                        AdminJogosultság = selectedAdmin.AdminJogosultság
                    });

                    dataGW_users.DataSource = adminList;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba történt az admin lekérdezése során: {ex.Message}");
                }
            }
            else if (boundItem is Question_Answer_Data)
            {
                Question_Answer_Data selectedQuestion = (Question_Answer_Data)boundItem;
                var QuestionList = new List<Question_Answer_Data>();

                try
                {
                    await using var connection = new MySqlConnection(dbConnection);
                    await connection.OpenAsync();

                    await using var command = connection.CreateCommand();
                    // a pontos azonosításhoz a FROM_USER és TO_USER párost használjuk.
                    command.CommandText = @"SELECT q.question_id, q.question_text, a.answer_id, a.answer_text, a.is_correct 
                                        FROM questions as q 
                                        JOIN answers as a on q.question_id = a.question_id
                                        WHERE q.question_id = @question_id;";

                    command.Parameters.AddWithValue("@question_id", selectedQuestion.KérdésAzonosító);

                    await using var reader = await command.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        QuestionList.Add(new Question_Answer_Data
                        {
                            KérdésAzonosító = reader.GetInt32("question_id"),
                            Kérdés = reader.GetString("question_text"),
                            VálaszAzonosító = reader.GetInt32("answer_id"),
                            Válasz = reader.GetString("answer_text"),
                            Helyes = Convert.ToBoolean(reader["is_correct"])
                        });
                    }
                    dataGW_users.DataSource = QuestionList;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba történt a kérdés és válaszok lekérdezése során: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Ismeretlen adattípus a táblázatban!");
            }
        }

        private async Task QuizDateSubmit()
        {
            DateTime startDate = dtp_start_date.Value.Date;
            DateTime endDate = dtp_end_date.Value.Date;
            var maxAttempts = (int)num_max_attempts.Value;
            if (startDate >= endDate)
            {
                MessageBox.Show("A kezdő dátum nem lehet nagyobb vagy egyenlő a befejező dátumnál.");
                return;
            }
            try
            {
                await using var connection = new MySqlConnection(dbConnection);
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();

                await using (var updateCommand = connection.CreateCommand())
                {
                    updateCommand.CommandText = "UPDATE exam_period SET valid = 0;";
                    await updateCommand.ExecuteNonQueryAsync();
                }

                await using (var insertCommand = connection.CreateCommand())
                {
                    // Nincs idézőjel a @start_date és @end_date körül!
                    insertCommand.CommandText = "INSERT INTO exam_period (start_date, end_date, max_attempts, valid) VALUES (@start_date, @end_date, @max_attempts, 1);";

                    // Közvetlenül a DateTime értéket adjuk át
                    insertCommand.Parameters.AddWithValue("@start_date", startDate);
                    insertCommand.Parameters.AddWithValue("@end_date", endDate);
                    insertCommand.Parameters.AddWithValue("@max_attempts", maxAttempts);

                    int rowsAffected = await insertCommand.ExecuteNonQueryAsync();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Sikeresen frissítve a vizsgaidőszak: {startDate:yyyy-MM-dd} -tól {endDate:yyyy-MM-dd} -ig {maxAttempts} kísérlettel.");
                    }
                    else
                    {
                        MessageBox.Show("Nem történt változás a vizsgaidőszakban.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a vizsga időszak frissítése során: {ex.Message}");
            }
        }

        private async Task QuizDatePeriod()
        {
            var quitPeriodList = new List<QuizDate>();
            try
            {
                await using var connection = new MySqlConnection(dbConnection);
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();

                // FIXED: Added SELECT clause and cleaned up SQL string concatenation
                command.CommandText = @"select * from exam_period;";

                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    quitPeriodList.Add(new QuizDate
                    {
                        Azonosító = reader.GetInt32("id"),
                        Megnevezés = reader.GetString("name"),
                        VizsgaKezdete = reader.GetDateOnly("start_date"),
                        VizsgaVége = reader.GetDateOnly("end_date"),
                        MaximumProbákSzáma = reader.GetInt32("max_attempts"),
                        Érvenyes = reader.GetBoolean("valid")
                    });
                }

                dataGW_users.DataSource = quitPeriodList;
                dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                // FIXED: Updated error message text
                MessageBox.Show($"Hiba történt a lekérdezés során: {ex.Message}");
            }
        }

        private async Task SelectedCellActionAsync(DataGridViewCellEventArgs e)
        {
            //Adattípus megszerzése
            Type forras = dataGW_users.DataSource.GetType();
            Type classTipus = forras.GetGenericArguments()[0];
            string className = classTipus.Name;
            // Oszlop nevének megszerzése
            string rowColumnName = dataGW_users.Columns[e.ColumnIndex].Name;
            string columnName = DataForForm4.GetOriginalColumnName(rowColumnName);
            // Cella értékének megszerzése
            var cellValue = dataGW_users.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            var adminCellValue = dataGW_users.Rows[e.RowIndex].Cells[3].Value;
            string cellData = cellValue?.ToString();

            if ((e.ColumnIndex == 0 || e.ColumnIndex == 2) && className == "Question_Answer_Data")
            {
                MessageBox.Show("Az azonosító mezők nem modosíthatóak", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (e.ColumnIndex == 0)
            {
                MessageBox.Show("A kiválasztott cella értéke NEM módosítható, mert elsődleges kulcs.");
                return;
            }

            if (adminCellValue?.ToString() != frm_login.AdminName && className == "Admin_data")
            {
                MessageBox.Show("A saját adataid modosítható! Másik adminé titltva.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((e.ColumnIndex == 1 || e.ColumnIndex == 4) && className == "Admin_data")
            {
                MessageBox.Show("A kiválasztott cella értéke NEM módosítható.");
                return;
            }

            if (className == "User_Answer_data")
            {
                MessageBox.Show("A leadott válaszok nem modosíthatóak!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                var idValue = Convert.ToInt32(dataGW_users.Rows[e.RowIndex].Cells[0].Value);

                using (frm_ask_value given_row_data = new frm_ask_value())
                // A using az ablak erőforrásait szabadítja fel a bezárás után.
                // Az if azért kell, mert Mégsem esetén a New_submitted_data null marad (nem példányosodik), és hibát dobna a kiolvasás.
                {
                    // Megjelenítjük az ablakot, és ha nem a Mentésre (OK) kattintott, kilépünk
                    if (given_row_data.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    //Bekért adatok:
                    string given_text = given_row_data.New_submitted_data.TextValue;
                    bool? given_bool = given_row_data.New_submitted_data.BoolValue;
                    DateOnly given_date = DateOnly.FromDateTime(given_row_data.New_submitted_data.DateValue ?? DateTime.MinValue);

                    //DataGrid-ből kinyert adatok:
                   /* DateOnly actual_min_date = (DateOnly)dataGW_users.Rows[e.RowIndex].Cells;
                    DateOnly actual_max_date = (DateOnly)dataGW_users.Rows[e.RowIndex].Cells;
                   */

                    switch (className)
                    {

                        case "User_data":
                            //frm_ask_value get_data_user = new frm_ask_value();//Példányosítom a beadott adatokat, azaz lézrehozom az objektumot New_subbmitted_data néven   
                            try
                            {
                                await using var connection = new MySqlConnection(dbConnection);
                                await connection.OpenAsync();
                                await using var command = connection.CreateCommand();
                                string submittedData;

                                switch (rowColumnName)
                                {
                                    case "Vezetélnév" or "Keresztnév" or "Felhasználónév" or "Email":
                                        if (!string.IsNullOrWhiteSpace(given_row_data.New_submitted_data.TextValue))
                                        {
                                            submittedData = given_row_data.New_submitted_data.TextValue;
                                            command.CommandText = $@"UPDATE users 
                                                            SET {columnName} = @subbmittedData 
                                                            WHERE user_id = {idValue};";
                                            command.Parameters.AddWithValue("@subbmittedData", submittedData);
                                        }

                                        break;
                                    case "Hitelesített":
                                        if (given_row_data.New_submitted_data.BoolValue is not null)
                                        {
                                            bool? submittedBool = given_row_data.New_submitted_data.BoolValue;
                                            command.CommandText = $@"UPDATE users 
                                                            SET {columnName} = @subbmittedBool 
                                                            WHERE user_id = {idValue};";
                                            command.Parameters.AddWithValue("@subbmittedBool", submittedBool);
                                        }
                                        break;
                                    case "Létrehozva":
                                        if (given_row_data.New_submitted_data.DateValue is not null)
                                        {
                                            DateTime submittedTime = given_row_data.New_submitted_data.DateValue.Value;
                                            command.CommandText = $@"UPDATE users 
                                                            SET {columnName} = @subbmittedTime 
                                                            WHERE user_id = {idValue};";
                                            command.Parameters.AddWithValue("@subbmittedTime", submittedTime);
                                        }
                                        break;
                                    case "Törölve":
                                        if (given_row_data.New_submitted_data.BoolValue is not null)
                                        {
                                            bool? submittedBool = given_row_data.New_submitted_data.BoolValue;
                                            command.CommandText = $@"UPDATE users 
                                                            SET {columnName} = @subbmittedBool 
                                                            WHERE user_id = {idValue};";
                                            command.Parameters.AddWithValue("@subbmittedBool", submittedBool);
                                        }
                                        break;
                                }
                                await command.ExecuteNonQueryAsync(); 
                                await LoadUsersAsync();

                            }
                            catch (Exception ex)
                            {
                                if (ex is System.InvalidOperationException)
                                {
                                    MessageBox.Show($"Kérlek megfelelő adatípust válassz!", "Hiba!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    MessageBox.Show($"Hiba történt a vizsgaidőszak szerkeztése során: {ex.Message}");
                                }
                            }
                        break;                                 
                        case "Admin_data":                                                    
                            try
                            {
                                string givenData = given_row_data.New_submitted_data.TextValue;
                                string oldHost = dataGW_users.Rows[e.RowIndex].Cells[2].Value.ToString();
                                string oldUserName = dataGW_users.Rows[e.RowIndex].Cells[3].Value.ToString();

                                await using var connection = new MySqlConnection(dbConnection);
                                await connection.OpenAsync();
                                await using var command = connection.CreateCommand();

                                switch (rowColumnName)
                                {
                                    case "CsatalakozásiHely":
                                        if (!string.IsNullOrWhiteSpace(given_row_data.New_submitted_data.TextValue))
                                        {
                                            command.CommandText = $@"RENAME USER '{oldUserName}'@'{oldHost}' TO '{oldUserName}'@'{givenData}'";
                                            await command.ExecuteNonQueryAsync();
                                        }
                                    break;
                                    case "AdminNeve":
                                        if (!string.IsNullOrWhiteSpace(given_row_data.New_submitted_data.TextValue))
                                        {
                                            command.CommandText = $@"RENAME USER '{oldUserName}'@'{oldHost}' TO '{givenData}'@'{oldHost}'";
                                            await command.ExecuteNonQueryAsync();
                                        }
                                    break;
                                    case "AdminPass":
                                        if (!string.IsNullOrWhiteSpace(given_row_data.New_submitted_data.TextValue))
                                        {
                                            DialogResult biztos = MessageBox.Show("Biztosan akarod modosítani a jelszót?", "Figyelmeztetés", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                                            if (biztos == DialogResult.Yes)
                                            {
                                                command.CommandText = $@"ALTER USER '{oldUserName}'@'{oldHost}' IDENTIFIED BY '{givenData}'";
                                                await command.ExecuteNonQueryAsync();
                                                //MessageBox.Show($"A {rowColumnName} értéket frissítetted a {oldUserName} felhasználó estén");
                                            }
                                            else
                                            {
                                                return;
                                            }
                                        }                                        
                                    break;
                                }
                                DialogResult result = MessageBox.Show($"A(z) {rowColumnName} értéket frissítetted a {oldUserName} felhasználó estén \n\n Kérlek jelentkezz be újra!", "Újratöltés szükséges", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                if (result == DialogResult.OK)
                                {
                                    Application.Restart();

                                    // Lezárja a jelenlegi szálat, hogy a restart után az alatta lévő kód már biztosan ne fusson le
                                    Environment.Exit(0);
                                }
                            }
                            catch (Exception ex)
                            {
                                // FIXED: Updated error message text
                                MessageBox.Show($"Hiba történt a felhasználó szerkeztése során: {ex.Message}");
                            }
                            
                        break;
                        case "User_Answer_data":
                            
                        break;
                        case "QuizDate":
                            //frm_ask_value get_data_for_date = new frm_ask_value();
                            //if (given_row_data.ShowDialog() == DialogResult.OK)
                            {
                                /*string given_text = given_row_data.New_submitted_data.TextValue;
                                bool given_bool = given_row_data.New_submitted_data.BoolValue;
                                DateOnly given_date = DateOnly.FromDateTime(given_row_data.New_submitted_data.DateValue ?? DateTime.MinValue);*/
                                
                                DateOnly actual_min_date = (DateOnly)dataGW_users.Rows[e.RowIndex].Cells[2].Value;
                                DateOnly actual_max_date = (DateOnly)dataGW_users.Rows[e.RowIndex].Cells[3].Value;

                                /*.Rows[e.RowIndex].Cells[3].value;
                                dataGW_users.Rows[e.RowIndex].Cells[e.ColumnIndex];*/
                                if (given_date != DateOnly.MinValue && given_date < DateOnly.FromDateTime(DateTime.Now))
                                {
                                    MessageBox.Show("Kérlek, adj meg egy érvényes dátumot!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return;
                                }
                                try
                                {
                                    switch (rowColumnName)
                                    {
                                        case "VizsgaKezdete":

                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            // ITT a dátumokat ellenőrizni kell mert nem tudom hogy a órák hogy vannak a php-ban!!!!!!!!!
                                            if (given_date != DateOnly.MinValue)
                                            {
                                                await using var connection = new MySqlConnection(dbConnection);
                                                await connection.OpenAsync();
                                                await using var command = connection.CreateCommand();
                                                command.CommandText = $"UPDATE exam_period set start_date = @recived_date where id = {idValue};";
                                                command.Parameters.AddWithValue("@recived_date", given_date);
                                                await command.ExecuteReaderAsync();
                                                await QuizDatePeriod();
                                            }
                                            break;
                                        case "VizsgaVége":
                                            if (given_date != DateOnly.MinValue)
                                            {
                                                await using var connection = new MySqlConnection(dbConnection);
                                                await connection.OpenAsync();
                                                await using var command = connection.CreateCommand();
                                                command.CommandText = $"UPDATE exam_period set end_date = @recived_date where id = {idValue};";
                                                command.Parameters.AddWithValue("@recived_date", given_date);
                                                await command.ExecuteReaderAsync();
                                                await QuizDatePeriod();
                                            }
                                            break;
                                        case "MaximumProbákSzáma":
                                            if (!string.IsNullOrWhiteSpace(given_text))
                                            {
                                                await using var connection = new MySqlConnection(dbConnection);
                                                await connection.OpenAsync();
                                                await using var command = connection.CreateCommand();
                                                command.CommandText = $"UPDATE exam_period set max_attempts = @recived_text where id = {idValue};";
                                                command.Parameters.AddWithValue("@recived_text", Convert.ToInt32(given_text));
                                                await command.ExecuteReaderAsync();
                                                await QuizDatePeriod();
                                            }
                                            break;
                                        case "Megnevezés":
                                            if (!string.IsNullOrWhiteSpace(given_text))
                                            {
                                                await using var connection = new MySqlConnection(dbConnection);
                                                await connection.OpenAsync();
                                                await using var command = connection.CreateCommand();
                                                command.CommandText = $"UPDATE exam_period set name = @recived_text where id = {idValue};";
                                                command.Parameters.AddWithValue("@recived_text", given_text);
                                                await command.ExecuteReaderAsync();
                                                await QuizDatePeriod();
                                            }
                                            break;
                                        case "Érvenyes":
                                            //if (dataGW_users.Columns[e.ColumnIndex].)
                                            {
                                                await using var connection = new MySqlConnection(dbConnection);
                                                await connection.OpenAsync();

                                                await using var command_clean = connection.CreateCommand();
                                                command_clean.CommandText = $"UPDATE exam_period set valid = 0;";
                                                await command_clean.ExecuteNonQueryAsync();

                                                await using var command = connection.CreateCommand();
                                                command.CommandText = $"UPDATE exam_period set valid = @recived_bool where id = {idValue};";
                                                command.Parameters.AddWithValue("@recived_bool", given_bool);
                                                await command.ExecuteNonQueryAsync();

                                                await QuizDatePeriod();
                                            }
                                            break;

                                    }
                                }
                                catch (Exception ex)
                                {
                                    // FIXED: Updated error message text
                                    MessageBox.Show($"Hiba történt a vizsgaidőszak szerkeztése során: {ex.Message}");
                                }
                            }
                        break;
                        case "Question_Answer_Data":
                            var válaszAzonosító = Convert.ToInt32(dataGW_users.Rows[e.RowIndex].Cells[2].Value);
                            try
                            {
                                switch (rowColumnName)
                                {
                                    case "Kérdés":
                                        if (!string.IsNullOrWhiteSpace(given_text))
                                        {
                                            await using var connection = new MySqlConnection(dbConnection);
                                            await connection.OpenAsync();
                                            await using var command = connection.CreateCommand();
                                            command.CommandText = $@"UPDATE questions 
                                                            SET question_text = @subbmittedData 
                                                            WHERE question_id = {idValue};";
                                            command.Parameters.AddWithValue("@subbmittedData", given_text);
                                            await command.ExecuteNonQueryAsync();
                                            await QueryAllQusetionAndAnswers();
                                        }
                                    break;
                                    case "Válasz":
                                        if (!string.IsNullOrWhiteSpace(given_text))
                                        {
                                            await using var connection = new MySqlConnection(dbConnection);
                                            await connection.OpenAsync();
                                            await using var command = connection.CreateCommand();
                                            command.CommandText = $@"UPDATE answers 
                                                            SET answer_text = @subbmittedData 
                                                            WHERE answer_id = {idValue};";
                                            command.Parameters.AddWithValue("@subbmittedData", given_text);
                                            await command.ExecuteNonQueryAsync();
                                            await QueryAllQusetionAndAnswers();
                                        }
                                    break;
                                    case "Helyes":
                                        if (given_bool is not null)
                                        {
                                            await using var connection = new MySqlConnection(dbConnection);
                                            await connection.OpenAsync();
                                            await using var command = connection.CreateCommand();
                                            command.CommandText = $@"UPDATE answers 
                                                            SET is_correct = @subbmittedBool 
                                                            WHERE answer_id = @answerId;";
                                            command.Parameters.AddWithValue("@subbmittedBool", given_bool);
                                            command.Parameters.AddWithValue("@answerId", válaszAzonosító);
                                            await command.ExecuteNonQueryAsync();
                                            await QueryAllQusetionAndAnswers();
                                        }
                                    break;
                                }
                            }                        
                            catch(Exception ex)
                            {
                                MessageBox.Show($"Hiba történt a kérdés és válasz szerkeztése során: {ex.Message}");
                            }
                            await QueryAllQusetionAndAnswers();
                        break;
                    }
                }

            }
        }

        // --------------------------------------------------------------------------
        // Eseményvezérelt methodok
        // --------------------------------------------------------------------------

        private async void btn_qry_users_Click(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async void btn_row_select_Click(object sender, EventArgs e)
        {
            await SelectDataAsync();
        }

        private async void btn_admin_query_Click(object sender, EventArgs e)
        {
            await LoadAdminAsync();
        }

        private async void btn_add_admin_Click(object sender, EventArgs e)
        {
            await AddAdminAsync();
        }

        private async void btn_del_admin_Click(object sender, EventArgs e)
        {
            await DeleteAdminAsync();
        }

        private async void btn_query_user_answers_Click(object sender, EventArgs e)
        {
            await QueryUserAnswersAsync();
        }

        private async void btn_qry_question_Click(object sender, EventArgs e)
        {
            await QueryAllQusetionAndAnswers();
        }

        private async void dataGW_users_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            await SelectedCellActionAsync(e);
        }

        private async void btn_quiz_date_sub_Click(object sender, EventArgs e)
        {
            await QuizDateSubmit();
        }

        private async void btn_query_quiz_date_Click(object sender, EventArgs e)
        {
            await QuizDatePeriod();
        }

        private async void btn_delete_user_Click(object sender, EventArgs e)
        {
            await DeleteUserAsync();
        }

        private async void btn_undelete_user_Click(object sender, EventArgs e)
        {
            await UnDeleteUserAsync();
        }

    }

    // --------------------------------------------------------------------------
    // Osztályok az adatok tárolására, amelyek a DataGridView-hoz lesznek kötve
    // --------------------------------------------------------------------------

    public class Admin_data
    {
        public int Azonosító { get; set; }
        public string Szerepkör { get; set; } = string.Empty;
        private string csatalakozasiHely = string.Empty;
        public string CsatalakozásiHely
        {
            get
            {
                return csatalakozasiHely;
            }
            set
            {
                csatalakozasiHely = value;
            }
        }
        public string AdminNeve { get; set; } = string.Empty;
        public string AdminJogosultság { get; set; } = string.Empty;
        private string adminPass = string.Empty;

        // A property alapértelmezetten mindig rejt
        public string AdminPass {
            get { return "Nem jeleníthető meg"; }
            set { adminPass = value; }
        }

        // egy method a jelszó meghívásra:
        public string getAdminPass()
        {
            return adminPass;
        }

        public string GetCsatlakozasiHely()
        {
            return (CsatalakozásiHely == "%") ? "Bárhonnan (%)" : CsatalakozásiHely;
        }

    }

    public class User_data
    {
        public int Azonositó { get; set; }
        public string Vezetéknév { get; set; } = string.Empty;
        public string Keresztnév { get; set; } = string.Empty;
        public string Felhasználónév { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Hitelesített { get; set; }
        public DateTime Létrehozva { get; set; }
        public bool Törölve { get; set; } 
    }

    public class Question_Answer_Data
    {
        public int KérdésAzonosító { get; set; }
        public string Kérdés { get; set; } = string.Empty;
        public int VálaszAzonosító { get; set; }
        public string Válasz { get; set; } = string.Empty;
        public bool Helyes { get; set; }
        public string GetHelyesText()
        {
            return Helyes ? "Helyes" : "Helytelen";
        }
    }

    public class User_Answer_data
    {
        public int Azonosito { get; set; }
        public string Vezeteknev { get; set; } = string.Empty;
        public string Keresztnev { get; set; } = string.Empty;
        public int Vizsgaperiod { get; set; }
        public DateOnly VizsgaperiodKezdete { get; set; }
        public DateOnly VizsgaperiodVege { get; set; }
        public string Kerdes { get; set; } = string.Empty;
        public string Valasz { get; set; } = string.Empty;
        public bool Helyes { get; set; }
        public bool Valid { get; set; }
    }

    public class QuizDate
    {
        public int Azonosító { get; set; }
        public string Megnevezés { get; set; } = string.Empty;
        public DateOnly VizsgaKezdete { get; set; }
        public DateOnly VizsgaVége { get; set; }
        public int MaximumProbákSzáma { get; set; }
        public bool Érvenyes { get; set; }
    }

    public class DataForForm4
    {
        private static readonly Dictionary<string, string> map = new()
        {
            { "Azonositó", "user_id" },
            { "Vezeteknév", "last_name" },
            { "Keresztnév", "first_name" },
            { "Felhasználónév", "username" },
            { "Email", "email" },
            { "Hitelesített", "is_verified" },
            { "Létrehozva", "created_at" },
            { "Törölve", "deleted_user" }
        };
        public string TextValue { get; set; } = string.Empty;
        public DateTime? DateValue { get; set; }
        public bool? BoolValue { get; set; }

        public static string? GetOriginalColumnName(string propertyName)
        {
            if (map.TryGetValue(propertyName, out var columnName))
            {
                return columnName;
            }

            return null; // Ha nem található a leképezésben
        }
    }

}