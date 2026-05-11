using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using MySqlConnector;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MMA.tests.Utils
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            "server=localhost;port=3306;database=mma;user=root;password=password123;";

        public static void CreateUser(string username, string password, int userRoleID)
        {
            Log.Logger.Information("Entering CreateUser()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                string insertQuery = "INSERT INTO users (Username, passwordHash, Email, CreatedAt, LastLogin, UserRoleID, phonenumber) VALUES (@u, @p, @e, NOW(), null, @r, '0612345678')";
                Log.Logger.Information("Executing query: " + insertQuery);
                Log.Logger.Debug($"@u={username}, @r={userRoleID}");

                using (var cmd = new MySqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", HashPassword(password));
                    cmd.Parameters.AddWithValue("@e", $"{username}@example.com");
                    cmd.Parameters.AddWithValue("@r", userRoleID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteUser(string username)
        {
            Log.Logger.Information("Entering DeleteUser()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                string deleteQuery = "DELETE FROM users WHERE username = @u";
                Log.Logger.Information("Executing query: " + deleteQuery);
                Log.Logger.Debug($"@u={username}");

                using (var cmd = new MySqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int GetUserId(string username)
        {
            Log.Logger.Information("Entering GetUserId()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                string query = "SELECT UserID FROM users WHERE Username = @username LIMIT 1";
                Log.Logger.Information("Executing query: " + query);
                Log.Logger.Debug($"@username={username}");

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    var result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        Log.Logger.Warning($"User '{username}' not found in database.");
                        throw new Exception($"User '{username}' not found in database.");
                    }

                    Log.Logger.Information("UserID retrieved successfully");
                    return Convert.ToInt32(result);
                }
            }
        }

        public static int GetUserRoleByUsername(string username)
        {
            Log.Logger.Information("Entering GetUserRoleByUsername()");
            using var conn = new MySqlConnection(connectionString);
            Log.Logger.Information("Opening connection");
            conn.Open();

            var query = "SELECT UserRoleID FROM users WHERE Username = @username LIMIT 1";
            Log.Logger.Information("Executing query: " + query);
            Log.Logger.Debug($"@username={username}");

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", username);
            var result = cmd.ExecuteScalar();

            Log.Logger.Information("Query executed successfully");
            return result != null ? Convert.ToInt32(result) : -1;
        }

        public static (string Status, DateTime Timestamp)? GetLatestLoginLog(string? username)
        {
            Log.Logger.Information("Entering GetLatestLoginLog()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                string query;
                if (string.IsNullOrEmpty(username))
                {
                    query = "SELECT status, timestamp FROM login_logs WHERE user_id IS NULL ORDER BY timestamp DESC LIMIT 1";
                }
                else
                {
                    query = @"SELECT l.status, l.timestamp 
                              FROM login_logs l
                              JOIN users u ON l.user_id = u.id
                              WHERE u.username = @u
                              ORDER BY l.timestamp DESC
                              LIMIT 1";
                }

                Log.Logger.Information("Executing query: " + query);
                Log.Logger.Debug($"@u={username}");

                using (var cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(username))
                        cmd.Parameters.AddWithValue("@u", username);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string status = reader.GetString("status");
                            DateTime timestamp = reader.GetDateTime("timestamp");
                            Log.Logger.Information("Login log retrieved successfully");
                            return (status, timestamp);
                        }
                    }
                }
            }

            Log.Logger.Warning("No login logs found for user");
            return null;
        }

        public static (int UserId, int PatientId, string Action, DateTime Timestamp, string Details)? GetLatestAuditLogForPrescription(string doctorUsername)
        {
            Log.Logger.Information("Entering GetLatestAuditLogForPrescription()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                int doctorId;
                using (var cmd = new MySqlCommand("SELECT UserID FROM users WHERE Username = @u", conn))
                {
                    Log.Logger.Information("Fetching doctor ID");
                    Log.Logger.Debug($"@u={doctorUsername}");
                    cmd.Parameters.AddWithValue("@u", doctorUsername);
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                        throw new Exception($"No user found with username '{doctorUsername}'");
                    doctorId = Convert.ToInt32(result);
                }

                string query = @"
                    SELECT UserID, PatientID, Action, Timestamp, Details
                    FROM auditlog
                    WHERE UserID = @id
                    ORDER BY Timestamp DESC
                    LIMIT 1";

                Log.Logger.Information("Executing query: " + query);
                Log.Logger.Debug($"@id={doctorId}");

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", doctorId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Log.Logger.Information("Audit log retrieved successfully");
                            return (
                                reader.GetInt32("UserID"),
                                reader.GetInt32("PatientID"),
                                reader.GetString("Action"),
                                reader.GetDateTime("Timestamp"),
                                reader.GetString("Details")
                            );
                        }
                    }
                }
            }

            Log.Logger.Warning("No audit log found for given doctor");
            return null;
        }

        public static void InsertDosageAuditLog(string userId, string patientId, string medicineName, string oldValue, string newValue)
        {
            Log.Logger.Information("Entering InsertDosageAuditLog()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();
                string insertQuery = @"
                    INSERT INTO DosageAuditLogs (UserID, PatientID, MedicineName, OldValue, NewValue, ChangeType, Timestamp)
                    VALUES (@u, @p, @m, @o, @n, 'Dosering aangepast', NOW())";

                Log.Logger.Information("Executing query: " + insertQuery);
                Log.Logger.Debug($"@u={userId}, @p={patientId}, @m={medicineName}");

                using (var cmd = new MySqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@p", patientId);
                    cmd.Parameters.AddWithValue("@m", medicineName);
                    cmd.Parameters.AddWithValue("@o", oldValue);
                    cmd.Parameters.AddWithValue("@n", newValue);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static (string MedicineName, string OldValue, string NewValue, DateTime Timestamp)? GetLatestDosageAuditLog(string userId, string patientId)
        {
            Log.Logger.Information("Entering GetLatestDosageAuditLog()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();
                string query = @"
                    SELECT MedicineName, OldValue, NewValue, Timestamp
                    FROM DosageAuditLogs
                    WHERE UserID = @u AND PatientID = @p
                    ORDER BY Timestamp DESC
                    LIMIT 1";

                Log.Logger.Information("Executing query: " + query);
                Log.Logger.Debug($"@u={userId}, @p={patientId}");

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@p", patientId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Log.Logger.Information("Dosage audit log found");
                            return (
                                reader.GetString("MedicineName"),
                                reader.GetString("OldValue"),
                                reader.GetString("NewValue"),
                                reader.GetDateTime("Timestamp")
                            );
                        }
                    }
                }
            }
            Log.Logger.Warning("No dosage audit logs found");
            return null;
        }

        public static void InsertIntakeAuditLog(string userId, string patientId, string medicineName, string oldValue, string newValue)
        {
            Log.Logger.Information("Entering InsertIntakeAuditLog()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();
                string insertQuery = @"
                    INSERT INTO IntakeAuditLogs (UserID, PatientID, MedicineName, OldValue, NewValue, ChangeType, Timestamp)
                    VALUES (@u, @p, @m, @o, @n, 'Innametijd aangepast', NOW())";

                Log.Logger.Information("Executing query: " + insertQuery);
                Log.Logger.Debug($"@u={userId}, @p={patientId}, @m={medicineName}");

                using (var cmd = new MySqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@p", patientId);
                    cmd.Parameters.AddWithValue("@m", medicineName);
                    cmd.Parameters.AddWithValue("@o", oldValue);
                    cmd.Parameters.AddWithValue("@n", newValue);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static (string MedicineName, string OldValue, string NewValue, DateTime Timestamp)? GetLatestIntakeAuditLog(string userId, string patientId)
        {
            Log.Logger.Information("Entering GetLatestIntakeAuditLog()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();
                string query = @"
                    SELECT MedicineName, OldValue, NewValue, Timestamp
                    FROM IntakeAuditLogs
                    WHERE UserID = @u AND PatientID = @p
                    ORDER BY Timestamp DESC
                    LIMIT 1";

                Log.Logger.Information("Executing query: " + query);
                Log.Logger.Debug($"@u={userId}, @p={patientId}");

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@p", patientId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Log.Logger.Information("Intake audit log found");
                            return (
                                reader.GetString("MedicineName"),
                                reader.GetString("OldValue"),
                                reader.GetString("NewValue"),
                                reader.GetDateTime("Timestamp")
                            );
                        }
                    }
                }
            }
            Log.Logger.Warning("No intake audit logs found");
            return null;
        }

        public static bool RoleChangeLogContainsEntry(string adminUsername, string targetUsername, string newRole)
        {
            Log.Logger.Information("Entering RoleChangeLogContainsEntry()");
            using var conn = new MySqlConnection(connectionString);
            Log.Logger.Information("Opening connection");
            conn.Open();

            var query = @"
                SELECT COUNT(*) 
                FROM RoleChangeLog 
                WHERE 
                    AdminUserID = (SELECT UserID FROM users WHERE Username = @adminUsername)
                    AND TargetUserID = (SELECT UserID FROM users WHERE Username = @targetUsername)
                    AND NewRole = @newRole";

            Log.Logger.Information("Executing query: " + query);
            Log.Logger.Debug($"@adminUsername={adminUsername}, @targetUsername={targetUsername}, @newRole={newRole}");

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@adminUsername", adminUsername);
            cmd.Parameters.AddWithValue("@targetUsername", targetUsername);
            cmd.Parameters.AddWithValue("@newRole", newRole);

            var count = Convert.ToInt32(cmd.ExecuteScalar());
            Log.Logger.Information("Query executed successfully, count=" + count);
            return count > 0;
        }

        public static void AddExistingPrescriptionWithMedicine(string patientUsername, string doctorUsername, string medicineTradeName, int quantity, string instructions)
        {
            Log.Logger.Information("Entering AddExistingPrescriptionWithMedicine()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                int patientId;
                using (var cmd = new MySqlCommand("SELECT UserID FROM users WHERE Username = @username", conn))
                {
                    Log.Logger.Information("Fetching patient ID");
                    Log.Logger.Debug($"@username={patientUsername}");
                    cmd.Parameters.AddWithValue("@username", patientUsername);
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                        throw new Exception($"No patient found with username '{patientUsername}'");
                    patientId = Convert.ToInt32(result);
                }

                int doctorId;
                using (var cmd = new MySqlCommand("SELECT UserID FROM users WHERE Username = @username", conn))
                {
                    Log.Logger.Information("Fetching doctor ID");
                    Log.Logger.Debug($"@username={doctorUsername}");
                    cmd.Parameters.AddWithValue("@username", doctorUsername);
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                        throw new Exception($"No doctor found with username '{doctorUsername}'");
                    doctorId = Convert.ToInt32(result);
                }

                int medicineId;
                using (var cmd = new MySqlCommand("SELECT MedicineID FROM medicines WHERE TradeName = @trade", conn))
                {
                    Log.Logger.Information("Fetching medicine ID");
                    Log.Logger.Debug($"@trade={medicineTradeName}");
                    cmd.Parameters.AddWithValue("@trade", medicineTradeName);
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                        throw new Exception($"No medicine found with trade name '{medicineTradeName}'");
                    medicineId = Convert.ToInt32(result);
                }

                long prescriptionId;
                using (var cmd = new MySqlCommand(@"
                    INSERT INTO prescriptions (patientID, prescriberID, prescription_date, description)
                    VALUES (@pid, @did, CURDATE(), 'Test prescription for duplicate medication check')", conn))
                {
                    Log.Logger.Information("Inserting prescription record");
                    Log.Logger.Debug($"@pid={patientId}, @did={doctorId}");
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    cmd.Parameters.AddWithValue("@did", doctorId);
                    cmd.ExecuteNonQuery();
                    prescriptionId = cmd.LastInsertedId;
                }

                using (var cmd = new MySqlCommand(@"
                    INSERT INTO prescription_medicines (prescriptionID, medicineID, quantity, instructions)
                    VALUES (@presId, @medId, @qty, @instr)", conn))
                {
                    Log.Logger.Information("Inserting prescription medicine record");
                    Log.Logger.Debug($"@presId={prescriptionId}, @medId={medicineId}, @qty={quantity}");
                    cmd.Parameters.AddWithValue("@presId", prescriptionId);
                    cmd.Parameters.AddWithValue("@medId", medicineId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@instr", instructions);
                    cmd.ExecuteNonQuery();
                }

                Log.Logger.Information($"Prescription added successfully for patient '{patientUsername}' by doctor '{doctorUsername}' with medicine '{medicineTradeName}'.");
            }
        }

        public static void DeletePrescriptionsForPatient(string patientUsername)
        {
            Log.Logger.Information("Entering DeletePrescriptionsForPatient()");
            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening connection");
                conn.Open();

                int patientId;
                using (var cmd = new MySqlCommand("SELECT UserID FROM users WHERE Username = @username", conn))
                {
                    Log.Logger.Information("Fetching patient ID for deletion");
                    Log.Logger.Debug($"@username={patientUsername}");
                    cmd.Parameters.AddWithValue("@username", patientUsername);
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        Log.Logger.Warning($"Patient '{patientUsername}' not found, nothing to delete");
                        return;
                    }
                    patientId = Convert.ToInt32(result);
                }

                using (var cmd = new MySqlCommand(@"
                    DELETE pm FROM prescription_medicines pm
                    INNER JOIN prescriptions p ON p.id = pm.prescriptionID
                    WHERE p.patientID = @pid", conn))
                {
                    Log.Logger.Information("Deleting prescription_medicines for patient");
                    Log.Logger.Debug($"@pid={patientId}");
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new MySqlCommand("DELETE FROM prescriptions WHERE patientID = @pid", conn))
                {
                    Log.Logger.Information("Deleting prescriptions for patient");
                    Log.Logger.Debug($"@pid={patientId}");
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    cmd.ExecuteNonQuery();
                }

                Log.Logger.Information($"All prescriptions deleted for patient '{patientUsername}'");
            }
        }

        public static void DeletePrescriptionsByUser(string username)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            int userId;
            using (var cmd = new MySqlCommand("SELECT UserID FROM users WHERE Username = @username", conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                var result = cmd.ExecuteScalar();
                if (result == null) return;
                userId = Convert.ToInt32(result);
            }

            using (var cmd = new MySqlCommand(@"
        DELETE pm FROM prescription_medicines pm
        INNER JOIN prescriptions p ON p.id = pm.prescriptionID
        WHERE p.patientID = @uid OR p.prescriberID = @uid;
        DELETE FROM prescriptions WHERE patientID = @uid OR prescriberID = @uid;", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.ExecuteNonQuery();
            }
        }


        public static string HashPassword(string password)
        {
            Log.Logger.Information("Entering HashPassword()");
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            Log.Logger.Information("Password hashed successfully");
            return Convert.ToBase64String(bytes);
        }
    }
}
