using System.ComponentModel.DataAnnotations;

namespace SuPapers.Models
    {
    public class Logx
        {
        public int AccAuthorId { get; set; } = 0;
        public DateTime LogDateTime { get; set; } = new DateTime ();
        public string LogString { get; set; }="";
        }

    public class Account 
        {
        public int AccountId { get; set; } = 0;
        public int AuthorId { get; set; } = 0;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public int AccountTags { get; set; } = 0;
        }
    public class Paper
        {
        public int PaperId { get; set; } = 0;
        public int PaperTypeId { get; set; } = 0;
        public int PaperFieldId { get; set; } = 0;
        public string PaperLang { get; set; } = "";
        public int YearEn { get; set; } = 0;
        public int YearFa { get; set; } = 0;
        public string PaperTitleEn { get; set; } = "";
        public string PaperTitleFa { get; set; } = "";
        public string JournalName { get; set; } = "";
        public string Detail { get; set; } = "";
        public string URL { get; set; } = "";
        public string PaperNotes { get; set; } = "";
        public int PaperTags { get; set; } = 0;
        public List<Author> Authors { get; set; } = new List<Author> ();
        }
    public class Author
        {
        public int AuthorId { get; set; } = 0;
        public int DepartmentId { get; set; } = 0;
        public string AuthorNameEn { get; set; } = "";
        public string AuthorNameFa { get; set; } = "";
        public string Mobile { get; set; } = "";
        public string Email { get; set; } = "";
        public int AuthorTags { get; set; } = 0;
        public int ZOrder { get; set; } = 1;
        public List<Paper> Papers { get; set; } = new List<Paper> ();
        }
    public class PaperAuthor
        {        
        public int PaperAuthorId { get; set;}
        public int PaperId { get; set;}
        public int AuthorId { get; set;}
        public int ZOrder { get; set;}
        }
    public class Department
        {
        public int DepartmentId {get; set;}
        public string DepartmentFa { get; set; } = "";
        }
    public class PaperType
        {        
        public int PaperTypeId { get; set;}
        public string PaperTypeFa { get; set; } = "";
        }
    public class PaperField
        {
        public int PaperFieldId {get; set;}
        public string PaperFieldEn { get; set; } = "";
        public string PaperFieldFa { get; set; } = "";
        }
    public class Journal
        {
        public int JournalId {get; set;}
        public string JournalEn { get; set; } = "";
        public string JournalFa { get; set; } = "";
        }
    public class Country
        {
        public int CountryId {get; set;}
        public string CountryEn { get; set; } = "";
        }
    }
