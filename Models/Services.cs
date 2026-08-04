using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2021.PowerPoint.Comment;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Data;
using System.Reflection;
using Utilities;
using static MudBlazor.CategoryTypes;
using Colors = QuestPDF.Helpers.Colors;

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
        #region Login, Log
        public async Task<Author> LoginAsync (Account account)
            {
            if (account.Username.Length == 0 || account.Password.Length == 0)
                {
                return new Author ();
                }
            Author _author = new Author ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Login";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@username", account.Username);
            cmd.Parameters.AddWithValue ("@password", account.Password);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _author.AuthorId = reader.GetInt32 (0);
                _author.DepartmentId = reader.GetInt32 (1);
                _author.AuthorNameEn = reader.GetString (2);
                _author.AuthorNameFa = reader.GetString (3);
                _author.NationalId = reader.GetInt32 (4);
                _author.Mobile = reader.GetString (5);
                _author.Email = reader.GetString (6);
                _author.AuthorTags = reader.GetInt32 (7);
                _author.AccountTags = reader.GetInt32 (8);
                _author.Papers = new List<Paper> ();
                }
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"login({_author.AuthorId}, {account.Username})" };
            bool result = await Create_LogAsync (_logx);
            return _author;
            }
        public async Task<bool> Create_LogAsync (Logx logx)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Create_Log";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@LogDateTime", logx.LogDateTime);
            cmd.Parameters.AddWithValue ("@LogString", logx.LogString);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Accounts
        public async Task<bool> Create_AccountAsync (Account account)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Create_Account";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@AuthorId", account.AuthorId);
            cmd.Parameters.AddWithValue ("@UserName", account.Username);
            cmd.Parameters.AddWithValue ("@Password", account.Password);
            cmd.Parameters.AddWithValue ("@AccountTags", account.AccountTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"new account created for({account.AuthorId}, {account.Username})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<Account> Read_AccountAsync (int authorId)
            {
            Account _account = new Account ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_Accounts";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", "oneAccount");
            cmd.Parameters.AddWithValue ("@id", authorId);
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
            string sql = @"sp_Update_Account";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@UserName", account.Username);
            cmd.Parameters.AddWithValue ("@Password", account.Password);
            cmd.Parameters.AddWithValue ("@AccountTags", account.AccountTags);
            cmd.Parameters.AddWithValue ("@AccountId", account.AccountId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"account updated({account.AuthorId}, {account.Username})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region Authors
        public async Task<int> Create_AuthorAsync (Author author)
            {
            author.AuthorTags = 1;
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Create_Author";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@DepartmentId", author.DepartmentId);
            cmd.Parameters.AddWithValue ("@AuthorNameEn", author.AuthorNameEn);
            cmd.Parameters.AddWithValue ("@AuthorNameFa", author.AuthorNameFa);
            cmd.Parameters.AddWithValue ("@NationalId", author.NationalId);
            cmd.Parameters.AddWithValue ("@Mobile", author.Mobile);
            cmd.Parameters.AddWithValue ("@Email", author.Email);
            cmd.Parameters.AddWithValue ("@AuthorTags", author.AuthorTags);
            int i = (int) await cmd.ExecuteScalarAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"author created({author.AuthorId}, {author.AuthorNameEn})" };
            bool result = await Create_LogAsync (_logx);
            return i;
            }
        public async Task<Author> Read_AuthorByIdAsync (int authorId)
            {
            Author _Author = new Author ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_Authors";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", "oneAuthor");
            cmd.Parameters.AddWithValue ("@id", authorId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _Author.AuthorId = reader.GetInt32 (0);
                _Author.DepartmentId = reader.GetInt32 (1);
                _Author.AuthorNameEn = reader.GetString (2);
                _Author.AuthorNameFa = reader.GetString (3);
                _Author.NationalId = reader.GetInt32 (4);
                _Author.Mobile = reader.GetString (5);
                _Author.Email = reader.GetString (6);
                _Author.AuthorTags = reader.GetInt32 (7);
                _Author.Papers = new List<Paper> ();
                }
            await cnn.CloseAsync ();
            return _Author;
            }
        public async Task<List<Author>> Read_AuthorsAsync ()
            {
            List<Author> _lstAuthors = new List<Author> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_Authors";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", "");
            cmd.Parameters.AddWithValue ("@id", 0);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstAuthors.Add (new Author
                    {
                    AuthorId = reader.GetInt32 (0),
                    DepartmentId = reader.GetInt32 (1),
                    AuthorNameEn = reader.GetString (2),
                    AuthorNameFa = reader.GetString (3),
                    NationalId = reader.GetInt32 (4),
                    Mobile = reader.GetString (5),
                    Email = reader.GetString (6),
                    AuthorTags = reader.GetInt32 (7),
                    Papers = new List<Paper> ()
                    });
                }
            await cnn.CloseAsync ();
            return _lstAuthors;
            }
        public async Task<bool> Update_AuthorAsync (Author author)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Update_Author";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@DepartmentId", author.DepartmentId);
            cmd.Parameters.AddWithValue ("@AuthorNameEn", author.AuthorNameEn);
            cmd.Parameters.AddWithValue ("@AuthorNameFa", author.AuthorNameFa);
            cmd.Parameters.AddWithValue ("@NationalId", author.NationalId);
            cmd.Parameters.AddWithValue ("@Mobile", author.Mobile);
            cmd.Parameters.AddWithValue ("@Email", author.Email);
            cmd.Parameters.AddWithValue ("@AuthorTags", author.AuthorTags);
            cmd.Parameters.AddWithValue ("@AuthorId", author.AuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"author updated({author.AuthorId}, {author.AuthorNameEn})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region Papers
        public async Task<int> Create_PaperAsync (Paper paper)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Create_Paper";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperTypeId", paper.PaperTypeId);
            cmd.Parameters.AddWithValue ("@PaperFieldId", paper.PaperFieldId);
            cmd.Parameters.AddWithValue ("@PaperLang", paper.PaperLang);
            cmd.Parameters.AddWithValue ("@YearEn", paper.YearEn);
            cmd.Parameters.AddWithValue ("@YearFa", paper.YearFa);
            cmd.Parameters.AddWithValue ("@PaperTitleEn", paper.PaperTitleEn);
            cmd.Parameters.AddWithValue ("@PaperTitleFa", paper.PaperTitleFa);
            cmd.Parameters.AddWithValue ("@Publisher", paper.Publisher);
            cmd.Parameters.AddWithValue ("@Detail", paper.Detail);
            cmd.Parameters.AddWithValue ("@DOI", paper.DOI);
            cmd.Parameters.AddWithValue ("@URLx", paper.URLx);
            cmd.Parameters.AddWithValue ("@PaperNotes", paper.PaperNotes);
            cmd.Parameters.AddWithValue ("@PaperTags", paper.PaperTags);
            int i = (int) await cmd.ExecuteScalarAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper created({paper.PaperId}, {paper.PaperLang})" };
            bool result = await Create_LogAsync (_logx);
            return i;
            }
        public async Task<List<Paper>> sp_Read_PapersByInjection (string whereString, bool _getCoAuthors)
            {
            List<Paper> _lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PapersByInjection";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@whereString", whereString);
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
                    Publisher = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    DOI = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    URLx = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperNotes = reader.IsDBNull (12) ? "" : reader.GetString (12),
                    PaperTags = reader.GetInt32 (13),
                    FirstAuthorName = reader.GetString (14),
                    Authors = new List<PaperAuthor> ()
                    });
                }
            await cnn.CloseAsync ();
            if (_getCoAuthors)
                {
                foreach (Paper paper in _lstPapers)
                    {
                    List<PaperAuthor> _lstPaperAuthors = new List<PaperAuthor> ();
                    _lstPaperAuthors = await Read_PaperAuthorsAsync (paper.PaperId);
                    paper.Authors = _lstPaperAuthors;
                    }
                }
            return _lstPapers;
            }
        public async Task<List<Paper>> Read_PapersAsync (string mode, int id, bool _getCoAuthors)
            {
            //list of modes available in: SQLServer stored_procedures
            List<Paper> _lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_Papers";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", mode);
            cmd.Parameters.AddWithValue ("@id", id);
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
                    Publisher = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    DOI = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    URLx = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperNotes = reader.IsDBNull (12) ? "" : reader.GetString (12),
                    PaperTags = reader.GetInt32 (13),
                    FirstAuthorName = reader.GetString (14),
                    Authors = new List<PaperAuthor> ()
                    });
                }
            await cnn.CloseAsync ();
            if (_getCoAuthors)
                {
                foreach (Paper paper in _lstPapers)
                    {
                    List<PaperAuthor> _lstPaperAuthors = new List<PaperAuthor> ();
                    _lstPaperAuthors = await Read_PaperAuthorsAsync (paper.PaperId);
                    paper.Authors = _lstPaperAuthors;
                    }
                }
            return _lstPapers;
            }
        public async Task<List<Paper>> Read_PapersByAuthorKeywordAsync (string Keyword)
            {
            List<Paper> _lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PapersByAuthorKeyword";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@keyword", Keyword);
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
                    Publisher = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    DOI = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    URLx = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperNotes = reader.IsDBNull (12) ? "" : reader.GetString (12),
                    PaperTags = reader.GetInt32 (13),
                    FirstAuthorName = reader.GetString (14),
                    Authors = new List<PaperAuthor> ()
                    });
                }
            await cnn.CloseAsync ();
            return _lstPapers;
            }
        public async Task<List<Paper>> Read_PapersByYearsAsync (int yearFrom, int yearTo, bool yearFa, bool onlyApprovedPapers)
            {
            List<Paper> _lstPapers = new List<Paper> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PapersByYear";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@yearFrom", yearFrom);
            cmd.Parameters.AddWithValue ("@yearTo", yearTo);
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
                    Publisher = reader.IsDBNull (8) ? "" : reader.GetString (8),
                    Detail = reader.IsDBNull (9) ? "" : reader.GetString (9),
                    DOI = reader.IsDBNull (10) ? "" : reader.GetString (10),
                    URLx = reader.IsDBNull (11) ? "" : reader.GetString (11),
                    PaperNotes = reader.IsDBNull (12) ? "" : reader.GetString (12),
                    PaperTags = reader.GetInt32 (13),
                    FirstAuthorName = reader.GetString (14),
                    Authors = new List<PaperAuthor> ()
                    });
                }
            await cnn.CloseAsync ();
            return _lstPapers;
            }
        public async Task<Paper> Read_PaperAsync (int paperId)
            {
            Paper paper = new Paper ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_Papers";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", "onePaper");
            cmd.Parameters.AddWithValue ("@id", paperId);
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
                paper.Publisher = reader.IsDBNull (8) ? "" : reader.GetString (8);
                paper.Detail = reader.IsDBNull (9) ? "" : reader.GetString (9);
                paper.DOI = reader.IsDBNull (10) ? "" : reader.GetString (10);
                paper.URLx = reader.IsDBNull (11) ? "" : reader.GetString (11);
                paper.PaperNotes = reader.IsDBNull (12) ? "" : reader.GetString (12);
                paper.PaperTags = reader.GetInt32 (13);
                paper.FirstAuthorName = reader.GetString (14);
                paper.Authors = new List<PaperAuthor> ();
                }
            await cnn.CloseAsync ();
            return paper;
            }
        public async Task<bool> Update_PaperAsync (Paper paper)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Update_Paper";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperTypeId", paper.PaperTypeId);
            cmd.Parameters.AddWithValue ("@PaperFieldId", paper.PaperFieldId);
            cmd.Parameters.AddWithValue ("@PaperLang", paper.PaperLang);
            cmd.Parameters.AddWithValue ("@YearEn", paper.YearEn);
            cmd.Parameters.AddWithValue ("@YearFa", paper.YearFa);
            cmd.Parameters.AddWithValue ("@PaperTitleEn", paper.PaperTitleEn);
            cmd.Parameters.AddWithValue ("@PaperTitleFa", paper.PaperTitleFa);
            cmd.Parameters.AddWithValue ("@Publisher", paper.Publisher);
            cmd.Parameters.AddWithValue ("@Detail", paper.Detail);
            cmd.Parameters.AddWithValue ("@DOI", paper.DOI);
            cmd.Parameters.AddWithValue ("@URLx", paper.URLx);
            cmd.Parameters.AddWithValue ("@PaperNotes", paper.PaperNotes);
            cmd.Parameters.AddWithValue ("@PaperTags", paper.PaperTags);
            cmd.Parameters.AddWithValue ("@PaperId", paper.PaperId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper updated({paper.PaperId}, tags={paper.PaperTags})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<bool> Update_Paper_SetWithAuthorAsync (int paperId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Update_Paper_SetWithAuthor";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperId", paperId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper updated({paperId}, tags=2)" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<bool> Delete_PaperAsync (int paperId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Delete_Papers";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", "onePaper");
            cmd.Parameters.AddWithValue ("@id", paperId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paper deleted({paperId})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region PaperAuthors
        public async Task<bool> Create_PaperAuthorAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Create_PaperAuthor";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperId", paperAuthor.PaperId);
            cmd.Parameters.AddWithValue ("@AuthorId", paperAuthor.AuthorId);
            cmd.Parameters.AddWithValue ("@ZOrder", paperAuthor.ZOrder);
            cmd.Parameters.AddWithValue ("@PercentShare", paperAuthor.PercentShare);
            cmd.Parameters.AddWithValue ("@PaperAuthorTags", paperAuthor.PaperAuthorTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAuthor created({paperAuthor.PaperId}, {paperAuthor.AuthorId})" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        public async Task<List<PaperAuthor>> Read_PaperAuthorsAsync (int paperId)
            {
            List<PaperAuthor> lstPaperAuthors = new List<PaperAuthor> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PaperAuthors";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@paperId", paperId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstPaperAuthors.Add (new PaperAuthor
                    {
                    PaperAuthorId = reader.GetInt32 (0),
                    PaperId = reader.GetInt32 (1),
                    AuthorId = reader.GetInt32 (2),
                    ZOrder = reader.GetInt32 (3),
                    PercentShare = reader.GetInt32 (4),
                    PaperAuthorTags = reader.GetInt32 (5),
                    AuthorNameEn = reader.GetString (6),
                    AuthorNameFa = reader.GetString (7),
                    });
                }
            await cnn.CloseAsync ();
            return lstPaperAuthors;
            }
        public async Task<bool> Update_PaperAuthorAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Update_PaperAuthorSpecs";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@ZOrder", paperAuthor.ZOrder);
            cmd.Parameters.AddWithValue ("@PercentShare", paperAuthor.PercentShare);
            cmd.Parameters.AddWithValue ("@PaperAuthorTags", paperAuthor.PaperAuthorTags);
            cmd.Parameters.AddWithValue ("@PaperAuthorId", paperAuthor.PaperAuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            await Update_Paper_SetWithAuthorAsync (paperAuthor.PaperId);
            return true;
            }
        public async Task<bool> Delete_PaperAuthorAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Delete_PaperAuthors";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@mode", "onePaperAuthor");
            cmd.Parameters.AddWithValue ("@id", paperAuthor.PaperAuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAuthor deleted({paperAuthor.PaperAuthorId})" };
            bool result = await Create_LogAsync (_logx);
            await Update_Paper_SetWithAuthorAsync (paperAuthor.PaperId);
            return true;
            }
        public async Task<bool> Delete_PaperAuthorByIdsAsync (PaperAuthor paperAuthor)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Delete_PaperAuthorsByIds";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@paperId", paperAuthor.PaperId);
            cmd.Parameters.AddWithValue ("@authorId", paperAuthor.AuthorId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAuthor deleted({paperAuthor.PaperId}, {paperAuthor.AuthorId})" };
            bool result = await Create_LogAsync (_logx);
            await Update_Paper_SetWithAuthorAsync (paperAuthor.PaperId);
            return true;
            }
        #endregion
        #region Departments
        public async Task<List<Department>> Read_DepartmentsAsync ()
            {
            List<Department> lstDepartments = new List<Department> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_Departments";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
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
        #region PaperTypes-PaperFields
        public async Task<List<PaperType>> Read_PaperTypesAsync ()
            {
            List<PaperType> lstPaperTypes = new List<PaperType> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PaperTypes";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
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
            string sql = @"sp_Read_PaperFields";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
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
        #region Save PaperAttachment to DB
        public async Task<int> Create_PaperAttachmentAsync (PaperAttachment _pa)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Create_PaperAttachment";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperId", _pa.PaperId);
            cmd.Parameters.AddWithValue ("@UploadByAuthorId", _pa.UploadByAuthorId);
            cmd.Parameters.AddWithValue ("@PaperAttachmentType", _pa.PaperAttachmentType);
            cmd.Parameters.AddWithValue ("@PaperAttachmentFileName", _pa.PaperAttachmentFileName);
            cmd.Parameters.AddWithValue ("@PaperAttachmentContent", _pa.PaperAttachmentContent);
            cmd.Parameters.AddWithValue ("@PaperAttachmentUploadDateTime", _pa.PaperAttachmentUploadDateTime);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAttacment created({_pa.PaperId}, {_pa.UploadByAuthorId})" };
            bool result = await Create_LogAsync (_logx);
            return i;
            }
        public async Task<List<PaperAttachment>> Read_PaperAttachmentsAsync (int paperId)
            {
            List<PaperAttachment> lstPaperAttachments = new List<PaperAttachment> ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PaperAttachments";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@paperId", paperId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstPaperAttachments.Add (new PaperAttachment
                    {
                    PaperAttachmentId = reader.GetInt32 (0),
                    PaperId = reader.GetInt32 (1),
                    UploadByAuthorId = reader.GetInt32 (2),
                    PaperAttachmentType = reader.GetString (3),
                    PaperAttachmentFileName = reader.GetString (4),
                    PaperAttachmentContent = null, //this column is not retrieved intentially (data traffic)
                    PaperAttachmentUploadDateTime = reader.GetDateTimeOffset (5),
                    UploadByAuthorName = reader.GetString (6)
                    });
                }
            await cnn.CloseAsync ();
            return lstPaperAttachments;
            }
        public async Task<PaperAttachment> Read_PaperAttachmentAsync (int paperAttachmentId)
            {
            PaperAttachment _paperAttachment = new PaperAttachment ();
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Read_PaperAttachment";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperAttachmentId", paperAttachmentId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _paperAttachment.PaperAttachmentId = reader.GetInt32 (0);
                _paperAttachment.PaperId = reader.GetInt32 (1);
                _paperAttachment.UploadByAuthorId = reader.GetInt32 (2);
                _paperAttachment.PaperAttachmentType = reader.GetString (3);
                _paperAttachment.PaperAttachmentFileName = reader.GetString (4);
                if (!reader.IsDBNull (5))
                    {
                    long blobLength = reader.GetBytes (5, 0, null, 0, 0);
                    byte [] buffer = new byte [blobLength];
                    reader.GetBytes (5, 0, buffer, 0, (int) blobLength);
                    _paperAttachment.PaperAttachmentContent = buffer;
                    }
                _paperAttachment.PaperAttachmentUploadDateTime = reader.GetDateTimeOffset (6);
                //notice: UploadByAuthorName is not retrieved intentially
                }
            await cnn.CloseAsync ();
            return _paperAttachment;
            }
        public async Task<bool> Delete_PaperAttachmentAsync (int _paId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"sp_Delete_PaperAttachment";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue ("@PaperAttachmentId", _paId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            Logx _logx = new Logx () { LogDateTime = DateTime.Now, LogString = $"paperAttacment deleted({_paId}" };
            bool result = await Create_LogAsync (_logx);
            return true;
            }
        #endregion
        #region Export
        public byte [] GenerateExcel<T> (List<T> data, string sheetName = "Papers")
            {
            using var wb = new XLWorkbook ();
            var ws = wb.Worksheets.Add (sheetName);
            var properties = typeof (T).GetProperties ();
            //add headers
            for (int i = 3; i < properties.Length - 2; i++)
                {
                ws.Cell (1, i - 2).Value = properties [i].Name;
                ws.Cell (1, i - 2).Style.Font.Bold = true;
                ws.Cell (1, i - 2).Style.Fill.BackgroundColor = XLColor.LightBlue;
                }
            //add rows
            for (int row = 0; row < data.Count; row++)
                {
                for (int col = 3; col < properties.Length - 2; col++)
                    {
                    var value = properties [col].GetValue (data [row]);
                    ws.Cell (row + 2, col - 2).Value = value?.ToString () ?? "";
                    }
                }
            //auto-fit
            ws.Columns ().AdjustToContents ();
            using var stream = new MemoryStream ();
            wb.SaveAs (stream);
            return stream.ToArray ();
            }
        public byte [] GeneratePdf<T> (List<T> data, string title)
            {
            QuestPDF.Settings.License = LicenseType.Community;
            var properties = typeof (T).GetProperties ();
            var document = Document.Create (container =>
            {
                container.Page (page =>
                {
                    page.Size (PageSizes.A4);
                    page.Margin (1, Unit.Centimetre);
                    page.PageColor (Colors.White);
                    page.DefaultTextStyle (x => x.FontSize (10));
                    page.Header ().Element (compose => ComposeHeader (compose, title));              //header
                    page.Content ().Element (compose => ComposeContent (compose, data, properties)); //body
                    page.Footer ().Element (ComposeFooter);                                          //footer
                });
            });
            return document.GeneratePdf ();
            }
        private void ComposeHeader (IContainer container, string title)
            {
            var imagePath = Path.Combine (Directory.GetCurrentDirectory (), "wwwroot", "img", "logo.png");
            container.Row (row =>
            {
                row.RelativeItem ().Column (column =>
                {
                    column.Item ()
                        .AlignCenter ()
                        .Width (140)
                        .Image (imagePath);
                    column.Item ()
                        .AlignRight ()
                        .Text (title)
                        .FontSize (10)
                        .Bold ()
                        .FontColor (Colors.Grey.Darken2)
                        .DirectionFromRightToLeft ();
                    column.Item ()
                        .Text ($"{DateTime.Now:yyyy-MM-dd HH:mm}")
                        .FontSize (9)
                        .FontColor (Colors.Grey.Darken1);
                });
            });
            }
        private void ComposeContent<T> (IContainer container, List<T> data, System.Reflection.PropertyInfo [] properties)
            {
            container.PaddingVertical (10).Column (column =>
            {
                column.Spacing (10); //space between cards

                foreach (var item in data)
                    {
                    column.Item ().Element (cardContainer => CardStyle (cardContainer, item, properties));
                    }
            });
            }
        private void CardStyle (IContainer container, object item, System.Reflection.PropertyInfo [] properties)
            {
            container
                .Border (1)
                .BorderColor (Colors.Grey.Lighten4)
                .Background (Colors.White)
                .Padding (12)
                .ShowEntire ()
                .Column (column =>
                {
                    column.Spacing (8);
                    //title section
                    var firstAut = properties.FirstOrDefault (p => p.Name == "FirstAuthorName");
                    if (firstAut != null)
                        {
                        column.Item ()
                            .Text (firstAut.GetValue (item)?
                            .ToString () ?? "No Title")
                            .FontSize (12).Bold ()
                            .FontColor (Colors.Blue.Darken3)
                            .AlignRight ();
                        }
                    column.Item ().PaddingVertical (2).LineHorizontal (0.5f).LineColor ("#1F3C88");
                    //list of authors
                    var authors = properties.FirstOrDefault (p => p.Name == "Authors")?.GetValue (item) as List<PaperAuthor>;
                    if (authors != null && authors.Any ())
                        {
                        foreach (var author in authors)
                            {
                            column.Item ()
                                .Text (author.AuthorNameFa)
                                .DirectionFromRightToLeft ()
                                .FontSize (8).Bold ()
                                .FontColor (Colors.Grey.Lighten1)
                                .AlignRight ();
                            }
                        }
                    //details section
                    //flag to track if we already handled the Year row
                    bool yearRowHandled = false;
                    foreach (var prop in properties)
                        {
                        //skip these columns
                        if (new [] {
                            "PaperId"
                           ,"PaperTypeId"
                           ,"PaperFieldId"
                           ,"PaperNotes"
                           ,"Authors"
                           ,"PaperTags"
                           ,"FirstAuthorName"
                           ,"YearFa"
                            }.Contains (prop.Name))
                            continue;
                        var value = prop.GetValue (item)?.ToString ();
                        if (string.IsNullOrWhiteSpace (value))
                            continue;
                        //keep on one line: YearEn,YearFa 
                        if ((prop.Name == "YearEn" || prop.Name == "YearFa" || prop.Name == "PaperLang") && !yearRowHandled)
                            {
                            yearRowHandled = true; // Ensure we only do this once
                            column.Item ().Row (row =>
                            {
                                //get values
                                var yearEn = properties.FirstOrDefault (p => p.Name == "YearEn")?.GetValue (item)?.ToString ();
                                var yearFa = properties.FirstOrDefault (p => p.Name == "YearFa")?.GetValue (item)?.ToString ();
                                var lang = properties.FirstOrDefault (p => p.Name == "PaperLang")?.GetValue (item)?.ToString ();
                                //YearEn
                                if (!string.IsNullOrWhiteSpace (yearEn))
                                    {
                                    row.RelativeItem ().Text (text =>
                                    {
                                        text.Span ("Year En: ").FontSize (9).Italic ();
                                        text.Span (yearEn).FontSize (9);
                                    });
                                    }
                                row.ConstantItem (10); //spacer
                                //YearFa
                                if (!string.IsNullOrWhiteSpace (yearFa))
                                    {
                                    row.RelativeItem ().Text (text =>
                                    {
                                        text.Span ("Year Fa: ").FontSize (9).Italic ();
                                        text.Span (yearFa).FontSize (9);
                                    });
                                    }
                                row.ConstantItem (10); //spacer
                                //PaperLang
                                if (!string.IsNullOrWhiteSpace (lang))
                                    {
                                    row.RelativeItem ().Text (text =>
                                    {
                                        text.Span ("Lang: ").FontSize (9).Italic ();
                                        text.Span (lang).FontSize (9);
                                    });
                                    }
                            });
                            continue; //move to next property in the loop
                            }
                        //HANDLING OTHER PROPERTIES
                        column.Item ().Text (text =>
                        {
                            switch (prop.Name)
                                {
                                case "PaperTitleFa":
                                    column.Item ()
                                        .AlignRight () //force the "block" to the right side of the card
                                        .Text (text =>
                                        {
                                            text.Span (value)
                                                .FontSize (9)
                                                .FontColor (Colors.Red.Darken3)
                                                .DirectionFromRightToLeft (); //handle character ordering
                                        });
                                    break;
                                case "PaperTitleEn":
                                    text.Span (value).FontSize (9).FontColor (Colors.Red.Darken3).DirectionFromLeftToRight ();
                                    break;


                                case "Publisher":
                                    text.Span (value).FontSize (7).FontColor (Colors.Green.Darken3);
                                    break;

                                case "DOI":
                                    text.Span ("DOI: ").FontSize (7).SemiBold ();
                                    text.Span (value).FontSize (7).FontColor (Colors.Blue.Lighten1);
                                    break;

                                //case "PaperLang":
                                //    text.Span ("Lang: ").FontSize (9).Bold ();
                                //    text.Span (value).FontSize (9);
                                //    break;

                                //case "Detail":
                                //    text.Span (value).FontSize (8).FontColor (Colors.Blue.Lighten1);
                                //    break;

                                //case "URLx":
                                //    text.Span ("Url: ").FontSize (10).Bold ();
                                //    text.Span (value).FontSize (10);
                                //    break;

                                //default:
                                //    text.Span ($"{prop.Name}: ").FontSize (10).SemiBold ();
                                //    text.Span (value).FontSize (10);
                                //    break;
                                }
                        });
                        }
                });
            }
        private void ComposeFooter (IContainer container)
            {
            container.AlignCenter ().Text (x =>
            {
                x.Span ("صفحه ");
                x.CurrentPageNumber ();
                x.Span (" از ");
                x.TotalPages ();
            });
            }
        #endregion
        }
    }
