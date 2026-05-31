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
        
        #region LOGIN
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
            return _account;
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
            return true;
            }
        public async Task<List<Author>> Read_AuthorsAsync (int paperId)
            {
            List<Author> lstAuthors = new List<Author> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT AuthorId, DepartmentId, AuthorNameEn,AuthorNameFa,Mobile, Email FROM Authors";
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
                    AuthorNameEn = reader.GetString (4),
                    AuthorNameFa = reader.GetString (6),
                    Mobile = reader.GetString (8),
                    Email = reader.GetString (9),
                    Papers = new List<Paper> ()
                    });
                }
            await cnn.CloseAsync ();
            return lstAuthors;
            }
        public async Task<List<Author>> Read_SimilarAuthorsAsync (string authorx)
            {
            List<Author> lstAuthors = new List<Author> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT AuthorId, DepartmentId, AuthorNameEn,AuthorNameFa,Mobile, Email
                            FROM Authors 
                            WHERE AuthorNameEn LIKE @authorx OR AuthorNameFa LIKE @authorx";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.Add ("@authorx", SqlDbType.NVarChar, 255).Value = authorx + "%";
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
            return true;
            }
        #endregion

        #region PAPER
        public async Task<bool> Create_PaperAsync (Paper paper)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Papers (PaperTypeId , PaperFieldId, PaperLang, YearEn, YearFa, PaperTitleEn, PaperTitleFa, JournalName, Detail, URL, PaperNotes, PaperTags) 
                            VALUES (@papertypeid @paperfieldid, @paperlang, @yearen, @yearfa, @papertitleen, @papertitlefa, @journalname, @detail, @url, @papernotes, @papertags)";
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
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Paper>> Read_PapersAsync (string mode, int authorid)
            {
            List<Paper> lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PaperId, PaperTypeId, PaperFieldId, PaperLang, YearEn, YearFa, PaperTitleEn, PaperTitleFa, JournalName, Detail, URL, PaperNotes, PaperTags 
                            FROM Papers
                            WHERE 1=1";
            switch (mode.ToLower())
                {
                case "admin":
                        {
                        sql += " AND PaperTags = 2";
                        break;
                        }
                case "author":
                        {
                        sql += " AND PaperId IN (SELECT PaperId From PaperAuthors WHERE AuthorId = @authorid) AND PaperTags IN (1, 3, 4)";
                        break;
                        }
                }
            sql += " ORDER BY PaperTags, YearEn";

            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@authorid", authorid);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstPapers.Add (new Paper
                    {
                    PaperId = reader.GetInt32 (0),
                    PaperTypeId = reader.IsDBNull (1) ? 0: reader.GetInt32 (1),
                    PaperFieldId = reader.IsDBNull (2) ? 0 : reader.GetInt32 (2),
                    PaperLang = reader.IsDBNull (3) ? "" : reader.GetString (3),
                    YearEn = reader.IsDBNull (4) ? 0: reader.GetInt32 (4),
                    YearFa = reader.IsDBNull (5) ? 0 : reader.GetInt32 (5),
                    PaperTitleEn = reader.IsDBNull (6) ? "": reader.GetString (6),
                    PaperTitleFa = reader.IsDBNull (7) ? "" : reader.GetString (7),
                    JournalName = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    URL = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    PaperNotes = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperTags = reader.GetInt32 (12)
                    });
                }
            await cnn.CloseAsync ();
            return lstPapers;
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
                            PaperId = @paperId,
                            PaperTypeId = @papertypeid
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
                            PaperTags = @papertags,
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
            return true;
            }
        public async Task<bool> Delete_PaperAuthorAsync (int paperAuthorId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"DELETE FROM PaperAuthors
                            WHERE PaperAuthorId=@paperauthorid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@paperauthorid", paperAuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        }



    }
