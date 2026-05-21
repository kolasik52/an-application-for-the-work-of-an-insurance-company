using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace InsuranceApp
{
    public class DatabaseHelper
    {
        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(Config.ConnectionString);
        }

        // ==================== АУТЕНТИФИКАЦИЯ ====================

        public User Authenticate(string username, string password)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT u.id, u.username, u.email, u.full_name, u.phone, u.role_id, 
                               r.role_name, u.is_active, u.created_at, u.last_login
                        FROM users u
                        LEFT JOIN roles r ON u.role_id = r.id
                        WHERE u.username = @username AND u.password_hash = crypt(@password, password_hash)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("username", username);
                        cmd.Parameters.AddWithValue("password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.GetString(2),
                                    FullName = reader.GetString(3),
                                    Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    RoleId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                                    RoleName = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                    IsActive = reader.GetBoolean(7),
                                    CreatedAt = reader.GetDateTime(8),
                                    LastLogin = reader.IsDBNull(9) ? (DateTime?)null : reader.GetDateTime(9)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
            return null;
        }

        public void UpdateLastLogin(int userId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE users SET last_login = CURRENT_TIMESTAMP WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== КЛИЕНТЫ (CRUD) ====================

        public DataTable GetClients()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT c.id, 
                           c.last_name || ' ' || c.first_name || ' ' || COALESCE(c.patronymic, '') as full_name,
                           c.passport_number, c.phone, c.email,
                           COALESCE(u.full_name, 'Не назначен') as agent_name,
                           c.registration_date, c.is_verified,
                           cc.category_name
                    FROM clients c
                    LEFT JOIN users u ON c.agent_id = u.id
                    LEFT JOIN client_categories cc ON c.category_id = cc.id";

                if (Config.IsAgent)
                {
                    sql += " WHERE c.agent_id = " + Config.CurrentUser.Id;
                }

                sql += " ORDER BY c.id DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public Client GetClientById(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM clients WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Client
                            {
                                Id = reader.GetInt32(0),
                                LastName = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                Patronymic = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                BirthDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
                                PassportSeries = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                PassportNumber = reader.GetString(6),
                                PassportIssuedBy = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                PassportIssueDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Inn = reader.IsDBNull(9) ? "" : reader.GetString(9),
                                Snils = reader.IsDBNull(10) ? "" : reader.GetString(10),
                                Phone = reader.GetString(11),
                                PhoneSecondary = reader.IsDBNull(12) ? "" : reader.GetString(12),
                                Email = reader.IsDBNull(13) ? "" : reader.GetString(13),
                                AddressRegister = reader.IsDBNull(14) ? "" : reader.GetString(14),
                                AddressActual = reader.IsDBNull(15) ? "" : reader.GetString(15),
                                CategoryId = reader.IsDBNull(16) ? (int?)null : reader.GetInt32(16),
                                AgentId = reader.IsDBNull(17) ? (int?)null : reader.GetInt32(17),
                                RegistrationDate = reader.GetDateTime(18),
                                IsVerified = reader.GetBoolean(19),
                                Notes = reader.IsDBNull(20) ? "" : reader.GetString(20)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void AddClient(Client client)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO clients (last_name, first_name, patronymic, birth_date, 
                        passport_series, passport_number, passport_issued_by, passport_issue_date,
                        inn, snils, phone, phone_secondary, email, address_register, address_actual,
                        category_id, agent_id, notes, is_verified)
                    VALUES (@last, @first, @patr, @birth, @pseries, @pnumber, @pissued, @pissuedate,
                        @inn, @snils, @phone, @phone2, @email, @addr_reg, @addr_act,
                        @cat, @agent, @notes, @verified)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("last", client.LastName);
                    cmd.Parameters.AddWithValue("first", client.FirstName);
                    cmd.Parameters.AddWithValue("patr", string.IsNullOrEmpty(client.Patronymic) ? (object)DBNull.Value : client.Patronymic);
                    cmd.Parameters.AddWithValue("birth", client.BirthDate.HasValue ? (object)client.BirthDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("pseries", string.IsNullOrEmpty(client.PassportSeries) ? (object)DBNull.Value : client.PassportSeries);
                    cmd.Parameters.AddWithValue("pnumber", client.PassportNumber);
                    cmd.Parameters.AddWithValue("pissued", string.IsNullOrEmpty(client.PassportIssuedBy) ? (object)DBNull.Value : client.PassportIssuedBy);
                    cmd.Parameters.AddWithValue("pissuedate", client.PassportIssueDate.HasValue ? (object)client.PassportIssueDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("inn", string.IsNullOrEmpty(client.Inn) ? (object)DBNull.Value : client.Inn);
                    cmd.Parameters.AddWithValue("snils", string.IsNullOrEmpty(client.Snils) ? (object)DBNull.Value : client.Snils);
                    cmd.Parameters.AddWithValue("phone", client.Phone);
                    cmd.Parameters.AddWithValue("phone2", string.IsNullOrEmpty(client.PhoneSecondary) ? (object)DBNull.Value : client.PhoneSecondary);
                    cmd.Parameters.AddWithValue("email", string.IsNullOrEmpty(client.Email) ? (object)DBNull.Value : client.Email);
                    cmd.Parameters.AddWithValue("addr_reg", string.IsNullOrEmpty(client.AddressRegister) ? (object)DBNull.Value : client.AddressRegister);
                    cmd.Parameters.AddWithValue("addr_act", string.IsNullOrEmpty(client.AddressActual) ? (object)DBNull.Value : client.AddressActual);
                    cmd.Parameters.AddWithValue("cat", client.CategoryId.HasValue ? (object)client.CategoryId.Value : DBNull.Value);

                    int agentId = (Config.IsAdmin && client.AgentId.HasValue) ? client.AgentId.Value : Config.CurrentUser.Id;
                    cmd.Parameters.AddWithValue("agent", agentId);

                    cmd.Parameters.AddWithValue("notes", string.IsNullOrEmpty(client.Notes) ? (object)DBNull.Value : client.Notes);
                    cmd.Parameters.AddWithValue("verified", client.IsVerified);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateClient(Client client)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE clients SET 
                        last_name = @last, first_name = @first, patronymic = @patr,
                        birth_date = @birth, passport_series = @pseries, passport_number = @pnumber,
                        passport_issued_by = @pissued, passport_issue_date = @pissuedate,
                        inn = @inn, snils = @snils, phone = @phone, phone_secondary = @phone2,
                        email = @email, address_register = @addr_reg, address_actual = @addr_act,
                        category_id = @cat, agent_id = @agent, notes = @notes, is_verified = @verified
                    WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", client.Id);
                    cmd.Parameters.AddWithValue("last", client.LastName);
                    cmd.Parameters.AddWithValue("first", client.FirstName);
                    cmd.Parameters.AddWithValue("patr", string.IsNullOrEmpty(client.Patronymic) ? (object)DBNull.Value : client.Patronymic);
                    cmd.Parameters.AddWithValue("birth", client.BirthDate.HasValue ? (object)client.BirthDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("pseries", string.IsNullOrEmpty(client.PassportSeries) ? (object)DBNull.Value : client.PassportSeries);
                    cmd.Parameters.AddWithValue("pnumber", client.PassportNumber);
                    cmd.Parameters.AddWithValue("pissued", string.IsNullOrEmpty(client.PassportIssuedBy) ? (object)DBNull.Value : client.PassportIssuedBy);
                    cmd.Parameters.AddWithValue("pissuedate", client.PassportIssueDate.HasValue ? (object)client.PassportIssueDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("inn", string.IsNullOrEmpty(client.Inn) ? (object)DBNull.Value : client.Inn);
                    cmd.Parameters.AddWithValue("snils", string.IsNullOrEmpty(client.Snils) ? (object)DBNull.Value : client.Snils);
                    cmd.Parameters.AddWithValue("phone", client.Phone);
                    cmd.Parameters.AddWithValue("phone2", string.IsNullOrEmpty(client.PhoneSecondary) ? (object)DBNull.Value : client.PhoneSecondary);
                    cmd.Parameters.AddWithValue("email", string.IsNullOrEmpty(client.Email) ? (object)DBNull.Value : client.Email);
                    cmd.Parameters.AddWithValue("addr_reg", string.IsNullOrEmpty(client.AddressRegister) ? (object)DBNull.Value : client.AddressRegister);
                    cmd.Parameters.AddWithValue("addr_act", string.IsNullOrEmpty(client.AddressActual) ? (object)DBNull.Value : client.AddressActual);
                    cmd.Parameters.AddWithValue("cat", client.CategoryId.HasValue ? (object)client.CategoryId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("agent", client.AgentId.HasValue ? (object)client.AgentId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("notes", string.IsNullOrEmpty(client.Notes) ? (object)DBNull.Value : client.Notes);
                    cmd.Parameters.AddWithValue("verified", client.IsVerified);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteClient(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM clients WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== ПОЛИСЫ (CRUD) ====================

        public DataTable GetPolicies()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT p.id, p.policy_number, 
                           c.last_name || ' ' || c.first_name as client_name,
                           COALESCE(it.type_name, 'Не указан') as insurance_type,
                           COALESCE(icomp.company_name, 'Не указана') as company_name,
                           p.start_date, p.end_date, p.premium_amount, 
                           p.insurance_amount, p.policy_status
                    FROM policies p
                    JOIN clients c ON p.client_id = c.id
                    LEFT JOIN insurance_types it ON p.insurance_type_id = it.id
                    LEFT JOIN insurance_companies icomp ON p.company_id = icomp.id";

                if (Config.IsAgent)
                {
                    sql += " WHERE c.agent_id = " + Config.CurrentUser.Id;
                }

                sql += " ORDER BY p.id DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetPoliciesForComboBox()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, policy_number FROM policies ORDER BY id DESC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public void AddPolicy(Policy policy)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO policies (policy_number, client_id, insurance_type_id, company_id,
                        agent_id, start_date, end_date, premium_amount, insurance_amount, 
                        franchise_amount, payment_frequency, policy_status)
                    VALUES (@number, @client, @type, @company, @agent, @start, @end, 
                        @premium, @insurance, @franchise, @freq, @status)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("number", policy.PolicyNumber);
                    cmd.Parameters.AddWithValue("client", policy.ClientId);
                    cmd.Parameters.AddWithValue("type", policy.InsuranceTypeId.HasValue ? (object)policy.InsuranceTypeId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("company", policy.CompanyId.HasValue ? (object)policy.CompanyId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("agent", Config.CurrentUser.Id);
                    cmd.Parameters.AddWithValue("start", policy.StartDate);
                    cmd.Parameters.AddWithValue("end", policy.EndDate);
                    cmd.Parameters.AddWithValue("premium", policy.PremiumAmount);
                    cmd.Parameters.AddWithValue("insurance", policy.InsuranceAmount);
                    cmd.Parameters.AddWithValue("franchise", policy.FranchiseAmount);
                    cmd.Parameters.AddWithValue("freq", policy.PaymentFrequency);
                    cmd.Parameters.AddWithValue("status", policy.PolicyStatus);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePolicyStatus(int policyId, string status, string reason = "")
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE policies SET policy_status = @status, cancellation_reason = @reason WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", policyId);
                    cmd.Parameters.AddWithValue("status", status);
                    cmd.Parameters.AddWithValue("reason", string.IsNullOrEmpty(reason) ? (object)DBNull.Value : reason);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeletePolicy(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM policies WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== СТРАХОВЫЕ СЛУЧАИ (CRUD) ====================

        public DataTable GetInsuranceCases()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT ic.id, ic.case_number, p.policy_number,
                           c.last_name || ' ' || c.first_name as client_name,
                           ic.event_date, COALESCE(ic.event_type, 'Не указан') as event_type,
                           ic.damage_amount, ic.requested_amount, ic.payout_amount, 
                           ic.case_status, ic.registration_date
                    FROM insurance_cases ic
                    JOIN policies p ON ic.policy_id = p.id
                    JOIN clients c ON p.client_id = c.id";

                if (Config.IsAgent)
                {
                    sql += " WHERE c.agent_id = " + Config.CurrentUser.Id;
                }

                sql += " ORDER BY ic.id DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public void AddInsuranceCase(InsuranceCase insuranceCase)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO insurance_cases (case_number, policy_id, event_date, event_location,
                        event_description, event_type, damage_amount, requested_amount,
                        case_status, handled_by, notes)
                    VALUES (@number, @policy, @date, @location, @desc, @type, @damage, 
                        @requested, @status, @handler, @notes)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("number", insuranceCase.CaseNumber);
                    cmd.Parameters.AddWithValue("policy", insuranceCase.PolicyId);
                    cmd.Parameters.AddWithValue("date", insuranceCase.EventDate);
                    cmd.Parameters.AddWithValue("location", string.IsNullOrEmpty(insuranceCase.EventLocation) ? (object)DBNull.Value : insuranceCase.EventLocation);
                    cmd.Parameters.AddWithValue("desc", string.IsNullOrEmpty(insuranceCase.EventDescription) ? (object)DBNull.Value : insuranceCase.EventDescription);
                    cmd.Parameters.AddWithValue("type", string.IsNullOrEmpty(insuranceCase.EventType) ? (object)DBNull.Value : insuranceCase.EventType);
                    cmd.Parameters.AddWithValue("damage", insuranceCase.DamageAmount.HasValue ? (object)insuranceCase.DamageAmount.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("requested", insuranceCase.RequestedAmount.HasValue ? (object)insuranceCase.RequestedAmount.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("status", insuranceCase.CaseStatus);
                    cmd.Parameters.AddWithValue("handler", Config.CurrentUser.Id);
                    cmd.Parameters.AddWithValue("notes", string.IsNullOrEmpty(insuranceCase.Notes) ? (object)DBNull.Value : insuranceCase.Notes);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateInsuranceCaseStatus(int caseId, string status, decimal? approvedAmount, decimal? payoutAmount, string rejectionReason)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE insurance_cases SET 
                        case_status = @status,
                        approved_amount = @approved,
                        payout_amount = @payout,
                        rejection_reason = @reason,
                        decision_date = CASE WHEN @status IN ('approved', 'rejected', 'paid') THEN CURRENT_DATE ELSE decision_date END,
                        payout_date = CASE WHEN @status = 'paid' THEN CURRENT_DATE ELSE payout_date END
                    WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", caseId);
                    cmd.Parameters.AddWithValue("status", status);
                    cmd.Parameters.AddWithValue("approved", approvedAmount.HasValue ? (object)approvedAmount.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("payout", payoutAmount.HasValue ? (object)payoutAmount.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("reason", string.IsNullOrEmpty(rejectionReason) ? (object)DBNull.Value : rejectionReason);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== СПРАВОЧНИКИ ====================

        public DataTable GetInsuranceTypes()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, type_name, type_code, base_rate FROM insurance_types WHERE is_active = true ORDER BY type_name", conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetInsuranceCompanies()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, company_name, rating FROM insurance_companies WHERE is_partner = true ORDER BY company_name", conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetClientCategories()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, category_name, discount_percent FROM client_categories ORDER BY id", conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetAgents()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, full_name, username FROM users WHERE role_id = 2 AND is_active = true ORDER BY full_name", conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetClientsForComboBox()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, last_name || ' ' || first_name as full_name FROM clients";
                if (Config.IsAgent)
                {
                    sql += " WHERE agent_id = " + Config.CurrentUser.Id;
                }
                sql += " ORDER BY id DESC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // ==================== СТАТИСТИКА ====================

        public int GetClientsCount()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM clients";
                    if (Config.IsAgent)
                    {
                        sql += " WHERE agent_id = " + Config.CurrentUser.Id;
                    }
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        public int GetActivePoliciesCount()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM policies WHERE policy_status = 'active'";
                    if (Config.IsAgent)
                    {
                        sql += " AND client_id IN (SELECT id FROM clients WHERE agent_id = " + Config.CurrentUser.Id + ")";
                    }
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        public int GetPendingCasesCount()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM insurance_cases WHERE case_status NOT IN ('paid', 'rejected')";
                    if (Config.IsAgent)
                    {
                        sql += " AND policy_id IN (SELECT id FROM policies WHERE client_id IN (SELECT id FROM clients WHERE agent_id = " + Config.CurrentUser.Id + "))";
                    }
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        public decimal GetTotalPremium()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT COALESCE(SUM(premium_amount), 0) FROM policies WHERE policy_status = 'active'";
                    if (Config.IsAgent)
                    {
                        sql += " AND client_id IN (SELECT id FROM clients WHERE agent_id = " + Config.CurrentUser.Id + ")";
                    }
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        return Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        public decimal GetTotalPayouts()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT COALESCE(SUM(payout_amount), 0) FROM insurance_cases WHERE case_status = 'paid'";
                    if (Config.IsAgent)
                    {
                        sql += " AND policy_id IN (SELECT id FROM policies WHERE client_id IN (SELECT id FROM clients WHERE agent_id = " + Config.CurrentUser.Id + "))";
                    }
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        return Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        // Генерация номера дела
        public string GenerateCaseNumber()
        {
            return "CASE-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);
        }

        // Генерация номера полиса
        public string GeneratePolicyNumber()
        {
            return "POL-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);
        }
    }
}
    