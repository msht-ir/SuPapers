using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2021.PowerPoint.Comment;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection;
using static MudBlazor.CategoryTypes;

namespace SuPapers.Models.Services
    {
    public class Services
        {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        public Services (HttpClient httpClient, IConfiguration config)
            {
            _httpClient = httpClient;
            _config = config;
            }

        #region ACCOUNT
        public async Task<bool> Create_LogAsync (Logx logx)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Logx (LogDateTime, LogString)
                            VALUES (@logdatetime, @logstring)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@logdatetime", logx.LogDateTime);
            cmd.Parameters.AddWithValue ("@logstring", logx.LogString);
            int i= await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<Account> LoginAsync (Account account)
            {
            Account _account = new Account ();
            if (account.Username.Length == 0 || account.Password.Length == 0)
                {
                return _account;
                }
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT AccountId, AuthorId, Username, Password, AccountTags
                            FROM Accounts 
                            WHERE Username=@username AND Password=@password AND (AccountTags & 1) = 1";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@username", account.Username);
            cmd.Parameters.AddWithValue ("@password", account.Password);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _account.AccountId = reader.GetInt32 (0);
                _account.AuthorId = reader.GetInt32 (1);
                _account.Username = reader.GetString (2);
                _account.Password = reader.GetString (3);
                _account.AccountTags = reader.GetInt32 (4);
                }
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"login({_account.AuthorId}, {account.Username})" };
            bool result = await Create_LogAsync (_logx);
            return _account;
            }
        public async Task<bool> Create_AccountAsync (Account account)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Accounts (AuthorId, Username, Password, AccountTags)
                            VALUES (@authorid, @username, @password, 1)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@authorid", account.AuthorId);
            cmd.Parameters.AddWithValue ("@username", account.Username);
            cmd.Parameters.AddWithValue ("@password", account.Password);
            int i= await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"new account created for({account.AuthorId}, {account.Username})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<Account> Read_AccountAsync (int authorId)
            {
            Account _account = new Account ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT AccountId, AuthorId, Username, Password, AccountTags
                            FROM Accounts 
                            WHERE AuthorId = @authorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@authorid", authorId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _account.AccountId = reader.GetInt32 (0);
                _account.AuthorId = reader.GetInt32 (1);
                _account.Username = reader.GetString (2);
                _account.Password = reader.GetString (3);
                _account.AccountTags = reader.GetInt32 (4);
                }
            await cnn.CloseAsync ();
            return _account;
            }
        public async Task<bool> Update_AccountAsync (Account account)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Accounts 
                            SET 
                                Username=@username,
                                Password=@password,
                                AccountTags=1
                            WHERE AuthorId=@authorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@username", account.Username);
            cmd.Parameters.AddWithValue ("@password", account.Password);
            cmd.Parameters.AddWithValue ("@authorid", account.AuthorId);
            int i= await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"account updated({account.AuthorId}, {account.Username})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region AUTHOR
        public async Task<bool> Create_AuthorAsync (Author author)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Authors (DepartmentId, AuthorNameEn, AuthorNameFa, Mobile, Email)
                            VALUES (@departmentid, @authornameen,@authornamefa, @mobile, @email)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@departmentid", author.DepartmentId);
            cmd.Parameters.AddWithValue ("@authornameen", author.AuthorNameEn);
            cmd.Parameters.AddWithValue ("@authornamefa", author.AuthorNameFa);
            cmd.Parameters.AddWithValue ("@mobile", author.Mobile);
            cmd.Parameters.AddWithValue ("@email", author.Email);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"author created({author.AuthorId}, {author.AuthorNameEn})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<Author> Read_AuthorByIdAsync (int authorId)
            {
            Author _Author = new Author ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT AuthorId, DepartmentId, AuthorNameEn,AuthorNameFa, Mobile, Email 
                            FROM Authors 
                            WHERE AuthorId=@authorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@authorid", authorId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _Author.AuthorId = reader.GetInt32 (0);
                _Author.DepartmentId = reader.GetInt32 (1);
                _Author.AuthorNameEn = reader.GetString (2);
                _Author.AuthorNameFa = reader.GetString (3);
                _Author.Mobile = reader.GetString (4);
                _Author.Email = reader.GetString (5);
                _Author.Papers = new List<Paper> ();
                }
            await cnn.CloseAsync ();
            return _Author;
            }
        public async Task<List<Author>> Read_AllAuthorsAsync ()
            {
            List<Author> lstAuthors = new List<Author> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT AuthorId, DepartmentId, AuthorNameEn,AuthorNameFa, Mobile, Email FROM Authors ORDER BY AuthorNameFa";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstAuthors.Add (new Author
                    {
                    AuthorId = reader.GetInt32 (0),
                    DepartmentId = reader.GetInt32 (1),
                    AuthorNameEn = reader.GetString (2),
                    AuthorNameFa = reader.GetString (3),
                    Mobile = reader.GetString (4),
                    Email = reader.GetString (5),
                    Papers = new List<Paper> ()
                    });
                }
            await cnn.CloseAsync ();
            return lstAuthors;
            }
        public async Task<bool> Update_AuthorAsync (Author author)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Authors
                            SET
                            DepartmentId = @departmentid
                            AuthorNameEn = @authornameen
                            AuthorNameFa = @authornamefa
                            Mobile = @mobile
                            Email = @email
                            WHERE AuthorId=@authorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@departmentid", author.DepartmentId);
            cmd.Parameters.AddWithValue ("@authornameen", author.AuthorNameEn);
            cmd.Parameters.AddWithValue ("@authornamefa", author.AuthorNameFa);
            cmd.Parameters.AddWithValue ("@mobile", author.Mobile);
            cmd.Parameters.AddWithValue ("@email", author.Email);
            cmd.Parameters.AddWithValue ("@authorid", author.AuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"author updated({author.AuthorId}, {author.AuthorNameEn})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region PAPER
        public async Task<int> Create_PaperAsync (Paper paper)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Papers (PaperTypeId , PaperFieldId, PaperLang, YearEn, YearFa, PaperTitleEn, PaperTitleFa, JournalName, Detail, URL, PaperNotes, PaperTags) 
                            VALUES (@papertypeid, @paperfieldid, @paperlang, @yearen, @yearfa, @papertitleen, @papertitlefa, @journalname, @detail, @url, @papernotes, @papertags);
                            SELECT CAST (scope_identity() AS int) ";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@papertypeid", paper.PaperTypeId);
            cmd.Parameters.AddWithValue ("@paperfieldid", paper.PaperFieldId);
            cmd.Parameters.AddWithValue ("@paperlang", paper.PaperLang);
            cmd.Parameters.AddWithValue ("@yearen", paper.YearEn);
            cmd.Parameters.AddWithValue ("@yearfa", paper.YearFa);
            cmd.Parameters.AddWithValue ("@papertitleen", paper.PaperTitleEn);
            cmd.Parameters.AddWithValue ("@papertitlefa", paper.PaperTitleFa);
            cmd.Parameters.AddWithValue ("@journalname", paper.JournalName);
            cmd.Parameters.AddWithValue ("@detail", paper.Detail);
            cmd.Parameters.AddWithValue ("@url", paper.URL);
            cmd.Parameters.AddWithValue ("@papernotes", paper.PaperNotes);
            cmd.Parameters.AddWithValue ("@papertags", paper.PaperTags);
            int i = (int)await cmd.ExecuteScalarAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper created({paper.PaperId}, {paper.PaperLang})" };
            bool result = await Create_LogAsync (_logx);
            return i;
            }
        public async Task<List<Paper>> Read_PapersByAuthorKeywordAsync (string Keyword)
            {
            List<Paper> _lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT p.PaperId, p.PaperTypeId, p.PaperFieldId, p.PaperLang, p.YearEn, p.YearFa, p.PaperTitleEn, p.PaperTitleFa,
                            p.JournalName, p.Detail, p.URL, p.PaperNotes, p.PaperTags 
                            FROM Papers p
                            INNER JOIN PaperAuthors pa
                            ON pa.paperId = p.PaperId
                            WHERE pa.AuthorId IN 
                                (SELECT AuthorId
                                    FROM Authors 
                                    WHERE 
                                        AuthorNameEn LIKE @keyword 
                                        OR AuthorNameFa LIKE @keyword
                                )";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.Add ("@keyword", SqlDbType.NVarChar, 255).Value = "%" + Keyword + "%";
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstPapers.Add (new Paper
                    {
                    PaperId = reader.GetInt32 (0),
                    PaperTypeId = reader.IsDBNull (1) ? 0 : reader.GetInt32 (1),
                    PaperFieldId = reader.IsDBNull (2) ? 0 : reader.GetInt32 (2),
                    PaperLang = reader.IsDBNull (3) ? "" : reader.GetString (3),
                    YearEn = reader.IsDBNull (4) ? 0 : reader.GetInt32 (4),
                    YearFa = reader.IsDBNull (5) ? 0 : reader.GetInt32 (5),
                    PaperTitleEn = reader.IsDBNull (6) ? "" : reader.GetString (6),
                    PaperTitleFa = reader.IsDBNull (7) ? "" : reader.GetString (7),
                    JournalName = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    URL = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    PaperNotes = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperTags = reader.GetInt32 (12)
                    });
                }
            await cnn.CloseAsync ();
            return _lstPapers;
            }
        public async Task<List<Paper>> Read_PapersAsync (string mode, int authorid)
            {
            List<Paper> _lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PaperId, PaperTypeId, PaperFieldId, PaperLang, YearEn, YearFa, PaperTitleEn, PaperTitleFa, JournalName, Detail, URL, PaperNotes, PaperTags 
                            FROM Papers ";
            switch (mode)
                {
                case "withAuthor":
                        {
                        sql += " WHERE PaperId IN (SELECT PaperId From PaperAuthors WHERE AuthorId = @authorid) AND PaperTags=2"; //b--10
                        break;
                        }
                case "withAuthorByAuthorId":
                        {
                        sql += " WHERE PaperId IN (SELECT PaperId From PaperAuthors WHERE AuthorId = @authorid)"; //b--20
                        break;
                        }
                case "withAdmin":
                        {
                        sql += " WHERE PaperTags=0"; //b--00
                        break;
                        }
                case "withAdminByAuthorId":
                        {
                        sql += " WHERE PaperId IN (SELECT PaperId From PaperAuthors WHERE AuthorId = @authorid) AND PaperTags=0"; //b--00
                        break;
                        }
                case "withAdminByPaperType":
                        {
                        sql += " WHERE PaperTags=3 AND PaperTypeId=@id "; //b--00
                        break;
                        }
                case "withAdminByPaperField":
                        {
                        sql += " WHERE PaperTags=3 AND PaperFieldId=@id "; //b--00
                        break;
                        }
                case "approvedPapersByAuthorId":
                        {
                        sql += " WHERE PaperId IN (SELECT PaperId From PaperAuthors WHERE AuthorId = @authorid) AND PaperTags=3"; //b--11
                        break;
                        }
                case "approvedPapersByPaperType":
                        {
                        sql += " WHERE PaperTypeId=@id AND PaperTags=3"; //b--11
                        break;
                        }
                case "approvedPapersByPaperField":
                        {
                        sql += " WHERE PaperFieldId=@id AND PaperTags=3"; //b--11
                        break;
                        }
                default:
                        {
                        sql = ""; //b--11
                        return new List<Paper> ();
                        }
                }
            sql += " ORDER BY YearEn DESC";

            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@authorid", authorid);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstPapers.Add (new Paper
                    {
                    PaperId = reader.GetInt32 (0),
                    PaperTypeId = reader.IsDBNull (1) ? 0 : reader.GetInt32 (1),
                    PaperFieldId = reader.IsDBNull (2) ? 0 : reader.GetInt32 (2),
                    PaperLang = reader.IsDBNull (3) ? "" : reader.GetString (3),
                    YearEn = reader.IsDBNull (4) ? 0 : reader.GetInt32 (4),
                    YearFa = reader.IsDBNull (5) ? 0 : reader.GetInt32 (5),
                    PaperTitleEn = reader.IsDBNull (6) ? "" : reader.GetString (6),
                    PaperTitleFa = reader.IsDBNull (7) ? "" : reader.GetString (7),
                    JournalName = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    URL = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    PaperNotes = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperTags = reader.GetInt32 (12)
                    });
                }
            await cnn.CloseAsync ();
            return _lstPapers;
            }
        public async Task<Paper> Read_PaperAsync (int paperId)
            {
            Paper paper = new Paper ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PaperId, PaperTypeId, PaperFieldId, PaperLang, YearEn, YearFa, PaperTitleEn, PaperTitleFa, JournalName, Detail, URL, PaperNotes, PaperTags 
                            FROM Papers
                            WHERE paperId=@paperid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperid", paperId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                paper.PaperId = reader.GetInt32 (0);
                paper.PaperTypeId = reader.IsDBNull (1) ? 0 : reader.GetInt32 (1);
                paper.PaperFieldId = reader.IsDBNull (2) ? 0 : reader.GetInt32 (2);
                paper.PaperLang = reader.IsDBNull (3) ? "" : reader.GetString (3);
                paper.YearEn = reader.IsDBNull (4) ? 0 : reader.GetInt32 (4);
                paper.YearFa = reader.IsDBNull (5) ? 0 : reader.GetInt32 (5);
                paper.PaperTitleEn = reader.IsDBNull (6) ? "" : reader.GetString (6);
                paper.PaperTitleFa = reader.IsDBNull (7) ? "" : reader.GetString (7);
                paper.JournalName = reader.IsDBNull (8) ? "" : reader.GetString (8);
                paper.Detail = reader.IsDBNull (9) ? "" : reader.GetString (9);
                paper.URL = reader.IsDBNull (10) ? "" : reader.GetString (10);
                paper.PaperNotes = reader.IsDBNull (11) ? "" : reader.GetString (11);
                paper.PaperTags = reader.GetInt32 (12);
                }
            await cnn.CloseAsync ();
            return paper;
            }
        public async Task<bool> Update_PaperAsync (Paper paper)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Papers
                            SET
                                PaperTypeId = @papertypeid,
                                PaperFieldId = @paperfieldid,
                                PaperLang = @paperlang,
                                YearEn = @yearen,
                                YearFa = @yearfa,
                                PaperTitleEn = @papertitleen,
                                PaperTitleFa = @papertitlefa,
                                JournalName = @journalname,
                                Detail = @detail,
                                URL = @url,
                                PaperNotes = @papernotes,
                                PaperTags = @papertags
                            WHERE PaperId=@paperid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@papertypeid", paper.PaperTypeId);
            cmd.Parameters.AddWithValue ("@paperfieldid", paper.PaperFieldId);
            cmd.Parameters.AddWithValue ("@paperlang", paper.PaperLang);
            cmd.Parameters.AddWithValue ("@yearen", paper.YearEn);
            cmd.Parameters.AddWithValue ("@yearfa", paper.YearFa);
            cmd.Parameters.AddWithValue ("@papertitleen", paper.PaperTitleEn);
            cmd.Parameters.AddWithValue ("@papertitlefa", paper.PaperTitleFa);
            cmd.Parameters.AddWithValue ("@journalname", paper.JournalName);
            cmd.Parameters.AddWithValue ("@detail", paper.Detail);
            cmd.Parameters.AddWithValue ("@url", paper.URL);
            cmd.Parameters.AddWithValue ("@papernotes", paper.PaperNotes);
            cmd.Parameters.AddWithValue ("@papertags", paper.PaperTags);
            cmd.Parameters.AddWithValue ("@paperid", paper.PaperId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper updated({paper.PaperId}, tags={paper.PaperTags})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<bool> Delete_PaperAsync (int paperId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"Delete FROM Papers WHERE paperId=@paperid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperid", paperId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper deleted({paperId})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region PAPER-AUTHOR
        public async Task<bool> Create_PaperAuthorAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO PaperAuthors (PaperId, AuthorId, ZOrder)
                            VALUES (@paperid, @authorid, @zorder)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperid", paperAuthor.PaperId);
            cmd.Parameters.AddWithValue ("@authorid", paperAuthor.AuthorId);
            cmd.Parameters.AddWithValue ("@zorder", paperAuthor.ZOrder);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAuthor created({paperAuthor.PaperId}, {paperAuthor.AuthorId})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<List<Author>> Read_PaperAuthorsAsync (int paperId)
            {
            List<Author> lstAuthors = new List<Author> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT a.AuthorId, a.DepartmentId, a.AuthorNameEn, a.AuthorNameFa, a.Mobile, a.Email, a.AuthorTags, pa.ZOrder
                            FROM Authors a
                            INNER JOIN PaperAuthors pa ON a.AuthorId = pa.AuthorId
                            WHERE PaperId=@paperid
                            ORDER BY pa.ZOrder";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperid", paperId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstAuthors.Add (new Author
                    {
                    AuthorId = reader.GetInt32 (0),
                    DepartmentId = reader.GetInt32 (1),
                    AuthorNameEn = reader.GetString (2),
                    AuthorNameFa = reader.GetString (3),
                    Mobile = reader.GetString (4),
                    Email = reader.GetString (5),
                    AuthorTags = reader.GetInt32 (6),
                    ZOrder = reader.GetInt32 (7),
                    Papers = new List<Paper> ()
                    });
                }
            await cnn.CloseAsync ();
            return lstAuthors;
            }
        public async Task<bool> Update_PaperAuthorAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE PaperAuthors
                            SET ZOrder=@zorder
                            WHERE PaperId=@paperid AND AuthorId=@authorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@zorder", paperAuthor.ZOrder);
            cmd.Parameters.AddWithValue ("@paperid", paperAuthor.PaperId);
            cmd.Parameters.AddWithValue ("@authorid", paperAuthor.AuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_PaperAuthorAsync (int paperAuthorId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"DELETE FROM PaperAuthors WHERE PaperAuthorId=@paperauthorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperauthorid", paperAuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAuthor deleted({paperAuthorId})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<bool> Delete_PaperAuthorByIdsAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"DELETE FROM PaperAuthors WHERE PaperId=@paperid AND AuthorId=@authorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperid", paperAuthor.PaperId);
            cmd.Parameters.AddWithValue ("@authorid", paperAuthor.AuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAuthor deleted({paperAuthor.PaperId}, {paperAuthor.AuthorId})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region Departments
        public async Task<List<Department>> Read_DepartmentsAsync ()
            {
            List<Department> lstDepartments = new List<Department> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT DepartmentId, DepartmentFa FROM Departments ORDER BY DepartmentFa";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstDepartments.Add (new Department
                    {
                    DepartmentId = reader.GetInt32 (0),
                    DepartmentFa = reader.GetString (1)
                    });
                }
            await cnn.CloseAsync ();
            return lstDepartments;
            }
        #endregion
        #region Paper Types and Fields
        public async Task<List<PaperType>> Read_PaperTypesAsync ()
            {
            List<PaperType> lstPaperTypes = new List<PaperType> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PaperTypeId, PaperTypeFa FROM PaperTypes ORDER BY PaperTypeFa";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstPaperTypes.Add (new PaperType
                    {
                    PaperTypeId = reader.GetInt32 (0),
                    PaperTypeFa = reader.GetString (1)
                    });
                }
            await cnn.CloseAsync ();
            return lstPaperTypes;
            }
        public async Task<List<PaperField>> Read_PaperFieldsAsync ()
            {
            List<PaperField> lstPaperFields = new List<PaperField> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PaperFieldId, PaperFieldEn, PaperFieldFa FROM PaperFields ORDER BY PaperFieldFa";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstPaperFields.Add (new PaperField
                    {
                    PaperFieldId = reader.GetInt32 (0),
                    PaperFieldEn = reader.GetString (1),
                    PaperFieldFa = reader.GetString (2)
                    });
                }
            await cnn.CloseAsync ();
            return lstPaperFields;
            }
        #endregion

        }
    }
